// Minimal out-of-process camera activity watcher using Windows Media Foundation's
// IMFSensorActivityMonitor (mfsensorgroup.dll). Detects ANY process streaming from
// ANY camera on Windows 10/11 (including 26H2 where ConsentStore\webcam can be stale).
//
// Protocol on stdout: one line per state change: "<pid>\n" (0 when no camera is active).
// Exits automatically when stdin closes (parent exited/unloaded).

#include <windows.h>
#include <wrl/client.h>

#include <atomic>
#include <cstdio>

using Microsoft::WRL::ComPtr;

namespace {
constexpr GUID kIID_Callback = {0x40386096, 0x6aa4, 0x4bc6, {0xa7, 0x05, 0xad, 0x34, 0xee, 0xb7, 0x56, 0xa6}};

struct SensorProcessActivity : IUnknown {
    virtual HRESULT STDMETHODCALLTYPE GetProcessId(ULONG* pPID) = 0;
    virtual HRESULT STDMETHODCALLTYPE GetStreamingState(BOOL* pfStreaming) = 0;
    virtual HRESULT STDMETHODCALLTYPE GetStreamingMode(int* pMode) = 0;
    virtual HRESULT STDMETHODCALLTYPE GetReportTime(FILETIME* pft) = 0;
};
struct SensorActivityReport : IUnknown {
    virtual HRESULT STDMETHODCALLTYPE GetFriendlyName(LPWSTR s, ULONG cch, ULONG* out) = 0;
    virtual HRESULT STDMETHODCALLTYPE GetSymbolicLink(LPWSTR s, ULONG cch, ULONG* out) = 0;
    virtual HRESULT STDMETHODCALLTYPE GetProcessActivityCount(ULONG* count) = 0;
    virtual HRESULT STDMETHODCALLTYPE GetProcessActivity(ULONG idx, SensorProcessActivity** act) = 0;
};
struct SensorActivitiesReport : IUnknown {
    virtual HRESULT STDMETHODCALLTYPE GetCount(ULONG* count) = 0;
    virtual HRESULT STDMETHODCALLTYPE GetActivityReport(ULONG idx, SensorActivityReport** rep) = 0;
    virtual HRESULT STDMETHODCALLTYPE GetActivityReportByDeviceName(LPCWSTR name, SensorActivityReport** rep) = 0;
};
struct SensorActivityMonitor : IUnknown {
    virtual HRESULT STDMETHODCALLTYPE Start() = 0;
    virtual HRESULT STDMETHODCALLTYPE Stop() = 0;
};

using MFCreateSensorActivityMonitor_t = HRESULT(WINAPI*)(void*, SensorActivityMonitor**);
using MFStartup_t = HRESULT(WINAPI*)(ULONG, DWORD);
using MFShutdown_t = HRESULT(WINAPI*)();

std::atomic<unsigned long> g_lastPid{0xFFFFFFFFul};

struct Callback final : IUnknown {
    std::atomic<ULONG> refs{1};
    HRESULT STDMETHODCALLTYPE QueryInterface(REFIID riid, void** ppv) override {
        if (riid == IID_IUnknown || riid == kIID_Callback) {
            *ppv = this;
            AddRef();
            return S_OK;
        }
        *ppv = nullptr;
        return E_NOINTERFACE;
    }
    ULONG STDMETHODCALLTYPE AddRef() override { return ++refs; }
    ULONG STDMETHODCALLTYPE Release() override {
        const ULONG r = --refs;
        if (r == 0) delete this;
        return r;
    }
    // Slot 3: IMFSensorActivitiesReportCallback::OnActivitiesReport
    virtual HRESULT STDMETHODCALLTYPE OnActivitiesReport(SensorActivitiesReport* rep) {
        ULONG activePid = 0;
        if (rep) {
            ULONG n = 0;
            if (SUCCEEDED(rep->GetCount(&n))) {
                for (ULONG i = 0; i < n && activePid == 0; ++i) {
                    ComPtr<SensorActivityReport> r;
                    if (FAILED(rep->GetActivityReport(i, r.GetAddressOf())) || !r) continue;
                    ULONG pc = 0;
                    if (FAILED(r->GetProcessActivityCount(&pc))) continue;
                    for (ULONG j = 0; j < pc; ++j) {
                        ComPtr<SensorProcessActivity> a;
                        if (FAILED(r->GetProcessActivity(j, a.GetAddressOf())) || !a) continue;
                        ULONG pid = 0;
                        BOOL streaming = FALSE;
                        if (SUCCEEDED(a->GetStreamingState(&streaming)) && streaming &&
                            SUCCEEDED(a->GetProcessId(&pid)) && pid != 0) {
                            activePid = pid;
                            break;
                        }
                    }
                }
            }
        }
        if (g_lastPid.exchange(activePid) != activePid) {
            printf("%lu\n", activePid);
            fflush(stdout);
        }
        return S_OK;
    }
    // Slot 4: Windows 11 state notification
    virtual HRESULT STDMETHODCALLTYPE OnState(HRESULT) { return S_OK; }
};
}  // namespace

int main() {
    if (FAILED(CoInitializeEx(nullptr, COINIT_MULTITHREADED))) return 1;
    HMODULE mfplat = LoadLibraryW(L"mfplat.dll");
    HMODULE mfsg = LoadLibraryW(L"mfsensorgroup.dll");
    if (!mfplat || !mfsg) return 2;
    auto pStartup = reinterpret_cast<MFStartup_t>(GetProcAddress(mfplat, "MFStartup"));
    auto pShutdown = reinterpret_cast<MFShutdown_t>(GetProcAddress(mfplat, "MFShutdown"));
    auto pCreate = reinterpret_cast<MFCreateSensorActivityMonitor_t>(
        GetProcAddress(mfsg, "MFCreateSensorActivityMonitor"));
    if (!pStartup || !pCreate) return 3;
    if (FAILED(pStartup(0x00020070, 0))) return 4;

    auto* cb = new Callback();
    SensorActivityMonitor* mon = nullptr;
    if (FAILED(pCreate(cb, &mon)) || !mon) {
        cb->Release();
        if (pShutdown) pShutdown();
        CoUninitialize();
        return 5;
    }
    if (FAILED(mon->Start())) {
        mon->Release();
        cb->Release();
        if (pShutdown) pShutdown();
        CoUninitialize();
        return 6;
    }

    // Block until parent closes our stdin pipe.
    HANDLE hIn = GetStdHandle(STD_INPUT_HANDLE);
    char buf[64];
    DWORD read = 0;
    while (hIn && hIn != INVALID_HANDLE_VALUE && ReadFile(hIn, buf, sizeof(buf), &read, nullptr) && read > 0) {
    }

    mon->Stop();
    mon->Release();
    cb->Release();
    if (pShutdown) pShutdown();
    CoUninitialize();
    return 0;
}

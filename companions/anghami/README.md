# Anghami companion (unofficial)

The Anghami desktop app does not publish a Windows media session, so the island cannot see it. This small helper publishes one on its behalf. The mod itself needs no changes for it.

With it, Anghami songs show their title, artist, cover, position and lyrics in the island, and play, pause, next, previous and the progress bar work.

## Install

**One-click setup:** download `Anghami-Island.zip` from [this release](https://github.com/mido200566/Dynamic-Island-for-Windows/releases/tag/anghami-island-1.1). It also installs a modified copy of the mod (1.5.1 with the right-to-left lyrics fix), and Windhawk if it is missing.

1. Install Anghami's Windows app from anghami.com, open it once and sign in.
2. Right-click the ZIP, choose **Extract All**, and open the new folder.
3. Double-click **Anghami Island Setup**. The program is not signed, so Windows may show "Windows protected your PC". If you trust the source, press **More info**, then **Run anyway**.
4. Press **Install**, and **Yes** if Windows asks for permission.
5. Keep opening Anghami from its usual icon.

**From source (helper only):** run `build.ps1`, open `AnghamiIsland.exe` and press **Install**. It uses the C# compiler that ships with Windows.

**Not working?** Close Anghami and open it again from its usual icon. If that does not help, run the setup again.

**Remove:** Windows Settings > Apps > Installed apps > **Anghami Island (unofficial)** > **Uninstall**.

<div dir="rtl">

### التثبيت بالعربية

1. ثبّت تطبيق أنغامي لويندوز من anghami.com، وافتحه مرة واحدة وسجّل الدخول.
2. حمّل `Anghami-Island.zip` من [هنا](https://github.com/mido200566/Dynamic-Island-for-Windows/releases/tag/anghami-island-1.1)، ثم اضغط عليه بالزر الأيمن واختر **Extract All** وافتح المجلد الجديد.
3. اضغط مرتين على **Anghami Island Setup**. البرنامج غير موقّع، لذلك قد تظهر نافذة "Windows protected your PC". إذا كنت تثق بالمصدر فاضغط **More info** ثم **Run anyway**.
4. اضغط **تثبيت**، ثم **نعم** إذا طلب ويندوز الإذن.
5. افتح أنغامي من أيقونته المعتادة دائماً.

**لا يعمل؟** أغلق أنغامي ثم افتحه من أيقونته المعتادة، أو شغّل ملف التثبيت مرة أخرى.

**الإزالة:** إعدادات ويندوز > Apps > Installed apps > **Anghami Island (unofficial)** > **Uninstall**.

</div>

## How it works

- It starts Anghami with `--remote-debugging-pipe`, a private pair of pipes that only Anghami and the helper hold. No network port is opened. Through it, the helper reads the player's exact position and cover address, and seeks.
- If Anghami was opened some other way, it falls back to the window title, media keys and the elapsed time from Anghami's accessible text. The position can then be up to about half a second off, and seeking and covers are not available.
- It publishes all of this through `SystemMediaTransportControls` under Anghami's own app ID.

## What it changes

- Copies itself to `%USERPROFILE%\AnghamiIsland` and starts at sign-in.
- Points the user's Anghami shortcuts (desktop, Start menu, taskbar) at itself. The originals are kept and put back on removal.
- Adds an entry under Installed apps.

It does not modify Anghami's files. Its only network access is downloading covers from Anghami's picture server.

## Limits

- Tested with Anghami 2.4.0 on one Windows 11 x64 PC. An Anghami update could break it.
- Lyrics still come from LRCLIB, so songs missing there show "No lyrics found".

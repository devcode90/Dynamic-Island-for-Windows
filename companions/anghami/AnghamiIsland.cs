// Reports the Anghami desktop app's current song to Windows, so media overlays can show it.
// Reads Anghami's window title, and the elapsed time from its windows (through accessibility).
// Opened with "AnghamiIsland.exe --open", Anghami also gives it the exact position and the cover, and
// overlays can move the song. The cover comes from Anghami's picture server; nothing else goes online.
// Installing puts it in the user's folder, starts it at sign-in, and makes Anghami's own shortcuts open
// Anghami through it. Removing it undoes all of that. Stop it with: AnghamiIsland.exe --stop
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading;
using Accessibility;
using Windows.Media;
using Windows.Media.Playback;

[assembly: System.Reflection.AssemblyTitle("Anghami Island (unofficial)")]
[assembly: System.Reflection.AssemblyProduct("Anghami Island")]
[assembly: System.Reflection.AssemblyVersion("1.1.0.0")]
[assembly: System.Reflection.AssemblyFileVersion("1.1.0.0")]

static partial class Program
{
    delegate bool EnumProc(IntPtr h, IntPtr l);
    [DllImport("user32.dll")] static extern bool EnumWindows(EnumProc p, IntPtr l);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder s, int n);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
    [DllImport("user32.dll")] static extern void keybd_event(byte vk, byte scan, uint flags, UIntPtr extra);
    [DllImport("user32.dll")] static extern bool AllowSetForegroundWindow(int pid);
    [DllImport("shell32.dll", CharSet = CharSet.Unicode)] static extern int SetCurrentProcessExplicitAppUserModelID(string id);

    const string PlayMark = "\u25B6";
    const byte VkNext = 0xB0, VkPrevious = 0xB1, VkPlayPause = 0xB3;

    static readonly AnghamiLink link = new AnghamiLink();
    static SystemMediaTransportControls controls;
    static volatile bool playing;
    static volatile bool active;
    static readonly object keyLock = new object();
    static DateTime lastKey = DateTime.MinValue;

    // Finds the song title. "▶ Song - Artist" while playing, "Song - Artist" while paused.
    static int turn;
    static string foundSong;
    static bool foundPlaying;

    // The clock is read ten times a second; the title only needs half of that.
    static string FindSong(out bool isPlaying)
    {
        if (turn++ % 2 == 0) foundSong = ScanSong(out foundPlaying);
        isPlaying = foundPlaying;
        return foundSong;
    }

    static string ScanSong(out bool isPlaying)
    {
        isPlaying = false;
        Process[] procs = Process.GetProcessesByName("Anghami");
        if (procs.Length == 0) return null;
        var ids = new System.Collections.Generic.HashSet<uint>();
        foreach (Process p in procs) { ids.Add((uint)p.Id); p.Dispose(); }

        string marked = null, plain = null;
        EnumWindows(delegate(IntPtr h, IntPtr l)
        {
            uint pid;
            GetWindowThreadProcessId(h, out pid);
            if (!ids.Contains(pid)) return true;
            var cls = new StringBuilder(64);
            GetClassName(h, cls, cls.Capacity);
            if (!cls.ToString().StartsWith("Chrome_WidgetWin")) return true;
            var text = new StringBuilder(1024);
            GetWindowText(h, text, text.Capacity);
            string t = text.ToString().Trim();
            if (t.StartsWith(PlayMark)) marked = t.Substring(PlayMark.Length).Trim('\uFE0F', ' ');
            else if (plain == null && t.Contains(" - ") && !t.StartsWith("Anghami", StringComparison.OrdinalIgnoreCase)) plain = t;
            return true;
        }, IntPtr.Zero);

        isPlaying = !string.IsNullOrEmpty(marked);
        return isPlaying ? marked : plain;
    }

    // Anghami listens for the media keys itself, so its controls are driven with them.
    static void SendKey(byte vk)
    {
        lock (keyLock)
        {
            // If Anghami ever stops claiming the keys they come back here; this breaks that loop.
            if (!active || (DateTime.UtcNow - lastKey).TotalMilliseconds < 400) return;
            lastKey = DateTime.UtcNow;
        }
        keybd_event(vk, 0, 1, UIntPtr.Zero);
        keybd_event(vk, 0, 3, UIntPtr.Zero);
    }

    static void PlayPause() { if (!link.PlayPause()) SendKey(VkPlayPause); }

    static volatile bool moved;
    static void OnSeek(SystemMediaTransportControls s, PlaybackPositionChangeRequestedEventArgs e)
    {
        if (link.Seek(e.RequestedPlaybackPosition.TotalSeconds)) moved = true;
    }

    static string wantedCover;
    static void ShowCover(string url)
    {
        wantedCover = url;
        ThreadPool.QueueUserWorkItem(delegate
        {
            try
            {
                var picture = Cover.Load(url);
                if (picture == null || wantedCover != url) return;
                controls.DisplayUpdater.Thumbnail = picture;
                controls.DisplayUpdater.Update();
            }
            catch (Exception ex) { Trace.WriteLine("AnghamiIsland: " + ex); }
        });
    }

    static void OnButton(SystemMediaTransportControls s, SystemMediaTransportControlsButtonPressedEventArgs e)
    {
        switch (e.Button)
        {
            case SystemMediaTransportControlsButton.Play: if (!playing) PlayPause(); break;
            case SystemMediaTransportControlsButton.Pause: if (playing) PlayPause(); break;
            case SystemMediaTransportControlsButton.Next: SendKey(VkNext); break;
            case SystemMediaTransportControlsButton.Previous: SendKey(VkPrevious); break;
        }
    }

    [MTAThread]
    static void Main(string[] args)
    {
        string arg = args.Length > 0 ? args[0] : "";
        if (arg == "--install") { Setup.OnUiThread(delegate { Setup.Install(); }); return; }
        if (arg == "--uninstall-quiet") { Setup.OnUiThread(Setup.Uninstall); return; }
        if (arg == "--uninstall" || (arg == "" && !Setup.IsInstalledCopy)) { Setup.OnUiThread(delegate { Setup.ShowWindow(arg != ""); }); return; }
        using (var stop = new EventWaitHandle(false, EventResetMode.ManualReset, "Local\\AnghamiIslandStop"))
        {
            if (args.Length > 0 && args[0] == "--stop") { stop.Set(); Thread.Sleep(1500); return; }
            bool open = args.Length > 0 && args[0] == "--open";
            bool first;
            using (var openRequest = new EventWaitHandle(false, EventResetMode.AutoReset, "Local\\AnghamiIslandOpen"))
            using (var mutex = new Mutex(true, "Local\\AnghamiIslandRunning", out first))
            {
                if (open) { AllowSetForegroundWindow(-1); openRequest.Set(); }
                if (!first) return;
                // Use Anghami's own app id so overlays show its name and icon.
                SetCurrentProcessExplicitAppUserModelID("com.squirrel.anghami.Anghami");
                if (Setup.IsInstalledCopy && Setup.Installed) Setup.OnUiThread(delegate { Setup.PointShortcuts(); });
                Run(stop, openRequest);
            }
        }
    }

    static void Run(EventWaitHandle stop, EventWaitHandle openRequest)
    {
        var player = new MediaPlayer();
        player.CommandManager.IsEnabled = false;
        SystemMediaTransportControls smtc = player.SystemMediaTransportControls;
        smtc.IsPlayEnabled = smtc.IsPauseEnabled = smtc.IsNextEnabled = smtc.IsPreviousEnabled = true;
        smtc.ButtonPressed += OnButton;
        smtc.IsEnabled = false;
        controls = smtc;

        string shown = null, cover = null;
        bool seekable = false;
        double lastPos = -1, lastDur = -1;
        bool lastPaused = false;
        Stopwatch lastSent = null;
        int misses = 0;
        var clock = new SongClock();
        // The island reads the like state here and sets the event to change it. Both go away with this program.
        var likeShared = System.IO.MemoryMappedFiles.MemoryMappedFile.CreateOrOpen("Local\\AnghamiIslandLike", 4);
        var likeState = likeShared.CreateViewAccessor(0, 4);
        var likeToggle = new EventWaitHandle(false, EventResetMode.AutoReset, "Local\\AnghamiIslandLikeToggle");
        do
        {
            try
            {
                if (openRequest.WaitOne(0)) link.Launch();
                bool now;
                string song = FindSong(out now);
                if (song == null)
                {
                    // Tolerate a brief blank title between songs.
                    if (active && ++misses >= 20)
                    {
                        active = playing = false;
                        likeState.Write(0, 0);
                        shown = cover = wantedCover = null;
                        smtc.PlaybackStatus = MediaPlaybackStatus.Closed;
                        smtc.DisplayUpdater.ClearAll();
                        smtc.DisplayUpdater.Update();
                        smtc.IsEnabled = false;
                    }
                    continue;
                }
                misses = 0;
                bool starting = !active;
                if (song != shown) clock.Reset();
                if (song != shown) { cover = wantedCover = null; smtc.DisplayUpdater.Thumbnail = null; }
                if (starting) { smtc.IsEnabled = true; active = true; }
                if (song != shown)
                {
                    int cut = song.LastIndexOf(" - ", StringComparison.Ordinal);
                    SystemMediaTransportControlsDisplayUpdater du = smtc.DisplayUpdater;
                    du.Type = MediaPlaybackType.Music;
                    du.MusicProperties.Title = cut > 0 ? song.Substring(0, cut).Trim() : song;
                    du.MusicProperties.Artist = cut > 0 ? song.Substring(cut + 3).Trim() : "";
                    du.Update();
                    shown = song;
                }
                if (starting || now != playing)
                {
                    playing = now;
                    smtc.PlaybackStatus = now ? MediaPlaybackStatus.Playing : MediaPlaybackStatus.Paused;
                }

                AnghamiLink.State st = link.Read();
                likeState.Write(0, st == null ? 0 : st.Like);
                if (likeToggle.WaitOne(0) && st != null) link.ToggleLike();
                // Offer moving the song only while it can work.
                if ((st != null) != seekable)
                {
                    seekable = st != null;
                    if (seekable) smtc.PlaybackPositionChangeRequested += OnSeek; else smtc.PlaybackPositionChangeRequested -= OnSeek;
                    lastSent = null;
                    clock.Reset();
                }
                if (st == null)
                {
                    if (clock.Update(now)) smtc.UpdateTimelineProperties(clock.Timeline());
                    continue;
                }
                if (!string.IsNullOrEmpty(st.Cover) && st.Cover != cover && st.Title.Length > 0 && song.StartsWith(st.Title.Trim())) { cover = st.Cover; ShowCover(cover); }
                double expected = lastSent == null ? -1 : lastPos + (lastPaused ? 0 : lastSent.Elapsed.TotalSeconds);
                double at = st.Position + (st.Paused ? 0 : st.Age.Elapsed.TotalSeconds);
                if (lastSent == null || moved || st.Paused != lastPaused || st.Duration != lastDur || Math.Abs(at - expected) > 0.08 || (!st.Paused && lastSent.Elapsed.TotalSeconds > 5))
                {
                    moved = false;
                    var t = new SystemMediaTransportControlsTimelineProperties();
                    t.StartTime = t.MinSeekTime = TimeSpan.Zero;
                    t.EndTime = t.MaxSeekTime = TimeSpan.FromSeconds(st.Duration);
                    t.Position = TimeSpan.FromSeconds(Math.Min(at, st.Duration));
                    smtc.UpdateTimelineProperties(t);
                    lastPos = at; lastDur = st.Duration; lastPaused = st.Paused; lastSent = Stopwatch.StartNew();
                }
            }
            catch (Exception ex) { Trace.WriteLine("AnghamiIsland: " + ex); }
        } while (!stop.WaitOne(100));

        likeToggle.Dispose(); likeState.Dispose(); likeShared.Dispose();
        smtc.IsEnabled = false;
        player.Dispose();
    }
}
// Follows the clock in Anghami's main window. The tray popup shows the same time up to a second
// later, so it only supplies the song length, and the position when the main clock is not updating.
sealed class SongClock
{
    // The popup changes up to a second late, and by a different amount for each song: use the middle.
    const double TrayLag = 0.4;
    string lastMain, lastTray;
    double anchor = -1;        // song position in seconds when `since` started, or -1 while unknown
    double duration;
    bool running, dirty;
    bool exact;                // the position came from the main window
    readonly Stopwatch since = new Stopwatch();
    readonly Stopwatch sent = Stopwatch.StartNew();
    readonly Stopwatch mainTick = new Stopwatch();
    readonly Queue<double> late = new Queue<double>();

    double Now { get { return anchor + (running ? since.Elapsed.TotalSeconds : 0); } }

    public void Reset() { anchor = -1; duration = 0; exact = false; late.Clear(); dirty = true; }

    void Set(double pos) { anchor = pos; since.Restart(); late.Clear(); dirty = true; }

    // A clock has just shown a new second. It can only be late, never early, so the song is at
    // `pos` or a little past it: move forward at once, but back only if every recent tick agrees.
    void Tick(double pos, bool fromMain)
    {
        if (!fromMain && exact)
        {
            // Better known already: the popup only tells us about jumps, and the least it can be.
            double behind = pos - Now;
            if (Math.Abs(behind) > 1.6) { exact = false; Set(pos + TrayLag); }
            else if (behind > 0.03) Set(pos);
            return;
        }
        if (!fromMain) pos += TrayLag;
        if (anchor < 0) { exact = fromMain; Set(pos); return; }
        double diff = pos - Now;
        if (fromMain && !exact) { exact = true; Set(pos); return; }
        if (diff > 0.03 || diff < -1.6) { Set(pos); return; }
        late.Enqueue(diff);
        if (late.Count < 6) return;
        double best = double.MinValue;
        foreach (double x in late) best = Math.Max(best, x);
        if (best < -0.25) Set(Now + best); else late.Dequeue();
    }

    // Returns true when Windows should be given a fresh position.
    public bool Update(bool playing)
    {
        if (playing != running)
        {
            if (anchor >= 0) anchor = Now;
            since.Restart();
            running = playing;
            late.Clear();
            dirty = true;
        }
        int pos, dur, mainPos;
        string tray = TrayTime.Read(out pos, out dur);
        string main = TrayTime.ReadMain(tray != null ? pos : -1, dur, out mainPos);
        if (tray != null && dur != duration) { duration = dur; dirty = true; }
        if (main != null && lastMain != null && main != lastMain)
        {
            mainTick.Restart();
            Tick(mainPos, true);
        }
        else if (tray != null && tray != lastTray && (!mainTick.IsRunning || mainTick.Elapsed.TotalSeconds > 2.5)) Tick(pos, false);
        else if (anchor < 0 && !playing && tray != null) Set(pos);
        if (main != null) lastMain = main;
        if (tray != null) lastTray = tray;
        if (!dirty && !(running && anchor >= 0 && sent.Elapsed.TotalSeconds >= 5)) return false;
        dirty = false;
        sent.Restart();
        return true;
    }

    public SystemMediaTransportControlsTimelineProperties Timeline()
    {
        var end = TimeSpan.FromSeconds(anchor < 0 ? 0 : duration);
        var t = new SystemMediaTransportControlsTimelineProperties();
        t.StartTime = t.MinSeekTime = TimeSpan.Zero;
        t.EndTime = t.MaxSeekTime = end;
        t.Position = TimeSpan.FromSeconds(anchor < 0 ? 0 : Math.Min(Now, duration));
        return t;
    }
}

static class TrayTime
{
    delegate bool EnumProc(IntPtr h, IntPtr l);
    [DllImport("user32.dll")] static extern bool EnumWindows(EnumProc p, IntPtr l);
    [DllImport("user32.dll")] static extern bool EnumChildWindows(IntPtr h, EnumProc p, IntPtr l);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder s, int n);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
    [DllImport("user32.dll")] static extern IntPtr SendMessageTimeout(IntPtr h, uint m, IntPtr w, IntPtr l, uint f, uint ms, out IntPtr r);
    [DllImport("oleacc.dll")] static extern int AccessibleObjectFromWindow(IntPtr h, uint id, ref Guid g, [MarshalAs(UnmanagedType.IUnknown)] out object o);
    [DllImport("oleacc.dll")] static extern int AccessibleChildren(IAccessible a, int start, int n, [Out, MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] object[] c, out int got);

    // English layout is "1:03 / " + "3:49"; the Arabic one is "3:49" + " / 1:03".
    static readonly System.Text.RegularExpressions.Regex English = new System.Text.RegularExpressions.Regex(@"^\s*([\d:]+)\s*/\s*\|\s*([\d:]+)\s*$");
    static readonly System.Text.RegularExpressions.Regex Arabic = new System.Text.RegularExpressions.Regex(@"^\s*([\d:]+)\s*\|\s*/\s*([\d:]+)\s*$");

    static IAccessible box;    // the element holding both time labels
    static DateTime nextSearch = DateTime.MinValue;

    public static string Read(out int pos, out int dur)
    {
        pos = dur = 0;
        string text = box == null ? null : Labels(box);
        if (text != null && Parse(text, out pos, out dur)) return text;
        if (DateTime.UtcNow < nextSearch) return null;
        nextSearch = DateTime.UtcNow.AddSeconds(1.5);
        box = Find();
        text = box == null ? null : Labels(box);
        return text != null && Parse(text, out pos, out dur) ? text : null;
    }

    static bool Parse(string text, out int pos, out int dur)
    {
        pos = dur = 0;
        var m = English.Match(text);
        bool arabic = !m.Success;
        if (arabic) m = Arabic.Match(text);
        if (!m.Success) return false;
        int a = Seconds(m.Groups[1].Value), b = Seconds(m.Groups[2].Value);
        pos = arabic ? b : a;
        dur = arabic ? a : b;
        return dur > 0 && pos >= 0 && pos <= dur + 1;
    }

    static int Seconds(string s)
    {
        int total = 0;
        foreach (string part in s.Split(':')) { int n; if (!int.TryParse(part, out n)) return -1; total = total * 60 + n; }
        return total;
    }

    static List<IAccessible> Children(IAccessible a, int max)
    {
        var list = new List<IAccessible>();
        int count = 0;
        try { count = a.accChildCount; } catch { }
        if (count <= 0 || count > max) return list;
        var kids = new object[count];
        int got;
        AccessibleChildren(a, 0, count, kids, out got);
        for (int i = 0; i < got; i++) { var k = kids[i] as IAccessible; if (k != null) list.Add(k); }
        return list;
    }

    static string Name(IAccessible a) { try { return a.get_accName(0) ?? ""; } catch { return ""; } }

    // Joins the two labels as "first|second"; each may sit one level down.
    static string Labels(IAccessible a)
    {
        var kids = Children(a, 4);
        if (kids.Count != 2) return null;
        var parts = new string[2];
        for (int i = 0; i < 2; i++)
        {
            parts[i] = Name(kids[i]);
            if (parts[i].Length == 0) { var inner = Children(kids[i], 4); if (inner.Count > 0) parts[i] = Name(inner[0]); }
        }
        return parts[0] + "|" + parts[1];
    }

    static readonly System.Text.RegularExpressions.Regex Time = new System.Text.RegularExpressions.Regex(@"^\d{1,3}(:\d\d){1,2}$");
    static IAccessible mainBox;    // the main window's player bar: elapsed and remaining time
    static int mainIndex = -1;     // which of the two is the elapsed one (depends on the language), -1 = not known yet
    static DateTime nextMainSearch = DateTime.MinValue;

    static List<string> Times(IAccessible a, int max)
    {
        var list = new List<string>();
        foreach (IAccessible k in Children(a, max)) { string n = Name(k).Trim(); if (Time.IsMatch(n)) list.Add(n); }
        return list;
    }

    // The main window stops updating while it is covered, so an old time must not decide which is which.
    static string Elapsed(List<string> t, int trayPos, out int pos)
    {
        pos = 0;
        if (mainIndex < 0 && trayPos >= 0)
        {
            bool first = Math.Abs(Seconds(t[0]) - trayPos) <= 2, second = Math.Abs(Seconds(t[1]) - trayPos) <= 2;
            if (first != second) mainIndex = first ? 0 : 1;
        }
        if (mainIndex < 0) return null;
        pos = Seconds(t[mainIndex]);
        return t[mainIndex];
    }

    // The elapsed time shown in the main window. The tray's values are used to recognise it.
    public static string ReadMain(int trayPos, int trayDur, out int pos)
    {
        pos = 0;
        if (mainBox != null)
        {
            var t = Times(mainBox, 20);
            if (t.Count == 2) return Elapsed(t, trayPos, out pos);
            mainBox = null;
            mainIndex = -1;
        }
        if (trayPos < 0 || DateTime.UtcNow < nextMainSearch) return null;
        nextMainSearch = DateTime.UtcNow.AddSeconds(3);
        foreach (IntPtr v in Views())
        {
            object root;
            var iid = new Guid("618736e0-3c3d-11cf-810c-00aa00389b71");
            if (AccessibleObjectFromWindow(v, 0xFFFFFFFC, ref iid, out root) != 0) continue;
            var queue = new Queue<KeyValuePair<IAccessible, int>>();
            queue.Enqueue(new KeyValuePair<IAccessible, int>((IAccessible)root, 0));
            for (int seen = 0; queue.Count > 0 && seen < 200; seen++)
            {
                var item = queue.Dequeue();
                var t = Times(item.Key, 20);
                if (t.Count == 2)
                {
                    int a = Seconds(t[0]), b = Seconds(t[1]);
                    if (Math.Abs(a + b - trayDur) <= 2 || Math.Abs(a - trayDur) <= 1 || Math.Abs(b - trayDur) <= 1)
                    {
                        mainBox = item.Key;
                        return Elapsed(t, trayPos, out pos);
                    }
                }
                if (item.Value < 7) foreach (IAccessible k in Children(item.Key, 40)) queue.Enqueue(new KeyValuePair<IAccessible, int>(k, item.Value + 1));
            }
        }
        return null;
    }

    static List<IntPtr> Views()
    {
        var ids = new HashSet<uint>();
        foreach (Process p in Process.GetProcessesByName("Anghami")) { ids.Add((uint)p.Id); p.Dispose(); }
        var views = new List<IntPtr>();
        EnumWindows(delegate(IntPtr h, IntPtr l)
        {
            uint pid;
            GetWindowThreadProcessId(h, out pid);
            if (ids.Contains(pid)) EnumChildWindows(h, delegate(IntPtr c, IntPtr z)
            {
                var cls = new StringBuilder(64);
                GetClassName(c, cls, cls.Capacity);
                if (cls.ToString() == "Chrome_RenderWidgetHostHWND") views.Add(c);
                return true;
            }, IntPtr.Zero);
            return true;
        }, IntPtr.Zero);
        return views;
    }

    static IAccessible Find()
    {
        foreach (IntPtr v in Views())
        {
            // Asks the app to publish its accessible text (WM_GETOBJECT, id 1).
            IntPtr r;
            SendMessageTimeout(v, 0x3D, IntPtr.Zero, (IntPtr)1, 2, 500, out r);
            object root;
            var iid = new Guid("618736e0-3c3d-11cf-810c-00aa00389b71");
            if (AccessibleObjectFromWindow(v, 0xFFFFFFFC, ref iid, out root) != 0) continue;
            var queue = new Queue<KeyValuePair<IAccessible, int>>();
            queue.Enqueue(new KeyValuePair<IAccessible, int>((IAccessible)root, 0));
            // The popup is small; the limits skip its long song queue and the big main window.
            for (int seen = 0; queue.Count > 0 && seen < 150; seen++)
            {
                var item = queue.Dequeue();
                int a, b;
                string text = Labels(item.Key);
                if (text != null && Parse(text, out a, out b)) return item.Key;
                if (item.Value < 6) foreach (IAccessible k in Children(item.Key, 40)) queue.Enqueue(new KeyValuePair<IAccessible, int>(k, item.Value + 1));
            }
        }
        return null;
    }
}

// A private connection to Anghami, available when Anghami was opened with "AnghamiIsland.exe --open".
// It is a pair of pipes that only Anghami and this program hold: no network port is opened, so other
// programs cannot use it. It gives the exact position, the cover, and lets overlays move the song.
sealed class AnghamiLink
{
    [StructLayout(LayoutKind.Sequential)] struct Security { public int Size; public IntPtr Descriptor; public int Inherit; }
    [StructLayout(LayoutKind.Sequential)] struct Startup
    {
        public int Size; public IntPtr R1, Desktop, Title; public int X, Y, W, H, CharsX, CharsY, Fill, Flags;
        public short Show, ExtraSize; public IntPtr Extra, In, Out, Err;
    }
    [StructLayout(LayoutKind.Sequential)] struct Started { public IntPtr Process, Thread; public int Pid, Tid; }
    [DllImport("kernel32.dll", SetLastError = true)] static extern bool CreatePipe(out IntPtr read, out IntPtr write, ref Security s, int size);
    [DllImport("kernel32.dll", SetLastError = true)] static extern bool SetHandleInformation(IntPtr h, int mask, int flags);
    [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr h);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    static extern bool CreateProcess(string app, StringBuilder cmd, IntPtr ps, IntPtr ts, bool inherit, uint flags, IntPtr env, string dir, ref Startup si, out Started pi);

    public sealed class State
    {
        public double Position, Duration;
        public bool Paused;
        public int Like;    // 0 = unknown, 1 = not liked, 2 = liked
        public string Title, Artist, Cover;
        public Stopwatch Age;
    }

    // Remembers the player Anghami last started; the page itself keeps it out of reach.
    const string Hook = "(()=>{if(window.__anghamiIsland)return;const s=window.__anghamiIsland={el:null},p=HTMLMediaElement.prototype,o=p.play;" +
        "p.play=function(){s.el=this;return o.apply(this,arguments)}})()";
    // The heart next to the song in Anghami's own player bar.
    const string LikeIcon = "'.player-wrapper use[*|href=\"#all--like\"],.player-wrapper use[*|href=\"#all--liked\"]'";
    const string Query = "(()=>{const s=window.__anghamiIsland,a=s&&s.el;if(!a||!(a.duration>1))return null;const m=navigator.mediaSession.metadata;" +
        "return [a.currentTime,a.duration,a.paused,m?m.title:'',m?m.artist:'',m&&m.artwork.length?m.artwork[0].src:'',(h=>!h?0:/#all--liked$/.test(h.getAttribute('xlink:href'))?2:1)(document.querySelector(" + LikeIcon + "))]})()";

    readonly System.Web.Script.Serialization.JavaScriptSerializer json = new System.Web.Script.Serialization.JavaScriptSerializer { MaxJsonLength = 32 << 20 };
    readonly object gate = new object();
    readonly Dictionary<int, ManualResetEventSlim> waiting = new Dictionary<int, ManualResetEventSlim>();
    readonly Dictionary<int, Dictionary<string, object>> replies = new Dictionary<int, Dictionary<string, object>>();
    System.IO.FileStream input, output;
    volatile bool open;
    volatile string session;
    int lastId;
    DateTime nextAttach;

    public bool Open { get { return open; } }

    // The Squirrel stub next to the app folders cannot pass the pipes on, so use the newest version directly.
    public static string FindExe()
    {
        string root = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "anghami");
        string best = null;
        var bestVersion = new Version(0, 0);
        if (!System.IO.Directory.Exists(root)) return null;
        foreach (string dir in System.IO.Directory.GetDirectories(root, "app-*"))
        {
            Version v;
            string exe = System.IO.Path.Combine(dir, "Anghami.exe");
            if (Version.TryParse(System.IO.Path.GetFileName(dir).Substring(4), out v) && v > bestVersion && System.IO.File.Exists(exe)) { best = exe; bestVersion = v; }
        }
        return best;
    }

    // Opens Anghami. If it is already running this only brings its window forward.
    public void Launch()
    {
        string exe = FindExe();
        if (exe == null) return;
        Process[] running = Process.GetProcessesByName("Anghami");
        foreach (Process p in running) p.Dispose();
        if (running.Length > 0) { Process.Start(new ProcessStartInfo(exe) { UseShellExecute = false }).Dispose(); return; }

        Close();
        var sa = new Security { Size = Marshal.SizeOf(typeof(Security)), Inherit = 1 };
        IntPtr theirRead, ourWrite, ourRead, theirWrite;
        if (!CreatePipe(out theirRead, out ourWrite, ref sa, 0)) return;
        if (!CreatePipe(out ourRead, out theirWrite, ref sa, 0)) { CloseHandle(theirRead); CloseHandle(ourWrite); return; }
        SetHandleInformation(ourWrite, 1, 0);
        SetHandleInformation(ourRead, 1, 0);

        // Anghami expects the pipes as C file numbers 3 and 4. This is the C runtime's own layout for
        // handing file numbers to a child: count, one flag byte each, then one handle each.
        const int count = 5;
        int size = 4 + count + count * IntPtr.Size;
        IntPtr extra = Marshal.AllocHGlobal(size);
        Marshal.WriteInt32(extra, count);
        for (int i = 0; i < count; i++)
        {
            Marshal.WriteByte(extra, 4 + i, (byte)(i < 3 ? 0 : 9));    // 9 = open pipe
            Marshal.WriteIntPtr(extra, 4 + count + i * IntPtr.Size, i == 3 ? theirRead : i == 4 ? theirWrite : (IntPtr)(-1));
        }
        var si = new Startup { Size = Marshal.SizeOf(typeof(Startup)), ExtraSize = (short)size, Extra = extra };
        Started pi;
        bool ok = CreateProcess(exe, new StringBuilder("\"" + exe + "\" --remote-debugging-pipe"), IntPtr.Zero, IntPtr.Zero, true, 0, IntPtr.Zero, System.IO.Path.GetDirectoryName(exe), ref si, out pi);
        Marshal.FreeHGlobal(extra);
        CloseHandle(theirRead);
        CloseHandle(theirWrite);
        if (!ok) { CloseHandle(ourWrite); CloseHandle(ourRead); return; }
        CloseHandle(pi.Process);
        CloseHandle(pi.Thread);

        output = new System.IO.FileStream(new Microsoft.Win32.SafeHandles.SafeFileHandle(ourWrite, true), System.IO.FileAccess.Write, 1);
        input = new System.IO.FileStream(new Microsoft.Win32.SafeHandles.SafeFileHandle(ourRead, true), System.IO.FileAccess.Read, 1);
        session = null;
        nextAttach = DateTime.MinValue;
        open = true;
        var from = input;
        new Thread(() => Listen(from)) { IsBackground = true }.Start();
    }

    // Messages end with a zero byte.
    void Listen(System.IO.FileStream from)
    {
        var message = new System.IO.MemoryStream();
        var chunk = new byte[65536];
        try
        {
            int n;
            while ((n = from.Read(chunk, 0, chunk.Length)) > 0)
                for (int i = 0; i < n; i++)
                {
                    if (chunk[i] != 0) { message.WriteByte(chunk[i]); continue; }
                    string text = Encoding.UTF8.GetString(message.ToArray());
                    message.SetLength(0);
                    var reply = json.DeserializeObject(text) as Dictionary<string, object>;
                    if (reply == null || !reply.ContainsKey("id")) continue;
                    int id = Convert.ToInt32(reply["id"]);
                    lock (waiting) { ManualResetEventSlim w; if (waiting.TryGetValue(id, out w)) { replies[id] = reply; w.Set(); } }
                }
        }
        catch (Exception ex) { Trace.WriteLine("AnghamiIsland: " + ex); }
        if (from == input) { open = false; session = null; }
    }

    void Close()
    {
        open = false;
        session = null;
        try { if (output != null) output.Dispose(); } catch { }
        output = null;
    }

    Dictionary<string, object> Call(string method, object args, string target)
    {
        if (!open) return null;
        int id = Interlocked.Increment(ref lastId);
        var done = new ManualResetEventSlim();
        lock (waiting) waiting[id] = done;
        try
        {
            var m = new Dictionary<string, object> { { "id", id }, { "method", method }, { "params", args } };
            if (target != null) m["sessionId"] = target;
            byte[] bytes = Encoding.UTF8.GetBytes(json.Serialize(m) + "\0");
            lock (gate) { output.Write(bytes, 0, bytes.Length); output.Flush(); }
            if (!done.Wait(2000)) return null;
            lock (waiting) return replies[id].ContainsKey("result") ? replies[id]["result"] as Dictionary<string, object> : null;
        }
        catch (Exception ex) { Trace.WriteLine("AnghamiIsland: " + ex); return null; }
        finally { lock (waiting) { waiting.Remove(id); replies.Remove(id); } }
    }

    bool Run(string script, out object value)
    {
        value = null;
        string s = session;
        if (s == null) return false;
        // userGesture: Anghami refuses to start playing after a fresh launch without one.
        var r = Call("Runtime.evaluate", new Dictionary<string, object> { { "expression", script }, { "returnByValue", true }, { "userGesture", true } }, s);
        if (r == null) { session = null; return false; }
        if (r.ContainsKey("exceptionDetails")) return false;
        var result = r["result"] as Dictionary<string, object>;
        if (result != null) result.TryGetValue("value", out value);
        return true;
    }

    void Attach()
    {
        if (DateTime.UtcNow < nextAttach) return;
        nextAttach = DateTime.UtcNow.AddSeconds(1);
        var r = Call("Target.getTargets", new Dictionary<string, object>(), null);
        if (r == null) return;
        foreach (object o in (object[])r["targetInfos"])
        {
            var t = (Dictionary<string, object>)o;
            if ((string)t["type"] != "page" || !((string)t["url"]).StartsWith("https://play.anghami.com/")) continue;
            var a = Call("Target.attachToTarget", new Dictionary<string, object> { { "targetId", t["targetId"] }, { "flatten", true } }, null);
            if (a == null) return;
            string s = (string)a["sessionId"];
            Call("Page.enable", new Dictionary<string, object>(), s);
            Call("Page.addScriptToEvaluateOnNewDocument", new Dictionary<string, object> { { "source", Hook } }, s);
            session = s;
            object ignored;
            Run(Hook, out ignored);
            return;
        }
    }

    // The player's state, or null while there is no connection or nothing has been played yet.
    public State Read()
    {
        if (!open) return null;
        if (session == null) Attach();
        object value;
        var asked = Stopwatch.StartNew();
        if (!Run(Query, out value)) return null;
        double half = asked.Elapsed.TotalSeconds / 2;
        var v = value as object[];
        if (v == null) return null;
        var st = new State { Duration = Convert.ToDouble(v[1]), Paused = (bool)v[2], Title = v[3] as string, Artist = v[4] as string, Cover = v[5] as string, Like = Convert.ToInt32(v[6]), Age = Stopwatch.StartNew() };
        st.Position = Convert.ToDouble(v[0]) + (st.Paused ? 0 : half);
        return st;
    }

    // Presses Anghami's own heart, so the like is saved the same way as in the app.
    public void ToggleLike() { object v; Run("(()=>{const u=document.querySelector(" + LikeIcon + "),b=u&&u.closest('anghami-icon');if(b)b.click()})()", out v); }

    public bool Seek(double seconds)
    {
        object v;
        return Run("(()=>{const s=window.__anghamiIsland,a=s&&s.el;if(!a||!(a.duration>1))return false;a.currentTime=Math.min(Math.max(0," +
            seconds.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture) + "),a.duration-0.5);return true})()", out v) && v is bool && (bool)v;
    }

    public bool PlayPause()
    {
        object v;
        return Run("(()=>{const b=document.querySelector('.play-pause-cont anghami-icon');if(!b)return false;b.click();return true})()", out v) && v is bool && (bool)v;
    }
}

// Downloads a cover from Anghami's own picture server and converts it to PNG, which every overlay can read.
static class Cover
{
    static T Wait<T>(T work) where T : Windows.Foundation.IAsyncInfo
    {
        for (int i = 0; i < 1000 && work.Status == Windows.Foundation.AsyncStatus.Started; i++) Thread.Sleep(5);
        return work;
    }

    public static Windows.Storage.Streams.RandomAccessStreamReference Load(string url)
    {
        Uri u;
        if (!Uri.TryCreate(url, UriKind.Absolute, out u) || u.Scheme != "https" || !(u.Host.EndsWith(".anghcdn.co") || u.Host.EndsWith(".anghami.com"))) return null;
        System.Net.ServicePointManager.SecurityProtocol |= System.Net.SecurityProtocolType.Tls12;
        var rq = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(u);
        rq.UserAgent = "AnghamiIsland/1.0";
        rq.Timeout = rq.ReadWriteTimeout = 8000;
        var data = new System.IO.MemoryStream();
        using (var rs = rq.GetResponse()) using (var s = rs.GetResponseStream()) s.CopyTo(data);
        var source = new Windows.Storage.Streams.InMemoryRandomAccessStream();
        var writer = new Windows.Storage.Streams.DataWriter(source);
        writer.WriteBytes(data.ToArray());
        Wait(writer.StoreAsync()).GetResults();
        writer.DetachStream();
        source.Seek(0);
        var bmp = Wait(Wait(Windows.Graphics.Imaging.BitmapDecoder.CreateAsync(source)).GetResults().GetSoftwareBitmapAsync()).GetResults();
        var png = new Windows.Storage.Streams.InMemoryRandomAccessStream();
        var enc = Wait(Windows.Graphics.Imaging.BitmapEncoder.CreateAsync(Windows.Graphics.Imaging.BitmapEncoder.PngEncoderId, png)).GetResults();
        enc.SetSoftwareBitmap(bmp);
        Wait(enc.FlushAsync()).GetResults();
        png.Seek(0);
        return Windows.Storage.Streams.RandomAccessStreamReference.CreateFromStream(png);
    }
}

// The same file is also its own installer: opened from anywhere but its own folder, it shows a small window.
static class Setup
{
    [ComImport, Guid("000214F9-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IShellLinkW
    {
        void GetPath([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder f, int n, IntPtr data, uint flags);
        void GetIDList(out IntPtr l); void SetIDList(IntPtr l);
        void GetDescription([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder s, int n); void SetDescription([MarshalAs(UnmanagedType.LPWStr)] string s);
        void GetWorkingDirectory([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder s, int n); void SetWorkingDirectory([MarshalAs(UnmanagedType.LPWStr)] string s);
        void GetArguments([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder s, int n); void SetArguments([MarshalAs(UnmanagedType.LPWStr)] string s);
        void GetHotkey(out short k); void SetHotkey(short k); void GetShowCmd(out int c); void SetShowCmd(int c);
        void GetIconLocation([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder s, int n, out int i); void SetIconLocation([MarshalAs(UnmanagedType.LPWStr)] string s, int i);
        void SetRelativePath([MarshalAs(UnmanagedType.LPWStr)] string s, uint r); void Resolve(IntPtr h, uint f); void SetPath([MarshalAs(UnmanagedType.LPWStr)] string s);
    }
    [ComImport, Guid("00021401-0000-0000-C000-000000000046")] class ShellLink { }
    [DllImport("shell32.dll", CharSet = CharSet.Unicode)] static extern void SHChangeNotify(int e, uint f, string a, IntPtr b);

    public static readonly string Home = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "AnghamiIsland");
    static readonly string Exe = System.IO.Path.Combine(Home, "AnghamiIsland.exe");
    static readonly string Backup = System.IO.Path.Combine(Home, "original-shortcuts");
    static readonly string List = System.IO.Path.Combine(Backup, "list.txt");
    static readonly string Startup = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Startup), "Anghami Island.lnk");
    static readonly string AnghamiRoot = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "anghami");
    const string UninstallKey = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\AnghamiIsland";

    static string Self { get { return System.Reflection.Assembly.GetExecutingAssembly().Location; } }
    public static bool IsInstalledCopy { get { return string.Equals(Self, Exe, StringComparison.OrdinalIgnoreCase); } }
    public static bool Installed { get { return System.IO.File.Exists(Exe) && System.IO.File.Exists(List); } }

    // Shortcuts and windows need this kind of thread.
    public static void OnUiThread(ThreadStart work)
    {
        var t = new Thread(work);
        t.SetApartmentState(ApartmentState.STA);
        t.Start();
        t.Join();
    }

    static string Target(string file)
    {
        var link = (IShellLinkW)new ShellLink();
        ((System.Runtime.InteropServices.ComTypes.IPersistFile)link).Load(file, 0);
        var s = new StringBuilder(1024);
        link.GetPath(s, s.Capacity, IntPtr.Zero, 4);
        return Environment.ExpandEnvironmentVariables(s.ToString());
    }

    static void WriteLink(string file, bool existing, string arguments, string icon)
    {
        var link = (IShellLinkW)new ShellLink();
        var store = (System.Runtime.InteropServices.ComTypes.IPersistFile)link;
        if (existing) store.Load(file, 2);    // keeps the app id the taskbar groups by
        link.SetPath(Exe);
        link.SetArguments(arguments);
        link.SetWorkingDirectory(Home);
        link.SetIconLocation(icon, 0);
        store.Save(file, true);
        SHChangeNotify(0x2000, 0x1005, file, IntPtr.Zero);
    }

    static Dictionary<string, string> ReadList()
    {
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (System.IO.File.Exists(List)) foreach (string line in System.IO.File.ReadAllLines(List)) { int i = line.IndexOf('|'); if (i > 0) map[line.Substring(i + 1)] = line.Substring(0, i); }
        return map;
    }

    // Makes Anghami's own shortcuts (desktop, Start menu, taskbar) open it through this program.
    // Runs again at every sign-in, because an Anghami update can put its originals back.
    public static int PointShortcuts()
    {
        System.IO.Directory.CreateDirectory(Backup);
        var map = ReadList();
        string roaming = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        string icon = System.IO.Path.Combine(AnghamiRoot, "app.ico");
        if (!System.IO.File.Exists(icon)) icon = System.IO.Path.Combine(AnghamiRoot, "Anghami.exe");
        int changed = 0;
        foreach (string dir in new[] { Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), Environment.GetFolderPath(Environment.SpecialFolder.Programs),
            System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "Anghami"), System.IO.Path.Combine(roaming, @"Microsoft\Internet Explorer\Quick Launch\User Pinned\TaskBar") })
        {
            if (!System.IO.Directory.Exists(dir)) continue;
            foreach (string file in System.IO.Directory.GetFiles(dir, "*.lnk"))
            {
                try
                {
                    string target = Target(file);
                    if (!target.StartsWith(AnghamiRoot + "\\", StringComparison.OrdinalIgnoreCase) || !target.EndsWith("\\Anghami.exe", StringComparison.OrdinalIgnoreCase)) continue;
                    string name;
                    if (!map.TryGetValue(file, out name)) { int n = 1; while (map.ContainsValue(n + ".lnk")) n++; map[file] = name = n + ".lnk"; }
                    System.IO.File.Copy(file, System.IO.Path.Combine(Backup, name), true);
                    SaveList(map);
                    WriteLink(file, true, "--open", icon);
                    changed++;
                }
                catch (Exception ex) { Trace.WriteLine("AnghamiIsland: " + ex); }
            }
        }
        SaveList(map);
        return changed;
    }

    static void SaveList(Dictionary<string, string> map)
    {
        var lines = new List<string>();
        foreach (var e in map) lines.Add(e.Value + "|" + e.Key);
        System.IO.File.WriteAllLines(List, lines.ToArray());
    }

    static void StopHelper()
    {
        EventWaitHandle stop;
        if (!EventWaitHandle.TryOpenExisting("Local\\AnghamiIslandStop", out stop)) return;
        using (stop)
        {
            stop.Set();
            for (int i = 0; i < 50; i++)
            {
                Mutex m;
                if (!Mutex.TryOpenExisting("Local\\AnghamiIslandRunning", out m)) break;
                m.Dispose();
                Thread.Sleep(100);
            }
            stop.Reset();
        }
    }

    static bool CloseAnghami()
    {
        for (int i = 0; i < 40; i++)
        {
            Process[] all = Process.GetProcessesByName("Anghami");
            if (all.Length == 0) return true;
            foreach (Process p in all) { try { if (i % 10 == 0 && p.MainWindowHandle != IntPtr.Zero) p.CloseMainWindow(); } catch { } p.Dispose(); }
            Thread.Sleep(250);
        }
        return false;
    }

    public static bool HasAnghami { get { return AnghamiLink.FindExe() != null; } }

    // Returns false when Anghami would not close, so it has to be reopened by hand.
    public static bool Install()
    {
        StopHelper();
        System.IO.Directory.CreateDirectory(Home);
        byte[] me = System.IO.File.ReadAllBytes(Self);
        for (int i = 0; ; i++) { try { System.IO.File.WriteAllBytes(Exe, me); break; } catch (System.IO.IOException) { if (i > 20) throw; Thread.Sleep(200); } }
        PointShortcuts();
        WriteLink(Startup, false, "", Exe);
        using (var k = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(UninstallKey))
        {
            k.SetValue("DisplayName", "Anghami Island (unofficial)");
            k.SetValue("DisplayVersion", "1.1");
            k.SetValue("DisplayIcon", Exe);
            k.SetValue("InstallLocation", Home);
            k.SetValue("UninstallString", "\"" + Exe + "\" --uninstall");
            k.SetValue("NoModify", 1);
            k.SetValue("NoRepair", 1);
        }
        bool closed = CloseAnghami();
        Process.Start(new ProcessStartInfo(Exe, "--open") { WorkingDirectory = Home }).Dispose();
        return closed;
    }

    public static void Uninstall()
    {
        StopHelper();
        foreach (var e in ReadList())
        {
            try
            {
                string saved = System.IO.Path.Combine(Backup, e.Value);
                // Leave shortcuts alone that were deleted or changed since.
                if (System.IO.File.Exists(e.Key) && System.IO.File.Exists(saved) && string.Equals(Target(e.Key), Exe, StringComparison.OrdinalIgnoreCase))
                {
                    System.IO.File.Copy(saved, e.Key, true);
                    SHChangeNotify(0x2000, 0x1005, e.Key, IntPtr.Zero);
                }
                System.IO.File.Delete(saved);
            }
            catch (Exception ex) { Trace.WriteLine("AnghamiIsland: " + ex); }
        }
        try { System.IO.File.Delete(List); System.IO.Directory.Delete(Backup); } catch { }
        try { System.IO.File.Delete(Startup); } catch { }
        Microsoft.Win32.Registry.CurrentUser.DeleteSubKeyTree(UninstallKey, false);
        if (!IsInstalledCopy) { try { System.IO.File.Delete(Exe); System.IO.Directory.Delete(Home); } catch { } return; }
        // A running program cannot delete itself: a hidden command does it a moment later.
        Process.Start(new ProcessStartInfo("cmd.exe", "/c ping -n 4 127.0.0.1 >nul & del \"" + Exe + "\" & rd \"" + Home + "\"") { UseShellExecute = false, CreateNoWindow = true, WorkingDirectory = System.IO.Path.GetTempPath() }).Dispose();
    }

    public static void ShowWindow(bool removing)
    {
        System.Windows.Forms.Application.EnableVisualStyles();
        System.Windows.Forms.Application.Run(new SetupWindow(removing));
    }
}

sealed class SetupWindow : System.Windows.Forms.Form
{
    bool arabic = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar";
    bool busy;
    int stage;    // 0 = start, 1 = working, 2 = installed, 3 = removed, 4 = failed, 5 = installed but Anghami must be reopened
    readonly System.Windows.Forms.Label title = new System.Windows.Forms.Label(), text = new System.Windows.Forms.Label();
    readonly System.Windows.Forms.Button main = new System.Windows.Forms.Button();
    readonly System.Windows.Forms.LinkLabel remove = new System.Windows.Forms.LinkLabel(), language = new System.Windows.Forms.LinkLabel();
    readonly bool removing;
    string error;

    string L(string en, string ar) { return arabic ? ar : en; }

    public SetupWindow(bool removing)
    {
        this.removing = removing;
        AutoScaleDimensions = new System.Drawing.SizeF(96, 96);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        ClientSize = new System.Drawing.Size(460, 330);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        BackColor = System.Drawing.Color.White;
        Font = new System.Drawing.Font("Segoe UI", 10.5f);
        Text = "Anghami Island";
        Icon = System.Drawing.Icon.ExtractAssociatedIcon(System.Reflection.Assembly.GetExecutingAssembly().Location);
        title.SetBounds(28, 24, 404, 38);
        title.Font = new System.Drawing.Font("Segoe UI Semibold", 16f);
        text.SetBounds(28, 70, 404, 158);
        main.SetBounds(28, 236, 404, 46);
        main.Font = new System.Drawing.Font("Segoe UI Semibold", 12f);
        main.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        main.FlatAppearance.BorderSize = 0;
        main.BackColor = System.Drawing.Color.FromArgb(90, 40, 200);
        main.ForeColor = System.Drawing.Color.White;
        remove.SetBounds(28, 294, 200, 24);
        language.SetBounds(232, 294, 200, 24);
        language.TextAlign = System.Drawing.ContentAlignment.TopRight;
        Controls.AddRange(new System.Windows.Forms.Control[] { title, text, main, remove, language });
        AcceptButton = main;
        main.Click += delegate { if (stage == 2 || stage == 3 || stage == 5) Close(); else Start(removing); };
        remove.LinkClicked += delegate { Start(true); };
        language.LinkClicked += delegate { arabic = !arabic; Fill(); };
        FormClosing += delegate(object s, System.Windows.Forms.FormClosingEventArgs e) { if (busy) e.Cancel = true; };
        Fill();
    }

    void Fill()
    {
        var rtl = arabic ? System.Windows.Forms.RightToLeft.Yes : System.Windows.Forms.RightToLeft.No;
        title.RightToLeft = text.RightToLeft = main.RightToLeft = remove.RightToLeft = rtl;
        language.Text = arabic ? "English" : "العربية";
        remove.Text = L("Remove it", "إزالة البرنامج");
        remove.Visible = stage == 0 && !removing && Setup.Installed;
        main.Enabled = stage != 1;
        if (stage == 1) { title.Text = L("One moment…", "لحظة واحدة…"); text.Text = L("This takes about 10 seconds.", "سيستغرق الأمر حوالي ١٠ ثوانٍ."); main.Text = L("Working…", "جارٍ العمل…"); }
        else if (stage == 2 || stage == 5)
        {
            title.Text = L("All done", "تم بنجاح");
            text.Text = stage == 5
                ? L("Please close Anghami, then open it again from its usual icon.", "من فضلك أغلق أنغامي ثم افتحه مرة أخرى من أيقونته المعتادة.")
                : L("Anghami is opening. Press play and look at your Dynamic Island.\n\nKeep opening Anghami from its usual icon. There is nothing else to do.\n\nYou can delete the file you downloaded.",
                    "يتم الآن فتح أنغامي. شغّل أغنية وانظر إلى الـ Dynamic Island.\n\nافتح أنغامي من أيقونته المعتادة دائماً. لا يلزمك أي شيء آخر.\n\nيمكنك حذف الملف الذي حمّلته.");
            main.Text = L("Close", "إغلاق");
        }
        else if (stage == 3) { title.Text = L("Removed", "تمت الإزالة"); text.Text = L("Your Anghami icons are back to how they were.", "عادت أيقونات أنغامي كما كانت."); main.Text = L("Close", "إغلاق"); }
        else if (stage == 4) { title.Text = L("That didn't work", "لم تنجح العملية"); text.Text = error; main.Text = L("Try again", "حاول مرة أخرى"); }
        else if (removing) { title.Text = L("Remove Anghami Island?", "إزالة Anghami Island؟"); text.Text = L("Your Anghami icons will go back to how they were. Anghami itself stays installed.", "ستعود أيقونات أنغامي كما كانت، وسيبقى أنغامي نفسه مثبتاً."); main.Text = L("Remove", "إزالة"); }
        else
        {
            title.Text = L("Anghami in your Dynamic Island", "أنغامي في الـ Dynamic Island");
            text.Text = L("Shows your Anghami song, cover and lyrics in the island, and lets you control and move the song from there.\n\nAnghami will close and open again. Your usual Anghami icons will start it with the island connected.\n\nUnofficial: not made by Anghami.",
                "يعرض أغنية أنغامي وغلافها وكلماتها في الـ island، ويتيح لك التحكم بالأغنية وتحريكها من هناك.\n\nسيُغلق أنغامي ثم يُفتح من جديد، وستفتحه أيقوناته المعتادة متصلاً بالـ island.\n\nبرنامج غير رسمي وليس من إنتاج أنغامي.");
            main.Text = Setup.Installed ? L("Install again", "تثبيت من جديد") : L("Install", "تثبيت");
        }
    }

    void Start(bool undo)
    {
        if (busy) return;
        if (!undo && !Setup.HasAnghami)
        {
            error = L("Anghami's Windows app isn't installed on this PC. Install it from anghami.com, open it once and sign in, then try again.", "تطبيق أنغامي لويندوز غير مثبت على هذا الجهاز. ثبّته من anghami.com وافتحه مرة واحدة وسجّل الدخول، ثم حاول مرة أخرى.");
            stage = 4;
            Fill();
            return;
        }
        busy = true;
        stage = 1;
        Fill();
        var worker = new Thread(delegate()
        {
            int next;
            try { if (undo) { Setup.Uninstall(); next = 3; } else next = Setup.Install() ? 2 : 5; }
            catch (Exception ex) { error = ex.Message; next = 4; }
            BeginInvoke((Action)delegate { busy = false; stage = next; Fill(); });
        });
        worker.SetApartmentState(ApartmentState.STA);
        worker.Start();
    }
}

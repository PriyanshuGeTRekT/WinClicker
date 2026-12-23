using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

enum EvKind { Move, Down, Up, Wheel, HWheel, KeyDown, KeyUp }

// One recorded step. T is milliseconds from the start.
//   Move: A = x, B = y                      Wheel / HWheel: A = amount, B = x, C = y
//   Down / Up: A = button, B = x, C = y     KeyDown / KeyUp: A = virtual key, B = scan code, C = 1 for an extended key
struct Ev
{
    public int T, A, B, C;
    public EvKind Kind;
}

// A recording, and its plain-text file format:
//   WinClicker macro 1
//   duration 5230
//   screen 0 0 1920 1080
//   350 down left 400 300
sealed class Macro
{
    public const string Header = "WinClicker macro 1";
    public const int MaxEvents = 1000000, MaxMs = 6 * 3600 * 1000;
    static readonly string[] Names = { "move", "down", "up", "wheel", "hwheel", "keydown", "keyup" };
    static readonly string[] Buttons = { "", "left", "right", "middle", "x1", "x2" };

    public readonly List<Ev> Events = new List<Ev>();
    public int Duration;
    public int ScreenX, ScreenY, ScreenW, ScreenH;

    public void UseCurrentScreen()
    {
        ScreenX = Native.GetSystemMetrics(76); ScreenY = Native.GetSystemMetrics(77);
        ScreenW = Native.GetSystemMetrics(78); ScreenH = Native.GetSystemMetrics(79);
    }

    public bool FitsCurrentScreen()
    {
        return ScreenX == Native.GetSystemMetrics(76) && ScreenY == Native.GetSystemMetrics(77)
            && ScreenW == Native.GetSystemMetrics(78) && ScreenH == Native.GetSystemMetrics(79);
    }

    int Total(EvKind k)
    {
        int n = 0;
        foreach (Ev e in Events) if (e.Kind == k) n++;
        return n;
    }

    static string Plural(int n, string one, string many) { return n.ToString("N0") + " " + (n == 1 ? one : many); }

    public string Summary()
    {
        return (Duration / 1000.0).ToString("0.0") + " s  ·  " + Plural(Total(EvKind.Down), "click", "clicks") + "  ·  " + Plural(Total(EvKind.KeyUp), "key press", "key presses");
    }

    public void Save(string path)
    {
        var sb = new StringBuilder();
        sb.Append(Header).Append("\r\nduration ").Append(Duration)
          .Append("\r\nscreen ").Append(ScreenX).Append(' ').Append(ScreenY).Append(' ').Append(ScreenW).Append(' ').Append(ScreenH).Append("\r\n");
        foreach (Ev e in Events)
        {
            sb.Append(e.T).Append(' ').Append(Names[(int)e.Kind]).Append(' ');
            if (e.Kind == EvKind.Down || e.Kind == EvKind.Up) sb.Append(Buttons[e.A]); else sb.Append(e.A);
            sb.Append(' ').Append(e.B);
            if (e.Kind != EvKind.Move) sb.Append(' ').Append(e.C);
            sb.Append("\r\n");
        }
        File.WriteAllText(path, sb.ToString(), new UTF8Encoding(false));
    }

    static int Num(string s, int min, int max)
    {
        int v;
        if (!int.TryParse(s, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out v) || v < min || v > max) throw new FormatException();
        return v;
    }

    // Throws InvalidDataException with a readable message when the file isn't a usable macro.
    public static Macro Load(string path)
    {
        if (new FileInfo(path).Length > 64L * 1024 * 1024) throw new InvalidDataException("The file is too big");
        var m = new Macro();
        int row = 0;
        foreach (string raw in File.ReadLines(path))
        {
            string line = raw.Trim();
            row++;
            if (row == 1)
            {
                if (line != Header) throw new InvalidDataException("This isn't a WinClicker macro");
                continue;
            }
            if (line.Length == 0 || line[0] == '#') continue;
            try
            {
                string[] p = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                if (p[0] == "duration") { m.Duration = Num(p[1], 0, MaxMs); continue; }
                if (p[0] == "screen")
                {
                    m.ScreenX = Num(p[1], -100000, 100000); m.ScreenY = Num(p[2], -100000, 100000);
                    m.ScreenW = Num(p[3], 1, 200000); m.ScreenH = Num(p[4], 1, 200000);
                    continue;
                }
                var e = new Ev { T = Num(p[0], 0, MaxMs) };
                int kind = Array.IndexOf(Names, p[1]);
                if (kind < 0) throw new FormatException();
                e.Kind = (EvKind)kind;
                if (m.Events.Count > 0 && e.T < m.Events[m.Events.Count - 1].T) throw new FormatException();
                if (m.Events.Count >= MaxEvents) throw new InvalidDataException("The macro has too many steps");
                switch (e.Kind)
                {
                    case EvKind.Move:
                        e.A = Num(p[2], -100000, 100000); e.B = Num(p[3], -100000, 100000);
                        break;
                    case EvKind.Down:
                    case EvKind.Up:
                        e.A = Array.IndexOf(Buttons, p[2]);
                        if (e.A < 1) throw new FormatException();
                        e.B = Num(p[3], -100000, 100000); e.C = Num(p[4], -100000, 100000);
                        break;
                    case EvKind.Wheel:
                    case EvKind.HWheel:
                        e.A = Num(p[2], -32768, 32767); e.B = Num(p[3], -100000, 100000); e.C = Num(p[4], -100000, 100000);
                        break;
                    default:
                        e.A = Num(p[2], 1, 254); e.B = Num(p[3], 0, 65535); e.C = Num(p[4], 0, 1);
                        break;
                }
                m.Events.Add(e);
            }
            catch (FormatException) { throw new InvalidDataException("Line " + row + " can't be read"); }
            catch (IndexOutOfRangeException) { throw new InvalidDataException("Line " + row + " can't be read"); }
        }
        if (m.Events.Count == 0) throw new InvalidDataException("The macro is empty");
        m.Duration = Math.Max(m.Duration, m.Events[m.Events.Count - 1].T);
        return m;
    }
}

// Collects mouse and keyboard input. The mouse hook only exists while recording; keys come from the app's own hook.
sealed class Recorder
{
    const int MoveEvery = 8;   // ms; a 1000 Hz mouse would fill the recording otherwise

    readonly Macro macro = new Macro();
    readonly Stopwatch clock = new Stopwatch();
    readonly HashSet<int> keysDown = new HashSet<int>(), buttonsDown = new HashSet<int>();
    readonly int ownPid = Process.GetCurrentProcess().Id;
    Native.HookProc proc;   // kept in a field so the GC doesn't collect the callback
    IntPtr hook;
    int lastMove = -MoveEvery;

    public int Count { get { return macro.Events.Count; } }
    public TimeSpan Elapsed { get { return clock.Elapsed; } }
    public bool Full { get { return Count >= Macro.MaxEvents || clock.ElapsedMilliseconds >= Macro.MaxMs; } }

    public bool Begin()
    {
        macro.UseCurrentScreen();
        Native.POINT p;
        Native.GetCursorPos(out p);
        proc = MouseHook;
        hook = Native.SetWindowsHookEx(Native.WH_MOUSE_LL, proc, Native.GetModuleHandle(null), 0);
        if (hook == IntPtr.Zero) return false;
        clock.Start();
        Add(EvKind.Move, p.X, p.Y, 0);
        return true;
    }

    void Add(EvKind k, int a, int b, int c)
    {
        if (!Full) macro.Events.Add(new Ev { T = (int)clock.ElapsedMilliseconds, Kind = k, A = a, B = b, C = c });
    }

    public void Key(int vk, int scan, bool extended, bool down)
    {
        if (down) keysDown.Add(vk);
        else if (!keysDown.Remove(vk)) return;   // pressed before the recording began
        Add(down ? EvKind.KeyDown : EvKind.KeyUp, vk, scan, extended ? 1 : 0);
    }

    bool OverOwnWindow(Native.POINT p)
    {
        uint pid;
        Native.GetWindowThreadProcessId(Native.WindowFromPoint(p), out pid);
        return pid == ownPid;
    }

    IntPtr MouseHook(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0)
        {
            var m = (Native.MSLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(Native.MSLLHOOKSTRUCT));
            if (m.dwExtraInfo != Native.Mark) Mouse(wParam.ToInt32(), m);
        }
        return Native.CallNextHookEx(hook, nCode, wParam, lParam);
    }

    void Mouse(int msg, Native.MSLLHOOKSTRUCT m)
    {
        int high = (short)(m.mouseData >> 16), button = 0;
        bool down = false;
        switch (msg)
        {
            case Native.WM_MOUSEMOVE:
                int now = (int)clock.ElapsedMilliseconds;
                if (now - lastMove >= MoveEvery) { lastMove = now; Add(EvKind.Move, m.pt.X, m.pt.Y, 0); }
                return;
            case 0x20A: Add(EvKind.Wheel, high, m.pt.X, m.pt.Y); return;
            case 0x20E: Add(EvKind.HWheel, high, m.pt.X, m.pt.Y); return;
            case 0x201: button = 1; down = true; break;
            case 0x202: button = 1; break;
            case 0x204: button = 2; down = true; break;
            case 0x205: button = 2; break;
            case 0x207: button = 3; down = true; break;
            case 0x208: button = 3; break;
            case 0x20B: button = 3 + high; down = true; break;
            case 0x20C: button = 3 + high; break;
        }
        if (button < 1 || button > 5) return;
        // clicks on WinClicker itself (its Finish button, for example) aren't part of the recording
        if (down) { if (OverOwnWindow(m.pt)) return; buttonsDown.Add(button); }
        else if (!buttonsDown.Remove(button)) return;
        Add(down ? EvKind.Down : EvKind.Up, button, m.pt.X, m.pt.Y);
    }

    // trimTail: finished with the mouse, so the way to the button isn't part of the recording either
    public Macro Finish(bool trimTail)
    {
        if (hook != IntPtr.Zero) Native.UnhookWindowsHookEx(hook);
        hook = IntPtr.Zero;
        clock.Stop();
        List<Ev> ev = macro.Events;
        macro.Duration = (int)Math.Min(clock.ElapsedMilliseconds, Macro.MaxMs);

        // A modifier still held is part of the hotkey that ended the recording: forget it. Anything else gets released.
        foreach (int vk in new List<int>(keysDown))
        {
            if (!Hotkey.IsModifier(vk)) continue;
            int up = ev.FindLastIndex(delegate(Ev e) { return e.Kind == EvKind.KeyUp && e.A == vk; });
            for (int i = ev.Count - 1; i > up; i--) if (ev[i].Kind == EvKind.KeyDown && ev[i].A == vk) ev.RemoveAt(i);
            keysDown.Remove(vk);
        }

        if (trimTail)
        {
            int last = ev.FindLastIndex(delegate(Ev e) { return e.Kind != EvKind.Move; });
            if (last >= 0) { ev.RemoveRange(last + 1, ev.Count - last - 1); macro.Duration = Math.Min(macro.Duration, ev[last].T + 250); }
        }
        foreach (int vk in keysDown)
        {
            Ev d = ev.FindLast(delegate(Ev e) { return e.Kind == EvKind.KeyDown && e.A == vk; });
            ev.Add(new Ev { T = macro.Duration, Kind = EvKind.KeyUp, A = d.A, B = d.B, C = d.C });
        }
        foreach (int b in buttonsDown)
        {
            Ev d = ev.FindLast(delegate(Ev e) { return e.Kind == EvKind.Down && e.A == b; });
            ev.Add(new Ev { T = macro.Duration, Kind = EvKind.Up, A = b, B = d.B, C = d.C });
        }
        return macro;
    }
}

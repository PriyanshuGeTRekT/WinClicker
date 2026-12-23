using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

[assembly: System.Reflection.AssemblyTitle("WinClicker")]
[assembly: System.Reflection.AssemblyProduct("WinClicker")]
[assembly: System.Reflection.AssemblyVersion("2.0.0.0")]
[assembly: System.Reflection.AssemblyFileVersion("2.0.0.0")]
[assembly: System.Reflection.AssemblyCopyright("MIT License, PriyanshuGeTRekT")]
[assembly: System.Runtime.Versioning.TargetFramework(".NETFramework,Version=v4.8", FrameworkDisplayName = ".NET Framework 4.8")]

static class Native
{
    public const int WH_KEYBOARD_LL = 13, WH_MOUSE_LL = 14;
    public const int WM_KEYDOWN = 0x100, WM_KEYUP = 0x101, WM_SYSKEYDOWN = 0x104, WM_SYSKEYUP = 0x105;
    public const int GWL_EXSTYLE = -20;
    public const int WS_EX_TRANSPARENT = 0x20, WS_EX_TOOLWINDOW = 0x80, WS_EX_NOACTIVATE = 0x08000000;
    public const uint INPUT_MOUSE = 0, INPUT_KEYBOARD = 1;
    public static readonly IntPtr Mark = (IntPtr)0x57434C4B;   // tags our own input, so the hooks can tell it from yours

    public delegate IntPtr HookProc(int nCode, IntPtr wParam, IntPtr lParam);

    [StructLayout(LayoutKind.Sequential)]
    public struct KBDLLHOOKSTRUCT { public uint vkCode, scanCode, flags, time; public IntPtr dwExtraInfo; }
    [StructLayout(LayoutKind.Sequential)]
    public struct POINT { public int X, Y; }
    [StructLayout(LayoutKind.Sequential)]
    public struct RECT { public int Left, Top, Right, Bottom; }
    [StructLayout(LayoutKind.Sequential)]
    public struct MOUSEINPUT { public int dx, dy; public uint mouseData, dwFlags, time; public IntPtr dwExtraInfo; }
    [StructLayout(LayoutKind.Sequential)]
    public struct KEYBDINPUT { public ushort wVk, wScan; public uint dwFlags, time; public IntPtr dwExtraInfo; }
    [StructLayout(LayoutKind.Explicit)]
    public struct INPUTDATA { [FieldOffset(0)] public MOUSEINPUT mi; [FieldOffset(0)] public KEYBDINPUT ki; }
    [StructLayout(LayoutKind.Sequential)]
    public struct INPUT { public uint type; public INPUTDATA u; }
    [StructLayout(LayoutKind.Sequential)]
    public struct MSLLHOOKSTRUCT { public POINT pt; public uint mouseData, flags, time; public IntPtr dwExtraInfo; }

    [DllImport("user32.dll", SetLastError = true)]
    public static extern IntPtr SetWindowsHookEx(int idHook, HookProc lpfn, IntPtr hMod, uint dwThreadId);
    [DllImport("user32.dll")] public static extern bool UnhookWindowsHookEx(IntPtr hhk);
    [DllImport("user32.dll")] public static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr GetModuleHandle(string name);
    [DllImport("user32.dll")] public static extern short GetAsyncKeyState(int vk);
    [DllImport("user32.dll")] public static extern bool GetCursorPos(out POINT p);
    [DllImport("user32.dll")] public static extern bool SetCursorPos(int x, int y);
    [DllImport("user32.dll")] public static extern uint SendInput(uint n, INPUT[] inputs, int size);
    [DllImport("user32.dll")] public static extern int GetWindowLong(IntPtr hWnd, int index);
    [DllImport("user32.dll")] public static extern int SetWindowLong(IntPtr hWnd, int index, int value);
    [DllImport("user32.dll")] public static extern int GetSystemMetrics(int index);
    [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr hWnd, IntPtr after, int x, int y, int cx, int cy, uint flags);
    [DllImport("user32.dll")] public static extern uint MapVirtualKey(uint code, uint mapType);
    [DllImport("user32.dll")] public static extern IntPtr WindowFromPoint(POINT p);
    [DllImport("winmm.dll")] public static extern uint timeBeginPeriod(uint ms);
    [DllImport("winmm.dll")] public static extern uint timeEndPeriod(uint ms);

    // window targeting
    public const uint GW_HWNDNEXT = 2, CWP_SKIPINVISIBLE = 1, CWP_SKIPDISABLED = 2, CWP_SKIPTRANSPARENT = 4;
    public const int WM_MOUSEMOVE = 0x200;
    [DllImport("user32.dll")] public static extern bool IsWindow(IntPtr h);
    [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] public static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] public static extern IntPtr GetWindow(IntPtr h, uint cmd);
    [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
    [DllImport("user32.dll")] public static extern bool ScreenToClient(IntPtr h, ref POINT p);
    [DllImport("user32.dll")] public static extern IntPtr ChildWindowFromPointEx(IntPtr h, POINT p, uint flags);
    [DllImport("user32.dll")] public static extern bool PostMessage(IntPtr h, int msg, IntPtr w, IntPtr l);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetWindowText(IntPtr h, System.Text.StringBuilder s, int n);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetClassName(IntPtr h, System.Text.StringBuilder s, int n);
    [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
    [DllImport("dwmapi.dll")] public static extern int DwmGetWindowAttribute(IntPtr h, int attr, out int value, int size);

    public static bool Cloaked(IntPtr h)
    {
        int v;
        return DwmGetWindowAttribute(h, 14 /* DWMWA_CLOAKED */, out v, 4) == 0 && v != 0;
    }

    // Top-level window under a screen point, walking the z-order below `skip` (our overlay).
    public static IntPtr TopLevelAt(POINT pt, IntPtr skip)
    {
        for (IntPtr h = GetWindow(skip, GW_HWNDNEXT); h != IntPtr.Zero; h = GetWindow(h, GW_HWNDNEXT))
        {
            if (!IsWindowVisible(h) || IsIconic(h) || Cloaked(h)) continue;
            int ex = GetWindowLong(h, GWL_EXSTYLE);
            if ((ex & WS_EX_TRANSPARENT) != 0 || (ex & WS_EX_TOOLWINDOW) != 0) continue;
            RECT r;
            if (!GetWindowRect(h, out r) || r.Right <= r.Left || r.Bottom <= r.Top) continue;
            if (pt.X >= r.Left && pt.X < r.Right && pt.Y >= r.Top && pt.Y < r.Bottom) return h;
        }
        return IntPtr.Zero;
    }

    public static string Describe(IntPtr h)
    {
        var sb = new System.Text.StringBuilder(256);
        GetWindowText(h, sb, 256);
        string title = sb.ToString();
        string app = "";
        try
        {
            uint pid;
            GetWindowThreadProcessId(h, out pid);
            app = Process.GetProcessById((int)pid).ProcessName;
            if (app.Length > 0) app = char.ToUpper(app[0]) + app.Substring(1);
        }
        catch (Exception) { }
        if (title.Length == 0) return app.Length > 0 ? app : "Untitled window";
        if (app.Length == 0 || title.IndexOf(app, StringComparison.OrdinalIgnoreCase) >= 0) return title;
        return app + " - " + title;
    }
}

sealed class Hotkey
{
    public const int Ctrl = 1, Alt = 2, Shift = 4, Win = 8;
    public readonly int Vk, Mods;
    public Hotkey(int vk, int mods) { Vk = vk; Mods = mods; }

    public string Serialize() { return Mods + ":" + Vk; }

    public static Hotkey Parse(string s, Hotkey fallback)
    {
        string[] p = (s ?? "").Split(':');
        int m, v;
        if (p.Length == 2 && int.TryParse(p[0], out m) && int.TryParse(p[1], out v) && v > 0) return new Hotkey(v, m);
        return fallback;
    }

    public static bool IsModifier(int vk)
    {
        return vk == 0x10 || vk == 0x11 || vk == 0x12 || (vk >= 0xA0 && vk <= 0xA5) || vk == 0x5B || vk == 0x5C;
    }

    public static string KeyName(int vk)
    {
        if (vk >= 0x30 && vk <= 0x39) return ((char)vk).ToString();
        if (vk >= 0x60 && vk <= 0x69) return "Num " + (vk - 0x60);
        switch (vk)
        {
            case 0x08: return "Backspace";
            case 0x0D: return "Enter";
            case 0x14: return "CapsLock";
            case 0x1B: return "Esc";
            case 0x20: return "Space";
            case 0x21: return "PageUp";
            case 0x22: return "PageDown";
            case 0x2C: return "PrintScreen";
            case 0xBA: return ";";
            case 0xBB: return "=";
            case 0xBC: return ",";
            case 0xBD: return "-";
            case 0xBE: return ".";
            case 0xBF: return "/";
            case 0xA0: return "Left Shift";
            case 0xA1: return "Right Shift";
            case 0xA2: return "Left Ctrl";
            case 0xA3: return "Right Ctrl";
            case 0xA4: return "Left Alt";
            case 0xA5: return "Right Alt";
            case 0xC0: return "`";
            case 0xDB: return "[";
            case 0xDC: return "\\";
            case 0xDD: return "]";
            case 0xDE: return "'";
        }
        Key k = KeyInterop.KeyFromVirtualKey(vk);
        return k == Key.None ? "Key " + vk : k.ToString();
    }

    public override string ToString()
    {
        string s = "";
        if ((Mods & Ctrl) != 0) s += "Ctrl + ";
        if ((Mods & Alt) != 0) s += "Alt + ";
        if ((Mods & Shift) != 0) s += "Shift + ";
        if ((Mods & Win) != 0) s += "Win + ";
        return s + KeyName(Vk);
    }
}

enum ClickMode { Fixed, Cursor, Window }
enum Job { Click, Key, Replay }

// One run; works on its own thread until it is done or StopEvent is set.
sealed class ClickRun
{
    public readonly ManualResetEvent StopEvent = new ManualResetEvent(false);
    public readonly Stopwatch Clock = new Stopwatch();
    public long Count;
    public Job Job;
    public ClickMode Mode;
    public bool Double, Hold;
    public int X, Y, Interval, Limit;   // Limit 0 = until stopped
    public int Delay;                   // ms to wait before the first action
    public uint DownFlag, UpFlag;
    // Window mode: target top-level window and the click point relative to its top-left corner
    public IntPtr Root;
    public int DownMsg, UpMsg, DblMsg, MkFlag;
    public Hotkey Key;
    public Macro Macro;
    public double Speed = 1;
    public volatile string Error;
    public volatile bool Finished;
    public Thread Thread;

    static readonly int InputSize = Marshal.SizeOf(typeof(Native.INPUT));
    // what is pressed right now (key: vk, scan, extended), so nothing stays stuck however the run ends
    readonly Dictionary<int, int[]> heldKeys = new Dictionary<int, int[]>();
    readonly HashSet<int> heldButtons = new HashSet<int>();

    public void Loop()
    {
        Native.timeBeginPeriod(1);
        try
        {
            if (Delay > 0 && StopEvent.WaitOne(Delay)) return;
            WaitForModifiers();
            Clock.Start();
            if (Job == Job.Replay) Replay();
            else if (Job == Job.Key) { if (Hold) HoldKey(); else PressKeys(); }
            else if (Hold) HoldButton();
            else Clicks();
        }
        catch (Exception e) { Error = e.Message; }
        finally
        {
            ReleaseAll();
            Native.timeEndPeriod(1);
            Finished = true;
        }
    }

    // With a start hotkey like Ctrl + F6, Ctrl is usually still down when the run begins.
    void WaitForModifiers()
    {
        if (Job == Job.Click || Mode == ClickMode.Window) return;
        for (int i = 0; i < 100; i++)
        {
            bool down = false;
            foreach (int vk in new[] { 0x10, 0x11, 0x12, 0x5B, 0x5C }) if ((Native.GetAsyncKeyState(vk) & 0x8000) != 0) down = true;
            if (!down || StopEvent.WaitOne(10)) return;
        }
    }

    // Counts one action and waits for the next one. False when the run is over.
    bool Next(ref long next)
    {
        long n = Interlocked.Increment(ref Count);
        if (Limit > 0 && n >= Limit) return false;
        next += Interval;
        long wait = next - Clock.ElapsedMilliseconds;
        if (wait < -50) next += -50 - wait;   // far behind (a busy PC): don't make up for all of it in one burst
        return !StopEvent.WaitOne((int)Math.Max(0, wait));
    }

    // ---------- mouse ----------

    static Native.INPUT MouseInput(uint flags, int dx, int dy, int data)
    {
        var i = new Native.INPUT { type = Native.INPUT_MOUSE };
        i.u.mi.dwFlags = flags; i.u.mi.dx = dx; i.u.mi.dy = dy; i.u.mi.mouseData = (uint)data; i.u.mi.dwExtraInfo = Native.Mark;
        return i;
    }

    static void Send(params Native.INPUT[] inputs) { Native.SendInput((uint)inputs.Length, inputs, InputSize); }

    void Clicks()
    {
        int n = Double ? 4 : 2;
        var inputs = new Native.INPUT[n];
        for (int i = 0; i < n; i++) inputs[i] = MouseInput((i % 2 == 0) ? DownFlag : UpFlag, 0, 0, 0);
        long next = 0;
        do
        {
            if (Mode == ClickMode.Window)
            {
                IntPtr h, lp;
                if (!FindTarget(out h, out lp)) return;
                Native.PostMessage(h, Native.WM_MOUSEMOVE, IntPtr.Zero, lp);
                Native.PostMessage(h, DownMsg, (IntPtr)MkFlag, lp);
                Native.PostMessage(h, UpMsg, IntPtr.Zero, lp);
                if (Double)
                {
                    Native.PostMessage(h, DblMsg, (IntPtr)MkFlag, lp);
                    Native.PostMessage(h, UpMsg, IntPtr.Zero, lp);
                }
            }
            else
            {
                if (Mode == ClickMode.Fixed) Native.SetCursorPos(X, Y);
                Native.SendInput((uint)n, inputs, InputSize);
            }
        } while (Next(ref next));
    }

    void HoldButton()
    {
        Interlocked.Increment(ref Count);
        if (Mode != ClickMode.Window)
        {
            if (Mode == ClickMode.Fixed) Native.SetCursorPos(X, Y);
            Send(MouseInput(DownFlag, 0, 0, 0));
            StopEvent.WaitOne();
            Send(MouseInput(UpFlag, 0, 0, 0));
            return;
        }
        IntPtr h, lp;
        if (!FindTarget(out h, out lp)) return;
        Native.PostMessage(h, Native.WM_MOUSEMOVE, IntPtr.Zero, lp);
        Native.PostMessage(h, DownMsg, (IntPtr)MkFlag, lp);
        while (!StopEvent.WaitOne(250)) if (!Native.IsWindow(Root)) { Error = "The target window was closed"; return; }
        Native.PostMessage(h, UpMsg, IntPtr.Zero, lp);
    }

    // The deepest child window at the target point. Input is posted to it, so the real
    // cursor is never touched and the window needn't be in front.
    bool FindTarget(out IntPtr h, out IntPtr lp)
    {
        h = Root; lp = IntPtr.Zero;
        if (!Native.IsWindow(Root)) { Error = "The target window was closed"; return false; }
        if (Native.IsIconic(Root)) { Error = "The target window was minimized"; return false; }

        Native.RECT rc;
        Native.GetWindowRect(Root, out rc);
        var pt = new Native.POINT { X = rc.Left + X, Y = rc.Top + Y };
        for (int depth = 0; depth < 32; depth++)
        {
            Native.POINT c = pt;
            Native.ScreenToClient(h, ref c);
            IntPtr child = Native.ChildWindowFromPointEx(h, c, Native.CWP_SKIPINVISIBLE | Native.CWP_SKIPDISABLED | Native.CWP_SKIPTRANSPARENT);
            if (child == IntPtr.Zero || child == h) break;
            h = child;
        }
        Native.POINT cp = pt;
        Native.ScreenToClient(h, ref cp);
        lp = (IntPtr)((cp.Y << 16) | (cp.X & 0xFFFF));
        return true;
    }

    // ---------- keyboard ----------

    static void ScanOf(int vk, out int scan, out bool extended)
    {
        uint s = Native.MapVirtualKey((uint)vk, 4 /* MAPVK_VK_TO_VSC_EX */);
        scan = (int)(s & 0xFF);
        // Windows reports arrows, Home, Delete and so on as their number pad twins, so those are listed here
        extended = ((s & 0xFF00) != 0 && vk != 0xA1) || (vk >= 0x21 && vk <= 0x28) || vk == 0x2C || vk == 0x2D || vk == 0x2E || vk == 0x6F || vk == 0x90;
    }

    // Both the key and its scan code are filled in: games usually read the scan code.
    void SendKey(int vk, int scan, bool extended, bool up)
    {
        var i = new Native.INPUT { type = Native.INPUT_KEYBOARD };
        bool unicode = vk == 0xE7;   // VK_PACKET: a character from a touch keyboard, carried in the scan code
        i.u.ki.wVk = (ushort)(unicode ? 0 : vk);
        i.u.ki.wScan = (ushort)scan;
        i.u.ki.dwFlags = (extended ? 1u : 0) | (up ? 2u : 0) | (unicode ? 4u : 0);
        i.u.ki.dwExtraInfo = Native.Mark;
        if (up) heldKeys.Remove(vk); else heldKeys[vk] = new[] { scan, extended ? 1 : 0 };
        Send(i);
    }

    void SendMods(bool up)
    {
        int[] vks = { 0xA2, 0xA4, 0xA0, 0x5B };   // Ctrl, Alt, Shift, Win: same order as the Hotkey bits
        for (int b = 0; b < 4; b++)
        {
            int i = up ? 3 - b : b, scan;
            bool ext;
            if ((Key.Mods & (1 << i)) == 0) continue;
            ScanOf(vks[i], out scan, out ext);
            SendKey(vks[i], scan, ext, up);
        }
    }

    bool PostKey(int scan, bool extended, bool up, bool repeat)
    {
        IntPtr h, lp;
        if (!FindTarget(out h, out lp)) return false;
        uint l = 1u | ((uint)scan << 16) | (extended ? 1u << 24 : 0) | (up || repeat ? 1u << 30 : 0) | (up ? 1u << 31 : 0);
        Native.PostMessage(h, up ? Native.WM_KEYUP : Native.WM_KEYDOWN, (IntPtr)Key.Vk, (IntPtr)unchecked((int)l));
        return true;
    }

    // Browsers drop keys once you have switched to another app, until the page gets a click. So the picked spot gets one.
    bool ClickToFocus()
    {
        IntPtr h, lp;
        if (!FindTarget(out h, out lp)) return false;
        Native.PostMessage(h, Native.WM_MOUSEMOVE, IntPtr.Zero, lp);
        Native.PostMessage(h, 0x201, (IntPtr)1, lp);
        Native.PostMessage(h, 0x202, IntPtr.Zero, lp);
        return !StopEvent.WaitOne(150);
    }

    void PressKeys()
    {
        int scan;
        bool ext;
        ScanOf(Key.Vk, out scan, out ext);
        // Held for a moment like a real press: games that look at the keyboard once per frame miss shorter ones.
        int down = Interval < 4 ? 0 : Math.Min(30, Interval / 2);
        if (Mode == ClickMode.Window && !ClickToFocus()) return;
        long next = Clock.ElapsedMilliseconds;
        do
        {
            if (Mode == ClickMode.Window)
            {
                if (!PostKey(scan, ext, false, false)) return;
                if (down > 0) StopEvent.WaitOne(down);
                if (!PostKey(scan, ext, true, false)) return;
            }
            else
            {
                SendMods(false);
                SendKey(Key.Vk, scan, ext, false);
                if (down > 0) StopEvent.WaitOne(down);
                SendKey(Key.Vk, scan, ext, true);
                SendMods(true);
            }
        } while (Next(ref next));
    }

    // Repeats like a real key that is held: once, a pause, then about 30 times a second.
    void HoldKey()
    {
        int scan;
        bool ext, win = Mode == ClickMode.Window;
        ScanOf(Key.Vk, out scan, out ext);
        if (win && !ClickToFocus()) return;
        Interlocked.Increment(ref Count);
        if (!win) SendMods(false);
        for (int i = 0; ; i++)
        {
            if (win) { if (!PostKey(scan, ext, false, i > 0)) return; }
            else SendKey(Key.Vk, scan, ext, false);
            if (StopEvent.WaitOne(i == 0 ? 500 : 33)) break;
        }
        if (win) PostKey(scan, ext, true, false);   // the other mode is released in ReleaseAll
    }

    // ---------- replay ----------

    void Replay()
    {
        while (true)
        {
            long start = Clock.ElapsedMilliseconds;
            foreach (Ev e in Macro.Events)
            {
                long wait = start + (long)(e.T / Speed) - Clock.ElapsedMilliseconds;
                if (StopEvent.WaitOne((int)Math.Max(0, wait))) return;
                Emit(e);
            }
            long rest = start + Math.Max(10, (long)(Macro.Duration / Speed)) - Clock.ElapsedMilliseconds;
            if (StopEvent.WaitOne((int)Math.Max(0, rest))) return;
            ReleaseAll();
            long n = Interlocked.Increment(ref Count);
            if (Limit > 0 && n >= Limit) return;
        }
    }

    static Native.INPUT MoveInput(int x, int y)
    {
        // Windows works the position out as value * size / 65536, rounded down, so round up here
        int vx = Native.GetSystemMetrics(76), vy = Native.GetSystemMetrics(77);
        long w = Math.Max(1, Native.GetSystemMetrics(78)), h = Math.Max(1, Native.GetSystemMetrics(79));
        int nx = (int)((Math.Max(0, Math.Min(w - 1, x - vx)) * 65536 + w - 1) / w), ny = (int)((Math.Max(0, Math.Min(h - 1, y - vy)) * 65536 + h - 1) / h);
        return MouseInput(0x0001 | 0x4000 | 0x8000 /* move, whole desktop, absolute */, nx, ny, 0);
    }

    static Native.INPUT ButtonInput(int button, bool up)
    {
        if (button >= 4) return MouseInput(up ? 0x0100u : 0x0080u, 0, 0, button - 3);
        uint down = button == 1 ? 0x0002u : button == 2 ? 0x0008u : 0x0020u;
        return MouseInput(up ? down << 1 : down, 0, 0, 0);
    }

    void Emit(Ev e)
    {
        switch (e.Kind)
        {
            case EvKind.Move: Send(MoveInput(e.A, e.B)); break;
            case EvKind.Down: heldButtons.Add(e.A); Send(MoveInput(e.B, e.C), ButtonInput(e.A, false)); break;
            case EvKind.Up: heldButtons.Remove(e.A); Send(MoveInput(e.B, e.C), ButtonInput(e.A, true)); break;
            case EvKind.Wheel: Send(MoveInput(e.B, e.C), MouseInput(0x0800, 0, 0, e.A)); break;
            case EvKind.HWheel: Send(MoveInput(e.B, e.C), MouseInput(0x1000, 0, 0, e.A)); break;
            case EvKind.KeyDown: SendKey(e.A, e.B, e.C == 1, false); break;
            case EvKind.KeyUp: SendKey(e.A, e.B, e.C == 1, true); break;
        }
    }

    void ReleaseAll()
    {
        foreach (int vk in new List<int>(heldKeys.Keys)) { int[] k = heldKeys[vk]; SendKey(vk, k[0], k[1] == 1, true); }
        foreach (int b in heldButtons) Send(ButtonInput(b, true));
        heldButtons.Clear();
    }
}

sealed class Controller
{
    public readonly Window Win;

    readonly TextBox xBox, yBox, intervalBox, limitBox, keyIntervalBox, keyLimitBox, repeatBox;
    readonly RadioButton tabClick, tabKeys, tabRecord, modeFixed, modeCursor, modeWindow, btnLeft, btnRight, btnMiddle, typeSingle, typeDouble, typeHold;
    readonly RadioButton keyRepeat, keyHold, keyToActive, keyToWindow;
    readonly RadioButton[] speeds;
    static readonly double[] SpeedValues = { 0.5, 1, 2, 5, 10 };
    readonly CheckBox anyKey;
    readonly Button mainBtn, startKeyBtn, stopKeyBtn, keyBtn, recKeyBtn, recBtn, openBtn, saveBtn;
    readonly TextBlock statusText, countText, subText, mainBtnText, mainBtnHint, windowName, windowPos, keyWindowName, keyWindowPos;
    readonly TextBlock anyKeyNote, footerNote, recBtnText, recInfo, recNote;
    readonly System.Windows.Shapes.Ellipse statusDot;
    readonly Border windowDot, keyWindowDot;
    readonly FrameworkElement settingsPanel, fixedPanel, cursorNote, windowPanel, clickTab, keysTab, recordTab, keyWindowPanel, keyActiveNote, clickRate, keyRate;

    // Window mode target (not persisted: window handles don't survive a restart)
    IntPtr targetWin;
    int targetX, targetY;

    static readonly Brush Green = Frozen(0x3D, 0xDC, 0x97), Red = Frozen(0xFF, 0x5C, 0x7A),
                          Amber = Frozen(0xF5, 0xA6, 0x23), Muted = Frozen(0x8A, 0x90, 0xA6), Idle = Frozen(0x5A, 0x60, 0x78);

    Hotkey startHk = new Hotkey(0x75, 0), stopHk = new Hotkey(0x76, 0), recHk = new Hotkey(0x77, 0);   // F6 / F7 / F8
    Hotkey key = new Hotkey(0x20, 0);   // the key to press: Space
    Button recording;   // the hotkey button waiting for a key
    int modifierDown;   // a lone modifier held while choosing the key to press
    bool picking;
    ClickRun run;
    Recorder rec;
    Macro macro;
    bool macroUnsaved, closeAsked;

    IntPtr hook;
    Native.HookProc hookProc;   // kept in a field so the GC doesn't collect the callback
    readonly HashSet<int> pressed = new HashSet<int>(), swallowed = new HashSet<int>();

    Window toast;
    FrameworkElement toastRoot;
    readonly DispatcherTimer uiTimer;
    public static string SettingsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WinClicker", "settings.ini");
    readonly string shotDir;

    public Controller(string[] args)
    {
        if (args.Length == 2 && args[0] == "--shot") shotDir = args[1];

        Win = Load<Window>("Main.xaml");
        Win.Icon = MakeIcon();

        xBox = Find<TextBox>("XBox"); yBox = Find<TextBox>("YBox"); intervalBox = Find<TextBox>("IntervalBox");
        modeFixed = Find<RadioButton>("ModeFixed"); modeCursor = Find<RadioButton>("ModeCursor"); modeWindow = Find<RadioButton>("ModeWindow");
        windowName = Find<TextBlock>("WindowName"); windowPos = Find<TextBlock>("WindowPos"); windowDot = Find<Border>("WindowDot");
        windowPanel = Find<FrameworkElement>("WindowPanel");
        anyKeyNote = Find<TextBlock>("AnyKeyNote"); footerNote = Find<TextBlock>("FooterNote");
        btnLeft = Find<RadioButton>("BtnLeft"); btnRight = Find<RadioButton>("BtnRight"); btnMiddle = Find<RadioButton>("BtnMiddle");
        typeSingle = Find<RadioButton>("TypeSingle"); typeDouble = Find<RadioButton>("TypeDouble");
        anyKey = Find<CheckBox>("AnyKey");
        mainBtn = Find<Button>("MainBtn"); startKeyBtn = Find<Button>("StartKeyBtn"); stopKeyBtn = Find<Button>("StopKeyBtn");
        statusText = Find<TextBlock>("StatusText"); countText = Find<TextBlock>("CountText"); subText = Find<TextBlock>("SubText");
        mainBtnText = Find<TextBlock>("MainBtnText"); mainBtnHint = Find<TextBlock>("MainBtnHint");
        statusDot = Find<System.Windows.Shapes.Ellipse>("StatusDot");
        settingsPanel = Find<FrameworkElement>("SettingsPanel");
        fixedPanel = Find<FrameworkElement>("FixedPanel"); cursorNote = Find<FrameworkElement>("CursorNote");

        limitBox = Find<TextBox>("LimitBox"); keyIntervalBox = Find<TextBox>("KeyIntervalBox"); keyLimitBox = Find<TextBox>("KeyLimitBox"); repeatBox = Find<TextBox>("RepeatBox");
        tabClick = Find<RadioButton>("TabClick"); tabKeys = Find<RadioButton>("TabKeys"); tabRecord = Find<RadioButton>("TabRecord");
        clickTab = Find<FrameworkElement>("ClickTab"); keysTab = Find<FrameworkElement>("KeysTab"); recordTab = Find<FrameworkElement>("RecordTab");
        typeHold = Find<RadioButton>("TypeHold");
        keyRepeat = Find<RadioButton>("KeyRepeat"); keyHold = Find<RadioButton>("KeyHold");
        keyToActive = Find<RadioButton>("KeyToActive"); keyToWindow = Find<RadioButton>("KeyToWindow");
        keyWindowPanel = Find<FrameworkElement>("KeyWindowPanel"); keyActiveNote = Find<FrameworkElement>("KeyActiveNote");
        keyWindowName = Find<TextBlock>("KeyWindowName"); keyWindowPos = Find<TextBlock>("KeyWindowPos"); keyWindowDot = Find<Border>("KeyWindowDot");
        clickRate = Find<FrameworkElement>("ClickRate"); keyRate = Find<FrameworkElement>("KeyRate");
        keyBtn = Find<Button>("KeyBtn"); recKeyBtn = Find<Button>("RecKeyBtn");
        recBtn = Find<Button>("RecBtn"); openBtn = Find<Button>("OpenBtn"); saveBtn = Find<Button>("SaveBtn");
        recBtnText = Find<TextBlock>("RecBtnText"); recInfo = Find<TextBlock>("RecInfo"); recNote = Find<TextBlock>("RecNote");
        speeds = new[] { Find<RadioButton>("Speed05"), Find<RadioButton>("Speed1"), Find<RadioButton>("Speed2"), Find<RadioButton>("Speed5"), Find<RadioButton>("Speed10") };

        if (shotDir == null) LoadSettings();
        else { xBox.Text = "960"; yBox.Text = "540"; }

        DigitsOnly(xBox, true); DigitsOnly(yBox, true); DigitsOnly(intervalBox, false);
        DigitsOnly(limitBox, false); DigitsOnly(keyIntervalBox, false); DigitsOnly(keyLimitBox, false); DigitsOnly(repeatBox, false);
        Placeholder(limitBox, "LimitHint"); Placeholder(keyLimitBox, "KeyLimitHint"); Placeholder(repeatBox, "RepeatHint");

        Find<FrameworkElement>("TitleBar").MouseLeftButtonDown += delegate { Win.DragMove(); };
        Find<Button>("MinBtn").Click += delegate { Win.WindowState = WindowState.Minimized; };
        Find<Button>("CloseBtn").Click += delegate { Win.Close(); };
        Find<Button>("PickBtn").Click += delegate { Pick(false); };
        Find<Button>("PickWinBtn").Click += delegate { Pick(true); };
        Find<Button>("KeyPickWinBtn").Click += delegate { Pick(true); };
        mainBtn.Click += delegate { if (rec != null) FinishMacro(true); else if (run != null) Stop(); else Start(true); };
        foreach (Button b in new[] { startKeyBtn, stopKeyBtn, keyBtn, recKeyBtn })
        {
            Button target = b;
            b.Click += delegate { BeginRecording(target); };
        }
        recBtn.Click += delegate { if (rec != null) FinishMacro(true); else RecordMacro(); };
        openBtn.Click += delegate { OpenMacro(); };
        saveBtn.Click += delegate { SaveMacro(); };
        foreach (RadioButton b in new[] { tabClick, tabKeys, tabRecord, modeFixed, modeCursor, modeWindow, typeSingle, typeDouble, typeHold, keyRepeat, keyHold, keyToActive, keyToWindow })
            b.Checked += delegate { UpdateMode(); };
        anyKey.Click += delegate { SaveSettings(); };
        Win.Deactivated += delegate { if (recording != null) EndRecording(null); };

        // Redraws as little as possible: every repaint of the window holds up Windows' input queue, which
        // costs clicks at 1 ms. That's also why the dot blinks here instead of using a smooth animation.
        uiTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(200) };
        int ticks = 0;
        uiTimer.Tick += delegate
        {
            statusDot.Opacity = ++ticks / 3 % 2 == 0 ? 1 : 0.3;
            if (rec != null)
            {
                countText.Text = rec.Count.ToString("N0");
                subText.Text = "steps  ·  " + Elapsed(rec.Elapsed);
                if (rec.Full) FinishMacro(false);
                return;
            }
            ClickRun r = run;
            if (r != null && r.Finished)
            {
                Stop(r.Error == null);
                if (r.Error != null) ShowToast("warn", Verb(r) + " stopped", r.Error);
                return;
            }
            ShowProgress(r);
        };

        UpdateMode();
        UpdateMacro();
        FitToScreen();

        Win.Loaded += delegate
        {
            if (shotDir != null) { TakeShots(); return; }
            hookProc = HookCallback;
            hook = Native.SetWindowsHookEx(Native.WH_KEYBOARD_LL, hookProc, Native.GetModuleHandle(null), 0);
            if (hook == IntPtr.Zero) ShowToast("warn", "Hotkeys unavailable", "Could not install the keyboard hook");
        };
        Win.Closing += delegate(object s, System.ComponentModel.CancelEventArgs e)
        {
            if (rec != null) FinishMacro(true);
            if (!macroUnsaved || closeAsked || shotDir != null) return;
            e.Cancel = closeAsked = true;
            tabRecord.IsChecked = true;
            ShowToast("warn", "Your recording isn't saved", "Save it, or close again to throw it away");
        };
        Win.Closed += delegate
        {
            ClickRun r = run;
            Stop(false);
            if (r != null) r.Thread.Join(1000);   // so a held key or button is let go before the process ends
            if (hook != IntPtr.Zero) Native.UnhookWindowsHookEx(hook);
            if (shotDir == null) SaveSettings();
        };
    }

    // ---------- helpers ----------

    static Brush Frozen(byte r, byte g, byte b)
    {
        var br = new SolidColorBrush(Color.FromRgb(r, g, b));
        br.Freeze();
        return br;
    }

    static T Load<T>(string name)
    {
        using (Stream s = typeof(Controller).Assembly.GetManifestResourceStream(name))
            return (T)XamlReader.Load(s);
    }

    T Find<T>(string name) where T : class { return (T)Win.FindName(name); }

    static void DigitsOnly(TextBox tb, bool allowNegative)
    {
        tb.PreviewTextInput += delegate(object s, TextCompositionEventArgs e)
        {
            foreach (char ch in e.Text)
                if (!(char.IsDigit(ch) || (allowNegative && ch == '-'))) { e.Handled = true; break; }
        };
    }

    // Grey text shown while a box is empty
    void Placeholder(TextBox tb, string hintName)
    {
        var hint = Find<FrameworkElement>(hintName);
        Action update = delegate { hint.Visibility = tb.Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed; };
        tb.TextChanged += delegate { update(); };
        update();
    }

    // The window is tall for a 1366 x 768 laptop: shrink it so the tallest tab fits above the taskbar.
    void FitToScreen()
    {
        const double tallest = 800;
        // it grows downwards when you switch to a taller tab: move it up instead of under the taskbar
        Win.SizeChanged += delegate
        {
            Rect wa = SystemParameters.WorkArea;
            if (wa.Contains(new Point(Win.Left + Win.Width / 2, Win.Top + 20)) && Win.Top + Win.ActualHeight > wa.Bottom)
                Win.Top = Math.Max(wa.Top, wa.Bottom - Win.ActualHeight);
        };
        double s = Math.Min(1, SystemParameters.WorkArea.Height / tallest);
        if (s >= 1) return;
        ((FrameworkElement)Win.Content).LayoutTransform = new ScaleTransform(s, s);
        Win.Width *= s;
    }

    static ImageSource MakeIcon()
    {
        var dv = new DrawingVisual();
        using (DrawingContext dc = dv.RenderOpen())
        {
            var g = new LinearGradientBrush(Color.FromRgb(0x7C, 0x5C, 0xFF), Color.FromRgb(0x4C, 0xC2, 0xFF), 45);
            dc.DrawRoundedRectangle(g, null, new Rect(0, 0, 64, 64), 16, 16);
            dc.PushTransform(new TranslateTransform(21, 14));
            dc.PushTransform(new ScaleTransform(2.2, 2.2));
            dc.DrawGeometry(Brushes.White, null, Geometry.Parse("M0,0 L0,14 L4,10.5 L6.5,16 L8.5,15 L6,9.8 L11,9.8 Z"));
        }
        var bmp = new RenderTargetBitmap(64, 64, 96, 96, PixelFormats.Pbgra32);
        bmp.Render(dv);
        return BitmapFrame.Create(bmp);
    }

    // ---------- settings ----------

    void LoadSettings()
    {
        try
        {
            if (!File.Exists(SettingsPath)) return;
            var d = new Dictionary<string, string>();
            foreach (string line in File.ReadAllLines(SettingsPath))
            {
                int i = line.IndexOf('=');
                if (i > 0) d[line.Substring(0, i)] = line.Substring(i + 1);
            }
            string v;
            if (d.TryGetValue("x", out v)) xBox.Text = v;
            if (d.TryGetValue("y", out v)) yBox.Text = v;
            if (d.TryGetValue("interval", out v)) intervalBox.Text = v;
            if (d.TryGetValue("mode", out v)) { if (v == "cursor") modeCursor.IsChecked = true; else if (v == "window") modeWindow.IsChecked = true; }
            if (d.TryGetValue("button", out v)) { if (v == "right") btnRight.IsChecked = true; else if (v == "middle") btnMiddle.IsChecked = true; }
            if (d.TryGetValue("double", out v) && v == "1") typeDouble.IsChecked = true;
            if (d.TryGetValue("hold", out v) && v == "1") typeHold.IsChecked = true;
            if (d.TryGetValue("limit", out v)) limitBox.Text = v;
            if (d.TryGetValue("tab", out v)) { if (v == "keys") tabKeys.IsChecked = true; else if (v == "record") tabRecord.IsChecked = true; }
            if (d.TryGetValue("key", out v)) key = Hotkey.Parse(v, key);
            if (d.TryGetValue("keyhold", out v) && v == "1") keyHold.IsChecked = true;
            if (d.TryGetValue("keywindow", out v) && v == "1") keyToWindow.IsChecked = true;
            if (d.TryGetValue("keyinterval", out v)) keyIntervalBox.Text = v;
            if (d.TryGetValue("keylimit", out v)) keyLimitBox.Text = v;
            if (d.TryGetValue("repeat", out v)) repeatBox.Text = v;
            int speed;
            if (d.TryGetValue("speed", out v) && int.TryParse(v, out speed) && speed >= 0 && speed < speeds.Length) speeds[speed].IsChecked = true;
            if (d.TryGetValue("record", out v)) recHk = Hotkey.Parse(v, recHk);
            if (d.TryGetValue("anykey", out v)) anyKey.IsChecked = v == "1";
            if (d.TryGetValue("start", out v)) startHk = Hotkey.Parse(v, startHk);
            if (d.TryGetValue("stop", out v)) stopHk = Hotkey.Parse(v, stopHk);
        }
        catch (Exception) { }
    }

    void SaveSettings()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath));
            File.WriteAllLines(SettingsPath, new[]
            {
                "x=" + xBox.Text.Trim(),
                "y=" + yBox.Text.Trim(),
                "interval=" + intervalBox.Text.Trim(),
                "mode=" + (modeCursor.IsChecked == true ? "cursor" : modeWindow.IsChecked == true ? "window" : "fixed"),
                "button=" + (btnRight.IsChecked == true ? "right" : btnMiddle.IsChecked == true ? "middle" : "left"),
                "double=" + (typeDouble.IsChecked == true ? "1" : "0"),
                "anykey=" + (anyKey.IsChecked == true ? "1" : "0"),
                "start=" + startHk.Serialize(),
                "stop=" + stopHk.Serialize(),
                "tab=" + (tabKeys.IsChecked == true ? "keys" : tabRecord.IsChecked == true ? "record" : "click"),
                "hold=" + (typeHold.IsChecked == true ? "1" : "0"),
                "limit=" + limitBox.Text.Trim(),
                "key=" + key.Serialize(),
                "keyhold=" + (keyHold.IsChecked == true ? "1" : "0"),
                "keywindow=" + (keyToWindow.IsChecked == true ? "1" : "0"),
                "keyinterval=" + keyIntervalBox.Text.Trim(),
                "keylimit=" + keyLimitBox.Text.Trim(),
                "repeat=" + repeatBox.Text.Trim(),
                "speed=" + Speed(),
                "record=" + recHk.Serialize()
            });
        }
        catch (Exception) { }
    }

    // ---------- UI state ----------

    Job CurrentJob() { return tabKeys.IsChecked == true ? Job.Key : tabRecord.IsChecked == true ? Job.Replay : Job.Click; }

    ClickMode CurrentMode()
    {
        Job j = CurrentJob();
        if (j == Job.Replay) return ClickMode.Cursor;
        if (j == Job.Key) return keyToWindow.IsChecked == true ? ClickMode.Window : ClickMode.Cursor;
        return modeWindow.IsChecked == true ? ClickMode.Window : modeCursor.IsChecked == true ? ClickMode.Cursor : ClickMode.Fixed;
    }

    int Speed()
    {
        for (int i = 0; i < speeds.Length; i++) if (speeds[i].IsChecked == true) return i;
        return 1;
    }

    static void Show(FrameworkElement el, bool on) { el.Visibility = on ? Visibility.Visible : Visibility.Collapsed; }

    static void Enable(FrameworkElement el, bool on) { el.IsEnabled = on; el.Opacity = on ? 1 : 0.45; }

    void UpdateMode()
    {
        Job j = CurrentJob();
        Show(clickTab, j == Job.Click); Show(keysTab, j == Job.Key); Show(recordTab, j == Job.Replay);
        Show(fixedPanel, modeFixed.IsChecked == true);
        Show(cursorNote, modeCursor.IsChecked == true);
        Show(windowPanel, modeWindow.IsChecked == true);
        Show(keyActiveNote, keyToWindow.IsChecked != true);
        Show(keyWindowPanel, keyToWindow.IsChecked == true);
        Enable(clickRate, typeHold.IsChecked != true);
        Enable(keyRate, keyHold.IsChecked != true);

        // In window mode the keyboard is yours to use, so only the stop hotkey stops it
        bool win = CurrentMode() == ClickMode.Window;
        Enable(anyKey, !win);
        anyKeyNote.Text = win ? "Off in window mode - typing goes to other apps" : "Off = only the stop hotkey stops it";
        footerNote.Text = win ? "Your mouse and keyboard stay free while it works in the background."
                              : "Moving the mouse never interrupts it - only your keyboard does.";
        if (run == null && rec == null) { countText.Text = "0"; subText.Text = Unit(j, 0) + " this run"; }
        UpdateWindowLabel();
        UpdateHotkeyTexts();
    }

    static string Unit(Job j, long n)
    {
        return j == Job.Key ? (n == 1 ? "key press" : "key presses") : j == Job.Replay ? (n == 1 ? "replay" : "replays") : (n == 1 ? "click" : "clicks");
    }

    static string Verb(ClickRun r)
    {
        if (r.Job == Job.Replay) return "Replay";
        if (r.Job == Job.Key) return (r.Hold ? "Holding " : "Pressing ") + r.Key;
        return r.Hold ? "Holding the button" : "Clicking";
    }

    void UpdateWindowLabel()
    {
        bool ok = targetWin != IntPtr.Zero && Native.IsWindow(targetWin);
        if (!ok && targetWin != IntPtr.Zero) targetWin = IntPtr.Zero;
        windowName.Text = keyWindowName.Text = ok ? Native.Describe(targetWin) : "No window picked yet";
        windowName.Foreground = keyWindowName.Foreground = ok ? (Brush)Win.FindResource("Fg") : Muted;
        windowPos.Text = keyWindowPos.Text = ok ? "@ " + targetX + ", " + targetY : "";
        windowDot.Background = keyWindowDot.Background = ok ? Green : Idle;
    }

    void UpdateHotkeyTexts()
    {
        startKeyBtn.Content = startHk.ToString();
        stopKeyBtn.Content = stopHk.ToString();
        recKeyBtn.Content = recHk.ToString();
        keyBtn.Content = key.ToString();
        mainBtnHint.Text = rec != null ? recHk.ToString() : run != null ? stopHk.ToString() : startHk.ToString();
    }

    void UpdateRunningUi()
    {
        bool on = run != null, busy = on || rec != null;
        statusText.Text = rec != null ? "RECORDING" : on ? (run.Delay > 0 ? "STARTING" : Active(run)) : "READY";
        statusText.Foreground = rec != null ? Red : on ? Green : Muted;
        statusDot.Fill = rec != null ? Red : on ? Green : Idle;
        statusDot.Opacity = 1;
        mainBtnText.Text = rec != null ? "Finish" : on ? "Stop" : "Start";
        mainBtn.Background = (Brush)Win.FindResource(busy ? "StopBrush" : "Accent");
        settingsPanel.IsEnabled = !busy;
        settingsPanel.Opacity = busy ? 0.5 : 1;
        UpdateHotkeyTexts();
    }

    static string Active(ClickRun r) { return r.Job == Job.Replay ? "REPLAYING" : r.Hold ? "HOLDING" : r.Job == Job.Key ? "PRESSING" : "CLICKING"; }

    static string Elapsed(TimeSpan t) { return string.Format("{0:00}:{1:00}", (int)t.TotalMinutes, t.Seconds); }

    void ShowProgress(ClickRun r)
    {
        if (r == null) return;
        long n = Interlocked.Read(ref r.Count);
        bool started = r.Clock.IsRunning || n > 0;
        if (run == r && started) statusText.Text = Active(r);
        countText.Text = n.ToString("N0");
        subText.Text = Unit(r.Job, n) + (r.Limit > 0 ? " of " + r.Limit.ToString("N0") : "") + "  ·  " + Elapsed(r.Clock.Elapsed);
    }

    // ---------- start / stop ----------

    bool Warn(string title, string sub) { ShowToast("warn", title, sub); return false; }

    void Start() { Start(false); }

    // fromButton: started with the mouse, so WinClicker is in front and needs a moment to get out of the way
    void Start(bool fromButton)
    {
        if (run != null || rec != null || picking) return;
        if (recording != null) EndRecording(null);

        var r = new ClickRun { Job = CurrentJob(), Mode = CurrentMode() };
        if (!(r.Job == Job.Click ? PrepareClick(r) : r.Job == Job.Key ? PrepareKey(r) : PrepareReplay(r))) return;
        if (r.Mode == ClickMode.Window && !UseTargetWindow(r)) return;
        if (fromButton && r.Mode == ClickMode.Cursor) r.Delay = 3000;

        run = r;
        r.Thread = new Thread(r.Loop) { IsBackground = true };
        r.Thread.Start();
        uiTimer.Start();
        UpdateRunningUi();
        SaveSettings();
        string stops = "Press " + stopHk + (r.Mode != ClickMode.Window && anyKey.IsChecked == true ? " or any key" : "") + " to stop";
        if (r.Delay > 0) ShowToast("start", "Starting in 3 seconds", (r.Job == Job.Click ? "Move the pointer to the right spot" : "Switch to the app you want") + "  ·  " + stops);
        else ShowToast("start", r.Mode == ClickMode.Window ? Verb(r) + " in " + Native.Describe(r.Root) : r.Job == Job.Replay ? "Replaying your recording" : Verb(r), stops);
    }

    bool ReadRate(ClickRun r, TextBox interval, TextBox limit)
    {
        if (r.Hold) return true;
        if (!int.TryParse(interval.Text.Trim(), out r.Interval) || r.Interval < 1) return Warn("Invalid interval", "Enter a delay of 1 ms or more");
        return ReadLimit(r, limit);
    }

    bool ReadLimit(ClickRun r, TextBox limit)
    {
        string t = limit.Text.Trim();
        return t.Length == 0 || int.TryParse(t, out r.Limit) || Warn("Invalid number", "Leave the box empty to run until you stop it");
    }

    bool PrepareClick(ClickRun r)
    {
        r.Double = typeDouble.IsChecked == true;
        r.Hold = typeHold.IsChecked == true;
        if (!ReadRate(r, intervalBox, limitBox)) return false;
        if (r.Mode == ClickMode.Fixed && (!int.TryParse(xBox.Text.Trim(), out r.X) || !int.TryParse(yBox.Text.Trim(), out r.Y)))
            return Warn("No target location", "Use “Pick on screen” to choose where to click");
        if (btnRight.IsChecked == true) { r.DownFlag = 0x0008; r.UpFlag = 0x0010; r.DownMsg = 0x204; r.UpMsg = 0x205; r.DblMsg = 0x206; r.MkFlag = 0x02; }
        else if (btnMiddle.IsChecked == true) { r.DownFlag = 0x0020; r.UpFlag = 0x0040; r.DownMsg = 0x207; r.UpMsg = 0x208; r.DblMsg = 0x209; r.MkFlag = 0x10; }
        else { r.DownFlag = 0x0002; r.UpFlag = 0x0004; r.DownMsg = 0x201; r.UpMsg = 0x202; r.DblMsg = 0x203; r.MkFlag = 0x01; }
        return true;
    }

    bool PrepareKey(ClickRun r)
    {
        r.Hold = keyHold.IsChecked == true;
        r.Key = key;
        if (!ReadRate(r, keyIntervalBox, keyLimitBox)) return false;
        if (r.Mode == ClickMode.Window && (key.Mods != 0 || Hotkey.IsModifier(key.Vk)))
            return Warn("One plain key only", "Ctrl, Alt, Shift and Win can't be sent to a window in the background");
        return true;
    }

    bool PrepareReplay(ClickRun r)
    {
        if (macro == null) return Warn("Nothing to replay yet", "Press " + recHk + " to record, or open a saved recording");
        r.Macro = macro;
        r.Speed = SpeedValues[Speed()];
        return ReadLimit(r, repeatBox);
    }

    bool UseTargetWindow(ClickRun r)
    {
        UpdateWindowLabel();
        if (targetWin == IntPtr.Zero) return Warn("No window picked", "Use “Pick on screen” to choose a spot inside a window");
        if (Native.IsIconic(targetWin)) return Warn("Window is minimized", "Restore the target window first - it may sit behind others");
        r.Root = targetWin; r.X = targetX; r.Y = targetY;
        return true;
    }

    void Stop() { Stop(true); }

    void Stop(bool notify)
    {
        ClickRun r = run;
        if (r == null) return;
        run = null;
        r.StopEvent.Set();
        r.Clock.Stop();
        uiTimer.Stop();
        ShowProgress(r);
        UpdateRunningUi();
        if (!notify) return;
        long n = Interlocked.Read(ref r.Count);
        string time = Elapsed(r.Clock.Elapsed);
        bool done = r.Limit > 0 && n >= r.Limit;
        ShowToast("stop", r.Job == Job.Click && !r.Hold ? (done ? "Clicking finished" : "Clicking stopped") : r.Job == Job.Replay ? (done ? "Replay finished" : "Replay stopped") : r.Hold ? "Let go of " + (r.Job == Job.Key ? r.Key.ToString() : "the button") : r.Key + (done ? " finished" : " stopped"),
            r.Hold ? "Held for " + time : n.ToString("N0") + " " + Unit(r.Job, n) + " in " + time);
    }

    // ---------- record / open / save ----------

    void RecordMacro()
    {
        if (run != null || rec != null || picking) return;
        if (recording != null) EndRecording(null);
        if (hook == IntPtr.Zero) { Warn("Can't record", "The keyboard hook isn't available"); return; }
        var r = new Recorder();
        if (!r.Begin()) { Warn("Can't record", "Could not install the mouse hook"); return; }
        rec = r;
        uiTimer.Start();
        UpdateRunningUi();
        ShowToast("rec", "Recording your mouse and keyboard", "Press " + recHk + " when you are done");
    }

    void FinishMacro(bool withMouse)
    {
        Recorder r = rec;
        if (r == null) return;
        rec = null;
        uiTimer.Stop();
        Macro m = r.Finish(withMouse);
        UpdateRunningUi();
        macro = m;
        macroUnsaved = true;
        closeAsked = false;
        UpdateMacro();
        SaveSettings();
        ShowToast("stop", "Recording finished", m.Summary());
    }

    void UpdateMacro()
    {
        Enable(saveBtn, macro != null);
        recBtnText.Text = macro == null ? "Record" : "Record again";
        recInfo.Text = macro == null ? "Nothing recorded yet" : macro.Summary();
        recInfo.Foreground = macro == null ? Muted : (Brush)Win.FindResource("Fg");
        recNote.Text = macro != null && !macro.FitsCurrentScreen()
            ? "This was recorded on a different screen setup (" + macro.ScreenW + " x " + macro.ScreenH + "), so clicks can land in the wrong place."
            : "Everything you type while recording is kept, so don't type passwords. A saved recording is a plain text file.";
        if (run == null && rec == null) UpdateMode();
    }

    const string MacroFilter = "WinClicker recording (*.wcmacro)|*.wcmacro";

    void OpenMacro()
    {
        var d = new Microsoft.Win32.OpenFileDialog { Filter = MacroFilter };
        picking = true;
        try { if (d.ShowDialog(Win) != true) return; }
        finally { picking = false; }
        OpenMacro(d.FileName);
    }

    public void OpenMacro(string path)
    {
        try { macro = Macro.Load(path); }
        catch (Exception e) { Warn("Can't open that file", e.Message); return; }
        macroUnsaved = false;
        UpdateMacro();
        ShowToast("start", "Recording opened", "Only replay files from people you trust: it presses whatever is in it");
    }

    void SaveMacro()
    {
        if (macro == null) return;
        var d = new Microsoft.Win32.SaveFileDialog { Filter = MacroFilter, FileName = "recording.wcmacro" };
        picking = true;
        try { if (d.ShowDialog(Win) != true) return; }
        finally { picking = false; }
        SaveMacro(d.FileName);
    }

    public void SaveMacro(string path)
    {
        try { macro.Save(path); }
        catch (Exception e) { Warn("Couldn't save the recording", e.Message); return; }
        macroUnsaved = false;
        ShowToast("start", "Recording saved", Path.GetFileName(path));
    }

    // ---------- keyboard hook ----------

    static bool IsDown(int vk) { return (Native.GetAsyncKeyState(vk) & 0x8000) != 0; }

    static int CurrentMods()
    {
        int m = 0;
        if (IsDown(0x11)) m |= Hotkey.Ctrl;
        if (IsDown(0x12)) m |= Hotkey.Alt;
        if (IsDown(0x10)) m |= Hotkey.Shift;
        if (IsDown(0x5B) || IsDown(0x5C)) m |= Hotkey.Win;
        return m;
    }

    IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0)
        {
            int msg = wParam.ToInt32();
            var k = (Native.KBDLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(Native.KBDLLHOOKSTRUCT));
            int vk = (int)k.vkCode;
            bool down = msg == Native.WM_KEYDOWN || msg == Native.WM_SYSKEYDOWN;
            if (k.dwExtraInfo != Native.Mark && (down || msg == Native.WM_KEYUP || msg == Native.WM_SYSKEYUP))
            {
                if (down)
                {
                    // pressed.Add is false for auto-repeat while a key is held
                    if (pressed.Add(vk) && HandleKeyDown(vk)) swallowed.Add(vk);
                    if (swallowed.Contains(vk)) return (IntPtr)1;
                }
                else
                {
                    pressed.Remove(vk);
                    if (recording == keyBtn && vk == modifierDown) EndRecording(new Hotkey(vk, 0));
                    if (swallowed.Remove(vk)) return (IntPtr)1;
                }
                if (rec != null) rec.Key(vk, (int)k.scanCode, (k.flags & 1) != 0, down);
            }
        }
        return Native.CallNextHookEx(hook, nCode, wParam, lParam);
    }

    // Returns true to swallow the key. Heavy work is posted so the hook returns quickly.
    bool HandleKeyDown(int vk)
    {
        if (recording != null)
        {
            if (Hotkey.IsModifier(vk))
            {
                modifierDown = vk == 0x5B || vk == 0x5C ? 0 : vk;   // the Windows key alone would only open the Start menu
                return false;
            }
            modifierDown = 0;
            EndRecording(vk == 0x1B ? null : new Hotkey(vk, CurrentMods()));
            return true;
        }
        if (picking) return false;

        int mods = CurrentMods();
        bool mod = Hotkey.IsModifier(vk);
        bool isStart = !mod && vk == startHk.Vk && mods == startHk.Mods;
        bool isStop = !mod && vk == stopHk.Vk && mods == stopHk.Mods;
        bool isRec = !mod && vk == recHk.Vk && mods == recHk.Mods;

        if (rec != null)
        {
            if (isRec || isStop) Win.Dispatcher.BeginInvoke(new Action(delegate { FinishMacro(false); }));
            return isRec || isStop || isStart;
        }
        ClickRun r = run;
        if (r != null)
        {
            // the run may be holding Ctrl, Alt or Shift itself, and that must never keep the stop hotkey from working
            if (!mod && vk == stopHk.Vk && (mods & stopHk.Mods) == stopHk.Mods) isStop = true;
            bool any = r.Mode != ClickMode.Window && anyKey.IsChecked == true;
            if (isStop || any)
            {
                Win.Dispatcher.BeginInvoke(new Action(Stop));
                return isStop || isStart || Win.IsActive;
            }
            return isStart;
        }
        if (isStart)
        {
            Win.Dispatcher.BeginInvoke(new Action(Start));
            return true;
        }
        if (isRec && CurrentJob() == Job.Replay)
        {
            Win.Dispatcher.BeginInvoke(new Action(RecordMacro));
            return true;
        }
        return false;
    }

    void BeginRecording(Button b)
    {
        if (recording != null) EndRecording(null);
        recording = b;
        modifierDown = 0;
        b.Tag = "rec";
        b.Content = "Press a key…";
    }

    void EndRecording(Hotkey hk)
    {
        Button b = recording;
        recording = null;
        if (b == null) return;
        b.Tag = null;
        if (hk != null && !Taken(b, hk))
        {
            if (b == startKeyBtn) startHk = hk; else if (b == stopKeyBtn) stopHk = hk; else if (b == recKeyBtn) recHk = hk; else key = hk;
            SaveSettings();
        }
        UpdateHotkeyTexts();
    }

    static bool Same(Hotkey a, Hotkey b) { return a.Vk == b.Vk && a.Mods == b.Mods; }

    // Start and stop may share a key (it then works as an on/off switch). The others have to differ.
    bool Taken(Button b, Hotkey hk)
    {
        bool clash = b == keyBtn ? Same(hk, startHk) || Same(hk, stopHk)
                   : b == recKeyBtn ? Same(hk, startHk) || Same(hk, stopHk)
                   : Same(hk, recHk) || Same(hk, key);
        if (clash) Win.Dispatcher.BeginInvoke(new Action(delegate { Warn(hk + " is already used", "Choose a different key"); }));
        return clash;
    }

    // ---------- location picker ----------

    void Pick(bool pickWindow)
    {
        if (recording != null) EndRecording(null);

        var coord = new TextBlock { FontSize = 15, FontWeight = FontWeights.SemiBold, Foreground = Brushes.White };
        var winLine = new TextBlock { FontSize = 12, Foreground = Frozen(0xB9, 0xA8, 0xFF), FontWeight = FontWeights.SemiBold,
                                      MaxWidth = 360, TextTrimming = TextTrimming.CharacterEllipsis, Margin = new Thickness(0, 3, 0, 0),
                                      Visibility = pickWindow ? Visibility.Visible : Visibility.Collapsed };
        var hint = new TextBlock { Text = pickWindow ? "Click a spot inside the window to target  ·  Esc to cancel" : "Click to set target  ·  Esc to cancel",
                                   FontSize = 11.5, Foreground = Muted, Margin = new Thickness(0, 2, 0, 0) };
        var sp = new StackPanel();
        sp.Children.Add(coord);
        sp.Children.Add(winLine);
        sp.Children.Add(hint);
        var label = new Border
        {
            Background = Frozen(0x17, 0x1A, 0x23), BorderBrush = Frozen(0x7C, 0x5C, 0xFF), BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(10), Padding = new Thickness(12, 8, 12, 8), Child = sp, IsHitTestVisible = false
        };
        var canvas = new Canvas();
        canvas.Children.Add(label);

        var w = new Window
        {
            WindowStyle = WindowStyle.None, AllowsTransparency = true, ResizeMode = ResizeMode.NoResize,
            Background = new SolidColorBrush(Color.FromArgb(0x59, 0, 0, 0)), Topmost = true, ShowInTaskbar = false,
            Cursor = Cursors.Cross, FontFamily = new FontFamily("Segoe UI"), Content = canvas,
            WindowStartupLocation = WindowStartupLocation.Manual,
            Left = SystemParameters.VirtualScreenLeft, Top = SystemParameters.VirtualScreenTop,
            Width = SystemParameters.VirtualScreenWidth, Height = SystemParameters.VirtualScreenHeight
        };

        IntPtr overlay = IntPtr.Zero, hoverWin = IntPtr.Zero;
        Action<Point> place = delegate(Point p)
        {
            Native.POINT c;
            Native.GetCursorPos(out c);
            coord.Text = "X " + c.X + "    Y " + c.Y;
            if (pickWindow && overlay != IntPtr.Zero)
            {
                hoverWin = Native.TopLevelAt(c, overlay);
                winLine.Text = hoverWin == IntPtr.Zero ? "No window here" : Native.Describe(hoverWin);
            }
            label.UpdateLayout();
            double lx = p.X + 20, ly = p.Y + 20;
            if (lx + label.ActualWidth > canvas.ActualWidth) lx = p.X - 20 - label.ActualWidth;
            if (ly + label.ActualHeight > canvas.ActualHeight) ly = p.Y - 20 - label.ActualHeight;
            Canvas.SetLeft(label, lx);
            Canvas.SetTop(label, ly);
        };

        bool picked = false;
        Native.POINT target = new Native.POINT();
        w.SourceInitialized += delegate
        {
            // cover every monitor in physical pixels, whatever their individual scaling
            overlay = new WindowInteropHelper(w).Handle;
            Native.SetWindowPos(overlay, IntPtr.Zero,
                Native.GetSystemMetrics(76), Native.GetSystemMetrics(77), Native.GetSystemMetrics(78), Native.GetSystemMetrics(79), 0x0004 | 0x0010);
        };
        w.Loaded += delegate { place(Mouse.GetPosition(canvas)); };
        w.MouseMove += delegate(object s, MouseEventArgs e) { place(e.GetPosition(canvas)); };
        w.MouseLeftButtonDown += delegate
        {
            Native.GetCursorPos(out target);
            if (pickWindow)
            {
                hoverWin = Native.TopLevelAt(target, overlay);
                if (hoverWin == IntPtr.Zero) return;   // clicked on bare desktop; keep picking
            }
            picked = true;
            w.Close();
        };
        w.KeyDown += delegate(object s, KeyEventArgs e) { if (e.Key == Key.Escape) w.Close(); };

        picking = true;
        Win.Hide();
        try { w.ShowDialog(); }
        finally
        {
            picking = false;
            Win.Show();
            Win.Activate();
        }
        if (!picked) return;
        if (pickWindow)
        {
            Native.RECT rc;
            Native.GetWindowRect(hoverWin, out rc);
            targetWin = hoverWin;
            targetX = target.X - rc.Left;
            targetY = target.Y - rc.Top;
            UpdateWindowLabel();
        }
        else
        {
            xBox.Text = target.X.ToString();
            yBox.Text = target.Y.ToString();
            SaveSettings();
        }
    }

    // ---------- toast popup ----------

    void ShowToast(string kind, string title, string sub)
    {
        if (toast != null) toast.Close();

        Window t = Load<Window>("Toast.xaml");
        var root = (FrameworkElement)t.FindName("Root");
        ((TextBlock)t.FindName("TitleText")).Text = title;
        ((TextBlock)t.FindName("SubText")).Text = sub;
        var icon = (Border)t.FindName("IconBox");
        var glyph = (System.Windows.Shapes.Path)t.FindName("Glyph");
        if (kind == "start") { icon.Background = Green; glyph.Data = Geometry.Parse("M0,0 L12,7.5 L0,15 Z"); glyph.Margin = new Thickness(3, 0, 0, 0); }
        else if (kind == "rec") { icon.Background = Red; glyph.Data = Geometry.Parse("M0,7 A7,7 0 1 1 14,7 A7,7 0 1 1 0,7 Z"); }
        else if (kind == "stop") { icon.Background = Red; glyph.Data = Geometry.Parse("M0,0 H12 V12 H0 Z"); }
        else { icon.Background = Amber; glyph.Data = Geometry.Parse("M0,0 H3 V10 H0 Z M0,12.5 H3 V15.5 H0 Z"); }

        var slide = new TranslateTransform(0, 14);
        root.RenderTransform = slide;

        t.SourceInitialized += delegate
        {
            // never takes focus and lets clicks pass straight through
            IntPtr h = new WindowInteropHelper(t).Handle;
            Native.SetWindowLong(h, Native.GWL_EXSTYLE, Native.GetWindowLong(h, Native.GWL_EXSTYLE)
                | Native.WS_EX_NOACTIVATE | Native.WS_EX_TRANSPARENT | Native.WS_EX_TOOLWINDOW);
        };
        t.Loaded += delegate
        {
            Rect wa = SystemParameters.WorkArea;
            t.Left = wa.Left + (wa.Width - t.ActualWidth) / 2;
            t.Top = wa.Bottom - t.ActualHeight - 40;
            var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
            root.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(180)));
            slide.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(14, 0, TimeSpan.FromMilliseconds(220)) { EasingFunction = ease });
        };

        var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2.2) };
        timer.Tick += delegate
        {
            timer.Stop();
            if (toast != t) return;
            var fade = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(260));
            fade.Completed += delegate { if (toast == t) { toast = null; t.Close(); } };
            root.BeginAnimation(UIElement.OpacityProperty, fade);
        };
        t.Closed += delegate { timer.Stop(); };

        toast = t;
        toastRoot = root;
        t.Show();
        timer.Start();
    }

    // ---------- design preview (WinClicker.exe --shot <dir>) ----------

    static void Shot(FrameworkElement el, string path)
    {
        const double pad = 24, scale = 2;
        double w = el.ActualWidth + pad * 2, h = el.ActualHeight + pad * 2;
        var dv = new DrawingVisual();
        using (DrawingContext dc = dv.RenderOpen())
        {
            dc.DrawRectangle(Frozen(0x3A, 0x40, 0x50), null, new Rect(0, 0, w, h));
            dc.DrawRectangle(new VisualBrush(el) { Stretch = Stretch.None }, null, new Rect(pad, pad, el.ActualWidth, el.ActualHeight));
        }
        var bmp = new RenderTargetBitmap((int)(w * scale), (int)(h * scale), 96 * scale, 96 * scale, PixelFormats.Pbgra32);
        bmp.Render(dv);
        var enc = new PngBitmapEncoder();
        enc.Frames.Add(BitmapFrame.Create(bmp));
        using (FileStream fs = File.Create(path)) enc.Save(fs);
    }

    void TakeShots()
    {
        var steps = new Queue<Action>();
        steps.Enqueue(delegate { Shot((FrameworkElement)Win.Content, Path.Combine(shotDir, "main.png")); ShowToast("start", "Clicking started", "Press F7 or any key to stop"); });
        steps.Enqueue(delegate { Shot(toastRoot, Path.Combine(shotDir, "toast.png")); });
        steps.Enqueue(delegate
        {
            targetWin = new WindowInteropHelper(Win).Handle; targetX = 412; targetY = 318;
            modeWindow.IsChecked = true;
            Win.UpdateLayout();
            Shot((FrameworkElement)Win.Content, Path.Combine(shotDir, "window.png"));
        });
        steps.Enqueue(delegate
        {
            tabKeys.IsChecked = true;
            Win.UpdateLayout();
            Shot((FrameworkElement)Win.Content, Path.Combine(shotDir, "keys.png"));
        });
        steps.Enqueue(delegate
        {
            // sample recording, only for the picture
            macro = new Macro { Duration = 12400 };
            macro.UseCurrentScreen();
            for (int i = 0; i < 8; i++) macro.Events.Add(new Ev { Kind = EvKind.Down, A = 1 });
            for (int i = 0; i < 14; i++) macro.Events.Add(new Ev { Kind = EvKind.KeyUp, A = 65 });
            tabRecord.IsChecked = true;
            UpdateMacro();
            Win.UpdateLayout();
            Shot((FrameworkElement)Win.Content, Path.Combine(shotDir, "record.png"));
            Win.Close();
        });
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(700) };
        timer.Tick += delegate { steps.Dequeue()(); if (steps.Count == 0) timer.Stop(); };
        timer.Start();
    }
}

static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        bool created;
        using (new Mutex(true, "WinClicker.SingleInstance.7c5cff", out created))
        {
            if (!created && args.Length == 0) return;
            var app = new Application { ShutdownMode = ShutdownMode.OnMainWindowClose };
            var c = new Controller(args);
            app.MainWindow = c.Win;
            app.Run(c.Win);
        }
    }
}

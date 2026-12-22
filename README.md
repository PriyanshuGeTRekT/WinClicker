<div align="center">

<img src="docs/icon.png" width="96" alt="WinClicker icon">

# WinClicker

**Free auto clicker for Windows 10 and 11 that clicks in the background.**<br>
Pick a spot inside any window and WinClicker keeps clicking there while you use your mouse and keyboard for everything else.

**[Download](https://github.com/PriyanshuGeTRekT/WinClicker/releases/latest/download/WinClicker.exe)** · [Video guide](https://youtu.be/zKsy6Z8fGRA) · [Website](https://priyanshugetrekt.github.io/WinClicker/) · [FAQ](#faq) · [Report a bug](https://github.com/PriyanshuGeTRekT/WinClicker/issues/new?template=bug_report.yml)

[![Latest release](https://img.shields.io/github/v/release/PriyanshuGeTRekT/WinClicker?style=flat-square&color=4CC2FF)](https://github.com/PriyanshuGeTRekT/WinClicker/releases/latest)
[![Total downloads](https://img.shields.io/github/downloads/PriyanshuGeTRekT/WinClicker/total?style=flat-square&color=4CC2FF)](https://github.com/PriyanshuGeTRekT/WinClicker/releases)
[![Stars](https://img.shields.io/github/stars/PriyanshuGeTRekT/WinClicker?style=flat-square&color=4CC2FF)](https://github.com/PriyanshuGeTRekT/WinClicker)
[![Build](https://img.shields.io/github/actions/workflow/status/PriyanshuGeTRekT/WinClicker/build.yml?branch=main&style=flat-square&label=build)](https://github.com/PriyanshuGeTRekT/WinClicker/actions/workflows/build.yml)
[![License: MIT](https://img.shields.io/github/license/PriyanshuGeTRekT/WinClicker?style=flat-square&color=4CC2FF)](LICENSE)
<br>
![Windows 10 | 11](https://img.shields.io/badge/Windows-10%20%7C%2011-4CC2FF?style=flat-square&logo=windows)
![Size 60 KB](https://img.shields.io/badge/size-60%20KB-4CC2FF?style=flat-square)
![No install](https://img.shields.io/badge/no-install-4CC2FF?style=flat-square)
![No admin](https://img.shields.io/badge/no-admin-4CC2FF?style=flat-square)

<a href="https://github.com/PriyanshuGeTRekT/WinClicker/releases/latest"><img src="docs/banner.png" width="100%" alt="WinClicker: auto clicker for Windows that clicks in the background"></a>

</div>

## Why

Most auto clickers take over your mouse: while they run, you can't do anything else on the PC. WinClicker is a free, open-source auto clicker that can **click in the background inside a specific window** (a Chrome tab, a game, a form) while you keep using your mouse and keyboard in other apps. It's a single 60 KB `.exe` with no installer, no ads and no dependencies.

## What you get

- **Background clicking in any window.** Clicks are posted straight to the window you picked. Your real pointer never moves, and the window can sit behind others (just not minimized).
- **Fixed location or follow cursor.** The classic auto clicker modes, with an on-screen picker to choose the exact pixel.
- **Custom global hotkeys.** Start with **F6** and stop with **F7**, or set your own keys, including Ctrl / Alt / Shift combinations.
- **Only your keyboard stops it.** Moving the mouse never interrupts a run. Press the stop hotkey, or optionally *any* key, and it stops instantly.
- **Adjustable interval from 1 ms.** A dedicated high-resolution timing thread allows thousands of clicks per minute.
- **Every kind of click.** Left, right or middle button; single or double click.
- **Start/stop popups.** A small notification shows the click count and run time, so you always know what it's doing.
- **Portable and tiny.** One `.exe`, a dark, DPI-aware window, and nothing to install.

## Install

| System | Get it |
|---|---|
| Windows 10 / 11 (64-bit) | **[WinClicker.exe](https://github.com/PriyanshuGeTRekT/WinClicker/releases/latest/download/WinClicker.exe)** (single 60 KB file, no installer, no admin rights) |
| Build from source | See [Build from source](#build-from-source) |

It needs .NET Framework 4.8, which ships with Windows 10 (1903 or newer) and Windows 11.

> **Windows SmartScreen:** WinClicker isn't code-signed, so the first time you run it Windows may warn about an unknown publisher.
> Click **More info**, then **Run anyway**. If you'd rather not run a downloaded binary, you can build it yourself from this source in a few seconds.

## Watch the guide

[<img src="https://img.youtube.com/vi/zKsy6Z8fGRA/maxresdefault.jpg" width="560" alt="Watch the video guide">](https://youtu.be/zKsy6Z8fGRA)

Prefer it short? Watch the Shorts: [Auto clicker that works in the background](https://youtube.com/shorts/gAdBhpjAWrY) · [One 60 KB file](https://youtube.com/shorts/7zJdFQIn_tI)

## Screenshots

<table>
<tr>
<td align="center" width="50%"><img src="docs/main.png" width="400" alt="WinClicker main window with target, interval and hotkey settings"><br><sub>Fixed location mode: target, interval, button and hotkeys</sub></td>
<td align="center" width="50%"><img src="docs/window.png" width="400" alt="WinClicker in background mode with a target window picked"><br><sub>In a window mode: background clicks, your mouse stays free</sub></td>
</tr>
<tr>
<td align="center" colspan="2"><img src="docs/toast.png" width="281" alt="WinClicker popup: Clicking started, press F7 or any key to stop"><br><sub>Popup when clicking starts</sub></td>
</tr>
</table>

## Quick start

1. Download `WinClicker.exe`, put it anywhere and run it.
2. Choose a target mode. For *Fixed location* and *In a window*, click **Pick on screen** to choose the exact spot.
3. Set the interval in milliseconds, the mouse button and single or double click.
4. Press **F6** (or your own hotkey) to start and **F7** to stop. A popup confirms each.

## Features

### Target modes

| Target mode | What happens | Stops on |
|---|---|---|
| **Fixed location** | Moves the pointer to X/Y and clicks there. Choose the spot with *Pick on screen*. | Stop hotkey, or any key (switchable) |
| **Follow cursor** | Clicks wherever your pointer currently is. | Stop hotkey, or any key (switchable) |
| **In a window** | Sends clicks directly to one window, mouse-free. The window may be behind others, but not minimized. | Stop hotkey only, because your typing goes to your other apps |

### Hotkeys
- Click a hotkey button and press the key you want, including Ctrl / Alt / Shift combinations. **Esc** cancels.
- The hotkeys are swallowed, so the app you're clicking in never sees them.

### Settings
- Your settings are remembered between launches in `%APPDATA%\WinClicker\settings.ini`.
- The target window of *In a window* mode isn't saved, so pick it again after a restart.

### How it works
- Fixed and cursor modes use `SendInput`, the same path real hardware takes.
- Window mode walks the target's child windows (`ChildWindowFromPointEx`) and posts `WM_MOUSEMOVE` + `WM_xBUTTONDOWN/UP` with `PostMessage`, so it never blocks on a busy target.
- Hotkeys and "any key stops it" come from a low-level keyboard hook (`WH_KEYBOARD_LL`). Auto-repeat is filtered, so a held key counts once.
- Timing uses a 1 ms multimedia timer period and a stopwatch-scheduled loop on its own thread, so UI work never delays a click.

## FAQ

**Does WinClicker work in the background while I use other apps?**
Yes, that's the main reason it exists. Use the *In a window* mode. Clicks are delivered to that window directly, so your mouse and keyboard stay free for everything else.

**Does it work with Chrome, browser games and web pages?**
Yes. Background mode is verified against Google Chrome: with the Chrome window covered by another app, 25 posted clicks were all received by the page.

**Does it work for Roblox, Minecraft and other games?**
Fixed-location and follow-cursor modes work with any game, since they use the same input path as a real mouse. Background mode works with games that accept standard window mouse messages. Some games that read raw hardware input ignore synthetic clicks, so use *Fixed location* for those.

**Can I set the click speed / clicks per second?**
Yes. The interval is in milliseconds, minimum 1 ms (up to ~1000 clicks per second). 100 ms = 10 CPS.

**How do I stop it?**
Press the stop hotkey (F7 by default). In *Fixed location* and *Follow cursor* modes you can also turn on *Any key press stops clicking*. Moving the mouse never stops it.

**Is it safe? Is it a virus?**
It's open source: the entire app is one C# file ([App.cs](App.cs)) and two XAML files, and you can compile it yourself with `build.bat`. The SmartScreen warning only means the exe isn't code-signed.

**Does it need admin rights?**
No. But apps that run as administrator ignore clicks from a non-elevated WinClicker, so run WinClicker as administrator too in that case.

**Does it work on Windows 10 and Windows 11?**
Yes, both, 64-bit. It needs .NET Framework 4.8, which ships with Windows 10 (1903+) and Windows 11.

## Troubleshooting

- **Clicks don't reach the app.** If that app runs as administrator, run WinClicker as administrator too. If it's a game in *In a window* mode, try *Fixed location*.
- **"The target window was minimized".** Background clicks stop when the window is minimized. Restore it; it can stay behind other windows.
- **"No window picked".** Use **Pick on screen** to choose a spot inside the window first. This is needed again after every restart of WinClicker.
- **Typing doesn't stop it in *In a window* mode.** That's on purpose, because you're typing in other apps. Use the stop hotkey.
- **"Windows protected your PC".** See the SmartScreen note under [Install](#install).

## Privacy

- **What it touches:** the mouse clicks you ask for and its own settings file, `%APPDATA%\WinClicker\settings.ini`.
- **What it reads:** key presses, through the keyboard hook, only to spot your hotkeys and "any key stops it"; and the title and process name of the window you pick, to show them in the app. None of that is saved or sent anywhere.
- **What it doesn't do:** the app has no network code, no telemetry and no ads, and it doesn't add itself to startup.

## Build from source

You need nothing but Windows: `build.bat` uses `csc.exe` from the .NET Framework that's already on every Windows 10/11 machine. No Visual Studio needed.

```bat
git clone https://github.com/PriyanshuGeTRekT/WinClicker.git
cd WinClicker
build.bat
```

The exe ends up next to the script as `WinClicker.exe`. The screenshots above were made with `WinClicker.exe --shot <existing folder>`.

Project layout: `App.cs` holds all the code, `Main.xaml` and `Toast.xaml` the window and the popup, and `docs/` the [website](https://priyanshugetrekt.github.io/WinClicker/) and images.

## More free tools by PriyanshuGeTRekT

| Tool | What it does | Platform |
|---|---|---|
| [SoundFlip](https://github.com/PriyanshuGeTRekT/SoundFlip) | Switch audio output (headset ↔ speakers) with one hotkey | Windows |
| [PingPulse](https://github.com/PriyanshuGeTRekT/PingPulse) | Live ping, jitter & packet-loss monitor: is it your Wi-Fi or your ISP? | Windows |
| [ShortsCut](https://github.com/PriyanshuGeTRekT/ShortsCut) | Turn horizontal videos into 9:16 Shorts, TikToks & Reels | Windows |
| [MonitorPin](https://github.com/PriyanshuGeTRekT/open-app-on-specific-monitor-windows) | Make any app always open on the monitor you choose | Windows |
| [DingDetective](https://github.com/PriyanshuGeTRekT/find-usb-device-disconnect-sound-windows) | Find the device behind the random USB disconnect sound | Windows |
| [SleepWhenDone](https://github.com/PriyanshuGeTRekT/shutdown-pc-when-download-finishes) | Shut down or sleep when a download or program finishes | Windows |
| [MicLock](https://github.com/PriyanshuGeTRekT/lock-microphone-volume-windows) | Lock your microphone volume so apps can't change it | Windows |
| [EarGuard](https://github.com/PriyanshuGeTRekT/windows-max-volume-limiter-headphones) | Set a max volume limit per headphone or speaker | Windows |
| [CursorCage](https://github.com/PriyanshuGeTRekT/lock-mouse-to-monitor-while-gaming) | Lock your mouse to one monitor while gaming | Windows |
| [SleepSleuth](https://github.com/PriyanshuGeTRekT/why-wont-my-pc-sleep-windows) | Find out why your PC won't sleep and what woke it | Windows |
| [Brightness Tray](https://github.com/PriyanshuGeTRekT/Universal-Monitor-Brightness-control) | Brightness slider for every monitor | Windows |
| [Solstice](https://github.com/PriyanshuGeTRekT/solstice-pc-game-streaming-sunshine-moonlight) | One-click PC game streaming to a ROG Ally / handheld | Windows |
| [Claude Profile Switcher](https://github.com/PriyanshuGeTRekT/Claude-Code-Desktop-Switcher) | Several Claude desktop accounts at once (unofficial) | Win · Mac · Linux |
| [AgentDeck](https://github.com/PriyanshuGeTRekT/AI-harness-Character-creator) | One GUI to configure your AI coding agents | Win · Mac · Linux |
| [Clash Rekt Bot](https://github.com/PriyanshuGeTRekT/Clashofclans-REKTBOT) | Free Clash of Clans farming bot | Win · Mac · Linux |
| [Warden](https://github.com/PriyanshuGeTRekT/warden-mac-safety-check-scam-shield) | Safety check + tech-support scam shield | macOS |
| [Hearth](https://github.com/PriyanshuGeTRekT/hearth-simple-mac-for-seniors) | Simple big-button Mac for seniors | macOS |
| [Mulligan](https://github.com/PriyanshuGeTRekT/mulligan-undo-deleted-files-mac) | Undo deleted files on Mac | macOS |
| [MacMate](https://github.com/PriyanshuGeTRekT/macmate-macos-all-in-one-tool) | All-in-one menu bar app | macOS |

More videos on the [GET REKT YouTube channel](https://www.youtube.com/channel/UCMAALSgiUMjkYTxhzrQhMsg).

## Contributing

Bug reports, ideas and pull requests are welcome. See [CONTRIBUTING.md](CONTRIBUTING.md) for how to build and test, and [SECURITY.md](SECURITY.md) for reporting a vulnerability privately.

## License

[MIT](LICENSE) © 2026 PriyanshuGeTRekT. Free for personal and commercial use.

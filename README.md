<div align="center">

<img src="docs/icon.png" width="96" alt="WinClicker icon">

# WinClicker

**Free auto clicker and key presser for Windows 10 and 11 that works in the background.**<br>
Click or press a key again and again, hold it down, or record your mouse and keyboard and replay it. One small file, no install.

**[Download](https://github.com/PriyanshuGeTRekT/WinClicker/releases/latest/download/WinClicker.exe)** · [Video guide](https://youtu.be/zKsy6Z8fGRA) · [Website](https://priyanshugetrekt.github.io/WinClicker/) · [FAQ](#faq) · [Report a bug](https://github.com/PriyanshuGeTRekT/WinClicker/issues/new?template=bug_report.yml)

[![Latest release](https://img.shields.io/github/v/release/PriyanshuGeTRekT/WinClicker?style=flat-square&color=4CC2FF)](https://github.com/PriyanshuGeTRekT/WinClicker/releases/latest)
[![Total downloads](https://img.shields.io/github/downloads/PriyanshuGeTRekT/WinClicker/total?style=flat-square&color=4CC2FF)](https://github.com/PriyanshuGeTRekT/WinClicker/releases)
[![Stars](https://img.shields.io/github/stars/PriyanshuGeTRekT/WinClicker?style=flat-square&color=4CC2FF)](https://github.com/PriyanshuGeTRekT/WinClicker)
[![Build](https://img.shields.io/github/actions/workflow/status/PriyanshuGeTRekT/WinClicker/build.yml?branch=main&style=flat-square&label=build)](https://github.com/PriyanshuGeTRekT/WinClicker/actions/workflows/build.yml)
[![License: MIT](https://img.shields.io/github/license/PriyanshuGeTRekT/WinClicker?style=flat-square&color=4CC2FF)](LICENSE)
<br>
![Windows 10 | 11](https://img.shields.io/badge/Windows-10%20%7C%2011-4CC2FF?style=flat-square&logo=windows)
![Size 94 KB](https://img.shields.io/badge/size-94%20KB-4CC2FF?style=flat-square)
![No install](https://img.shields.io/badge/no-install-4CC2FF?style=flat-square)
![No admin](https://img.shields.io/badge/no-admin-4CC2FF?style=flat-square)

<a href="https://github.com/PriyanshuGeTRekT/WinClicker/releases/latest"><img src="docs/banner.png" width="100%" alt="WinClicker: auto clicker, key presser and macro recorder for Windows"></a>

</div>

## Why

Most auto clickers take over your mouse: while they run, you can't do anything else on the PC. WinClicker is a free, open-source auto clicker that can **click in the background inside a specific window** (a Chrome tab, a game, a form) while you keep using your mouse and keyboard in other apps. Since version 2.0 it's also a **keyboard auto clicker** (it presses or holds any key) and a **macro recorder**: record what you do once, then replay it as often as you like. It's a single 94 KB `.exe` with no installer, no ads and no dependencies.

## What you get

- **Background clicking in any window.** Clicks are posted straight to the window you picked. Your real pointer never moves, and the window can sit behind others (just not minimized).
- **Auto key presser.** Press any key or combination (Space, E, Ctrl + V, F5…) at your interval, in the app in front or in a background window.
- **Hold a key or mouse button.** Keep W, Shift or the left button pressed until you stop it. It's always let go at the end, also when you close the app.
- **Record and replay.** Records your mouse, clicks, wheel and keyboard, then replays it at 0.5x to 10x speed, once, a set number of times or until you stop it. Save recordings to a file and open them later.
- **Stop after a number.** Let it finish by itself after 50 clicks, 10 key presses or 3 replays.
- **Fixed location or follow cursor.** The classic auto clicker modes, with an on-screen picker to choose the exact pixel.
- **Custom global hotkeys.** Start with **F6** and stop with **F7**, or set your own keys, including Ctrl / Alt / Shift combinations.
- **Only your keyboard stops it.** Moving the mouse never interrupts a run. Press the stop hotkey, or optionally *any* key, and it stops instantly.
- **Adjustable interval from 1 ms.** A dedicated timing thread; about 970 clicks a second measured at 1 ms.
- **Every kind of click.** Left, right or middle button; single, double or held down.
- **Start/stop popups.** A small notification shows the count and run time, so you always know what it's doing.
- **Portable and tiny.** One `.exe`, a dark, DPI-aware window, and nothing to install.

## Install

| System | Get it |
|---|---|
| Windows 10 / 11 (64-bit) | **[WinClicker.exe](https://github.com/PriyanshuGeTRekT/WinClicker/releases/latest/download/WinClicker.exe)** (single 94 KB file, no installer, no admin rights) |
| Build from source | See [Build from source](#build-from-source) |

It needs .NET Framework 4.8, which ships with Windows 10 (1903 or newer) and Windows 11.

> **Windows SmartScreen:** WinClicker isn't code-signed, so the first time you run it Windows may warn about an unknown publisher.
> Click **More info**, then **Run anyway**. If you'd rather not run a downloaded binary, you can build it yourself from this source in a few seconds.

## Watch the guide

This guide shows version 1. Background clicking and the hotkeys work the same in 2.0; key pressing and recording are new.

[<img src="https://img.youtube.com/vi/zKsy6Z8fGRA/maxresdefault.jpg" width="560" alt="Watch the video guide">](https://youtu.be/zKsy6Z8fGRA)

Prefer it short? Watch the Shorts: [Auto clicker that works in the background](https://youtube.com/shorts/gAdBhpjAWrY) · [One tiny file](https://youtube.com/shorts/7zJdFQIn_tI)

## Screenshots

<table>
<tr>
<td align="center" width="50%"><img src="docs/main.png" width="400" alt="WinClicker Click tab with target, button, interval and hotkey settings"><br><sub>Click: at a fixed spot or at your pointer</sub></td>
<td align="center" width="50%"><img src="docs/window.png" width="400" alt="WinClicker in background mode with a target window picked"><br><sub>In a window: background clicks, your mouse stays free</sub></td>
</tr>
<tr>
<td align="center"><img src="docs/keys.png" width="400" alt="WinClicker Press keys tab: key to press, repeat or hold, interval"><br><sub>Press keys: again and again, or held down</sub></td>
<td align="center"><img src="docs/record.png" width="400" alt="WinClicker Record and replay tab: record, open, save, speed and number of replays"><br><sub>Record &amp; replay: your mouse and keyboard, at any speed</sub></td>
</tr>
<tr>
<td align="center" colspan="2"><img src="docs/toast.png" width="281" alt="WinClicker popup: Clicking started, press F7 or any key to stop"><br><sub>Popup when it starts</sub></td>
</tr>
</table>

## Quick start

**Click automatically**
1. Download `WinClicker.exe`, put it anywhere and run it.
2. On the **Click** tab choose where: *Fixed location*, *Follow cursor* or *In a window*. For the first and the last, use **Pick on screen** to choose the exact spot.
3. Choose the button, single, double or hold, and the time between clicks.
4. Press **F6** to start and **F7** to stop.

**Press a key automatically**
1. Open the **Press keys** tab, click the key button and press the key or combination you want.
2. Choose *Press again and again* or *Hold it down*.
3. Switch to your game or app, then press **F6** to start and **F7** to stop.

**Record and replay**
1. Open the **Record & replay** tab and press **F8**. Do what you want to repeat, then press **F8** again.
2. Pick the speed and how many replays (leave the box empty to repeat until you stop it).
3. Press **F6** to replay and **F7** to stop. **Save…** keeps the recording for later.

## Features

### Where it goes

| Mode | What happens | Stops on |
|---|---|---|
| **Fixed location** | Moves the pointer to X/Y and clicks there. | Stop hotkey, or any key (switchable) |
| **Follow cursor** | Clicks wherever your pointer currently is. | Stop hotkey, or any key (switchable) |
| **In a window** (clicks) | Sends clicks directly to one window, mouse-free. The window may be behind others, but not minimized. | Stop hotkey only, because your typing goes to your other apps |
| **The app in front** (keys) | Presses the key in whichever app you're using, like a real keyboard. | Stop hotkey, or any key (switchable) |
| **In a window** (keys) | Clicks the picked spot once, then sends the key to that window in the background. Single keys only, no Ctrl / Alt / Shift combinations. | Stop hotkey only |
| **Replay** | Plays back your recording with the real pointer and keyboard. | Stop hotkey, or any key (switchable) |

### Recordings
- Everything is recorded: pointer moves, all mouse buttons, the wheel and every key. **Don't type passwords while recording.**
- Clicks on WinClicker itself and its hotkeys are left out.
- A saved recording (`.wcmacro`) is a plain text file with one step per line, so you can read and edit it. Only replay files from people you trust, because a recording can press anything.
- A recording clicks at the same screen positions, so keep your windows where they were. WinClicker warns you when the screen size has changed since.
- Closing the app with an unsaved recording asks you first.

### Hotkeys
- **F6** starts, **F7** stops, **F8** starts and finishes a recording (only on the *Record & replay* tab). Start and stop can be the same key.
- Click a hotkey button and press the key you want, including Ctrl / Alt / Shift combinations. **Esc** cancels.
- The hotkeys are swallowed, so the app you're using never sees them.

### Settings
- Started with the **Start** button instead of the hotkey? Then *Follow cursor*, keys and replays wait 3 seconds, so you can switch to the right app.
- Your settings are remembered between launches in `%APPDATA%\WinClicker\settings.ini`.
- The target window of *In a window* mode isn't saved, so pick it again after a restart.

### How it works
- Fixed and cursor modes, keys and replays use `SendInput`, the same path real hardware takes. Keys are sent with their scan code, which many games need, and each press is held for up to 30 ms.
- Window mode walks the target's child windows (`ChildWindowFromPointEx`) and posts `WM_MOUSEMOVE` + `WM_xBUTTONDOWN/UP` with `PostMessage`, so it never blocks on a busy target. Background keys are `WM_KEYDOWN/UP` sent the same way.
- The recorder uses a low-level mouse hook (`WH_MOUSE_LL`) that only exists while you record.
- Every key and button it presses is tracked and let go when a run ends, however it ends. (Ending WinClicker from Task Manager is the exception: tap the key once to free it.)
- Hotkeys and "any key stops it" come from a low-level keyboard hook (`WH_KEYBOARD_LL`). WinClicker marks its own input, so its key presses never stop it.
- Timing uses a 1 ms multimedia timer period and a stopwatch-scheduled loop on its own thread, so UI work never delays a click.

## FAQ

**Does WinClicker work in the background while I use other apps?**
Yes, that's the main reason it exists. Use the *In a window* mode. Clicks are delivered to that window directly, so your mouse and keyboard stay free for everything else.

**Does it work with Chrome, browser games and web pages?**
Yes. Background mode is verified against Google Chrome: with the Chrome window covered by another app, 25 posted clicks were all received by the page.

**Can it press keyboard keys too?**
Yes, since version 2.0. Use the *Press keys* tab: pick any key or combination and it presses it at your interval, or holds it down.

**Can it hold down the mouse button or a key for me?**
Yes. Choose *Hold* on the *Click* tab or *Hold it down* on the *Press keys* tab. It stays pressed until you press the stop hotkey.

**Is it an alternative to TinyTask?**
For recording and replaying, yes: record, replay at another speed, repeat, save and open. It can't open TinyTask's `.rec` files and it doesn't turn recordings into `.exe` files.

**Do background keys work in every app?**
No. They were tested in Chrome, Edge and a normal Windows text box. Some games and apps only listen to the keyboard while they're in front; use *The app in front* for those.

**Does it work for Roblox, Minecraft and other games?**
The normal modes use the same input path as a real mouse and keyboard, which most games accept. Background mode needs a game that accepts standard window messages, and many don't. Some games block or forbid auto clickers, so check the rules of the game first: you use it at your own risk.

**Can I set the click speed / clicks per second?**
Yes. The interval is in milliseconds, minimum 1 ms (about 970 clicks per second measured in version 2.0; version 1 only reached about 215 on the same PC). 100 ms = 10 CPS.

**How do I stop it?**
Press the stop hotkey (F7 by default). Outside background mode you can also turn on *Any key press stops it*. Moving the mouse never stops it.

**Is it safe? Is it a virus?**
It's open source: the entire app is two C# files ([App.cs](App.cs) and [Macro.cs](Macro.cs)) and two XAML files, and you can compile it yourself with `build.bat`. The SmartScreen warning only means the exe isn't code-signed.

**Does it need admin rights?**
No. But apps that run as administrator ignore clicks and keys from a non-elevated WinClicker, so run WinClicker as administrator too in that case.

**Does it work on Windows 10 and Windows 11?**
Yes, both, 64-bit. It needs .NET Framework 4.8, which ships with Windows 10 (1903+) and Windows 11.

## Troubleshooting

- **Clicks don't reach the app.** If that app runs as administrator, run WinClicker as administrator too. If it's a game in *In a window* mode, try *Fixed location*.
- **"The target window was minimized".** Background clicks stop when the window is minimized. Restore it; it can stay behind other windows.
- **"No window picked".** Use **Pick on screen** to choose a spot inside the window first. This is needed again after every restart of WinClicker.
- **Typing doesn't stop it in *In a window* mode.** That's on purpose, because you're typing in other apps. Use the stop hotkey.
- **A replay clicks in the wrong place.** The windows moved since you recorded. Put them back, or record with the window maximized.
- **A replay is too fast for the app.** Use 1x or 0.5x, because the app may still be loading when the next click comes.
- **"Windows protected your PC".** See the SmartScreen note under [Install](#install).

## Privacy

- **What it touches:** the clicks and keys you ask for, its own settings file, `%APPDATA%\WinClicker\settings.ini`, and the recordings you save.
- **What it reads:** key presses, through the keyboard hook, to spot your hotkeys and "any key stops it"; your mouse and keyboard while you record, kept in memory until you save it yourself; and the title and process name of the window you pick, to show them in the app. Nothing is sent anywhere.
- **What it doesn't do:** the app has no network code, no telemetry and no ads, and it doesn't add itself to startup.

## Build from source

You need nothing but Windows: `build.bat` uses `csc.exe` from the .NET Framework that's already on every Windows 10/11 machine. No Visual Studio needed.

```bat
git clone https://github.com/PriyanshuGeTRekT/WinClicker.git
cd WinClicker
build.bat
```

The exe ends up next to the script as `WinClicker.exe`. The screenshots above were made with `WinClicker.exe --shot <existing folder>`.

Project layout: `App.cs` holds the app, `Macro.cs` recordings and their file format, `Main.xaml` and `Toast.xaml` the window and the popup, and `docs/` the [website](https://priyanshugetrekt.github.io/WinClicker/) and images.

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

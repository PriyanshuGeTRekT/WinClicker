# Contributing to WinClicker

Thanks for helping out. Bug reports, ideas and pull requests are all welcome.

## Build

You need Windows 10 or 11, 64-bit. There is nothing else to install: `build.bat` uses the C# compiler (`csc.exe`)
from the .NET Framework that is already part of Windows.

```bat
git clone https://github.com/PriyanshuGeTRekT/WinClicker.git
cd WinClicker
build.bat
```

The result is `WinClicker.exe` in the same folder. Every push and pull request is also built with `build.bat`
by GitHub Actions (`.github/workflows/build.yml`).

To regenerate the screenshots in `docs/`: `WinClicker.exe --shot docs`.

## Code style

- C# with WPF. The app is in `App.cs`, recordings are in `Macro.cs`; the window and the popup are `Main.xaml` and `Toast.xaml`, embedded as resources and loaded at runtime.
- The compiler that ships with Windows only supports C# 5, so no newer syntax (`$"..."`, `?.`, `nameof`, expression-bodied members).
- No NuGet packages and no extra files. The exe should stay a single small file.
- Four-space indentation, braces on their own line. Match the code around your change.
- If something works around a Windows quirk, say so in a short comment so nobody removes it later.
- Keep the app offline: no network calls, no telemetry.

## Testing

There is no automated test suite. Before opening a pull request, please check by hand:

- *Fixed location*, *Follow cursor* and *In a window* all click where they should.
- In *In a window* mode, clicks still arrive when the target is behind another window, and your pointer doesn't move.
- The start and stop hotkeys work, and *Any key press stops it* does what it says.
- *Press keys* types and holds, and nothing stays pressed after you stop it or close the app.
- A recording replays the same way, also after you save it and open it again.
- Settings survive a restart.

In the pull request, say which Windows version and which target apps you tested with.

## Reporting bugs

Open an issue with the [bug report form](https://github.com/PriyanshuGeTRekT/WinClicker/issues/new?template=bug_report.yml).
Include your Windows version, the WinClicker version, the target mode, the steps, and what you expected versus what happened.

**Privacy reminder:** paths such as `C:\Users\yourname\AppData\Roaming\WinClicker\settings.ini` contain your Windows username,
and issues are public. Replace your username with `USERNAME` in anything you paste, and check that window titles
in screenshots don't show anything private.

For security problems, don't open a public issue; see [SECURITY.md](SECURITY.md).

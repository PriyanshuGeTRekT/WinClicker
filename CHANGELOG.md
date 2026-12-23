# Changelog

All notable changes to WinClicker are listed here.
The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project uses [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [2.0.0] - 2026-12-23

### Added
- **Press keys**: press any key or combination at an interval, in the app in front or in a window in the background.
- **Hold**: keep a key or mouse button pressed until you stop it.
- **Record & replay**: record the mouse and keyboard, replay at 0.5x to 10x, a set number of times or without end, and save recordings as `.wcmacro` files.
- *Stop after*: finish by itself after a number of clicks, key presses or replays.
- `F8` starts and finishes a recording. It can be changed like the other hotkeys.
- The Start button waits 3 seconds in the modes that act on the app in front, so you can switch to it.
- README with banner, video guide, more screenshots, troubleshooting, privacy notes and the list of other free tools.
- GitHub Actions build, issue forms, pull request template, `CONTRIBUTING.md` and `SECURITY.md`.

### Changed
- Much faster at short intervals: about 970 clicks a second at 1 ms, where version 1 reached about 215 on the same PC.
- The window shrinks to fit small laptop screens.

### Fixed
- `build.bat` no longer prints a "not recognized" error before building (the file started with a byte order mark).
- The main window screenshot no longer shows garbled characters in the footer.

## [1.0.0] - 2026-10-04

### Added
- Three target modes: fixed location, follow cursor, and in a window (clicks are posted straight to a window, so your mouse stays free).
- On-screen picker for the target spot.
- Global, configurable start/stop hotkeys (`F6` / `F7` by default), plus "any key stops it".
- Start/stop popup with click count and run time.
- Adjustable interval from 1 ms; left, right or middle button; single or double click.
- Single 60 KB exe with no installer and no runtime to install.

[Unreleased]: https://github.com/PriyanshuGeTRekT/WinClicker/compare/v2.0.0...HEAD
[2.0.0]: https://github.com/PriyanshuGeTRekT/WinClicker/compare/v1.0.0...v2.0.0
[1.0.0]: https://github.com/PriyanshuGeTRekT/WinClicker/releases/tag/v1.0.0

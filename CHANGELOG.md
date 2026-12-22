# Changelog

All notable changes to WinClicker are listed here.
The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project uses [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added
- README with banner, video guide, more screenshots, troubleshooting, privacy notes and the list of other free tools.
- GitHub Actions build, issue forms, pull request template, `CONTRIBUTING.md` and `SECURITY.md`.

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

[Unreleased]: https://github.com/PriyanshuGeTRekT/WinClicker/compare/v1.0.0...HEAD
[1.0.0]: https://github.com/PriyanshuGeTRekT/WinClicker/releases/tag/v1.0.0

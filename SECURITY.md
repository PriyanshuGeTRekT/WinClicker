# Security policy

## Supported versions

| Version | Supported |
|---|---|
| 2.0.x (latest release) | Yes |
| Older builds | No, please update to the latest release |

## Reporting a vulnerability

Please **don't** open a public issue for security problems.

Report it privately through GitHub Security Advisories:
[Report a vulnerability](https://github.com/PriyanshuGeTRekT/WinClicker/security/advisories/new)
(the **Security** tab → **Report a vulnerability**).

Include what you found, how to reproduce it, and which version you used. You'll get a reply as soon as possible,
and a fix will be released before the details are made public. Credit is given in the release notes if you want it.

## Scope

WinClicker runs as your normal user (no admin rights) and has no network code. It sends mouse clicks and key presses, installs a
low-level keyboard hook for its hotkeys while it is running (and a mouse hook while you record), and writes one settings file,
`%APPDATA%\WinClicker\settings.ini`. Recordings (`.wcmacro`) are only written where you save them. They hold everything you typed while
recording, and replaying one presses whatever is in it, so only open files from people you trust.

Release builds are not code-signed. Only download `WinClicker.exe` from this repository's
[Releases page](https://github.com/PriyanshuGeTRekT/WinClicker/releases).

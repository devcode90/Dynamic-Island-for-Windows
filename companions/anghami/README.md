# Anghami companion (unofficial)

The Anghami desktop app does not publish a Windows media session, so the island cannot see it. This small helper publishes one on its behalf. The mod itself needs no changes for it.

With it, Anghami songs show their title, artist, cover, position and lyrics in the island, and play, pause, next, previous and the progress bar work.

## Use

1. Run `build.ps1` to build `AnghamiIsland.exe`. It uses the C# compiler that ships with Windows.
2. Open the exe and press **Install**. The window is in English and Arabic.
3. Keep opening Anghami from its usual icon.

Remove it from Windows Settings > Apps, or open the exe again and choose **Remove it**.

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

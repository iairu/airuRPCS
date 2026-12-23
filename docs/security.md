# Security

Richcord is open source under the Apache 2.0 license; every line is in this repository.

## Antivirus false positives

Some antivirus products flag the executable because Richcord uses low-level Windows APIs by design:

- **Global hotkeys** (`RegisterHotKey`) for the system-wide shortcuts you keep
- **Mouse hook** (`SetWindowsHookEx`) for the Mouse Energy Detector, fully removed when the feature is off
- **Foreground-window event hook** for accurate per-app detection
- **Discord IPC socket** for rich presence updates
- **Windows startup entry**, only when you turn on Run on Windows startup

## Verifying a download

Every release lists SHA-256 checksums in `checksums-v<version>.txt`. Compare them with:

```powershell
Get-FileHash .\Richcord-<version>-setup.msi -Algorithm SHA256
```

The PowerShell installer (`install.ps1`) does this check automatically before installing. You can also upload the file to [VirusTotal](https://www.virustotal.com).

## Network access

Richcord talks to the local Discord client, to GitHub (update and app-database checks) and to the image hosts referenced by the app database when it renders previews. Telemetry is off by default; see [PRIVACY.md](../PRIVACY.md).

## Reporting a vulnerability

Open an [issue](https://github.com/iairu/richcord/issues) without exploit details and ask for a private contact, or use GitHub's private vulnerability reporting if it is enabled for the repository.

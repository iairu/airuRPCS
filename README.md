<p align="center">
  <a href="README.md"><img src="https://img.shields.io/badge/Language-English-5865F2?style=flat" alt="English"/></a>
  <a href="README.id.md"><img src="https://img.shields.io/badge/Bahasa-Indonesia-1E1F22?style=flat" alt="Indonesia"/></a>
</p>

<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="brand/logos/richcord-wordmark-dark.svg">
    <img src="brand/logos/richcord-wordmark-light.svg" width="380" alt="Richcord">
  </picture>
</p>

<p align="center"><b>Rich presence for Discord.</b></p>

<p align="center">
  <a href="https://github.com/iairu/richcord/actions/workflows/ci.yml"><img alt="Build" src="https://github.com/iairu/richcord/actions/workflows/ci.yml/badge.svg?branch=main"></a>
  <a href="https://github.com/iairu/richcord/releases"><img alt="Latest release" src="https://img.shields.io/github/v/release/iairu/richcord?include_prereleases&label=release&color=5865F2"></a>
  <img alt="Windows 10 and 11" src="https://img.shields.io/badge/platform-Windows%2010%20%7C%2011-1E1F22">
  <img alt="Built with .NET 8" src="https://img.shields.io/badge/built%20with-.NET%208%20%C2%B7%20WPF-1E1F22">
  <a href="https://github.com/iairu/richcord/stargazers"><img alt="GitHub stars" src="https://img.shields.io/github/stars/iairu/richcord?style=flat&logo=github&color=1E1F22"></a>
  <a href="LICENSE"><img alt="Apache-2.0 license" src="https://img.shields.io/badge/license-Apache--2.0-1E1F22"></a>
</p>

<p align="center">
  <a href="https://github.com/iairu/richcord/releases/latest">Download</a> ·
  <a href="docs/README.md">Documentation</a> ·
  <a href="CHANGELOG.md">Changelog</a> ·
  <a href="PRIVACY.md">Privacy</a>
</p>

Richcord is a Windows tray app that shows what you are working on as your Discord status. It scans your PC, previews every program it finds as a Discord profile card, and puts the ones you pick on your profile. There is nothing to configure before it works.

## Features

- Detects the focused app and updates your Discord presence instantly, with about 9,800 apps and games supported out of the box (games start switched off, since most have their own presence)
- Presence Studio: scan your PC, preview each app as a Discord card and switch it on or off with one click
- Quick styles for every app at once (Witty, Focused, Minimal, Locked in, Incognito, Linus)
- Private mode and automatic private-browsing detection that mask window titles
- Custom presence text, buttons, images and your own Discord Application ID
- Usage statistics with CSV/JSON export, configurable global shortcuts, 23 languages
- Local first: telemetry is off by default ([privacy policy](PRIVACY.md))

## Install

- **Installer:** download `Richcord-<version>-setup.msi` from the [latest release](https://github.com/iairu/richcord/releases/latest) and run it. It installs for your Windows account only, without an admin prompt, and upgrades older versions in place.
- **Portable:** download `Richcord-v<version>-portable.zip`, unzip it anywhere and run `Richcord.exe`.
- **PowerShell:** `irm https://raw.githubusercontent.com/iairu/richcord/main/install.ps1 | iex` downloads the latest MSI, checks its SHA-256 and installs it. Run it again to update.

The Presence Studio opens on first launch. After that, Richcord lives in the tray: right-click it for every option, including Help & Guide.

To uninstall, open Windows Settings > Apps > Installed apps > Richcord > Uninstall.

## Documentation

- [Features](docs/features.md)
- [Supported apps](docs/supported-apps.md)
- [Usage: tray menu, shortcuts, Presence Studio](docs/usage.md)
- [Configuration and data files](docs/configuration.md)
- [Custom Discord Application ID](docs/CUSTOM_APP_ID.md)
- [FAQ and troubleshooting](docs/faq.md)
- [Security and antivirus notes](docs/security.md)
- [Building, testing and releasing](docs/building.md)
- [Architecture](docs/ARCHITECTURE.md) and [localization](docs/LOCALIZATION.md)
- [Contributing](CONTRIBUTING.md)

## Build from source

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0).

```powershell
git clone https://github.com/iairu/richcord.git && cd richcord
dotnet build Richcord.csproj -c Release
dotnet run --project Tests
```

See [docs/building.md](docs/building.md) for portable builds, the MSI and the release process.

## Brand

Logos, colours, type and design tokens are in the [Richcord brand book](brand/README.md).

## License

Apache 2.0, see [LICENSE](LICENSE).

<p align="center">
  <img src="brand/logos/richcord-mark.svg" width="40" alt=""/><br/>
  <sub>Based on <a href="https://github.com/geetcr4ck/geetRPCS">geetRPCS</a> by <a href="https://github.com/geetcr4ck">geetcr4ck</a>. Not affiliated with or endorsed by Discord Inc.</sub>
</p>

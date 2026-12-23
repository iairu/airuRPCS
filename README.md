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

<p align="center"><b>Rich presence for Discord.</b><br/>
<sub>Richcord scans your PC, previews every app as a Discord profile card and puts the ones you pick on your status, with no setup to speak of.</sub></p>

<p align="center">
  <a href="https://github.com/iairu/richcord/actions/workflows/ci.yml"><img alt="Build" src="https://github.com/iairu/richcord/actions/workflows/ci.yml/badge.svg?branch=main"></a>
  <a href="https://github.com/iairu/richcord/releases"><img alt="Latest release" src="https://img.shields.io/github/v/release/iairu/richcord?include_prereleases&label=release&color=5865F2"></a>
  <img alt="Windows 10 and 11" src="https://img.shields.io/badge/platform-Windows%2010%20%7C%2011-1E1F22">
  <img alt="Built with .NET 8" src="https://img.shields.io/badge/built%20with-.NET%208%20%C2%B7%20WPF-1E1F22">
  <a href="https://github.com/iairu/richcord/stargazers"><img alt="GitHub stars" src="https://img.shields.io/github/stars/iairu/richcord?style=flat&logo=github&color=1E1F22"></a>
  <a href="LICENSE"><img alt="Apache-2.0 license" src="https://img.shields.io/badge/license-Apache--2.0-1E1F22"></a>
</p>

<p align="center">
  <a href="https://github.com/iairu/richcord/releases/latest"><img alt="Download the latest release" src="https://img.shields.io/github/v/release/iairu/richcord?label=download%20latest%20release&color=23A55A&style=for-the-badge"></a>
</p>

<p align="center">
  <a href="#-quick-start">Quick Start</a> •
  <a href="#-features">Features</a> •
  <a href="#-supported-apps">Supported Apps</a> •
  <a href="#%EF%B8%8F-configuration">Configuration</a> •
  <a href="#-faq">FAQ</a> •
  <a href="CHANGELOG.md">Changelog</a>
</p>

---

## 🚀 Quick Start

1. Download **`Richcord-<version>-setup.msi`** from the [latest release](https://github.com/iairu/richcord/releases/latest) and run it. It installs for your Windows account only (no admin prompt) and can launch Richcord when it finishes.
2. The **Presence Studio** opens on first launch: it scans your PC, shows a Discord-style preview for each app it finds, and you click the cards you want on your profile.
3. That's it. Richcord lives in the tray; right-click it for every option, including **❓ Help & Guide**.

Prefer no installer? Grab **`Richcord-v<version>-portable.zip`**, unzip anywhere and run `Richcord.exe`. Every release also lists SHA-256 checksums.

**Uninstall:** Windows Settings → Apps → Installed apps → **Richcord** → Uninstall.

> 💡 Coming from geetRPCS or airuRPCS? The installer upgrades it in place, and on first start Richcord copies your settings and statistics over from `%LOCALAPPDATA%\geetRPCS`.

<details>
<summary><b>🛠️ For Developers: Build from Source</b></summary>

Requires the **[.NET 8.0 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)**. The app runs on Windows; it also builds on Linux with `-p:EnableWindowsTargeting=true`.

```powershell
git clone https://github.com/iairu/richcord.git
cd richcord

# Portable: single self-contained EXE
dotnet publish Richcord.csproj -c Release -r win-x64 -p:PublishSingleFile=true -p:SelfContained=true --output publish/portable

# Run the test suite (Windows)
dotnet run --project Tests
```

**Releasing:** bump `<Version>` in `Richcord.csproj` and push to `main`. Once CI passes, `.github/workflows/release.yml` builds the installer (`installer/build_msi.py`, needs the `msitools` and `wixl` packages), a portable zip and checksums, and publishes the GitHub release `v<version>`. Pushes that keep the version publish nothing. Optional hand-written notes go in `.github/release-notes/v<version>.md`; otherwise the version's CHANGELOG section is used. To change a published release, edit its CHANGELOG heading or `.github/release-notes/v<version>.md` on `main`: `.github/workflows/sync-releases.yml` updates the release title and notes to match.

</details>

---

## ✨ Features

**Core**

- 🎯 **Hybrid detection** — foreground window + taskbar event hook, single instance, ~70 MB working set idle
- 🎨 **Tray icon animation** — 800 ms rotation + brightness pulse on app switch
- 🖱️ **Mouse Energy Detector** — Sleeping / Relaxing / Normal / Focused / Rush shown on your Discord status
- 🎭 **Witty Narrative Engine** — rotating humorous texts via `witty.json` + `{witty_text}` placeholder
- 🛡️ **Automatic private-browsing detection** — Chrome, Edge, Firefox, Brave, Zen in any UI language; titles masked as `**********`
- 🔄 **Sticky presence** + zero input lag + JSON-with-comments support

**Setup in one click — Presence Studio**

- 🔍 **Scans your PC** (running apps, Start menu, installed programs) and lists *your* programs instead of the whole app database
- 🪟 **Live Discord previews in a two-column grid** — click any card to switch that app on or off; changes apply instantly
- 🎛️ **Quick styles** for every app at once: ✨ Witty · 🎯 Focused · 🪶 Minimal · 🔥 Locked in · 🕶️ Incognito · 🐧 **Linus** (rotating Linus Torvalds quotes via `{linus_text}` — *talk is cheap, show me the code*)
- 🖼️ **Fun icon for apps without artwork** — swap the generic logo for Linus (Torvalds or LTT), Tux, 🗿, 🤓, 🔥, 💀, 🧠, ☕, 🦆, 🐸 or any image URL
- ✎ Editing a presence is optional — the editor slides in beside the grid; programs Richcord doesn't know yet are offered as one-click suggestions
- Opens automatically on first launch; afterwards via tray → **Manage Apps**

**Control**

- ⏸️ Pause • 🔒 Private Mode • 📊 Statistics (CSV/JSON export) • 🛠️ Manage Apps
- ✨ **Custom Rich Presence editor** — idle/active templates, buttons, elapsed time, your own Discord Application ID, all from the tray
- ➕ **Add Custom App** from the menu — process name pickers, stored in `settings.json` (survives apps-database updates)
- ⌨️ Global hotkeys (Pause / Preview / Private / Reload / Stats, plus an optional Presence Studio key) — change or remove any of them in tray → **Keyboard Shortcuts** and a 14-item Fluent tray menu with System / Dark / Light theme switcher
- 🌐 **23 languages** shipped; English + Bahasa Indonesia fully translated, rest fall back per-key to English

**Customization**

- Dynamic witty texts, custom Discord assets, per-app overrides, per-app timestamps
- Text placeholders: `{app_name}` • `{process_name}` • `{window_title}` • `{witty_text}`
- Two button slots, `http(s)://` URL validation, 32-char label cap — invalid buttons are silently skipped

**Internals**

- 🔇 Optional auto-update from Richcord releases (default off) + automatic app-database sync
- 🔁 Network retry, shared `HttpClient`, true hot reload of `config.json` / `apps.json`
- 📡 Telemetry is **off by default**; see [PRIVACY.md](PRIVACY.md) for exactly what it would send
- 🪵 Centralized logging to `%LOCALAPPDATA%\Richcord\Richcord.log` (tray → **Open Log File**): records why each run ended, crashes with full details, Windows crash entries after an unexpected stop, and a health line (memory, GDI/USER handles) every 30 minutes
- 🧹 Event-driven memory trims (no scheduled 30-min cycle), FIFO 16-entry preview image cache

> 🆕 **New in Richcord** — the Presence Studio (PC scan + click-to-toggle preview grid), quick styles including 🐧 Linus, fun fallback icons, a keyboard-shortcut manager, tray toggles that show On/Off, crash-proof error handling with exit-reason logging, and telemetry off by default. Full list in the [changelog](CHANGELOG.md).

---

## 🎯 Supported Apps

150 process entries ship in `apps.json` across:

| Category | Applications |
| :--- | :--- |
| 🎵 **Music Production** | FL Studio 2026, Ableton Live, Cubase, REAPER, Pro Tools, Studio One, Reason, Cakewalk by BandLab, Bitwig Studio |
| 🎤 **Audio Editing** | Adobe Audition, Audacity |
| 🎬 **Video Editing** | Adobe Premiere Pro, Adobe After Effects, DaVinci Resolve, Wondershare Filmora, Vegas Pro, CapCut |
| 🧊 **3D & Animation** | Blender, Autodesk Maya, ZBrush, Substance 3D Painter |
| 🏛️ **CAD** | SketchUp, AutoCAD |
| 🎨 **Graphic & Photo** | Adobe Photoshop, Illustrator, Lightroom, GIMP, Inkscape, Affinity Studio, CorelDRAW, Krita, Clip Studio Paint, Aseprite, Photon Studio |
| 💻 **UI/UX Design** | Figma, Canva, Miro |
| 🌐 **Web Browsers** | Brave, Google Chrome, Mozilla Firefox, Zen Browser, Microsoft Edge |
| 📊 **Office** | Word, Excel, PowerPoint, Notion |
| 💬 **Communication** | Telegram, Slack, WhatsApp, Zoom |
| 📈 **Data** | Orange Data Mining |
| 🎮 **Game Engines** | Unity, Unreal Engine, Godot Engine, Roblox Studio |
| 🕹️ **Games** | Guild Wars 2, AION 2, World of Warcraft, OpenMW / Morrowind (Tamriel Rebuilt), osu!, Where Winds Meet |
| 🚀 **Game Launchers** | Steam, GOG GALAXY |
| 🧑‍💻 **Development** | Visual Studio Code, Cursor, Zed, OpenCode, Fork, Wireshark, WinSCP, FileZilla, PuTTY |
| 📝 **Notes & Productivity** | Obsidian, OneNote, Anki, LibreOffice, draw.io, SumatraPDF, NAPS2, Buzz |
| 🧰 **Utilities** | ShareX, JDownloader 2, qBittorrent, AOMEI Partition Assistant, Windhawk, CCleaner, Everything, WinDirStat, 7-Zip, Notepad++, HandBrake, Aegisub |
| 🍿 **Media** | VLC, MPC-HC, foobar2000, iTunes, OBS Studio, Mangayomi, MyPaint |
| 🧩 **Craft Suite** | PhotoCraft, VectorCraft, FilmCraft, LightCraft, PdfCraft, EffectCraft, DesignCraft, FigCraft, WordCraft, SoundCraft, DeckCraft, CADCraft, GridCraft, SolidCraft, MailCraft, TextureCraft, MaterialCraft, AniCraft, ArtCraft |

> 💡 Programs found on your PC but missing here are offered automatically in tray → **Manage Apps** (one click to add). You can also use **Full library…** → **➕ Add Custom App** (GUI) or edit [`apps.json`](apps.json) and press `Ctrl+Alt+R`.

---

## 🖥️ Usage

### ⌨️ Global Hotkeys

| Shortcut | Function |
| :--- | :--- |
| `Ctrl + Alt + P` | ⏸️ Pause / Resume Presence |
| `Ctrl + Alt + V` | 👀 Toggle Preview Window |
| `Ctrl + Alt + H` | 🔒 Toggle Private Mode |
| `Ctrl + Alt + R` | 🔄 Reload Config |
| `Ctrl + Alt + S` | 📊 Show Today's Stats |
| *(not set)* | 🛠️ Open Presence Studio |

These are the defaults. Tray → **⌨️ Keyboard Shortcuts…** lists every system-wide shortcut Richcord takes: click one to record a new combination (Ctrl, Alt or Win required), ✕ to remove it so the keys are free for other programs, ↺ to restore its default. Combinations already owned by another program are refused, and the tray menu shows the current shortcut next to each action. Saved as `hotkeys` in `settings.json`.

### 🖱️ System Tray Menu

Right-click the tray icon:

| Menu | What it does |
| :--- | :--- |
| ⚡ Quick Actions | Manage shortcuts, open folder, edit configs |
| ⏸️ Pause / 🔒 Private Mode | Toggle presence or mask window titles |
| 🖱️ Mouse Energy / 🔄 Auto-Update / 🎨 Tray Animation / 📡 Telemetry | Feature toggles |
| 🌓 Theme | Switch UI theme: System / Dark / Light |
| 🛠️ Manage Apps | **Presence Studio**: PC scan, live preview grid, click-to-toggle, quick styles, optional editor; **Full library…** keeps the classic list + **Add Custom App** |
| ✨ Custom Rich Presence | Build your own presence (text, buttons, elapsed time, your own Application ID) |
| 👀 Preview Window | Live preview of the Discord presence |
| 📊 Statistics | View & export CSV/JSON |
| 🌐 Language | Switch between 23 translations |
| ❓ Help & Guide | Built-in 6-topic guide, localized |

### 📸 Screenshots

<p align="center">
  <table>
    <tr>
      <td><img src="assets/screenshot-1.png" width="100%"/></td>
      <td><img src="assets/screenshot-2.png" width="100%"/></td>
      <td><img src="assets/screenshot-3.png" width="100%"/></td>
    </tr>
    <tr>
      <td><img src="assets/screenshot-6.png" width="100%"/></td>
      <td><img src="assets/screenshot-4.png" width="100%"/></td>
      <td><img src="assets/screenshot-5.png" width="100%"/></td>
    </tr>
  </table>
</p>

---

## ⚙️ Configuration

> 💡 **Prefer the GUI** — the **Custom Rich Presence** and **Manage Apps** tray dialogs cover everything below. The JSON files remain fully supported for power users.

Out of the box Richcord works without any config file. Edit [`config.json`](config.json) (auto-created via Quick Actions → **Edit config.json**) only if you want your own Discord Application ID, custom presence text, or custom buttons.

```json
{
  "Discord": {
    "ApplicationId": "YOUR_DEFAULT_DISCORD_APP_ID",
    "Details": "Idling...",
    "State": "Ready to work",
    "ActiveDetails": "Working on {app_name}",
    "ActiveState": "{window_title}",
    "showTimestamps": true,
    "Assets": {
      "LargeImageKey": "richcord-logo",
      "LargeImageText": "Richcord v1.5.0",
      "SmallImageKey": "verified",
      "SmallImageText": "Powered by Richcord"
    },
    "Buttons": [
      { "Label": "GitHub", "Url": "https://github.com/iairu/richcord" }
    ]
  }
}
```

**Need a Discord Application ID?** Follow [`docs/CUSTOM_APP_ID.md`](docs/CUSTOM_APP_ID.md) for the step-by-step Discord Developer Portal walkthrough (create app, copy ID, upload art assets).

**Per-app overrides** (large image, per-app App ID, buttons, timestamps) live in [`apps.json`](apps.json) — add a `"clientId"` field to a single entry to switch Discord App IDs dynamically when that app is focused.

> Buttons need `http(s)://` and ≤32-char labels; invalid buttons are skipped silently.

---

## ❓ FAQ

<details>
<summary><b>Presence not showing on Discord?</b></summary>

1. Use **Discord Desktop** (not the web app).
2. Discord → Settings → Activity Privacy → enable **Display current activity as a status message**.
3. Restart Discord and Richcord.
4. Make sure you are not in **Pause** mode.

</details>

<details>
<summary><b>How does the Automatic Apps Database Update work?</b></summary>

On startup Richcord checks if your `apps.json` is outdated. If a newer version is published, a one-click prompt offers to update it. Your custom apps are stored in `settings.json`, so app-database updates never remove them.

</details>

<details>
<summary><b>How do I update Richcord?</b></summary>

Download the newest `Richcord-<version>-setup.msi` from [Releases](https://github.com/iairu/richcord/releases/latest) and run it. It closes the running app, upgrades it in place and keeps your settings, statistics and startup choice.

**Auto-Update** in the tray (off by default) checks Richcord's releases every ~6 hours and can notify you or show a dialog. Installing from inside the app needs the portable build's updater; with the installer, just run the new MSI.

</details>

<details>
<summary><b>Where are my config, stats, and log files?</b></summary>

```
📁 %LOCALAPPDATA%\Richcord\
├── config.json        # optional Discord RPC configuration
├── settings.json      # user settings & custom apps
├── statistics.json    # usage statistics
└── Richcord.log       # log file

📁 Install folder (the same %LOCALAPPDATA%\Richcord, next to Richcord.exe)
├── apps.json          # application database
├── witty.json         # witty texts
└── Languages/         # translation files
```

</details>

---

## 🛡️ Security

**100% open source (Apache 2.0)**: inspect every line in this repository.

Some antivirus products may flag the EXE as a false positive because Richcord uses low-level Windows APIs by design:

- **Global hotkeys** (`RegisterHotKey`) for the system-wide shortcuts you keep
- **Mouse hook** (`SetWindowsHookEx`) for the Mouse Energy Detector (fully uninstalled when the feature is off)
- **Foreground-window event hook** for accurate per-app detection
- **Discord IPC socket** for Rich Presence updates
- **Auto-start registry key**, opt-in from the tray menu

Verify the binary on [VirusTotal](https://www.virustotal.com) or against the release's `checksums-v<version>.txt`.

---

## 🎨 Brand

The **[Richcord brand book](brand/README.md)** lives in [`brand/`](brand/): name and voice, logo files, the colour palette for dark and light, type (Figtree and Unbounded, bundled), spacing, radius and the reference components, with design tokens as [`tokens.json`](brand/tokens.json) and [`tokens.css`](brand/tokens.css). Richcord's look borrows the feel of Discord's own apps (dark surfaces, one bright indigo, round shapes, presence-dot colours) with its own name and mark.

<p><img src="brand/previews/cover-dark.png" alt="Richcord: rich presence for Discord." width="100%"></p>

---

## 📞 Links

<p align="center">
  <a href="https://github.com/iairu/richcord/issues">🐛 Report a bug</a> •
  <a href="https://github.com/iairu/richcord/releases">📦 Releases</a> •
  <a href="CHANGELOG.md">📝 Changelog</a> •
  <a href="PRIVACY.md">🔒 Privacy</a>
</p>

---

<p align="center">
  <img src="brand/logos/richcord-mark.svg" width="40" alt=""/><br/>
  <sub><b>Richcord</b> · Rich presence for Discord · Apache 2.0</sub><br/>
  <sub>Based on <a href="https://github.com/geetcr4ck/geetRPCS">geetRPCS</a> by <a href="https://github.com/geetcr4ck">geetcr4ck</a>. Not affiliated with or endorsed by Discord Inc.</sub>
</p>

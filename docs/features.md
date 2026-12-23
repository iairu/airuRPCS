# Features

## Core

- **Hybrid detection:** the foreground window plus a taskbar event hook decide which app you are using. Richcord runs as a single instance and uses about 70 MB of memory when idle.
- **Sticky presence:** the presence persists across brief app switches to avoid flicker.
- **Tray icon animation:** an 800 ms rotation and brightness pulse when the active app changes (can be turned off, and a monochrome tray icon is available).
- **Mouse Energy Detector:** turns mouse activity into a level (Sleeping, Relaxing, Normal, Focused, Rush) shown on your Discord status. Raw mouse data never leaves memory.
- **Witty Narrative Engine:** rotating humorous status texts from `witty.json`, used through the `{witty_text}` placeholder.
- **Private-browsing detection:** private and incognito windows in Chrome, Edge, Firefox, Brave and Zen are detected in any UI language, and their titles are masked as `**********`.
- **JSON with comments:** all config files accept comments.

## Presence Studio

The Presence Studio is the one-click setup screen. It opens on first launch and later from the tray via **Manage Apps**.

- Scans your PC (running apps, Start menu, installed programs) and lists the programs you have, not the whole app database.
- Shows a live Discord preview card for each app in a two-column grid. Click a card to switch that app on or off; changes apply immediately.
- Quick styles apply to every app at once: Witty, Focused, Minimal, Locked in, Incognito and Linus (rotating Linus Torvalds quotes via `{linus_text}`).
- Apps without artwork can use a fun icon instead of the generic logo: Linus (Torvalds or LTT), Tux, emoji-style icons, or any image URL.
- Editing a presence is optional: the editor slides in beside the grid. Programs Richcord does not know yet are offered as one-click suggestions.

## Control

- Pause, Private Mode, Statistics (with CSV and JSON export) and Manage Apps from the tray.
- **Custom Rich Presence** editor: idle and active templates, buttons, elapsed time and your own Discord Application ID.
- **Add Custom App:** pick a process and give it a presence. Custom apps are stored in `settings.json`, so app-database updates never remove them.
- Global shortcuts for Pause, Preview, Private, Reload and Stats, plus an optional Presence Studio shortcut. Change or remove any of them in **Keyboard Shortcuts**. See [usage](usage.md#global-shortcuts).
- System, Dark and Light themes.
- 23 languages. English and Bahasa Indonesia are fully translated; other languages fall back to English per string.

## Customization

- Text placeholders: `{app_name}`, `{process_name}`, `{window_title}`, `{witty_text}`, `{linus_text}`. See [configuration](configuration.md#placeholders).
- Custom Discord assets, per-app overrides, per-app Application IDs and per-app timestamps.
- Up to two buttons per presence. Buttons need an `http(s)://` URL and a label of at most 32 characters; invalid buttons are skipped.

## Internals

- Optional auto-update from Richcord releases (off by default) and automatic app-database sync.
- Network retries, a shared `HttpClient`, and hot reload of `config.json` and `apps.json`.
- Telemetry is off by default. [PRIVACY.md](../PRIVACY.md) lists exactly what it sends when turned on.
- Centralized logging to `%LOCALAPPDATA%\Richcord\Richcord.log` (tray > **Open Log File**). The log records why each run ended, crashes with full details, Windows crash entries after an unexpected stop, and a health line (memory, GDI and USER handles) every 30 minutes.
- Event-driven memory trims and a 16-entry preview image cache.

The [changelog](../CHANGELOG.md) lists what changed in each version.

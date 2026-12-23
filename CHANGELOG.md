# Changelog

All notable changes to **Richcord**, newest first. Entries before v1.3.4 are condensed from repository history; the v1.0.0 – v1.2.9 period is reconstructed from git tags and the READMEs of the time.

---

## v1.6.0 — The Richcord look

Every window now follows the [brand book](brand/README.md): Discord-style dark and light surfaces, the Figtree typeface, roomier spacing and one clear main button per window.

### Changed

- `[UI]` **Presence Studio** – Quick Styles and fallback icons move to a sidebar; app cards sit in two columns with readable names and chip labels in both themes (they were dark text on dark grey). Customize is a small link in the card corner, and chips are rounded buttons instead of stretched ovals.
- `[UI]` **All other windows** – Add custom app, Custom presence, Keyboard shortcuts, Manage apps, Presence preview, Statistics, Help & guide, the update dialogs and message boxes use the same colours, type scale and 24px padding. Inputs are taller, footers hold the actions, status is shown with coloured dots, and emoji are gone from labels.
- `[UI]` **Tray menu** – Darker flyout with an indigo highlight, like Discord's context menus.
- `[DOCS]` **Shorter README** – Install steps and a summary; the full documentation (features, usage, configuration, FAQ, building, architecture, localization) is in [docs/](docs/README.md). The brand book, logos, fonts and tokens are in [brand/](brand/README.md).

### Fixed

- `[FIX]` **PowerShell install command** – The update dialog showed an unset short link; it now shows the real `install.ps1` command.
- `[FIX]` **Release notes logo** – Release pages show the Richcord wordmark again, in light and dark.

---

## v1.5.1 — Richcord everywhere

The last traces of the old names are gone: the program, its data folder, the Discord images and the release downloads are all Richcord now. Your settings move over on their own.

### Changed 🔄

- `[BRAND]` **Program file is now `Richcord.exe`** – Task Manager, the Startup apps list and Windows' "open with" lists show Richcord. The installer installs to `%LOCALAPPDATA%\Richcord` and replaces an older install in place, closing a running old copy first.
- `[BRAND]` **Richcord images on Discord** – The large logo for apps without artwork of their own and the small badge on every presence now show the Richcord mark (served from this repository) instead of the old app's images. Saved custom presences and overrides that named the old image keys switch over automatically.
- `[BRAND]` **Remaining names renamed** – Code namespaces, the solution and project files, the maintenance tool, the log file (`Richcord.log`), statistics exports, documentation, the app database's "Try it" buttons (now linking to this repository), and the default custom presence.
- `[CHORE]` **`install.ps1` / `uninstall.ps1` rewritten** – They used to install upstream geetRPCS. `install.ps1` now downloads the latest Richcord MSI, checks it against the release checksums and installs it; `uninstall.ps1` removes it (any version), clears startup entries and asks before deleting your data.

### Migration 🧳

- `[COMPAT]` **Settings carry over** – On first start, `settings.json`, `config.json`, `statistics.json` and the telemetry choice are copied from `%LOCALAPPDATA%\geetRPCS` to `%LOCALAPPDATA%\Richcord` (never overwriting, never deleting the old folder). Each step is noted in the log.
- `[COMPAT]` **Start with Windows keeps working** – An enabled `geetRPCS` startup entry is replaced by one for `Richcord.exe`; one you had disabled in Windows is removed rather than re-enabled.
- `[COMPAT]` **No double presence** – Richcord won't start while an old geetRPCS-named copy is still running, and the app scanner skips both names.

---

## v1.5.0 — A new name

airuRPCS is now **Richcord: rich presence for Discord.** New name, logo and look, inspired by Discord's own apps; same app, settings and data underneath.

### Changed 🔄

- `[BRAND]` **Renamed to Richcord** – Every user-visible name (windows, tray, dialogs, all 23 language files, the Discord idle presence "Powered by Richcord", shortcuts, the installer and its Start-menu entry, Task Manager's description via `AssemblyTitle`/`Product`, statistics exports) now says Richcord, with the tagline "Rich presence for Discord." on the About page and installer. Update checks, app-database sync and links point at `iairu/richcord`.
- `[BRAND]` **New logo and app icon** – A Discord-style indigo tile holding a mini presence card: an avatar with a green status dot and two text lines. `rpicon.ico` (exe, tray, windows) is rebuilt from it at 16–256px; SVG marks and wordmarks are in `brand/logos/`.
- `[DOCS]` **README rewritten** – New header with the wordmark (dark/light), badges for build, release, platform, .NET, stars and license, a download button, installer-based Quick Start, and an attribution footer. The Indonesian README gets the same header and install steps.
- `[COMPAT]` **Nothing to migrate** – The program file stays `geetRPCS.exe` and data stays in `%LOCALAPPDATA%\geetRPCS`, so settings, statistics, startup entries and upgrades keep working. Desktop and Start-menu shortcuts made under the old name are still found and replaced by `Richcord` ones.

---

## v1.4.8 — Presence Studio

Getting good rich presence no longer means scrolling the whole app database and filling in forms. **Manage Apps** now opens the **Presence Studio**: Richcord scans the PC, shows each program it found as a live Discord rich-presence preview in a two-column grid, and a click on a card switches that app on or off. A row of quick styles (including a Linus Torvalds meme preset) restyles every preview at once. Editing stays available but is optional. On first launch the studio opens by itself, so setup is: launch → pick a style → Start sharing.

### Added ✨

- `[FEAT]` **PC Scan (`Services/AppScanner.cs`)** – Collects programs from running processes with a window (`QueryFullProcessImageNameW`), Start-menu shortcuts (`IShellLinkW`), the Uninstall registry (`DisplayIcon` + top-level `InstallLocation` exes) and App Paths. Results are matched against `apps.json` + custom apps with the same match modes as `TaskbarWatcher` (exact / contains / startswith / endswith / regex). Entries for the same product (FL + FL64) are grouped into one card. Generic hosts (`python`, `java`, `node`, …) only match when the shortcut name fits, so `python.exe` is no longer mistaken for Orange Data Mining. Unknown real programs (Start menu or running, without uninstallers/updaters/helpers/docs/Windows components) are offered as suggestions.
- `[FEAT]` **Presence Studio (`UI/Modern/PresenceStudioWindow`)** – Scan overlay with progress steps, a two-column grid of Discord-style preview cards (exe icon, real large image from the Discord CDN, details/state/elapsed/buttons computed with the live template precedence), click/Space/Enter to toggle with an animated switch, filter box, turn all on/off, rescan, and a slide-in editor panel (the full per-app override editor, no extra dialog). Suggestions become custom apps when switched on and are removed again when switched off. **Full library…** opens the classic Manage Applications window.
- `[FEAT]` **Quick Styles (`Services/PresencePresets.cs`)** – ✨ Witty (classic), 🎯 Focused, 🪶 Minimal, 🔥 Locked in, 🕶️ Incognito and 🐧 Linus. Saved as `activePreset` in `settings.json`. Template precedence is now: per-app override > style > `apps.json` `customDetails` > `config.json`.
- `[FEAT]` **`{linus_text}` placeholder** – Rotating Linus Torvalds quotes ("Talk is cheap. Show me the code.", "WE DO NOT BREAK USERSPACE!", "NVIDIA, f*** you! 🖕", …) on the same 60 s cadence as witty texts.
- `[FEAT]` **Fallback icons (`Services/FallbackIcons.cs`)** – Apps without their own Discord artwork (the generic logo, or no large key at all, e.g. scanned apps) can show a fun icon instead: Linus (Torvalds), Linus (LTT), Tux, Moai, Nerd, This is fine, Skull, Big brain, Coffee, Rubber duck, Frog, or any https image URL. Picked in the studio's new icon row (saved as `fallbackIcon` in `settings.json`); Discord loads the image by URL, served from `assets/presence-icons` via jsDelivr pinned to a commit. Apps with real artwork and hand-set large keys are untouched.
- `[FEAT]` **Keyboard Shortcuts manager (`UI/Modern/HotkeyManagerWindow`, `Services/HotkeyCatalog.cs`)** – Tray → ⌨️ Keyboard Shortcuts… lists every system-wide shortcut Richcord registers (Pause, Private mode, Preview, Reload, Today's stats, and a new optional Open Presence Studio). Click a shortcut and press a new combination, ✕ removes it (freeing the keys for other programs), ↺ restores the default, plus Restore defaults / Remove all and a toggle for the confirmation beep. Combinations without Ctrl/Alt/Win, duplicates and keys already owned by another program are refused with an explanation. Our shortcuts are released while the window is open so they can be re-recorded. The tray menu shows each action's current shortcut. Saved as `hotkeys` / `hotkeySound` in `settings.json`; registration now uses `MOD_NOREPEAT` and a valid hotkey id.
- `[UX]` **Tray toggles show their state** – Private mode, Mouse Energy Tracking, Tray animation, Telemetry, Auto-Update and Run on Windows startup now read “…: On” / “…: Off”, updated on every change (including hotkeys). The startup item is re-checked each time the menu opens. It also notices when startup was turned off in Windows Settings → Startup apps or Task Manager (`StartupApproved`), and turning it on from the tray clears that block so it really takes effect.
- `[FIX]` **Stability: errors no longer close the app** – Exceptions in a click handler, window, menu action or shortcut are logged with full details and the app keeps running (previously WPF and WinForms UI-thread exceptions were fatal by design). The foreground-app watcher's timer and WinEvent callbacks, which run on background/native threads where an escaping exception kills the process, are now guarded too.
- `[FEAT]` **Session diagnostics (`Services/SessionMonitor.cs`)** – A `session.json` marker with a one-minute heartbeat: every clean exit logs its reason (tray Exit, auto-update, Update now, Windows sign-out/shutdown, startup failure), and a run that ended without one is reported at the next start with its last sign of life plus any Windows Application-log crash entries for the process. A health line (memory, handles, GDI/USER objects) is logged every 30 minutes, as a WARN when GDI/USER objects approach Windows' limit. Warnings and errors are flushed to disk immediately.
- `[UX]` **Tray submenus open in the right place** – Submenus are placed flush against the menu (shared border, no gap) with their first item level with the hovered item, flipping to the left near the screen edge and staying above the taskbar (`UI/SubmenuPlacement.cs`).
- `[PRIVACY]` **Telemetry is off by default** – New installs start with it off, and installs that only had it on because of the old default are switched off once (`telemetryChoiceMade` in `settings.json`); turning it on in the tray is remembered. PRIVACY.md now states what is actually sent (Discord username and user ID, version, language, launch count, session length) and when (every Discord connection and at shutdown).
- `[UX]` **First-run setup** – The studio opens automatically on first launch (`setupCompleted` in `settings.json`).
- `[FEAT]` **51 new apps (60 process entries)** – Games (Guild Wars 2, AION 2, World of Warcraft, OpenMW/Morrowind, osu!, Where Winds Meet), launchers (Steam, GOG GALAXY), development tools (VS Code, Cursor, Zed, OpenCode, Fork, Wireshark, WinSCP, FileZilla, PuTTY), notes and productivity apps (Obsidian, OneNote, Anki, LibreOffice, draw.io, SumatraPDF, NAPS2, Buzz), utilities (ShareX, JDownloader 2, qBittorrent, AOMEI Partition Assistant, Windhawk, CCleaner, Everything, WinDirStat, 7-Zip, Notepad++, HandBrake, Aegisub), media apps (VLC, MPC-HC, foobar2000, iTunes, OBS Studio, Mangayomi, MyPaint) and the remaining Craft Suite apps (SolidCraft, MailCraft, TextureCraft, MaterialCraft, AniCraft, ArtCraft), each with its own witty lines. They use the default Richcord Discord application and logo until dedicated applications and artwork are created; details read `{app_name} · {witty_text}` so the app name is visible. `apps.json` `db_version` → `1.4.6`, `witty.json` `_version` → `1.3.2`.
- `[TEST]` Shortcut parsing/validation/removal and the tray entry, fallback icon resolution, preset precedence, Linus line limits and rotation, and scanner composition (grouping, source merge, generic-host guard, noise filter, suggestions).

### Changed 🔄

- `[CI]` **Automatic releases (`.github/workflows/release.yml`)** – After CI passes on `main`, a release is published if `<Version>` in `Richcord.csproj` has no release yet: the installer (`installer/build_msi.py`, built on Linux with msitools), a portable zip and `checksums-v<version>.txt` for the in-app updater. Notes come from `.github/release-notes/v<version>.md` or the version's CHANGELOG section.
- `[CHORE]` **First release of this fork (then named Richcord)** – Version 1.4.8. Update checks, the in-app release link and the guide's repository link now point at `iairu/richcord` (then `iairu/Richcord`), and the app database (`apps.json`, `witty.json`) is synced from the fork, so an update never swaps the fork for upstream Richcord and upstream's smaller app list never overwrites this one.
- `[FIX]` An empty state line (Minimal style) with Mouse Energy on now shows just the energy label instead of ` | Focused`.

---

## v1.4.4 — Miro Support

This update adds **Miro** to the app database so the collaborative whiteboard is detected and surfaces a Rich Presence with a custom icon and 18 new witty status lines. The data-driven model keeps the change to two JSON files (no code) and bumps both database versions to keep the in-app updater in sync.

### Added ✨

- `[FEAT]` **Miro App Entry** – New entry in `apps.json` under `UI/UX DESIGN` (process `Miro`, Discord Application ID `1543218469515034694`, large image key `miro`). The desktop app is detected by process name and switches to a dedicated Discord client; `apps.json`'s `db_version` bumps to `1.4.4` and the existing `Tests/Program.cs` validator already confirms the 19-digit clientId, unique process, and empty-button shape.
- `[FEAT]` **Miro Witty Texts** – 18 new lines in `witty.json` keyed by `Miro` (sticky-note storm, infinite canvas flex, mind map madness, wireframe warrior, design sprint running, voting dot democracy, etc.), matching the playful one-emoji-per-line tone of the Figma / Canva / Notion sets. `witty.json`'s `_version` bumps to `1.2.1` so the in-app updater picks the change up.
- `[ASSET]` **Miro Icon** – `assets/assetpack/miro.png` is added and `assets/AssetPack.zip` is rebuilt to include it so the in-app asset-pack download stays in sync with the source folder. Discord-side, the icon must be uploaded to the Miro Discord application under the asset name `miro` (matches `largeKey`); without that, the presence posts but the large image is blank.

### Changed 🔄

- `[DOC]` **README Mirrors** – `README.md` and `README.id.md` list Miro in the UI/UX Design row of the supported-apps table, alongside Figma and Canva.

---

## v1.4.2 — The Incognito, Custom Presence GUI & Built-in Guide Update

This update is about **privacy masking**, the **move off WinForms**, and removing the last reasons to open a JSON file: **rich presence can now be customized entirely from the system tray**, and a **built-in Help & Guide window** explains how the app works without opening GitHub. Every window and dialog is now Fluent WPF (`UI/Modern/`, ModernWpf), leaving WinForms to host only the tray icon and its Fluent-rendered menu. Browser private/incognito windows are detected automatically in any UI language, and the window title is redacted from Discord Rich Presence (the tested external patch now lives in the source tree; no PowerShell script is needed anymore). On top of that, the Manage Apps window lost its white flash and gained the native Windows open animation, and an instrumentation-driven pass cut idle CPU and RAM (working set avg 78.4 → 69.3 MB, max 90.6 → 72.6 MB; idle CPU 3.83% → 3.29% of one core, verified with `Tests/measure.ps1` and a ~142 samples/s screen-capture watcher).

### Added ✨

- `[FEAT]` **Custom Rich Presence Editor (GUI for config.json)** – New tray item "✨ Custom Rich Presence" opens a Fluent dialog editing the idle details/state, the active templates with click-to-insert placeholder chips (`{app_name}`, `{process_name}`, `{window_title}`, `{witty_text}`), the elapsed-time toggle, up to two buttons with live http(s)/label validation, and an advanced **Discord Application ID** section (live 17-20 digit validation, amber warning callout, tutorial + asset-pack links) that absorbs the old Change Application ID dialog — the separate tray item is gone; per-app App IDs remain in Manage Apps. Save writes through the new `AppCoordinator.SaveConfig`; Reset Default restores `GetDefaultConfig()`. `Assets` pass through untouched.
- `[FEAT]` **Full Per-App Override Editor** – The Manage Apps expander now customizes much more than Details/State: large image key/text, per-app Application ID (validated; invalid input is never propagated to the RPC client switch), elapsed time (three-state: inherit/on/off) and buttons. Empty fields inherit the app-database defaults; "Reset to default" clears the customization. The override model (`AppOverrideConfig`) gained `largeKey`, `largeText`, `showTimestamps`, `buttons` and `clientId` — all optional, backward compatible.
- `[FEAT]` **Add Custom App (GUI for apps.json)** – New "➕ Add Custom App" button in Manage Apps: process name (with `.exe` stripping, character validation and duplicate detection), match-mode pickers for process and optional window title, details template with placeholder chips, large image, timestamps and buttons. Entries are stored as `customApps` in `settings.json` and merged at load by `AppConfigManager` — a custom entry with the same process **replaces** the built-in (a way to tune built-ins), new processes are appended and become detectable. `apps.json` stays read-only, so the automatic app-database updates never remove user apps.
- `[FEAT]` **Effective-App Resolution** – New `AppConfigManager.GetEffectiveApp` merges a user override over the database entry (clone) and is now used at the three lookup sites: `PresenceBuilder` (timestamps/buttons), `PresenceAssets` (large image) and `AppCoordinator` (per-app Discord client switching). Details/State precedence stays in `PresenceBuilder` where it already lived.
- `[FEAT]` **Built-in Help & Guide** – New tray item "❓ Help & Guide" opens a Fluent window with six topics distilled from the README: Getting Started (tray overview + hotkeys), Customize Presence (placeholders, the new editors, custom apps, App ID & assets), Features (mouse energy, witty engine, private mode, preview & statistics), Updates & Stats, Troubleshooting (the "presence not showing" checklist, reload, log), and About (version + links to the full online README, tutorial, issues, discussions, releases). No documentation is shipped with the binary; the guide is localized instead.
- `[FEAT]` **Tray Theme Switcher** – New Theme submenu in the tray menu (System / Dark / Light) restyles the whole UI immediately, without a restart. The choice persists as the new `themeMode` setting in `settings.json`, applies to every ModernWpf window via `WpfHost.ApplyThemeMode`, and the tray menu itself re-renders its glyphs and colors with the matching palette (`ThemePalette`). The active mode is shown in the submenu.
- `[UX]` **Fluent Tray Menu** – The tray `ContextMenuStrip` is now drawn by a custom renderer (`UI/FluentMenuRenderer.cs`) with Segoe Fluent glyph bitmaps (`UI/Modern/FluentGlyphs.cs`), real checked-state icons and colors mapped from the active ModernWpf theme (`UI/ThemePalette.cs`), so the menu matches the Fluent windows instead of the native WinForms look.
- `[TEST]` **New Regression Tests** – Override precedence (each new field wins/ inherits), custom-app merge semantics (append, replace-by-process case-insensitively, exact-match set membership, advanced modes preserved), config JSON round-trip via `SerializeConfig`, plus WPF interop smoke tests for the Custom Rich Presence editor (pre-fill, button + App ID validation gating, save payload), the Guide window (six topics, topic rendering) and the always-on-top regressions (Manage Apps releases its Topmost pin after activation; the preview window opens un-pinned).
- `[FEAT]` **Automatic Private-Browsing Detection** – New `Utils/PrivateBrowsingDetector` recognizes private windows of Chrome, Edge, Firefox, Brave and Zen from the native window title and the MSAA accessible window name (new `Placeholders.GetAccessibleWindowName`, with a local COM interop declaration because the classic `Accessibility` assembly does not exist on .NET 8). A detected private window replaces `{window_title}` with `**********` instead of leaking the page title.
- `[FEAT]` **Language-Independent Chromium Detection** – For Chromium-based browsers the detector matches the *shape* of the private-mode annotation — `"<title> (<word>)"` appended to the accessible window name on a genuine browser window — rather than translated words, so private windows are caught in **every** UI language. Known non-private annotations (Guest, Tamu, Gast, Invité, Гость, ゲスト, 访客, …) are excluded so guest windows stay visible.
- `[FEAT]` **Extended Firefox/Zen Indicators** – Curated private-mode phrases for 35+ languages: DE, FR, ES, PT, IT, NL, PL, RU, UK, CS, SK, SL, HR, HU, EL, TR, RO, CA, BG, AR, HE, FA, HI, TH, VI, MS, FI, SV, DA, NB, LT, JA, KO, zh-CN and zh-TW, on top of the existing EN/ID set.
- `[TEST]` **Detector Test Coverage** – 47 automated cases in the dependency-free test runner: per-language positives, unknown-language annotations caught by the structural rule, and false-positive guards (lone "privé"/"anonymous" words, Brave guest windows, page titles ending in "(Private)", non-browser apps).
- `[TEST]` **Self-Test Harness** – New diagnostic flags: `--selftest-manageapps` opens/closes the Manage Apps window 3 times through the real tray-menu path then exits cleanly (pairs with an external screen watcher), and `--selftest-idle` runs normally for ~65s then exits cleanly (pairs with `Tests/measure.ps1`).
- `[PERF]` **RAM/CPU Measurement Harness** – New `Tests/measure.ps1` samples working set, private bytes and CPU time of an idle run, drops the startup-skewed first 10 seconds and writes a CSV + summary; baseline vs optimized runs are committed as the verification method for this update.
- `[CORE]` **Crash Trace Logging** – Global handlers for WPF `DispatcherUnhandledException`, `AppDomain.UnhandledException` and unobserved task exceptions now write to `Richcord.log` before the process goes down; the runtime log previously showed a process death with zero trace right after "Creating PresencePreviewWindow...". UI-thread exceptions from the WinForms tray host are routed to the AppDomain handler.
- `[CORE]` **Trim Telemetry** – `MemoryHelper.TrimMemory` logs the working set before/after at DEBUG, so memory behavior is finally visible in the log.
- `[TEST]` **New Regression Tests** – Manage Apps fresh-window lifecycle (Esc really closes), instant full-opacity show, and the presence-preview image-cache FIFO bound (16 entries, oldest evicted, newest kept). Full suite passes warning-free.

### Changed 🔄

- `[CORE]` **Watcher Tracks the Exact Foreground Window** – `TaskbarWatcher` now also hooks `EVENT_OBJECT_NAMECHANGE`, tracks the active window handle and refreshes presence when the foreground tab title changes; the existing 3-second liveness poll doubles as a fallback for browsers that miss name-change events.
- `[CORE]` **Serialized Presence Updates** – `AppCoordinator` stores the watcher's window handle and serializes presence updates with a dedicated lock, so a stale normal-window update can never overwrite a private-window mask; periodic refreshes (witty rotation, mouse energy, mode toggles) reuse the exact foreground window instead of guessing via `Process.MainWindowHandle` — the core fix for Brave multi-window masking.
- `[UX]` **Unified Title Redaction** – Manual Private Mode now shows the same `**********` redaction as automatic detection (previously a shorter `********` mask applied to manual mode only).
- `[UX]` **Fluent Message Dialogs** – New `UI/Modern/MessageDialog` (ModernWpf, same visual language as the Change App ID dialog, severity accent bar, Enter/Esc keyboard semantics) is now the app's single message surface: it replaces the remaining WinForms `InfoDialog`/`ConfirmDialog` Forms and every user-facing native `MessageBox` (app-ID results, shortcut and config errors, stats export, update-check failures, startup errors, link errors inside the WPF windows). The one remaining native box is the pre-initialization "already running" notice, where loading the whole ModernWpf stack for a duplicate-instance popup is not worth it.
- `[PERF]` **Idle CPU: Input-Side Machinery** – The global low-level mouse hook is fully uninstalled while Mouse Energy is toggled off (previously only accumulation was skipped, leaving up to ~1000 managed callbacks/s installed); the `EVENT_OBJECT_NAMECHANGE` filter compares against a cached foreground HWND instead of calling `GetForegroundWindow` for every system-wide title change; the 3-second liveness check uses one `GetProcessById` PID lookup instead of a full `Process.GetProcessesByName` system snapshot; and config matches are cached per process name with a 5-minute TTL.
- `[PERF]` **Mouse Energy Stability** – A state must hold ~10 seconds before committing (was 2) and energy-driven presence rebuilds are at least 30 seconds apart (was 5), ending the Normal/Relaxing flapping that rebuilt and re-pushed the full presence every 5-10 seconds during casual use. Both constants are named and commented for easy tuning back.
- `[PERF]` **Log Volume & I/O** – Mouse "Energy:" transition lines demoted to DEBUG (they were 27% of all real-app production log lines at INFO); the 1-second log flush skips quiet periods via a dirty flag; the witty rotation timer only runs while an app is actually tracked instead of waking the UI thread every 5 seconds forever.
- `[PERF]` **Memory Management** – `TrimMemory` now runs a forced blocking Gen2 collection (the old `GCCollectionMode.Optimized` call was frequently skipped by the runtime, so the managed heap never actually shrank; all call sites run on background threads), and Statistics, Update and Change App ID dialogs get the same deferred post-close trim the Manage Apps window already had.
- `[PERF]` **Presence Preview Footprint** – One process-shared static `HttpClient` replaces the per-open instance (no more handler/connection-pool churn on every open), and the decoded-image memory cache is FIFO-capped at 16 entries.
- `[DOC]` **Honest RAM Claim** – README (EN + ID) now states ~70 MB idle working set instead of the stale "5-20 MB"; the number comes from `Tests/measure.ps1` and the resident Fluent/ModernWpf UI stack is called out as by design.
- `[CORE]` **Generalized config.json Writing** – config.json persistence is now the single `SaveConfig(Config)` path (exposed to the tray as `ITrayCoordinator.SaveConfig`), used by the Custom Rich Presence editor; the old `ChangeApplicationId` method was removed together with its dialog.
- `[UX]` **Tray Menu Slimmed** – The redundant "Change Application ID..." item is gone: changing the default ID lives in Custom Rich Presence → advanced section, and per-app IDs live in Manage Apps.
- `[UX]` **Live Custom-App Changes** – Adding/removing a custom app refreshes the merged app list via `AppConfigManager.Reload` + `RefreshCurrentPresence` instead of a full `ReloadConfig`, so the RPC connection is never torn down for a small data change; removing the currently-active custom app falls back to idle presence.
- `[DOC]` **Localization Note** – ~66 new keys per language (presence editors + guide). English values are the placeholder in the 22 non-English/non-Indonesian languages until translators catch up (runtime already falls back per-key to English); **Indonesian is fully translated**.

### Removed 🗑️

- `[MAINT]` **The Last WinForms Windows** – `ManageAppsForm`, `PresencePreviewForm`, `InfoDialog` and `ConfirmDialog` are all gone; their Fluent WPF replacements live in `UI/Modern/`, with `MessageDialog` taking over the message-surface role (see Changed).
- `[PERF]` **Scheduled Memory-Trim Loop** – The unconditional every-30-minutes `EmptyWorkingSet` cycle is gone; it was the classic "RAM optimizer" anti-pattern (paged-out pages immediately soft-fault back in). Trims are now purely event-driven.
- `[MAINT]` **Dead Reuse Machinery** – The `_reallyClose`/`CloseForReal` leftovers from the abandoned hide-don't-close window lifecycle were removed.
- `[MAINT]` **HandBrake Support** – The HandBrake entry was removed from `apps.json`, its witty texts from `witty.json`, and its asset from the asset pack; HandBrake is no longer detected.

---

## v1.4.1 — The Polished Update

This update is all about **polish and correctness**: custom Discord-style dark-theme dialogs, real Application ID validation, a 100% localized UI in all 24 languages, game engine support, app database cleanup, and an automated test suite with a CI pipeline.

### Added ✨

- `[FEAT]` **Game Engine Presets** – New Discord presets for **Unity**, **Unreal Engine** (UnrealEditor & UE4Editor), **Godot Engine** (Godot & Godot_v) and **Roblox Studio**, each with dedicated assets.
- `[FEAT]` **Discord-style Dialogs** – Custom dark-theme `InfoDialog` (single OK button) and `ConfirmDialog` (Yes/No) replace the native `MessageBox` across statistics, config reload, shortcut management, update checks and error paths.
- `[UX]` **Redesigned Change App ID Dialog** – Discord-style palette with a warning callout (amber accent bar), inline validation error, a **Reset Default** button, and a **Save** button that only enables for a valid, changed ID.
- `[CORE]` **Application ID Validation** – New `IsValidApplicationId()` guard enforces Discord snowflake rules (17–20 decimal digits) in the Change App ID dialog and at config load.
- `[LOC]` **Full Tray Menu Localization** – The Auto-Update toggle, Manage Shortcuts submenu, shortcut created/removed notifications, Yes/No/OK buttons and shortcut error messages are now translated across all 24 language files.
- `[LOC]` **100% Localization Coverage** – Every user-visible string (tray menu, dialogs, Change App ID dialog, preview window, update dialogs, startup errors) now flows through `LanguageManager`, and all 24 language files ship complete translations for every key — nothing falls back to English anymore.
- `[LOC]` **Fallback Warnings** – `LanguageManager` logs a warning naming each key that falls back to English (`Language "xx": N untranslated key(s) fell back to English: ...`), surfacing untranslated strings in `Richcord.log`.
- `[TEST]` **Automated Test Suite** – New dependency-free `Tests` project validating ID rules, telemetry defaults, `apps.json` integrity (unique processes, valid client ids, non-empty image keys, valid button URLs/labels, max 2 buttons) **and language parity** (every `en.json` key exists in every language file and `template.json`).
- `[CI]` **GitHub Actions Pipeline** – New `.github/workflows/ci.yml` builds the solution and runs the full test suite on every push to `main` and every pull request; a missing translation key fails the build.
- `[DOC]` **Localization Guide & Contributing** – [`LOCALIZATION.md`](docs/LOCALIZATION.md) documents the fallback architecture and how to add keys/languages; [`CONTRIBUTING.md`](CONTRIBUTING.md) now points contributors at it and at the `Tests` project.

### Changed 🔄

- `[DATA]` **apps.json Cleanup** – Added missing client IDs to **Krita** and **Orange Data Mining**; removed duplicate **Maya** and **Figma** entries; introduced a dedicated **Game Engines** section.
- `[UX]` **Dialog Consistency** – Statistics, config reload, export, update-check and shortcut confirmations now share the same dark visual language as the rest of the app.
- `[UX]` **Timer Reset Removed** – The "Reset All Timers" / "Clear All Timers" tray items and their localization keys were removed from the menu.
- `[BUILD]` **Test Isolation** – The `Tests` project is excluded from the main build and enabled via `InternalsVisibleTo`.
- `[BUILD]` **Template Sync** – `Languages/template.json` is now a complete English mirror of `en.json` (202 keys) as the canonical translator reference.

### Fixed 🐛

- `[FIX]` **Invalid config rejected** – A `config.json` containing a malformed Discord Application ID is now rejected at load instead of being silently accepted.

---

## v1.4.0 — The Architecture Refactor Update

This update focused on **internal architecture and foundation improvements**: the monolithic `Program.cs` was decomposed, single-source versioning and unified user data paths were introduced, localization was rebuilt with a central fallback, and the idle presence experience was polished.

### Added ✨

- `[CORE]` **Split Program.cs** – The 1,549-line monolith was broken down into single-purpose components (`AppCoordinator`, `PresenceBuilder`, `TrayMenuController`, `StatsCoordinator`, `UpdateOrchestrator`), leaving `Program.cs` as a thin host.
- `[CORE]` **AppVersion** – New single source of truth for version info, read directly from the assembly and consumed by all version consumers.
- `[CORE]` **AppPaths** – Centralized path definitions splitting ship-able resources (`apps.json`, `witty.json`, `rpicon.ico`, `Languages\`) from user data (`%LOCALAPPDATA%\Richcord`).
- `[LOC]` **Localization Overhaul** – Languages are now scanned from `Languages\*.json` instead of being hardcoded, with centralized fallback to `en.json`.
- `[FEAT]` **Idle Presence Fallback** – Idle presence now falls back to config `Details`/`State` when empty and appends the current mouse energy state.
- `[FEAT]` **Per-App Timestamps** – Added a `showTimestamps` toggle per app (overrides the global Discord setting), backward compatible with existing configs.

### Changed 🔄

- `[CORE]` **Version Sync** – All projects and tools bumped to `1.4.0`, with a single `AppVersion` source of truth and updated `LargeImageText`.
- `[CORE]` **Hotkeys Preserved** – Ctrl+Alt+P (pause), V (preview), R (reload), H (private), S (stats today) via the thin host.
- `[UX]` **Idle Energy Refresh** – Idle presence now re-renders on mouse energy changes even when no app is active (rate-limited to 5s).

### Fixed 🐛

- `[FIX]` **Empty Idle Presence** – Empty `Details`/`State` values no longer produce a blank idle display in Discord.

---

## v1.3.9 — Network & Reliability Update

- `[CORE]` **Comprehensive service architecture** – Centralized app configuration with JSON source generation and dynamic narrative support.
- `[FEAT]` **Enhanced app database** – Improved handling of app configs and witty-text (narrative) placeholders.
- `[REL]` **Reliability improvements** – Network/update-path hardening for a smoother experience.

---

## v1.3.8 — Updater Helper & New Services

- `[FEAT]` **Updater Helper** – Dedicated maintenance tool (`Updater.exe`) for install/update/uninstall flows.
- `[CORE]` **New services** – Centralized **logging**, **statistics**, **witty narrative**, **taskbar watching** and an **animated tray icon**.
- `[TELEMETRY]` **TelemetryService** – Anonymous usage reporting with a copy-friendly user ID (see `PRIVACY.md`).
- `[PERF]` **Memory & CPU optimization** – Lower resource usage while idle.
- `[DOCS]` **ARCHITECTURE.md** – New architecture documentation (EN + ID).

---

## v1.3.7 — Expanded Language Support

- `[LOC]` **Multi-language support** – New `LanguageManager` with **20+ languages** and dynamic language switching.
- `[FEAT]` **New RPC status text** – Updated presence status lines.

---

## v1.3.6 — Silent Auto-Update & Shortcut Manager

- `[FEAT]` **Silent Auto-Update** – Background update checker that updates without interrupting your work.
- `[FEAT]` **Shortcut Manager** – Create/remove Desktop and Start Menu shortcuts from the tray menu.

---

## v1.3.5 — Centralized Logging System

- `[CORE]` **Centralized logging** – Unified log service replacing scattered logging, with a single log file.

---

## v1.3.4 — Sticky Presence Update

- `[FEAT]` **Sticky Rich Presence** – Presence persists across brief app switches to avoid flicker.
- `[PERF]` **Zero Input Lag** – Reduced hook latency for hotkeys and mouse tracking.
- `[UX]` **Non-Intrusive Updates** – Update prompts no longer interrupt your workflow.
- `[PRIVACY]` **Privacy Policy** – Added `PRIVACY.md` documenting data handling.

---

## v1.3.0 – v1.3.3 — Maintenance

- `[MAINT]` **Stabilization** – Minor fixes, asset cleanup and README/docs updates across the 1.3 line.

---

## v1.0.0 – v1.2.9 — Early Releases

The early versions built the foundation of Richcord. Tag history for this period only carries documentation commits, so these entries are reconstructed from the READMEs of the time.

### v1.2.x — Docs & Repo Polish

- `[DOCS]` Supported-app list revisions and README refactors (EN + ID).
- `[SEC]` VirusTotal link and **SHA-256 hash** added for build verification.
- `[MAINT]` New issue template and repository cleanup across v1.2.1 – v1.2.9.

### v1.1.0 — Licensing

- `[DOCS]` License information added and updated in the README.

### v1.0.0 — Initial Release

- `[FEAT]` **Automatic Discord Rich Presence** – Detects the app you're using and shows it on Discord in real time, hassle-free.
- `[DATA]` Initial app database – FL Studio, Ableton Live, Adobe Audition / Premiere Pro / After Effects / Photoshop / Illustrator / Lightroom, CapCut, Affinity, browsers (Brave, Chrome, Firefox, Zen Browser, Edge) and Office (Word, Excel, PowerPoint).
- `[FEAT]` By v1.2.9 the core feature set already included: **hybrid detection** (event-based + polling), **single instance** enforcement, **ultra-low RAM** (5–15 MB), **tray animation**, **smart preview window**, **app manager** (blacklist), **pause & private mode**, **statistics** (tracking + CSV/JSON export), **multi-language** (EN/ID), **mouse energy detector**, **true hot reload**, **quick actions**, **auto startup**, and **custom assets**.

---

<div align="center">
<sub>Made with ❤️ by geetcr4ck • © 2026 geetcr4ck</sub>
</div>

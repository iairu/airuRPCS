# Configuration

Richcord works without any configuration file. The **Custom Rich Presence** and **Manage Apps** windows in the tray cover everything on this page; the JSON files remain supported for power users. All files accept comments.

## Where files live

Richcord installs to `%LOCALAPPDATA%\Richcord` and keeps user data in the same folder:

```
%LOCALAPPDATA%\Richcord\
├── Richcord.exe
├── config.json        optional Discord presence configuration
├── settings.json      your settings, custom apps and shortcuts
├── statistics.json    usage statistics
├── Richcord.log       log file (tray > Open Log File)
├── apps.json          app database (shipped, updated by Richcord)
├── witty.json         witty status texts (shipped)
└── Languages\         translation files (shipped)
```

The portable build keeps `apps.json`, `witty.json` and `Languages\` next to `Richcord.exe`; user data still goes to `%LOCALAPPDATA%\Richcord`.

Coming from geetRPCS or airuRPCS: on first start Richcord copies settings and statistics from `%LOCALAPPDATA%\geetRPCS`. The old folder is left untouched.

## config.json

Only needed for your own default Discord Application ID, presence text or buttons. Tray > Quick Actions > **Edit config.json** creates it if it does not exist.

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
      "LargeImageText": "Richcord",
      "SmallImageKey": "verified",
      "SmallImageText": "Powered by Richcord"
    },
    "Buttons": [
      { "Label": "GitHub", "Url": "https://github.com/iairu/richcord" }
    ]
  }
}
```

`Details` and `State` are used while idle, `ActiveDetails` and `ActiveState` while a supported app is focused. To get an Application ID, follow [CUSTOM_APP_ID.md](CUSTOM_APP_ID.md).

## settings.json

Written by Richcord whenever you change something in the tray or the Presence Studio. Notable keys:

| Key | Meaning |
| :--- | :--- |
| `language` | UI language code, for example `en` or `id` |
| `disabledApps` | Apps you switched off in the Presence Studio |
| `activePreset` | Current quick style (`witty` by default) |
| `appOverrides` | Per-app edits made in the Presence Studio |
| `customApps` | Apps added with **Add Custom App** (kept across app-database updates) |
| `hotkeys` | Global shortcuts; a missing entry uses the default, `""` removes the shortcut |
| `fallbackIcon` | Icon used for apps without artwork |
| `themeMode` | `System`, `Dark` or `Light` |
| `mouseEnergyEnabled`, `trayAnimationEnabled` | Feature toggles |
| `telemetryEnabled` | Telemetry, `false` by default |
| `autoUpdateEnabled`, `updateNotificationMode` | Auto-update (off by default) and how updates are announced |
| `logLevel` | `DEBUG`, `INFO`, `WARN` or `ERROR` |

## apps.json

The app database maps a process to a presence. A typical entry:

```json
{
  "process": "FL64",
  "appName": "FL Studio 2026",
  "clientId": "1461667363102654518",
  "largeKey": "flstudio",
  "largeText": "FL Studio 2026",
  "smallKey": "https://example.com/small.png",
  "customDetails": "Making beats",
  "showTimestamps": true,
  "buttons": [ { "label": "Website", "url": "https://www.image-line.com" } ]
}
```

- `clientId` switches to that Discord application while the app is focused.
- `largeKey` and `smallKey` are asset keys from the Discord application or image URLs.
- Optional: `windowTitle`, `processMatchMode` and `titleMatchMode` for matching, `wittyTexts` for app-specific texts.

Edit it from tray > Quick Actions > **Edit apps.json** and press `Ctrl+Alt+R` to reload. Prefer **Add Custom App** for your own entries: `apps.json` is replaced when a newer database is published.

## Placeholders

| Placeholder | Replaced with |
| :--- | :--- |
| `{app_name}` | Display name of the focused app |
| `{process_name}` | Process name of the focused app |
| `{window_title}` | Window title (masked in private mode and private browsing) |
| `{witty_text}` | A rotating text from `witty.json` |
| `{linus_text}` | A rotating Linus Torvalds quote |

## Buttons

Up to two buttons per presence. Each needs an `http://` or `https://` URL and a label of at most 32 characters. Invalid buttons are skipped without an error.

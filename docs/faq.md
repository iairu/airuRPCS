# FAQ

## My presence is not showing on Discord

1. Use the Discord desktop app, not Discord in a browser.
2. In Discord, open Settings > Activity Privacy and turn on **Share your detected activities with others** (older versions: **Display current activity as a status message**).
3. Make sure Richcord is not paused and the app is switched on in the Presence Studio.
4. Restart Discord, then Richcord.

If it still does not work, check `%LOCALAPPDATA%\Richcord\Richcord.log` (tray > **Open Log File**) and attach it to a [bug report](https://github.com/iairu/richcord/issues).

## How do I update Richcord?

Download the newest `Richcord-<version>-setup.msi` from the [releases page](https://github.com/iairu/richcord/releases/latest) and run it, or run the PowerShell one-liner again:

```powershell
irm https://raw.githubusercontent.com/iairu/richcord/main/install.ps1 | iex
```

The installer closes the running app, upgrades it in place and keeps your settings, statistics and startup choice.

**Auto-Update** in the tray (off by default) checks Richcord's releases about every six hours and can notify you or show a dialog. Installing from inside the app needs the portable build's updater; with the installer, run the new MSI.

## How does the app database update work?

On startup Richcord checks whether a newer `apps.json` has been published and offers a one-click update. Apps you added yourself live in `settings.json`, so database updates never remove them.

## Where are my settings, statistics and logs?

In `%LOCALAPPDATA%\Richcord`. See [configuration](configuration.md#where-files-live) for the full layout.

## An app I use is not detected

Open tray > **Manage Apps**: programs found on your PC but missing from the database are offered as suggestions. You can also use **Full library…** > **Add Custom App**. See [supported apps](supported-apps.md#adding-an-app-that-is-not-listed).

## Can I hide what I am doing?

Turn on **Private Mode** (`Ctrl+Alt+H`) to keep a generic presence, or **Pause** (`Ctrl+Alt+P`) to stop sharing. Private and incognito browser windows are masked automatically.

## Does Richcord collect data?

Telemetry is off by default. The [privacy policy](../PRIVACY.md) lists what is sent if you turn it on.

## How do I uninstall?

Windows Settings > Apps > Installed apps > **Richcord** > Uninstall. Your data folder `%LOCALAPPDATA%\Richcord` can be deleted afterwards if you do not plan to reinstall.

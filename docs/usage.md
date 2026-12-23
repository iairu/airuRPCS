# Usage

Richcord runs in the system tray. Right-click the tray icon for every option; **Help & Guide** in the same menu opens a built-in, localized guide.

## Presence Studio

The Presence Studio opens on first launch and afterwards from tray > **Manage Apps**.

1. Richcord scans your PC (running apps, Start menu, installed programs) and matches what it finds against the app database.
2. Each app appears as a Discord-style preview card. Click a card to show or hide that app on your profile; changes apply immediately.
3. Pick a quick style to change the text for every app at once: Witty, Focused, Minimal, Locked in, Incognito or Linus.
4. Optionally open the editor beside the grid to change one app's text, image, Application ID, buttons or elapsed time.

Programs Richcord does not know yet are listed as suggestions you can add with one click. **Full library…** shows the complete app database and **Add Custom App**.

## Tray menu

| Item | What it does |
| :--- | :--- |
| Pause / Resume | Stop or restart sharing your activity on Discord |
| Private Mode | Keep a generic presence but hide what you are doing |
| Mouse Energy Tracking | Show your mouse activity level on your status |
| Tray Icon Animation | Animate the tray icon when the active app changes |
| Theme | System, Dark or Light |
| Send Usage Data | Optional telemetry, off by default (see [PRIVACY.md](../PRIVACY.md)) |
| Auto-Update | Check Richcord releases in the background, off by default |
| Manage Apps | Opens the Presence Studio |
| Custom Rich Presence… | Your own presence text, buttons, elapsed time and, under the advanced section, your own Discord Application ID |
| Keyboard Shortcuts… | Change or remove the global shortcuts |
| Preview Window | Live preview of your Discord presence |
| Statistics | Today, this week, this month and all-time usage; export to CSV or JSON; reset |
| Run on Windows startup | Start Richcord when you sign in |
| Quick Actions | Open the app folder, edit `config.json` or `apps.json`, reload everything, manage desktop and Start menu shortcuts |
| Language | Switch between 23 languages |
| Help & Guide | Built-in guide |
| Check for Updates / Open Log File / Exit | |

Toggles show their current state in the label, for example "Private Mode: On".

## Global shortcuts

| Default | Action |
| :--- | :--- |
| `Ctrl+Alt+P` | Pause or resume presence |
| `Ctrl+Alt+H` | Private mode |
| `Ctrl+Alt+V` | Preview window |
| `Ctrl+Alt+R` | Reload config, apps and language files |
| `Ctrl+Alt+S` | Today's statistics |
| not set | Open Presence Studio |

Tray > **Keyboard Shortcuts…** lists every system-wide shortcut Richcord registers. Click one to record a new combination (Ctrl, Alt or Win is required), remove it to free the keys for other programs, or restore its default. Combinations already taken by another program are refused. The tray menu shows the current shortcut next to each action. Shortcuts are saved as `hotkeys` in `settings.json`.

## Screenshots

<table>
  <tr>
    <td><img src="../assets/screenshot-1.png" width="100%" alt=""/></td>
    <td><img src="../assets/screenshot-2.png" width="100%" alt=""/></td>
    <td><img src="../assets/screenshot-3.png" width="100%" alt=""/></td>
  </tr>
  <tr>
    <td><img src="../assets/screenshot-6.png" width="100%" alt=""/></td>
    <td><img src="../assets/screenshot-4.png" width="100%" alt=""/></td>
    <td><img src="../assets/screenshot-5.png" width="100%" alt=""/></td>
  </tr>
</table>

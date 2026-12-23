# Privacy Policy for Richcord

_Richcord is based on geetRPCS. Data from a geetRPCS-named install is copied to `%LOCALAPPDATA%\Richcord\` on first start; the old folder is left as it was._

Last Updated: August 15, 2026

Richcord ("we", "our", or "the Application") is designed with privacy as a core principle. This Privacy Policy explains what data we collect, how it is used, and your control over it.

## 1. Data Collection & Usage

### 1.1. Local Processing
**Richcord is a "Local First" application.**
- All processing of your active windows, mouse activity, and configuration happens entirely on your local machine.
- We do **not** upload your process list, window titles, or mouse statistics to any external server.

### 1.2. Discord Rich Presence
The Application connects to the local Discord client via Discord's RPC (Remote Procedure Call) API.
- **Shared Data:** The Application sends the name of the active supported application, its state (e.g., "Editing file.cs"), and timestamps to your local Discord client.
- **Privacy Control:** This data is only visible on your Discord profile based on your Discord privacy settings ("Activity Privacy").

### 1.3. Telemetry (Optional, off by default)
Telemetry is **off** unless you turn it on (System Tray Menu → **"Send Usage Data: Off"**). Installs from older versions, where it was on by default, are switched off once; if you turn it on yourself, that choice is kept.

When it is on, the Application posts a message to the developer's Discord webhook each time it connects to Discord (including when it switches to an app's own Discord application) and when it shuts down.
- **What is sent:**
  - Your Discord username and Discord user ID.
  - Application version and UI language.
  - Launch count and whether this is the first launch.
  - At shutdown: session duration and the number of apps tracked.
- **What is NOT sent:**
  - Window titles, file paths or the names of the programs you use.
  - Your IP address is not included in the message (the webhook service, Discord, sees the connection as with any web request).
- **How to opt out:** Turn it off at any time via the System Tray Menu → **"Send Usage Data: On"** (click to switch it off).

### 1.4. Mouse Energy Detector
This feature analyzes mouse movement speed and click frequency locally to determine an "Energy Level" (e.g., 'Focused', 'Relaxing').
- **Raw Data:** Mouse coordinates and individual clicks are processed in real-time RAM and **discarded immediately**. They are never saved to disk or transmitted.
- **Aggregated Data:** Only the calculated "Level" (e.g., "Focused") is displayed on Discord.

## 2. External Services

- **GitHub API:** The Application checks `api.github.com` to detect updates for the application and the `apps.json` database. This interaction is subject to [GitHub's Privacy Statement](https://docs.github.com/en/site-policy/privacy-policies/github-privacy-statement).

## 3. Data Storage

All user data is stored locally in your `%LOCALAPPDATA%\Richcord\` directory:
- `settings.json`: Your configuration.
- `apps.json`: App definitions.
- `statistics.json`: Your personal usage stats (viewable only by you).
- `Richcord.log`: Local debug logs.
- `Languages\`: Translation files shipped with the app (updated with each release; no user data). Your language preference is stored in `settings.json`.

## 4. Updates to this Policy

We may update this policy as the application evolves. Significant changes will be communicated via the Application's update notes.

## 5. Contact

If you have questions about this Privacy Policy, please open an issue on our [GitHub Repository](https://github.com/iairu/richcord).

# How to Get Your Custom Application ID (Client ID)

This guide will help you create a Discord Application to use with **Richcord**.

## Steps

1.  **Open Discord Developer Portal**
    Go to [https://discord.com/developers/applications](https://discord.com/developers/applications) and log in with your Discord account.

2.  **Create a New Application**
    *   Click on the **"New Application"** button (top right).
    *   Give it a name (e.g., "Richcord Custom"). This name will represent your "Game" name in Discord status.
    *   Agree to the terms and click **Create**.

3.  **Get the Application ID**
    *   You will be redirected to the **General Information** page.
    *   Look for **"Application ID"**.
    *   Click the **"Copy"** button to copy your Client ID.

4.  **Upload Assets (Optional - for images)**
    *   Go to the **"Rich Presence"** -> **"Art Assets"** tab in the left menu.
    *   Click **"Add Images"** and upload your images (e.g., logo, cover).
    *   **Important:** Remember the name (Key) of the image you uploaded. You will need to type this *exactly* in the config.

5.  **Use it in Richcord**
    *   Open **Richcord**.
    *   Right-click the tray icon -> **Custom Rich Presence...**
    *   Open the **Discord Application ID (advanced)** section and paste your **Application ID**.
    *   To use it for a single app only, open that app in **Manage Apps** and set its Application ID in the editor, or add a `"clientId"` to its entry (see [configuration](configuration.md#appsjson)).

You're all set! Your custom presence should now be active.

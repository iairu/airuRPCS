# Supported apps

The app database, [`apps.json`](../apps.json), has about 9,800 entries in two parts:

- **About 150 hand-picked apps and games** (below), each with its own artwork and status lines.
- **About 9,600 games and apps from Discord's own list** of programs it can recognize. They are imported by [`tools/import_discord_apps.py`](../tools/import_discord_apps.py) and use each game's own Discord application, so your profile shows its real name and icon.

**Games are off by default.** Most games already publish their own rich presence, so Richcord leaves them alone until you switch one on in Presence Studio (or in Manage apps). Everything else is on by default.

Hand-picked entries:

| Category | Applications |
| :--- | :--- |
| Music production | FL Studio 2026, Ableton Live, Cubase, REAPER, Pro Tools, Studio One, Reason, Cakewalk by BandLab, Bitwig Studio |
| Audio editing | Adobe Audition, Audacity |
| Video editing | Adobe Premiere Pro, Adobe After Effects, DaVinci Resolve, Wondershare Filmora, Vegas Pro, CapCut |
| 3D and animation | Blender, Autodesk Maya, ZBrush, Substance 3D Painter |
| CAD | SketchUp, AutoCAD |
| Graphics and photo | Adobe Photoshop, Illustrator, Lightroom, GIMP, Inkscape, Affinity Studio, CorelDRAW, Krita, Clip Studio Paint, Aseprite, Photon Studio |
| UI/UX design | Figma, Canva, Miro |
| Web browsers | Brave, Google Chrome, Mozilla Firefox, Zen Browser, Microsoft Edge |
| Office | Word, Excel, PowerPoint, Notion |
| Communication | Telegram, Slack, WhatsApp, Zoom |
| Data | Orange Data Mining |
| Game engines | Unity, Unreal Engine, Godot Engine, Roblox Studio |
| Games | Guild Wars 2, AION 2, World of Warcraft, OpenMW / Morrowind (Tamriel Rebuilt), osu!, Where Winds Meet |
| Game launchers | Steam, GOG GALAXY |
| Development | Visual Studio Code, Cursor, Zed, OpenCode, Fork, Wireshark, WinSCP, FileZilla, PuTTY |
| Notes and productivity | Obsidian, OneNote, Anki, LibreOffice, draw.io, SumatraPDF, NAPS2, Buzz |
| Utilities | ShareX, JDownloader 2, qBittorrent, AOMEI Partition Assistant, Windhawk, CCleaner, Everything, WinDirStat, 7-Zip, Notepad++, HandBrake, Aegisub |
| Media | VLC, MPC-HC, foobar2000, iTunes, OBS Studio, Mangayomi, MyPaint |
| Craft Suite | PhotoCraft, VectorCraft, FilmCraft, LightCraft, PdfCraft, EffectCraft, DesignCraft, FigCraft, WordCraft, SoundCraft, DeckCraft, CADCraft, GridCraft, SolidCraft, MailCraft, TextureCraft, MaterialCraft, AniCraft, ArtCraft |

## Refreshing the Discord list

```bash
python3 tools/import_discord_apps.py
```

It downloads the current list, replaces the generated section at the end of `apps.json` and leaves the hand-picked entries alone. It keeps a Windows exe name only when it belongs to exactly one game, skips generic names such as `game.exe` or `launcher.exe`, and skips processes the hand-picked part already covers. Bump `db_version` at the top of `apps.json` afterwards so installed copies pick up the new list.

## Adding an app that is not listed

- Programs found on your PC but missing from the database are offered in tray > **Manage Apps** as one-click suggestions.
- In Manage Apps, **Full library…** > **Add Custom App** lets you pick any process and give it a presence. Custom apps are saved in `settings.json` and survive database updates.
- Power users can edit `apps.json` directly (tray > Quick Actions > **Edit apps.json**) and press `Ctrl+Alt+R` to reload. The entry format is described in [configuration](configuration.md#appsjson).

When a newer app database is published, Richcord offers to update `apps.json` on startup.

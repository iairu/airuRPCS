<p align="center">
  <a href="README.md"><img src="https://img.shields.io/badge/Language-English-5865F2?style=flat" alt="English"/></a>
  <a href="README.id.md"><img src="https://img.shields.io/badge/Bahasa-Indonesia-1E1F22?style=flat" alt="Indonesia"/></a>
</p>

<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="assets/brand/richcord-wordmark-dark.svg">
    <img src="assets/brand/richcord-wordmark-light.svg" width="380" alt="Richcord">
  </picture>
</p>

<p align="center"><b>Rich presence untuk Discord.</b><br/>
<sub>Richcord memindai PC Anda, menampilkan pratinjau setiap aplikasi sebagai kartu profil Discord, dan menampilkan yang Anda pilih di status Anda.</sub></p>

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
  <a href="#-mulai-cepat">Mulai Cepat</a> •
  <a href="#-fitur">Fitur</a> •
  <a href="#-aplikasi-yang-didukung">Aplikasi yang Didukung</a> •
  <a href="#%EF%B8%8F-konfigurasi">Konfigurasi</a> •
  <a href="#-faq">FAQ</a> •
  <a href="CHANGELOG.md">Changelog</a>
</p>

---

> ℹ️ Richcord adalah fork dari [geetRPCS](https://github.com/geetcr4ck/geetRPCS). Sebagian teks di bawah ini berasal dari dokumentasi geetRPCS; untuk instalasi Richcord, unduh `Richcord-<versi>-setup.msi` dari [rilis terbaru](https://github.com/iairu/richcord/releases/latest) dan lihat [README bahasa Inggris](README.md#-quick-start).

## 🚀 Mulai Cepat

1. Unduh **`Richcord-<versi>-setup.msi`** dari [rilis terbaru](https://github.com/iairu/richcord/releases/latest) lalu jalankan. Terpasang untuk akun Windows Anda saja (tanpa hak admin).
2. **Presence Studio** terbuka saat pertama kali dijalankan: memindai PC Anda dan menampilkan pratinjau Discord untuk setiap aplikasi; klik kartu yang ingin ditampilkan.

Tanpa installer: unduh **`Richcord-v<versi>-portable.zip`**, ekstrak, lalu jalankan `Richcord.exe`.

**Uninstall:** Pengaturan Windows → Aplikasi → Aplikasi terpasang → **Richcord** → Uninstall.

> 💡 Setiap dialog, menu tray, editor per-aplikasi, dan **Help & Guide bawaan** (6 topik terlokalisasi) ada di dalam aplikasi — klik kanan ikon tray → **❓ Help & Guide** untuk tur lengkap tanpa membaca dokumentasi.

<details>
<summary><b>🛠️ Untuk Developer: Build dari Sumber</b></summary>

Membutuhkan **[.NET 8.0 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)** di Windows.

```powershell
git clone https://github.com/iairu/richcord.git
cd richcord

# Portable (direkomendasikan): satu EXE self-contained
dotnet publish -c Release -r win-x64 -p:PublishSingleFile=true -p:SelfContained=true --output publish/portable

# Minimal: build kecil, butuh .NET 8 Runtime di mesin target
dotnet publish -c Release -r win-x64 -p:PublishSingleFile=false -p:SelfContained=false --output publish/minimal

# Jalankan test suite (integritas apps.json + parity bahasa)
dotnet run --project Tests
```

Output ada di `publish/portable/` atau `publish/minimal/`.

</details>

---

## ✨ Fitur

**Inti**

- 🎯 **Deteksi hybrid** — foreground window + event hook taskbar, single instance, working set ~70 MB saat idle
- 🎨 **Animasi ikon tray** — rotasi 800 ms + pulse kecerahan saat berganti aplikasi
- 🖱️ **Mouse Energy Detector** — Sleeping / Relaxing / Normal / Focused / Rush ditampilkan di status Discord Anda
- 🎭 **Witty Narrative Engine** — teks humor bergilir lewat `witty.json` + placeholder `{witty_text}`
- 🛡️ **Deteksi otomatis mode private/incognito** — Chrome, Edge, Firefox, Brave, Zen dalam bahasa UI apa pun; judul窗口 disamarkan jadi `**********`
- 🔄 **Sticky presence** + zero input lag + dukungan JSON dengan komentar

**Kontrol**

- ⏸️ Pause • 🔒 Private Mode • 📊 Statistik (ekspor CSV/JSON) • 🛠️ Manage Apps
- ✨ **Editor Custom Rich Presence** — template idle/active, tombol, elapsed time, Discord Application ID Anda sendiri, semua dari tray
- ➕ **Tambah Custom App** dari menu — process name picker, tersimpan di `settings.json` (aman dari pembaruan apps-database)
- ⌨️ Lima global hotkey (Pause / Preview / Private / Reload / Stats) dan menu tray Fluent 14-item dengan pengalih tema System / Dark / Light
- 🌐 **23 bahasa** disertakan; English + Bahasa Indonesia diterjemahkan penuh, sisanya fallback per-key ke English

**Kustomisasi**

- Teks witty dinamis, aset Discord kustom, override per-aplikasi, timestamp per-aplikasi
- Placeholder teks: `{app_name}` • `{process_name}` • `{window_title}` • `{witty_text}`
- Dua slot tombol, validasi URL `http(s)://`, batas label 32 karakter — tombol invalid dilewati diam-diam

**Internal**

- 🔇 Silent auto-update (cadangan configurable, default mati) + auto apps-DB sync
- 🔁 Network retry, shared `HttpClient`, true hot reload untuk `config.json` / `apps.json`
- 🪵 Logging terpusat ke `%LOCALAPPDATA%\Richcord\Richcord.log`
- 🧹 Trim memori berbasis event (tanpa siklus 30-menit terjadwal), cache gambar preview FIFO 16-entri

> 🆕 **Yang berubah di v1.4.2** — setiap window dan dialog pindah ke Fluent WPF, jendela private/incognito browser terdeteksi otomatis, Custom Rich Presence bisa diedit dari tray, dan CPU/RAM idle turun (working set 78.4 → 69.3 MB, idle CPU 3.83% → 3.29%).

---

## 🎯 Aplikasi yang Didukung

76 entri process di [`apps.json`](apps.json) mencakup:

| Kategori | Aplikasi |
| :--- | :--- |
| 🎵 **Music Production** | FL Studio 2026, Ableton Live, Cubase, REAPER, Pro Tools, Studio One, Reason, Cakewalk by BandLab, Bitwig Studio |
| 🎤 **Audio Editing** | Adobe Audition, Audacity |
| 🎬 **Video Editing** | Adobe Premiere Pro, Adobe After Effects, DaVinci Resolve, Wondershare Filmora, Vegas Pro, CapCut |
| 🧊 **3D & Animasi** | Blender, Autodesk Maya, ZBrush, Substance 3D Painter |
| 🏛️ **CAD** | SketchUp, AutoCAD |
| 🎨 **Grafis & Foto** | Adobe Photoshop, Illustrator, Lightroom, GIMP, Inkscape, Affinity Studio, CorelDRAW, Krita, Clip Studio Paint, Aseprite, Photon Studio |
| 💻 **UI/UX Design** | Figma, Canva, Miro |
| 🌐 **Web Browser** | Brave, Google Chrome, Mozilla Firefox, Zen Browser, Microsoft Edge |
| 📊 **Office** | Word, Excel, PowerPoint, Notion |
| 💬 **Komunikasi** | Telegram, Slack, WhatsApp, Zoom |
| 📈 **Data** | Orange Data Mining |
| 🎮 **Game Engine** | Unity, Unreal Engine, Godot Engine, Roblox Studio |
| 🕹️ **Games** | Guild Wars 2, AION 2, World of Warcraft, OpenMW / Morrowind (Tamriel Rebuilt), osu!, Where Winds Meet |
| 🚀 **Game Launchers** | Steam, GOG GALAXY |
| 🧑‍💻 **Development** | Visual Studio Code, Cursor, Zed, OpenCode, Fork, Wireshark, WinSCP, FileZilla, PuTTY |
| 📝 **Notes & Productivity** | Obsidian, OneNote, Anki, LibreOffice, draw.io, SumatraPDF, NAPS2, Buzz |
| 🧰 **Utilities** | ShareX, JDownloader 2, qBittorrent, AOMEI Partition Assistant, Windhawk, CCleaner, Everything, WinDirStat, 7-Zip, Notepad++, HandBrake, Aegisub |
| 🍿 **Media** | VLC, MPC-HC, foobar2000, iTunes, OBS Studio, Mangayomi, MyPaint |
| 🧩 **Craft Suite** | PhotoCraft, VectorCraft, FilmCraft, LightCraft, PdfCraft, EffectCraft, DesignCraft, FigCraft, WordCraft, SoundCraft, DeckCraft, CADCraft, GridCraft, SolidCraft, MailCraft, TextureCraft, MaterialCraft, AniCraft, ArtCraft |

> 💡 Tambahkan sendiri lewat tray → **Manage Apps** → **➕ Add Custom App** (GUI) atau edit [`apps.json`](apps.json) lalu tekan `Ctrl+Alt+R`.

---

## 🖥️ Penggunaan

### ⌨️ Global Hotkey

| Shortcut | Fungsi |
| :--- | :--- |
| `Ctrl + Alt + P` | ⏸️ Pause / Resume Presence |
| `Ctrl + Alt + V` | 👀 Toggle Preview Window |
| `Ctrl + Alt + H` | 🔒 Toggle Private Mode |
| `Ctrl + Alt + R` | 🔄 Reload Config |
| `Ctrl + Alt + S` | 📊 Tampilkan Statistik Hari Ini |

### 🖱️ Menu Tray

Klik kanan ikon tray:

| Menu | Fungsi |
| :--- | :--- |
| ⚡ Quick Actions | Kelola shortcut, buka folder, edit config |
| ⏸️ Pause / 🔒 Private Mode | Toggle presence atau samarkan judul window |
| 🖱️ Mouse Energy / 🔄 Auto-Update / 🎨 Tray Animation / 📡 Telemetry | Toggle fitur |
| 🌓 Theme | Ganti tema UI: System / Dark / Light |
| 🛠️ Manage Apps | Enable/disable app, editor presence per-app, **Add Custom App** |
| ✨ Custom Rich Presence | Buat presence sendiri (teks, tombol, elapsed time, Application ID Anda) |
| 👀 Preview Window | Preview langsung presence Discord |
| 📊 Statistik | Lihat & ekspor CSV/JSON |
| 🌐 Language | Ganti di antara 23 terjemahan |
| ❓ Help & Guide | Panduan 6-topik bawaan, terlokalisasi |

### 📸 Screenshot

<p align="center">
  <table>
    <tr>
      <td><img src="https://raw.githubusercontent.com/iairu/richcord/main/assets/screenshot-1.png" width="100%"/></td>
      <td><img src="https://raw.githubusercontent.com/iairu/richcord/main/assets/screenshot-2.png" width="100%"/></td>
      <td><img src="https://raw.githubusercontent.com/iairu/richcord/main/assets/screenshot-3.png" width="100%"/></td>
    </tr>
    <tr>
      <td></td>
      <td><img src="https://raw.githubusercontent.com/iairu/richcord/main/assets/screenshot-4.png" width="100%"/></td>
      <td><img src="https://raw.githubusercontent.com/iairu/richcord/main/assets/screenshot-5.png" width="100%"/></td>
    </tr>
  </table>
</p>

---

## ⚙️ Konfigurasi

> 💡 **Lebih suka GUI** — dialog tray **Custom Rich Presence** dan **Manage Apps** mencakup semua hal di bawah. File JSON tetap didukung penuh untuk power user.

Richcord bekerja langsung tanpa file config apa pun. Edit [`config.json`](config.json) (otomatis dibuat lewat Quick Actions → **Edit config.json**) hanya jika Anda ingin Discord Application ID sendiri, teks presence kustom, atau tombol kustom.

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
      "LargeImageText": "Richcord v1.4.2",
      "SmallImageKey": "verified",
      "SmallImageText": "Powered by Richcord"
    },
    "Buttons": [
      { "Label": "GitHub", "Url": "https://github.com/iairu/richcord" }
    ]
  }
}
```

**Butuh Discord Application ID?** Ikuti [`docs/CUSTOM_APP_ID.md`](docs/CUSTOM_APP_ID.md) untuk panduan langkah-demi-langkah Discord Developer Portal (buat app, salin ID, unggah art asset).

**Override per-aplikasi** (large image, App ID per-app, tombol, timestamp) ada di [`apps.json`](apps.json) — tambahkan field `"clientId"` ke satu entri untuk berganti App ID Discord secara dinamis saat aplikasi tersebut aktif.

> Tombol butuh `http(s)://` dan label ≤32 karakter; tombol invalid dilewati diam-diam.

---

## ❓ FAQ

<details>
<summary><b>Presence tidak muncul di Discord?</b></summary>

1. Pakai **Discord Desktop** (bukan versi web).
2. Discord → Settings → Activity Privacy → aktifkan **Display current activity as a status message**.
3. Restart Discord dan Richcord.
4. Pastikan Anda tidak dalam mode **Pause**.

</details>

<details>
<summary><b>Bagaimana cara kerja Automatic Apps Database Update?</b></summary>

Saat startup Richcord mengecek apakah [`apps.json`](apps.json) Anda sudah kadaluwarsa. Jika versi baru tersedia, sebuah prompt satu-klik menawarkan untuk memperbaruinya. Custom app Anda tersimpan di `settings.json`, jadi pembaruan apps-database tidak pernah menghapusnya.

</details>

<details>
<summary><b>Bagaimana cara memperbarui Richcord?</b></summary>

Unduh `Richcord-<versi>-setup.msi` terbaru dari [Releases](https://github.com/iairu/richcord/releases/latest) lalu jalankan. Aplikasi yang sedang berjalan ditutup, diperbarui di tempat, dan pengaturan Anda tetap tersimpan.

</details>

<details>
<summary><b>Di mana file config, statistik, dan log saya?</b></summary>

```
📁 %LOCALAPPDATA%\Richcord\
├── config.json        # konfigurasi Discord RPC (opsional)
├── settings.json      # pengaturan & custom app
├── statistics.json    # statistik penggunaan
└── Richcord.log       # file log

📁 Folder instalasi (di samping Richcord.exe)
├── apps.json          # database aplikasi
├── witty.json         # teks witty
└── Languages/         # file terjemahan
```

</details>

---

## 🛡️ Keamanan

**100% open source (Apache 2.0)** — periksa setiap baris di repository ini.

Beberapa produk antivirus dapat menandai EXE sebagai false positive karena Richcord menggunakan API Windows level-rendah secara desain:

- **Global hotkey hook** (`RegisterHotKey`) — untuk 5 shortcut sistem-wide
- **Mouse hook** (`SetWindowsHookEx`) — untuk Mouse Energy Detector (dicabut penuh saat fitur mati)
- **Event hook foreground-window** — untuk deteksi per-aplikasi yang akurat
- **Socket IPC Discord** — untuk update Rich Presence
- **Kunci registry auto-start** — opt-in, dikelola dari menu tray
- **Rendering ikon tray GDI+** — untuk animasi rotasi

Verifikasi biner di [VirusTotal](https://www.virustotal.com) atau whitelist di perangkat lunak keamanan Anda.

---

## 📞 Tautan

<p align="center">
  <a href="https://github.com/iairu/richcord/issues">🐛 Laporkan Bug</a> •
  <a href="https://github.com/iairu/richcord/discussions">💬 Diskusi</a> •
  <a href="https://github.com/iairu/richcord/releases">📦 Rilis</a>
</p>

---

<p align="center">
  <sub>Dibuat dengan ❤️ oleh <a href="https://github.com/geetcr4ck">geetcr4ck</a></sub><br/>
  <sub>Richcord v1.4.2 • Lisensi Apache 2.0 • 2026</sub>
</p>

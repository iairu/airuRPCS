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

<p align="center"><b>Rich presence untuk Discord.</b></p>

<p align="center">
  <a href="https://github.com/iairu/richcord/actions/workflows/ci.yml"><img alt="Build" src="https://github.com/iairu/richcord/actions/workflows/ci.yml/badge.svg?branch=main"></a>
  <a href="https://github.com/iairu/richcord/releases"><img alt="Latest release" src="https://img.shields.io/github/v/release/iairu/richcord?include_prereleases&label=release&color=5865F2"></a>
  <img alt="Windows 10 and 11" src="https://img.shields.io/badge/platform-Windows%2010%20%7C%2011-1E1F22">
  <img alt="Built with .NET 8" src="https://img.shields.io/badge/built%20with-.NET%208%20%C2%B7%20WPF-1E1F22">
  <a href="https://github.com/iairu/richcord/stargazers"><img alt="GitHub stars" src="https://img.shields.io/github/stars/iairu/richcord?style=flat&logo=github&color=1E1F22"></a>
  <a href="LICENSE"><img alt="Apache-2.0 license" src="https://img.shields.io/badge/license-Apache--2.0-1E1F22"></a>
</p>

<p align="center">
  <a href="https://github.com/iairu/richcord/releases/latest">Unduh</a> ·
  <a href="docs/README.md">Dokumentasi</a> ·
  <a href="CHANGELOG.md">Changelog</a> ·
  <a href="PRIVACY.md">Privasi</a>
</p>

Richcord adalah aplikasi tray Windows yang menampilkan apa yang sedang Anda kerjakan sebagai status Discord. Richcord memindai PC Anda, menampilkan pratinjau setiap program sebagai kartu profil Discord, dan memasang yang Anda pilih di profil Anda. Tidak perlu konfigurasi apa pun agar langsung berfungsi.

## Fitur

- Mendeteksi aplikasi yang sedang aktif dan memperbarui presence Discord seketika, dengan sekitar 9.800 aplikasi dan game yang didukung sejak awal (game awalnya nonaktif, karena kebanyakan sudah punya presence sendiri)
- Presence Studio: pindai PC, lihat pratinjau setiap aplikasi sebagai kartu Discord, aktifkan atau matikan dengan satu klik
- Gaya cepat untuk semua aplikasi sekaligus (Witty, Focused, Minimal, Locked in, Incognito, Linus)
- Mode privat dan deteksi otomatis jendela penjelajahan privat yang menyamarkan judul jendela
- Teks presence, tombol, gambar, dan Discord Application ID milik Anda sendiri
- Statistik penggunaan dengan ekspor CSV/JSON, pintasan global yang bisa diatur, 23 bahasa
- Lokal: telemetri mati secara default ([kebijakan privasi](PRIVACY.md))

## Instalasi

- **Installer:** unduh `Richcord-<versi>-setup.msi` dari [rilis terbaru](https://github.com/iairu/richcord/releases/latest) lalu jalankan. Terpasang untuk akun Windows Anda saja, tanpa hak admin, dan memperbarui versi lama di tempat.
- **Portabel:** unduh `Richcord-v<versi>-portable.zip`, ekstrak di mana saja, lalu jalankan `Richcord.exe`.
- **PowerShell:** `irm https://raw.githubusercontent.com/iairu/richcord/main/install.ps1 | iex` mengunduh MSI terbaru, memeriksa SHA-256, lalu memasangnya. Jalankan lagi untuk memperbarui.

Presence Studio terbuka saat pertama kali dijalankan. Setelah itu Richcord berada di tray: klik kanan ikonnya untuk semua opsi, termasuk Help & Guide.

Untuk uninstall, buka Pengaturan Windows > Aplikasi > Aplikasi terpasang > Richcord > Uninstall.

## Dokumentasi

Dokumentasi lengkap tersedia dalam bahasa Inggris:

- [Fitur](docs/features.md)
- [Aplikasi yang didukung](docs/supported-apps.md)
- [Penggunaan: menu tray, pintasan, Presence Studio](docs/usage.md)
- [Konfigurasi dan file data](docs/configuration.md)
- [Discord Application ID sendiri](docs/CUSTOM_APP_ID.md)
- [FAQ dan pemecahan masalah](docs/faq.md)
- [Keamanan dan catatan antivirus](docs/security.md)
- [Build, pengujian, dan rilis](docs/building.md)
- [Arsitektur](docs/ARCHITECTURE.md) dan [lokalisasi](docs/LOCALIZATION.md)
- [Berkontribusi](CONTRIBUTING.md)

## Build dari sumber

Membutuhkan [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0).

```powershell
git clone https://github.com/iairu/richcord.git && cd richcord
dotnet build Richcord.csproj -c Release
dotnet run --project Tests
```

Lihat [docs/building.md](docs/building.md) untuk build portabel, MSI, dan proses rilis.

## Brand

Logo, warna, tipografi, dan design token ada di [brand book Richcord](brand/README.md).

## Lisensi

Apache 2.0, lihat [LICENSE](LICENSE).

<p align="center">
  <img src="brand/logos/richcord-mark.svg" width="40" alt=""/><br/>
  <sub>Berbasis <a href="https://github.com/geetcr4ck/geetRPCS">geetRPCS</a> oleh <a href="https://github.com/geetcr4ck">geetcr4ck</a>. Tidak berafiliasi dengan atau didukung oleh Discord Inc.</sub>
</p>

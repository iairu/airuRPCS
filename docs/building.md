# Building, testing and releasing

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- Windows 10 or 11 to run the app. It also builds on Linux and macOS with `-p:EnableWindowsTargeting=true`.

## Build

```powershell
git clone https://github.com/iairu/richcord.git
cd richcord
dotnet build Richcord.csproj -c Release
```

Portable single-file executable, as published in releases:

```powershell
dotnet publish Richcord.csproj -c Release -r win-x64 -p:PublishSingleFile=true -p:SelfContained=true --output publish/portable
```

The MSI is built by `installer/build_msi.py` from the publish output. It needs the `msitools` and `wixl` packages (Linux), which is how the release workflow builds it:

```bash
python3 installer/build_msi.py --publish publish-out --out dist/Richcord-<version>-setup.msi --version <version>
```

## Tests

```powershell
dotnet run --project Tests
```

`Tests/` is a dependency-free console runner. It checks `apps.json` integrity, Application ID rules, the telemetry default, language-file parity with `en.json`, and more. It ends with `ALL TESTS PASSED`. CI (`.github/workflows/ci.yml`) builds the solution, runs the tests and checks that relative Markdown links resolve on every push to `main` and every pull request.

## Releasing

1. Bump `<Version>` (and `AssemblyVersion`, `FileVersion`) in `Richcord.csproj`.
2. Add a `## vX.Y.Z — Title` section to [CHANGELOG.md](../CHANGELOG.md). Optionally write release notes in `.github/release-notes/vX.Y.Z.md`; without that file the changelog section is used.
3. Push to `main`.

Once CI passes on `main`, `.github/workflows/release.yml` publishes the app, builds the MSI, the portable zip and `checksums-vX.Y.Z.txt`, and creates the GitHub release `vX.Y.Z`. Pushes that keep the same version publish nothing.

To change a release that is already published, edit its CHANGELOG heading or `.github/release-notes/vX.Y.Z.md` on `main`. `.github/workflows/sync-releases.yml` then updates the release title and notes to match, and renames old `geetRPCS-*` or `airuRPCS-*` downloads to `Richcord-*`.

## More

- [Architecture](ARCHITECTURE.md)
- [Localization](LOCALIZATION.md)
- [Contributing](../CONTRIBUTING.md)

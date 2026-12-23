# Richcord installer / updater: rich presence for Discord.
#   irm https://raw.githubusercontent.com/iairu/richcord/main/install.ps1 | iex
# Downloads the latest Richcord MSI from GitHub Releases, checks its SHA-256
# against the release's checksums file, and installs it for the current user
# (no admin rights). Running it again updates in place; settings are kept.

function Install-Richcord {
    [CmdletBinding()]
    param([switch]$Silent)

    $ErrorActionPreference = 'Stop'
    $repo = 'iairu/richcord'
    [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12

    Write-Host ''
    Write-Host '  Richcord - rich presence for Discord' -ForegroundColor Cyan
    Write-Host ''

    Write-Host '[1/4] Finding the latest release...'
    $release = Invoke-RestMethod "https://api.github.com/repos/$repo/releases/latest" -Headers @{ 'User-Agent' = 'Richcord-installer' }
    $msi = $release.assets | Where-Object { $_.name -like 'Richcord-*-setup.msi' } | Select-Object -First 1
    $sums = $release.assets | Where-Object { $_.name -like 'checksums-*.txt' } | Select-Object -First 1
    if (-not $msi) { throw "No Richcord MSI found in release $($release.tag_name)." }
    Write-Host "      $($release.tag_name): $($msi.name)"

    $dir = Join-Path $env:TEMP "Richcord_install_$(Get-Random)"
    New-Item -ItemType Directory -Path $dir | Out-Null
    try {
        $msiPath = Join-Path $dir $msi.name
        Write-Host '[2/4] Downloading...'
        Invoke-WebRequest $msi.browser_download_url -OutFile $msiPath -UseBasicParsing

        Write-Host '[3/4] Verifying checksum...'
        if ($sums) {
            $text = (Invoke-WebRequest $sums.browser_download_url -UseBasicParsing).Content
            if ($text -is [byte[]]) { $text = [Text.Encoding]::UTF8.GetString($text) }
            $line = ($text -split "`n") | Where-Object { $_ -match "^([0-9a-fA-F]{64})\s+\*?$([regex]::Escape($msi.name))\s*$" } | Select-Object -First 1
            if (-not $line) { throw "$($msi.name) is not listed in $($sums.name)." }
            $expected = $Matches[1].ToLower()
            $actual = (Get-FileHash $msiPath -Algorithm SHA256).Hash.ToLower()
            if ($actual -ne $expected) { throw "Checksum mismatch for $($msi.name): the download is corrupt or was tampered with." }
            Write-Host '      OK'
        } else {
            Write-Warning 'This release has no checksums file; skipping verification.'
        }

        Write-Host '[4/4] Installing...'
        $args = @('/i', "`"$msiPath`"")
        if ($Silent) { $args += @('/qn', '/norestart') } else { $args += '/passive' }
        $p = Start-Process msiexec.exe -ArgumentList $args -Wait -PassThru
        if ($p.ExitCode -ne 0 -and $p.ExitCode -ne 3010) { throw "The installer exited with code $($p.ExitCode)." }
    }
    finally {
        Remove-Item $dir -Recurse -Force -ErrorAction SilentlyContinue
    }

    Write-Host ''
    Write-Host '  Richcord is installed. Find it in the Start menu or the system tray.' -ForegroundColor Green
    Write-Host ''
}

Install-Richcord

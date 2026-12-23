# Richcord uninstaller.
#   irm https://raw.githubusercontent.com/iairu/richcord/main/uninstall.ps1 | iex
# Removes the installed Richcord MSI (and an older geetRPCS/airuRPCS install of
# it, which shares the same upgrade code). Your settings and statistics in
# %LOCALAPPDATA%\Richcord are kept unless you choose to delete them.

function Uninstall-Richcord {
    $upgradeCode = '{8E0C1C9A-3F5B-4C51-9C1E-4A7B2D6E9F10}'

    Write-Host ''
    Write-Host '  Richcord uninstaller' -ForegroundColor Red
    Write-Host ''

    Get-Process -Name 'Richcord', 'geetRPCS' -ErrorAction SilentlyContinue | Stop-Process -Force

    $installer = New-Object -ComObject WindowsInstaller.Installer
    $products = @($installer.GetType().InvokeMember('RelatedProducts', 'GetProperty', $null, $installer, @($upgradeCode)))
    if ($products.Count -eq 0) {
        Write-Host '  Richcord is not installed.' -ForegroundColor Yellow
    }
    foreach ($code in $products) {
        Write-Host "  Removing $code..."
        $p = Start-Process msiexec.exe -ArgumentList @('/x', $code, '/passive', '/norestart') -Wait -PassThru
        if ($p.ExitCode -ne 0 -and $p.ExitCode -ne 3010) { Write-Warning "msiexec exited with code $($p.ExitCode)." }
    }

    # Leftover startup entries from any version.
    foreach ($name in 'Richcord', 'geetRPCS') {
        Remove-ItemProperty -Path 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run' -Name $name -ErrorAction SilentlyContinue
    }

    $data = Join-Path $env:LOCALAPPDATA 'Richcord'
    if (Test-Path $data) {
        $answer = Read-Host "  Also delete your settings and statistics in $data? (y/N)"
        if ($answer -match '^(y|yes)$') {
            Remove-Item $data -Recurse -Force
            Write-Host '  Deleted.'
        }
    }

    Write-Host ''
    Write-Host '  Richcord has been removed.' -ForegroundColor Green
    Write-Host ''
}

Uninstall-Richcord

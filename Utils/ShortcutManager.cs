using System;
using System.Diagnostics;
using System.IO;
using Richcord.Services;

namespace Richcord.Utils
{
    public static class ShortcutManager
    {
        private static readonly string AppName = "Richcord";
        // Shortcuts made before the rename are still found and removed.
        private static readonly string LegacyName = "geetRPCS";
        private static string DesktopDir => Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        private static string StartMenuDir(string name) => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\Windows\Start Menu\Programs", name);
        private static readonly string ExePath = Environment.ProcessPath!;
        private static readonly string WorkingDir = Path.GetDirectoryName(ExePath) ?? "";
 
        // Check if desktop shortcut exists
        public static bool IsDesktopShortcutExists()
        {
            return File.Exists(Path.Combine(DesktopDir, $"{AppName}.lnk"))
                || File.Exists(Path.Combine(DesktopDir, $"{LegacyName}.lnk"));
        }

        // Check if start menu shortcut exists
        public static bool IsStartMenuShortcutExists()
        {
            return File.Exists(Path.Combine(StartMenuDir(AppName), $"{AppName}.lnk"))
                || File.Exists(Path.Combine(StartMenuDir(LegacyName), $"{LegacyName}.lnk"));
        }

        // Create desktop shortcut using PowerShell
        public static void CreateDesktopShortcut()
        {
            try
            {
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string shortcutPath = Path.Combine(desktopPath, $"{AppName}.lnk");

                // Remove existing shortcut if any
                if (File.Exists(shortcutPath))
                {
                    File.Delete(shortcutPath);
                }

                string legacy = Path.Combine(DesktopDir, $"{LegacyName}.lnk");
                if (File.Exists(legacy)) File.Delete(legacy);

                // Create shortcut using PowerShell
                CreateShortcutViaPowerShell(shortcutPath, ExePath, WorkingDir);

                LogService.Log($"Desktop shortcut created: {shortcutPath}", "INFO");
            }
            catch (Exception ex)
            {
                LogService.Log($"Failed to create desktop shortcut: {ex.Message}", "ERROR");
                throw;
            }
        }

        // Create start menu shortcut using PowerShell
        public static void CreateStartMenuShortcut()
        {
            try
            {
                string startMenuPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    @"Microsoft\Windows\Start Menu\Programs",
                    AppName
                );
                
                // Create folder if it doesn't exist
                if (!Directory.Exists(startMenuPath))
                {
                    Directory.CreateDirectory(startMenuPath);
                }

                string shortcutPath = Path.Combine(startMenuPath, $"{AppName}.lnk");

                // Remove existing shortcut if any
                if (File.Exists(shortcutPath))
                {
                    File.Delete(shortcutPath);
                }

                // Create shortcut using PowerShell
                CreateShortcutViaPowerShell(shortcutPath, ExePath, WorkingDir);

                LogService.Log($"Start Menu shortcut created: {shortcutPath}", "INFO");
            }
            catch (Exception ex)
            {
                LogService.Log($"Failed to create Start Menu shortcut: {ex.Message}", "ERROR");
                throw;
            }
        }
        
        // Remove desktop shortcut
        public static void RemoveDesktopShortcut()
        {
            try
            {
                foreach (string name in new[] { AppName, LegacyName })
                {
                    string shortcutPath = Path.Combine(DesktopDir, $"{name}.lnk");
                    if (File.Exists(shortcutPath))
                    {
                        File.Delete(shortcutPath);
                        LogService.Log($"Desktop shortcut removed: {shortcutPath}", "INFO");
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.Log($"Failed to remove desktop shortcut: {ex.Message}", "ERROR");
                throw;
            }
        }

        // Remove start menu shortcut
        public static void RemoveStartMenuShortcut()
        {
            try
            {
                foreach (string name in new[] { AppName, LegacyName })
                {
                    string startMenuPath = StartMenuDir(name);
                    string shortcutPath = Path.Combine(startMenuPath, $"{name}.lnk");
                    if (File.Exists(shortcutPath))
                    {
                        File.Delete(shortcutPath);
                        LogService.Log($"Start Menu shortcut removed: {shortcutPath}", "INFO");
                    }
                    // Remove folder if empty
                    if (Directory.Exists(startMenuPath) && Directory.GetFileSystemEntries(startMenuPath).Length == 0)
                        Directory.Delete(startMenuPath);
                }
            }
            catch (Exception ex)
            {
                LogService.Log($"Failed to remove Start Menu shortcut: {ex.Message}", "ERROR");
                throw;
            }
        }

        // Refresh icon cache to make shortcuts appear immediately
        public static void RefreshIconCache()
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "ie4uinit.exe",
                    Arguments = "-show",
                    CreateNoWindow = true,
                    UseShellExecute = false
                });
            }
            catch
            {
                // Ignore errors, not critical
            }
        }

        // Create shortcut using PowerShell
        private static void CreateShortcutViaPowerShell(string shortcutPath, string targetPath, string workingDir)
        {
            // Escape paths for PowerShell
            string escapedShortcutPath = shortcutPath.Replace("'", "''");
            string escapedTargetPath = targetPath.Replace("'", "''");
            string escapedWorkingDir = workingDir.Replace("'", "''");

            string psCommand = $@"
$WshShell = New-Object -ComObject WScript.Shell
$Shortcut = $WshShell.CreateShortcut('{escapedShortcutPath}')
$Shortcut.TargetPath = '{escapedTargetPath}'
$Shortcut.WorkingDirectory = '{escapedWorkingDir}'
$Shortcut.IconLocation = '{escapedTargetPath},0'
$Shortcut.Description = '{AppName} - Rich presence for Discord'
$Shortcut.Save()
";

            var psi = new ProcessStartInfo
            {
                FileName = "powershell.exe",
                Arguments = $"-NoProfile -Command {psCommand}",
                CreateNoWindow = true,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };

            using (var process = Process.Start(psi))
            {
                if (process != null)
                {
                    process.WaitForExit(5000); // 5 second timeout
                    if (process.ExitCode != 0)
                    {
                        string error = process.StandardError.ReadToEnd();
                        throw new Exception($"PowerShell shortcut creation failed: {error}");
                    }
                }
            }
        }
    }
}

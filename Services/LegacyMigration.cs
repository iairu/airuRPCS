/**
 * Richcord - Legacy migration
 * Earlier builds were named geetRPCS: their data folder was
 * %LOCALAPPDATA%\geetRPCS, their program file geetRPCS.exe and their
 * Windows startup entry "geetRPCS". On the first start of Richcord this
 * copies the user's files into %LOCALAPPDATA%\Richcord and re-points an
 * enabled startup entry at Richcord.exe, so nothing is lost or left
 * pointing at a deleted file. The old folder is left in place (it may hold
 * logs the user wants), never deleted.
 */
/*
 * Copyright (c) 2026 geetcr4ck
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 */

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Win32;

namespace Richcord.Services
{
    internal static class LegacyMigration
    {
        /// <summary>The name this app had before it became Richcord.</summary>
        internal const string LegacyName = "geetRPCS";
        /// <summary>Single-instance mutex of the legacy app.</summary>
        internal const string LegacyMutex = LegacyName + "-v1-SingleInstance";

        /// <summary>User files carried over. Shipped files (apps.json, the exe,
        /// languages), caches, logs and the session marker stay behind.</summary>
        internal static readonly string[] CarriedFiles =
        {
            "settings.json", "config.json", "statistics.json", ".telemetry", "telemetry.log",
        };

        private static readonly List<string> _notes = new List<string>();

        /// <summary>What happened, for the log (LogService is not running yet when Run is called).</summary>
        public static IReadOnlyList<string> Notes => _notes;

        /// <summary>Copies the legacy data folder's user files into the new one.
        /// Call before anything reads settings. Never throws.</summary>
        public static void MigrateData(string newDataDir)
        {
            try
            {
                string legacyDir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), LegacyName);
                foreach (string f in Plan(legacyDir, newDataDir, File.Exists))
                {
                    try
                    {
                        Directory.CreateDirectory(newDataDir);
                        File.Copy(Path.Combine(legacyDir, f), Path.Combine(newDataDir, f), overwrite: false);
                        _notes.Add($"Carried {f} over from {legacyDir}");
                    }
                    catch (Exception ex) { _notes.Add($"Could not carry {f} over: {ex.Message}"); }
                }
            }
            catch (Exception ex) { _notes.Add($"Data migration skipped: {ex.Message}"); }
        }

        /// <summary>The files to copy: present in the legacy folder and not yet in
        /// the new one. Pure, so it is testable.</summary>
        internal static IEnumerable<string> Plan(string legacyDir, string newDir, Func<string, bool> exists)
        {
            if (string.IsNullOrEmpty(legacyDir) || string.IsNullOrEmpty(newDir)) return Array.Empty<string>();
            if (string.Equals(Path.GetFullPath(legacyDir).TrimEnd('\\', '/'), Path.GetFullPath(newDir).TrimEnd('\\', '/'),
                    StringComparison.OrdinalIgnoreCase)) return Array.Empty<string>();
            return CarriedFiles.Where(f => exists(Path.Combine(legacyDir, f)) && !exists(Path.Combine(newDir, f))).ToList();
        }

        /// <summary>Replaces a legacy "geetRPCS" startup entry with one for this
        /// exe, keeping the user's choice: an entry Windows had disabled is
        /// removed, not re-enabled. Never throws.</summary>
        public static void MigrateStartupEntry(string newName, string exePath)
        {
            const string RunKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";
            const string ApprovedKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run";
            try
            {
                using var run = Registry.CurrentUser.OpenSubKey(RunKey, true);
                if (run?.GetValue(LegacyName) == null) return;
                bool disabled;
                using (var approved = Registry.CurrentUser.OpenSubKey(ApprovedKey, true))
                {
                    disabled = StartupTask.IsDisabledByWindows(approved?.GetValue(LegacyName) as byte[]);
                    approved?.DeleteValue(LegacyName, false);
                }
                run.DeleteValue(LegacyName, false);
                if (!disabled && run.GetValue(newName) == null && !string.IsNullOrEmpty(exePath))
                {
                    run.SetValue(newName, $"\"{Path.GetFullPath(exePath)}\"");
                    _notes.Add($"Startup entry moved from {LegacyName} to {newName} ({exePath})");
                }
                else
                {
                    _notes.Add($"Removed the old {LegacyName} startup entry ({(disabled ? "it was disabled in Windows" : "already set up")})");
                }
            }
            catch (Exception ex) { _notes.Add($"Startup entry migration skipped: {ex.Message}"); }
        }
    }
}

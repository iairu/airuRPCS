/**
 * Richcord - Startup Service
 * Manages application startup and registration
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
using Microsoft.Win32;
using System;
using System.IO;
using System.Runtime.Versioning;
using System.Windows.Forms;
using Richcord.Models;
namespace Richcord.Services
{
    [SupportedOSPlatform("windows")]
    internal static class StartupTask
    {
        private const string REG_KEY = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";
        internal const string AppName = "Richcord";
        private const string APP_NAME = AppName;
        // Windows Settings → Startup apps and Task Manager's Startup tab don't
        // delete the Run value; they mark it disabled here instead.
        private const string APPROVED_KEY = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run";
        public static void Enable(bool on = true)
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(REG_KEY, true);
                if (on)
                {
                    string exePath = Application.ExecutablePath;
                    if (!IsValidExecutablePath(exePath, out string errorMessage))
                    {
                        throw new InvalidOperationException(errorMessage);
                    }
                    string normalizedPath = Path.GetFullPath(exePath);
                    try
                    {
                        var logMethod = typeof(Program).GetMethod("Log",
                            System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
                        logMethod?.Invoke(null, new object[] {
                            $"Enabling startup with path: {normalizedPath}",
                            "INFO",
                            "StartupTask"
                        });
                    }
                    catch { /* Logging is optional */ }
                    key?.SetValue(APP_NAME, $"\"{normalizedPath}\"");
                    // Clear a "disabled" mark left by Settings/Task Manager, or
                    // turning it on here would have no effect.
                    ClearApproval();
                }
                else
                {
                    key?.DeleteValue(APP_NAME, false);
                    ClearApproval();
                    try
                    {
                        var logMethod = typeof(Program).GetMethod("Log",
                            System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
                        logMethod?.Invoke(null, new object[] {
                            "Disabled startup",
                            "INFO",
                            "StartupTask"
                        });
                    }
                    catch { /* Logging is optional */ }
                }
            }
            catch (Exception ex)
            {
                UI.Modern.MessageDialog.ShowError($"{LanguageManager.Current.ErrorStartupFailed}\n{ex.Message}",
                    LanguageManager.Current.AppName);
                throw; // Re-throw to let caller handle if needed
            }
        }
        /// <summary>True when Windows will actually start Richcord at sign-in: the
        /// Run entry exists and Settings / Task Manager haven't disabled it.</summary>
        public static bool IsEnabled()
        {
            using var key = Registry.CurrentUser.OpenSubKey(REG_KEY);
            if (key?.GetValue(APP_NAME) == null) return false;
            try
            {
                using var approved = Registry.CurrentUser.OpenSubKey(APPROVED_KEY);
                return !IsDisabledByWindows(approved?.GetValue(APP_NAME) as byte[]);
            }
            catch { return true; }
        }

        /// <summary>StartupApproved values start with 0x02/0x06 when enabled and
        /// 0x03/0x07 when the user disabled the entry (low bit set). A missing
        /// value means enabled.</summary>
        internal static bool IsDisabledByWindows(byte[] approvedValue)
            => approvedValue != null && approvedValue.Length > 0 && (approvedValue[0] & 1) == 1;

        private static void ClearApproval()
        {
            try
            {
                using var approved = Registry.CurrentUser.OpenSubKey(APPROVED_KEY, true);
                approved?.DeleteValue(APP_NAME, false);
            }
            catch { /* optional: only matters if Windows marked it disabled */ }
        }
        private static bool IsValidExecutablePath(string path, out string errorMessage)
        {
            errorMessage = null;
            if (string.IsNullOrWhiteSpace(path))
            {
                errorMessage = LanguageManager.Current.ErrorStartupPathEmpty;
                return false;
            }
            if (!File.Exists(path))
            {
                errorMessage = $"{LanguageManager.Current.ErrorStartupFileNotFound}\n{path}";
                return false;
            }
            if (!Path.IsPathRooted(path))
            {
                errorMessage = LanguageManager.Current.ErrorStartupPathNotAbsolute;
                return false;
            }
            string tempPath = Path.GetTempPath();
            string normalizedPath = Path.GetFullPath(path);
            string normalizedTemp = Path.GetFullPath(tempPath);
            if (normalizedPath.StartsWith(normalizedTemp, StringComparison.OrdinalIgnoreCase))
            {
                errorMessage = LanguageManager.Current.ErrorStartupTempPath;
                return false;
            }
            return true;
        }
    }
}

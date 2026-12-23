/**
 * Richcord - UI-thread error guard
 * Logs an exception that escaped a click handler, window or menu action on
 * the WPF or WinForms UI thread, and lets the app keep running. Logging is
 * rate-limited so an error that repeats in a loop cannot flood the log.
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

namespace Richcord.Services
{
    internal static class UiErrorGuard
    {
        internal const int MaxDetailedPerMinute = 10;

        private static readonly object _lock = new object();
        private static DateTime _windowStart = DateTime.MinValue;
        private static int _inWindow;
        private static int _suppressed;
        private static int _total;

        /// <summary>Total UI-thread errors survived this session.</summary>
        public static int Total { get { lock (_lock) return _total; } }

        /// <summary>Logs the exception and returns true (= handled, keep running).</summary>
        public static bool Report(string what, Exception ex) => Report(what, ex, DateTime.UtcNow);

        internal static bool Report(string what, Exception ex, DateTime now)
        {
            bool detailed;
            int suppressed = 0;
            lock (_lock)
            {
                _total++;
                if (now - _windowStart >= TimeSpan.FromMinutes(1))
                {
                    suppressed = _suppressed;
                    _windowStart = now;
                    _inWindow = 0;
                    _suppressed = 0;
                }
                detailed = ++_inWindow <= MaxDetailedPerMinute;
                if (!detailed) _suppressed++;
            }
            try
            {
                if (suppressed > 0)
                    LogService.Log($"{suppressed} more UI errors in the previous minute were not logged in detail", "WARN", "Fatal");
                if (detailed)
                    LogService.Log($"{what} (app kept running): {ex}", "ERROR", "Fatal");
            }
            catch { }
            return true;
        }

        /// <summary>Test hook.</summary>
        internal static void Reset()
        {
            lock (_lock) { _windowStart = DateTime.MinValue; _inWindow = _suppressed = _total = 0; }
        }
    }
}

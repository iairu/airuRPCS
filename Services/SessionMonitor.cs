/**
 * Richcord - Session monitor (why did the app stop?)
 * Leaves a small "session.json" marker while the app runs and refreshes it
 * once a minute. A clean exit records its reason and removes the marker, so
 * a marker found at the next start means the previous run ended without
 * going through shutdown: a crash, a forced kill (Task Manager, an
 * installer, an updater) or Windows stopping it. That run is then reported
 * in Richcord.log with its last sign of life and any Windows error-log
 * entries for the process (native crashes never reach .NET handlers).
 *
 * The heartbeat also logs memory and GDI/USER handle counts every 30
 * minutes: a slow handle leak is a classic way for a tray app to die.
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
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Richcord.Services
{
    internal static class SessionMonitor
    {
        private const int HeartbeatMs = 60_000;
        private const int ResourceLogEveryBeats = 30;
        private const int GdiWarnThreshold = 7_000;   // Windows' per-process limit is 10,000
        private const int UserWarnThreshold = 7_000;

        private static readonly object _lock = new object();
        private static Timer _timer;
        private static string _path;
        private static DateTime _started;
        private static int _beats;
        private static string _exitReason;
        private static bool _ended;

        internal sealed class Marker
        {
            public int Pid { get; set; }
            public string Version { get; set; }
            public DateTime Started { get; set; }
            public DateTime LastAlive { get; set; }
        }

        /// <summary>Call once at startup, after LogService is initialized.</summary>
        public static void Start(string dataDir, string version)
        {
            try
            {
                _path = Path.Combine(dataDir, "session.json");
                _started = DateTime.Now;
                var previous = ReadMarker(_path);
                if (previous != null) ReportUnexpectedEnd(previous);
                WriteMarker();
                _timer = new Timer(_ => Heartbeat(), null, HeartbeatMs, HeartbeatMs);
                LogService.Log($"Session started (pid {Environment.ProcessId}, v{version}, {Environment.OSVersion}, " +
                               $"{(Environment.Is64BitProcess ? "x64" : "x86")}, DPI-aware process)", "INFO", "Session");
            }
            catch (Exception ex)
            {
                LogService.Log($"Session monitor start failed: {ex.Message}", "WARN", "Session");
            }
        }

        /// <summary>Remembers why the app is about to exit (logged at shutdown).
        /// The first reason wins: "Windows is shutting down" is not overwritten
        /// by the generic exit that follows it.</summary>
        public static void SetExitReason(string reason)
        {
            lock (_lock) { _exitReason ??= reason; }
        }

        /// <summary>Clean shutdown: logs the reason and removes the marker.</summary>
        public static void End()
        {
            lock (_lock)
            {
                if (_ended) return;
                _ended = true;
            }
            try
            {
                _timer?.Dispose();
                _timer = null;
                var up = DateTime.Now - _started;
                LogService.Log($"Session ended normally after {Format(up)}: {_exitReason ?? "exit requested"}", "INFO", "Session");
                if (_path != null && File.Exists(_path)) File.Delete(_path);
            }
            catch { }
            LogService.FlushNow();
        }

        /// <summary>Logs a fatal error and flushes, for the last-chance handlers.</summary>
        public static void RecordFatal(string what, object exception)
        {
            try
            {
                LogService.Log($"{what}: {exception}", "ERROR", "Fatal");
                LogService.Log($"Resources at failure: {ResourceSummary()}", "ERROR", "Fatal");
            }
            catch { }
            LogService.FlushNow();
        }

        // ------------------------------------------------------------------
        private static void Heartbeat()
        {
            try
            {
                WriteMarker();
                if (++_beats % ResourceLogEveryBeats != 0) return;
                GetHandleCounts(out int gdi, out int user);
                bool high = gdi > GdiWarnThreshold || user > UserWarnThreshold;
                LogService.Log($"Health after {Format(DateTime.Now - _started)}: {ResourceSummary()}",
                    high ? "WARN" : "INFO", "Session");
            }
            catch { /* never let the heartbeat take the app down */ }
        }

        private static void WriteMarker()
        {
            if (_path == null) return;
            var m = new Marker
            {
                Pid = Environment.ProcessId,
                Version = Utils.AppVersion.VersionText,
                Started = _started,
                LastAlive = DateTime.Now,
            };
            string tmp = _path + ".tmp";
            File.WriteAllText(tmp, JsonSerializer.Serialize(m));
            File.Move(tmp, _path, overwrite: true);
        }

        internal static Marker ReadMarker(string path)
        {
            try
            {
                if (!File.Exists(path)) return null;
                return JsonSerializer.Deserialize<Marker>(File.ReadAllText(path));
            }
            catch { return null; }
        }

        private static void ReportUnexpectedEnd(Marker previous)
        {
            LogService.Log(
                $"The previous session (pid {previous.Pid}, v{previous.Version}, started {previous.Started:yyyy-MM-dd HH:mm:ss}) " +
                $"did not shut down normally. Last sign of life: {previous.LastAlive:yyyy-MM-dd HH:mm:ss} " +
                "(it stopped within a minute after that). Cause: crash, forced kill, or Windows ending the process. " +
                "Look for \"[Fatal]\" lines above for .NET crashes; Windows error-log entries follow if any.",
                "WARN", "Session");
            // Off the startup path: wevtutil can take a moment.
            var since = previous.Started;
            Task.Run(() => LogWindowsCrashEvents(since));
        }

        /// <summary>Copies Windows Application-log crash entries for Richcord.exe
        /// (".NET Runtime" 1026, "Application Error" 1000, "Application Hang"
        /// 1002, Windows Error Reporting 1001) since the previous start.</summary>
        private static void LogWindowsCrashEvents(DateTime since)
        {
            try
            {
                long ms = (long)Math.Max(60_000, Math.Min((DateTime.Now - since).TotalMilliseconds + 60_000, 30L * 24 * 3600 * 1000));
                string query = "*[System[(Provider[@Name='.NET Runtime'] or Provider[@Name='Application Error'] or " +
                               "Provider[@Name='Application Hang'] or Provider[@Name='Windows Error Reporting']) and " +
                               $"TimeCreated[timediff(@SystemTime) <= {ms}]]]";
                var psi = new ProcessStartInfo("wevtutil.exe")
                {
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    StandardOutputEncoding = Encoding.UTF8,
                };
                foreach (var a in new[] { "qe", "Application", "/q:" + query, "/f:text", "/rd:true", "/c:30" })
                    psi.ArgumentList.Add(a);
                using var p = Process.Start(psi);
                if (p == null) return;
                string output = p.StandardOutput.ReadToEnd();
                p.WaitForExit(10_000);

                int found = 0;
                foreach (string evt in output.Split(new[] { "Event[" }, StringSplitOptions.RemoveEmptyEntries))
                {
                    if (evt.IndexOf("Richcord", StringComparison.OrdinalIgnoreCase) < 0) continue;
                    string text = evt.Trim();
                    if (text.Length > 4000) text = text.Substring(0, 4000) + " …";
                    LogService.Log("Windows event log entry for the previous session:\n" + text, "WARN", "Session");
                    if (++found >= 5) break;
                }
                if (found == 0)
                    LogService.Log("No Windows crash entries for Richcord.exe since the previous start " +
                                   "(points to a forced kill or a shutdown rather than a crash).", "INFO", "Session");
            }
            catch (Exception ex)
            {
                LogService.Log($"Could not read the Windows event log: {ex.Message}", "DEBUG", "Session");
            }
        }

        // ------------------------------------------------------------------
        internal static string ResourceSummary()
        {
            try
            {
                using var me = Process.GetCurrentProcess();
                GetHandleCounts(out int gdi, out int user);
                return $"working set {me.WorkingSet64 / (1024 * 1024)} MB, private {me.PrivateMemorySize64 / (1024 * 1024)} MB, " +
                       $"managed {GC.GetTotalMemory(false) / (1024 * 1024)} MB, handles {me.HandleCount}, GDI {gdi}, USER {user}, threads {me.Threads.Count}";
            }
            catch (Exception ex) { return $"unavailable ({ex.Message})"; }
        }

        private static void GetHandleCounts(out int gdi, out int user)
        {
            gdi = user = -1;
            try
            {
                IntPtr h = Process.GetCurrentProcess().Handle;
                gdi = (int)GetGuiResources(h, 0);
                user = (int)GetGuiResources(h, 1);
            }
            catch { }
        }

        internal static string Format(TimeSpan t)
            => t.TotalHours >= 1 ? $"{(int)t.TotalHours}h {t.Minutes}m" : t.TotalMinutes >= 1 ? $"{t.Minutes}m {t.Seconds}s" : $"{t.Seconds}s";

        [DllImport("user32.dll")]
        private static extern uint GetGuiResources(IntPtr hProcess, uint uiFlags);
    }
}

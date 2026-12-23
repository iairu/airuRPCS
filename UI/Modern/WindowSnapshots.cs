/**
 * Richcord - Window snapshots
 * `Richcord.exe --snapshot <folder>` opens every window with sample data, in
 * the dark and then the light theme, and saves each as a PNG
 * (<window>-<theme>.png), then exits. CI runs it on Windows and uploads the
 * images, so a visual change can be reviewed without a Windows machine.
 * Sample data only: nothing is saved and Discord is never contacted.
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
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Richcord.Models;
using Richcord.Services;

namespace Richcord.UI.Modern
{
    internal static class WindowSnapshots
    {
        public static int Run(string outDir)
        {
            Directory.CreateDirectory(outDir);
            var report = new StringBuilder();
            int failures = 0;
            foreach (string theme in new[] { "Dark", "Light" })
            {
                WpfHost.ApplyThemeMode(theme);
                foreach (var (name, make) in Windows())
                {
                    string file = Path.Combine(outDir, $"{name}-{theme.ToLowerInvariant()}.png");
                    try
                    {
                        Window w = make();
                        Capture(w, file);
                        report.AppendLine($"OK    {name} {theme} {w.ActualWidth:0}x{w.ActualHeight:0}");
                        try { w.Close(); } catch { }
                    }
                    catch (Exception ex)
                    {
                        failures++;
                        report.AppendLine($"FAIL  {name} {theme}: {ex}");
                    }
                }
            }
            File.WriteAllText(Path.Combine(outDir, "report.txt"), report.ToString());
            Console.WriteLine(report.ToString());
            return failures;
        }

        private static IEnumerable<(string, Func<Window>)> Windows()
        {
            var config = AppCoordinator.GetDefaultConfig();
            var apps = AppConfigManager.Apps ?? new List<AppConfig>();
            yield return ("presence-studio", () => new PresenceStudioWindow(new SampleStudioHost(config, apps)));
            yield return ("presence-studio-wide", () => new PresenceStudioWindow(new SampleStudioHost(config, apps)) { Width = 1680 });
            yield return ("presence-studio-first-run", () => new PresenceStudioWindow(new SampleStudioHost(config, apps), firstRun: true));
            yield return ("manage-apps", () => new ManageAppsWindow(apps,
                new HashSet<string>(apps.Skip(2).Take(3).Select(a => a.Process), StringComparer.OrdinalIgnoreCase),
                new Dictionary<string, AppOverrideConfig>(), new HashSet<string>(), (_, __) => { }, (_, __) => { }, _ => { }, _ => { }));
            yield return ("add-custom-app", () => new AddCustomAppWindow(apps.Select(a => a.Process).ToList()));
            yield return ("custom-presence", () => new CustomRichPresenceWindow(config));
            yield return ("presence-preview", () => new PresencePreviewWindow(config.Discord?.ApplicationId));
            yield return ("keyboard-shortcuts", () => new HotkeyManagerWindow(new SampleHotkeyHost()));
            yield return ("statistics", () =>
            {
                var w = new StatisticsWindow();
                var vm = new StatisticsViewModel { Title = LanguageManager.Current.StatsTodayTitle, EmptyMessage = LanguageManager.Current.StatsNoDataToday };
                int rank = 1;
                foreach (var (n, t) in new[] { ("Visual Studio Code", "3h 12m"), ("Guild Wars 2", "1h 48m"), ("Spotify", "1h 05m"), ("Firefox", "42m"), ("Blender", "18m") })
                    vm.Rows.Add(new StatsRow { Rank = rank++, AppName = n, TimeText = t });
                vm.Totals.Add($"{LanguageManager.Current.StatsTotal} 7h 05m");
                w.LoadView(vm);
                return w;
            });
            yield return ("guide", () => new GuideWindow());
            yield return ("update-available", () => UpdateDialog.CreateEnhanced(new UpdateChecker.GitHubRelease
            {
                TagName = "v9.9.9", Name = "Richcord v9.9.9 — Sample release", PublishedAt = DateTime.Today,
                HtmlUrl = "https://github.com/iairu/richcord/releases",
                Body = "## What changed\n- **Presence Studio** got faster.\n- New quick styles.\n- Fixed a crash when Discord restarts.",
                Assets = new List<UpdateChecker.GitHubAsset> { new UpdateChecker.GitHubAsset { Name = "Richcord-v9.9.9-portable.zip", Size = 52_000_000 } }
            }));
            yield return ("update-apps", () => UpdateDialog.CreateApps("1.4.7"));
            yield return ("up-to-date", () => UpdateDialog.CreateUpToDate());
            yield return ("message-info", () => new MessageDialog(LanguageManager.Current.MsgPresenceSaved ?? "Custom Rich Presence saved.", LanguageManager.Current.AppName, confirm: false));
            yield return ("message-confirm", () => new MessageDialog("Remove all custom apps? Their presences are deleted too.", LanguageManager.Current.AppName, confirm: true));
        }

        private static void Capture(Window w, string file)
        {
            w.WindowStartupLocation = WindowStartupLocation.Manual;
            w.Left = 0; w.Top = 0;
            w.ShowActivated = false;
            w.Show();
            Pump(TimeSpan.FromMilliseconds(1500)); // layout, async loads, first render
            var root = (FrameworkElement)VisualTreeHelper.GetChild(w, 0);
            int width = (int)Math.Ceiling(root.ActualWidth), height = (int)Math.Ceiling(root.ActualHeight);
            var bmp = new RenderTargetBitmap(Math.Max(1, width), Math.Max(1, height), 96, 96, PixelFormats.Pbgra32);
            var dv = new DrawingVisual();
            using (var dc = dv.RenderOpen())
            {
                dc.DrawRectangle(w.Background ?? Brushes.Transparent, null, new Rect(0, 0, width, height));
                dc.DrawRectangle(new VisualBrush(root), null, new Rect(0, 0, width, height));
            }
            bmp.Render(dv);
            var enc = new PngBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(bmp));
            using var fs = File.Create(file);
            enc.Save(fs);
        }

        private static void Pump(TimeSpan time)
        {
            var frame = new DispatcherFrame();
            var timer = new DispatcherTimer(time, DispatcherPriority.Background, (s, e) => { frame.Continue = false; ((DispatcherTimer)s).Stop(); }, Dispatcher.CurrentDispatcher);
            timer.Start();
            Dispatcher.PushFrame(frame);
        }

        private sealed class SampleStudioHost : IPresenceStudioHost
        {
            public SampleStudioHost(Config config, IReadOnlyList<AppConfig> apps) { Config = config; Apps = apps; }
            public Config Config { get; }
            public IReadOnlyList<AppConfig> Apps { get; }
            public ICollection<string> DisabledApps { get; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            public Dictionary<string, AppOverrideConfig> Overrides { get; } = new Dictionary<string, AppOverrideConfig>();
            public ICollection<string> CustomProcesses { get; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            public string ActivePreset => "witty";
            public void SetAppEnabled(string process, bool enabled) { }
            public void SetOverride(string process, AppOverrideConfig ov) { }
            public void AddCustomApp(AppConfig app) { }
            public void RemoveCustomApp(string process) { }
            public void SetPreset(string presetId) { }
            public string FallbackIcon => "default";
            public void SetFallbackIcon(string idOrUrl) { }
            public Action OpenFullLibrary => null;
        }

        private sealed class SampleHotkeyHost : IHotkeyHost
        {
            private Dictionary<string, string> _map = new Dictionary<string, string>();
            public Dictionary<string, string> Load() => new Dictionary<string, string>(_map);
            public void Save(Dictionary<string, string> map) => _map = new Dictionary<string, string>(map);
            public bool Sound { get; set; } = true;
            public bool IsAvailable(HotkeyGesture gesture) => true;
        }
    }
}

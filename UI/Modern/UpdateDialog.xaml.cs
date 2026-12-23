/**
 * Richcord - Update dialog (ModernWpf / Fluent)
 * WPF replacement for the four WinForms dialogs that used to live in
 * UI/UpdateDialogs.cs. UI/UpdateDialogs keeps its public surface as a thin
 * shim so Program.cs and UpdateChecker.cs stay unchanged. The enhanced
 * dialog drives the same UpdateDownloader flow: progress bar + ETA, cancel,
 * and launching the updater before exiting the app.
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
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Richcord.Services;

#nullable enable

namespace Richcord.UI.Modern
{
    public partial class UpdateDialog : Window
    {
        private const string PowerShellCommand = "irm https://raw.githubusercontent.com/iairu/richcord/main/install.ps1 | iex";

        private UpdateChecker.GitHubRelease? _release;
        private string _downloadUrl = "";
        private CancellationTokenSource? _cts;

        public UpdateDialog()
        {
            InitializeComponent();
            CloseFooterBtn.Content = Clean(LanguageManager.Current.BtnClose ?? "Close");
            try
            {
                string iconPath = Utils.AppPaths.IconPath;
                if (File.Exists(iconPath)) Icon = LoadIcon(iconPath);
            }
            catch { }
        }

        // ----------------------------------------------------------------
        // Static factories (called by the UI.UpdateDialogs shim)
        // ----------------------------------------------------------------
        internal static void ShowEnhanced(UpdateChecker.GitHubRelease release)
            => CreateEnhanced(release).ShowDialog();

        internal static bool ShowApps(string remoteVersion)
            => CreateApps(remoteVersion).ShowDialog() == true;

        internal static bool ShowWitty(string remoteVersion)
            => CreateWitty(remoteVersion).ShowDialog() == true;

        internal static void ShowUpToDate()
            => CreateUpToDate().ShowDialog();

        internal static UpdateDialog CreateEnhanced(UpdateChecker.GitHubRelease release)
        {
            var win = new UpdateDialog();
            win.ConfigureEnhanced(release);
            return win;
        }

        internal static UpdateDialog CreateApps(string remoteVersion)
        {
            var win = new UpdateDialog();
            win.ConfigureSimple(FluentGlyphs.Refresh,
                LanguageManager.Current.UpdateAppsAvailableTitle,
                LanguageManager.Current.UpdateAppsAvailableMessage,
                LanguageManager.Current.UpdateAppsLatestVersion,
                $"v{remoteVersion}",
                LanguageManager.Current.UpdateAppsAvailableBody,
                "PresenceIdleBrush",
                LanguageManager.Current.BtnUpdateNow);
            return win;
        }

        internal static UpdateDialog CreateWitty(string remoteVersion)
        {
            var win = new UpdateDialog();
            win.ConfigureSimple(FluentGlyphs.Chat,
                LanguageManager.Current.UpdateWittyAvailableTitle ?? "Witty Texts Update",
                LanguageManager.Current.UpdateWittyAvailableMessage ?? "🎉 New Witty Texts Available!",
                LanguageManager.Current.UpdateWittyLatestVersion ?? "Latest Version:",
                $"v{remoteVersion}",
                LanguageManager.Current.UpdateWittyAvailableBody,
                "BrandBrush",
                LanguageManager.Current.BtnUpdateNow);
            return win;
        }

        internal static UpdateDialog CreateUpToDate()
        {
            var win = new UpdateDialog();
            win.ConfigureSimple(FluentGlyphs.CheckMark,
                LanguageManager.Current.DialogUpToDateTitle ?? "You're Up to Date!",
                LanguageManager.Current.DialogUpToDateTitle ?? "You're Up to Date!",
                LanguageManager.Current.UpdateDialogCurrentVersion ?? "📦 Current Version:",
                $"v{Utils.AppVersion.VersionText}",
                LanguageManager.Current.UpdateDialogUpToDateMessage ?? "You have the latest version of Richcord installed.\nEnjoy your productivity! 🚀",
                "PresenceOnlineBrush",
                LanguageManager.Current.UpdateBtnAwesome ?? "👍 Awesome!",
                showClose: false);
            return win;
        }

        internal static string FormatReleaseNotes(string? notes)
        {
            if (string.IsNullOrEmpty(notes)) return LanguageManager.Current.UpdateNoReleaseNotes;
            if (notes.Length > 800)
            {
                notes = notes.Substring(0, 800) + "...\n\n[View full changelog on GitHub]";
            }
            return notes;
        }

        // ----------------------------------------------------------------
        // Configuration
        // ----------------------------------------------------------------
        /// <summary>Brand voice: no emoji in UI labels. The localized strings
        /// lead with one ("🚀 Update Now", "📝 Changelog:") and a few end with
        /// one ("... productivity! 🚀"): drop both.</summary>
        internal static string Clean(string? text)
        {
            string s = FluentGlyphs.StripLeadingEmoji(text ?? "");
            int end = s.Length;
            while (end > 0)
            {
                if (char.IsWhiteSpace(s[end - 1]) || s[end - 1] == '\uFE0F') { end--; continue; }
                if (end >= 2 && char.IsLowSurrogate(s[end - 1]) && char.IsHighSurrogate(s[end - 2])
                    && char.ConvertToUtf32(s[end - 2], s[end - 1]) >= 0x1F000) { end -= 2; continue; }
                break;
            }
            return s.Substring(0, end);
        }

        /// <param name="icon">A Segoe Fluent glyph (FluentGlyphs), shown on the header tile.</param>
        private void ConfigureHeader(string icon, string title, string? subtitle)
        {
            HeaderIcon.Text = icon;
            HeaderTitle.Text = FluentGlyphs.StripLeadingEmoji(title ?? "");
            HeaderSubtitle.Text = Clean(subtitle);
            HeaderSubtitle.Visibility = string.IsNullOrEmpty(subtitle)
                ? Visibility.Collapsed : Visibility.Visible;
        }

        private void ConfigureEnhanced(UpdateChecker.GitHubRelease release)
        {
            _release = release;
            _downloadUrl = release.HtmlUrl ?? "https://github.com/iairu/richcord/releases";
            string latestVersion = release.TagName?.TrimStart('v')
                ?? LanguageManager.Current.UpdateVersionUnknown;

            Title = Clean(LanguageManager.Current.UpdateAvailableTitle);
            ConfigureHeader(FluentGlyphs.UpdateRestore,
                LanguageManager.Current.UpdateAvailableMessage,
                LanguageManager.Current.UpdateSubtitle);

            // Status shows as a presence dot beside each version (presence
            // colours are never text colours): idle = outdated, online = latest.
            VersionLeftLabel.Text = Clean(LanguageManager.Current.UpdateCurrentVersion);
            VersionLeftValue.Text = $"v{Utils.AppVersion.VersionText}";
            VersionLeftDot.SetResourceReference(Shape.FillProperty, "PresenceIdleBrush");
            VersionRightLabel.Text = Clean(LanguageManager.Current.UpdateLatestVersion);
            VersionRightValue.Text = $"v{latestVersion}";
            VersionRightDot.SetResourceReference(Shape.FillProperty, "PresenceOnlineBrush");

            ReleaseDateText.Text = $"{Clean(LanguageManager.Current.UpdateReleased)} " +
                $"{release.PublishedAt:MMMM dd, yyyy 'at' HH:mm} UTC";
            ChangelogHeader.Text = Clean(LanguageManager.Current.UpdateChangelog);
            ChangelogBox.Text = FormatReleaseNotes(release.Body);
            HowToHeader.Text = Clean(LanguageManager.Current.UpdateHowTo);

            InAppTitle.Text = Clean(LanguageManager.Current.UpdateMethodInApp ?? "In-App Update (Recommended)");
            UpdateNowBtn.Content = Clean(LanguageManager.Current.BtnUpdateNow);
            CancelBtn.Content = Clean(LanguageManager.Current.BtnCancel ?? "Cancel");
            PsTitle.Text = Clean(LanguageManager.Current.UpdateMethodPs);
            CmdBox.Text = PowerShellCommand;
            CopyBtn.Content = Clean(LanguageManager.Current.BtnCopy ?? "Copy");
            GithubTitle.Text = Clean(LanguageManager.Current.UpdateMethodGithub);
            OpenLinkBtn.Content = Clean(LanguageManager.Current.BtnOpenLink);

            PrimaryFooterBtn.Visibility = Visibility.Collapsed;
        }

        private void ConfigureSimple(string icon, string title, string headerTitle, string versionLabel,
            string versionValue, string body, string valueBrushKey,
            string primaryText, bool showClose = true)
        {
            Width = 480;
            Title = Clean(title);
            ConfigureHeader(icon, headerTitle, null);

            RightVersionGrid.Visibility = Visibility.Collapsed;
            VersionLeftBox.Margin = new Thickness(0);
            VersionLeftLabel.Text = Clean(versionLabel);
            VersionLeftValue.Text = versionValue;
            // valueBrushKey is a theme key (BrandTheme), so the dot follows a live theme switch.
            VersionLeftDot.SetResourceReference(Shape.FillProperty, valueBrushKey);
            InfoText.Text = Clean(body);
            InfoText.Visibility = Visibility.Visible;

            ReleaseDateText.Visibility = Visibility.Collapsed;
            ChangelogHeader.Visibility = Visibility.Collapsed;
            ChangelogBox.Visibility = Visibility.Collapsed;
            ChangelogPanel.Visibility = Visibility.Collapsed;
            HowToHeader.Visibility = Visibility.Collapsed;
            InAppBox.Visibility = Visibility.Collapsed;
            PsBox.Visibility = Visibility.Collapsed;
            GithubBox.Visibility = Visibility.Collapsed;

            PrimaryFooterBtn.Content = Clean(primaryText);
            PrimaryFooterBtn.Visibility = Visibility.Visible;
            CloseFooterBtn.Visibility = showClose ? Visibility.Visible : Visibility.Collapsed;
        }

        // ----------------------------------------------------------------
        // Actions
        // ----------------------------------------------------------------
        private void OnPrimaryClick(object sender, RoutedEventArgs e) => DialogResult = true;

        private void OnCloseClick(object sender, RoutedEventArgs e) => DialogResult = false;

        private void OnOpenLinkClick(object sender, RoutedEventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = _downloadUrl,
                    UseShellExecute = true
                });
            }
            catch (Exception ex) { LogService.Log($"Failed to open release link: {ex.Message}", "ERROR", "UpdateDialog"); }
        }

        private async void OnCopyClick(object sender, RoutedEventArgs e)
        {
            try { System.Windows.Clipboard.SetText(CmdBox.Text); }
            catch (Exception ex) { LogService.Log($"Failed to copy to clipboard: {ex.Message}", "ERROR", "UpdateDialog"); }
            CopyBtn.Content = Clean(LanguageManager.Current.BtnCopied ?? "Copied");
            await Task.Delay(2000);
            CopyBtn.Content = Clean(LanguageManager.Current.BtnCopy ?? "Copy");
        }

        private void OnCancelDownloadClick(object sender, RoutedEventArgs e)
        {
            _cts?.Cancel();
            ResetDownloadUi();
        }

        private async void OnUpdateNowClick(object sender, RoutedEventArgs e)
        {
            try
            {
                UpdateNowBtn.Visibility = Visibility.Collapsed;
                ProgressBar.Visibility = Visibility.Visible;
                CancelBtn.Visibility = Visibility.Visible;
                StatusText.Visibility = Visibility.Visible;
                ProgressBar.Value = 0;
                SetStatus(LanguageManager.Current.UpdatePreparing ?? "Preparing update...");

                _cts?.Dispose();
                _cts = new CancellationTokenSource();
                var downloader = new UpdateDownloader();

                downloader.OnProgressChanged += (percent, current, total, speed) =>
                {
                    try { Dispatcher.BeginInvoke(new Action(() => UpdateProgress(percent, current, total, speed))); }
                    catch { }
                };
                downloader.OnStatusChanged += (status) =>
                {
                    try { Dispatcher.BeginInvoke(new Action(() => { if (IsLoaded) SetStatus(status); })); }
                    catch { }
                };
                downloader.OnError += (error) =>
                {
                    try
                    {
                        Dispatcher.BeginInvoke(new Action(() =>
                        {
                            MessageDialog.ShowError(error, LanguageManager.Current.UpdateErrorTitle);
                            ResetDownloadUi();
                        }));
                    }
                    catch { }
                };

                string? extractedPath = await downloader.PrepareUpdateAsync(_release!, _cts.Token);

                if (!string.IsNullOrEmpty(extractedPath) && !_cts.IsCancellationRequested)
                {
                    if (downloader.LaunchUpdater(extractedPath))
                    {
                        LogService.Log("Updater launched, closing application for update", "INFO", "UpdateDialog");
                        DialogResult = true;
                        // Defer the app exit until the modal frame has unwound.
                        SessionMonitor.SetExitReason("closing to install an update (Update now)");
                        _ = Dispatcher.BeginInvoke(new Action(() => System.Windows.Forms.Application.Exit()));
                    }
                    else
                    {
                        ResetDownloadUi();
                        SetStatus(LanguageManager.Current.UpdateDownloadFailed ?? "Update failed. Try another method.", isError: true);
                    }
                }
                else if (!_cts.IsCancellationRequested)
                {
                    ResetDownloadUi();
                    SetStatus(LanguageManager.Current.UpdateDownloadFailed ?? "Download failed. Try another method.", isError: true);
                }
            }
            catch (Exception ex)
            {
                LogService.Log($"In-app update error: {ex.Message}", "ERROR", "UpdateDialog");
                ResetDownloadUi();
                SetStatus(LanguageManager.Current.ErrorPrefix + ex.Message, isError: true);
            }
        }

        private void UpdateProgress(int percent, long current, long total, double speed)
        {
            if (!IsLoaded) return;
            ProgressBar.Value = Math.Min(Math.Max(percent, 0), 100);
            double currentMB = current / 1024.0 / 1024.0;
            double totalMB = total / 1024.0 / 1024.0;
            double speedMBps = speed / 1024.0 / 1024.0;
            string etaStr = "";
            if (speed > 0 && total > current)
            {
                double remainingBytes = total - current;
                double etaSeconds = remainingBytes / speed;
                etaStr = etaSeconds < 60
                    ? $" | ETA: {etaSeconds:F0}s"
                    : $" | ETA: {etaSeconds / 60:F0}m {etaSeconds % 60:F0}s";
            }
            SetStatus($"{currentMB:F1} / {totalMB:F1} MB @ {speedMBps:F2} MB/s{etaStr}");
        }

        /// <summary>Status line under the in-app update: ink-muted, presence-dnd for errors.</summary>
        private void SetStatus(string? text, bool isError = false)
        {
            StatusText.Text = Clean(text);
            StatusText.SetResourceReference(TextBlock.ForegroundProperty, isError ? "PresenceDndBrush" : "InkMutedBrush");
        }

        private void ResetDownloadUi()
        {
            UpdateNowBtn.Visibility = Visibility.Visible;
            ProgressBar.Visibility = Visibility.Collapsed;
            CancelBtn.Visibility = Visibility.Collapsed;
            SetStatus("");
        }

        protected override void OnClosed(EventArgs e)
        {
            _cts?.Cancel();
            _cts?.Dispose();
            base.OnClosed(e);
        }

        private static ImageSource LoadIcon(string path)
        {
            using var icon = new System.Drawing.Icon(path);
            return Imaging.CreateBitmapSourceFromHIcon(
                icon.Handle, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
        }

        // Test accessors (InternalsVisibleTo: Tests)
        internal string HeaderTitleText => HeaderTitle.Text;
        internal string VersionLeftValueText => VersionLeftValue.Text;
        internal string VersionRightValueText => VersionRightValue.Text;
        internal string ChangelogText => ChangelogBox.Text;
        internal bool IsInAppBoxVisible => InAppBox.Visibility == Visibility.Visible;
        internal bool IsInfoTextVisible => InfoText.Visibility == Visibility.Visible;
    }
}

/**
 * Richcord - Presence Studio window (ModernWpf / Fluent)
 * Scan -> preview -> click. Replaces the "browse the whole apps.json
 * library" flow with the user's own programs:
 *   1. on open the PC is scanned (AppScanner) behind a progress overlay;
 *   2. every supported program appears as a live Discord preview card in a
 *      two-column grid, already ON; other real programs found on the PC are
 *      listed below as one-click suggestions (OFF until clicked);
 *   3. the preset chip row restyles every preview instantly;
 *   4. the optional editor slides in from the right — no extra dialogs.
 * Every change writes through immediately; "Done" just closes the window.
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
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Richcord.Services;

namespace Richcord.UI.Modern
{
    public partial class PresenceStudioWindow : Window
    {
        /// <summary>Narrowest a presence card may get before a column is dropped.</summary>
        internal const double MinCardWidth = 320;

        public static readonly DependencyProperty CardColumnsProperty = DependencyProperty.Register(
            nameof(CardColumns), typeof(int), typeof(PresenceStudioWindow), new PropertyMetadata(2));

        /// <summary>Cards per row: as many as fit the cards area.</summary>
        public int CardColumns
        {
            get => (int)GetValue(CardColumnsProperty);
            set => SetValue(CardColumnsProperty, value);
        }

        /// <summary>Columns for a cards area this wide (padding and the
        /// scroll bar included). Pure, for tests.</summary>
        internal static int ColumnsFor(double areaWidth)
        {
            double usable = areaWidth - 32 - 16; // ScrollViewer padding + scroll bar
            if (double.IsNaN(usable) || usable <= 0) return 1;
            return Math.Max(1, (int)(usable / MinCardWidth));
        }

        private void OnCardsAreaSizeChanged(object sender, SizeChangedEventArgs e)
        {
            int columns = ColumnsFor(e.NewSize.Width);
            if (columns != CardColumns) CardColumns = columns;
        }

        private readonly IPresenceStudioHost _host;
        private readonly bool _firstRun;
        private readonly ObservableCollection<PresenceCardViewModel> _supported = new ObservableCollection<PresenceCardViewModel>();
        private readonly ObservableCollection<PresenceCardViewModel> _suggestions = new ObservableCollection<PresenceCardViewModel>();
        private readonly ListCollectionView _supportedView;
        private readonly ListCollectionView _suggestionsView;
        private readonly List<PresetChipViewModel> _presets;
        private readonly List<FallbackIconChipViewModel> _icons;
        private const string CustomIconId = "custom";
        private readonly DispatcherTimer _searchTimer;
        private PresenceCardViewModel _editing;
        private bool _scanning;
        private static ImageSource _windowIcon;

        // Labels bound from the card template (DataContext = this window).
        public string PlayingLabel { get; } = LanguageManager.Current.StudioPlaying ?? "PLAYING";
        public string CustomizeLabel { get; } = LanguageManager.Current.StudioCustomize ?? "✎ Customize";
        public string CustomizedLabel { get; } = LanguageManager.Current.StudioCustomized ?? "● Customized";
        public string PlaceholderHint { get; } = LanguageManager.Current.StudioPlaceholderHint
            ?? "Placeholders: {app_name} {window_title} {witty_text} {linus_text} {process_name}";

        /// <summary>Raised whenever an app is switched on/off or edited (host refreshes tray etc.).</summary>
        internal event EventHandler Changed;

        internal IReadOnlyList<PresenceCardViewModel> SupportedCards => _supported;
        internal IReadOnlyList<PresenceCardViewModel> SuggestionCards => _suggestions;
        internal Task ScanTask { get; private set; } = Task.CompletedTask;

        internal PresenceStudioWindow(IPresenceStudioHost host, bool firstRun = false)
        {
            InitializeComponent();
            _host = host ?? throw new ArgumentNullException(nameof(host));
            _firstRun = firstRun;
            DataContext = this;

            var L = LanguageManager.Current;
            Title = L.StudioWindowTitle ?? "Richcord — Your Discord presence";
            HeaderTitle.Text = firstRun
                ? (L.StudioWelcomeTitle ?? "Welcome! Let's set up your Discord presence")
                : (L.StudioTitle ?? "Your Discord presence");
            HeaderSubtitle.Text = L.StudioScanningSubtitle ?? "Looking for your programs…";
            RescanButton.Content = L.StudioRescan ?? "↻ Rescan";
            LibraryButton.Content = L.StudioFullLibrary ?? "Full library…";
            LibraryButton.ToolTip = L.StudioFullLibraryTip ?? "Every app Richcord supports, custom apps and advanced options";
            LibraryButton.Visibility = host.OpenFullLibrary != null ? Visibility.Visible : Visibility.Collapsed;
            PresetsLabel.Text = L.StudioPresetsLabel ?? "QUICK STYLE — applies to every app";
            SearchPlaceholder.Text = L.StudioSearch ?? "Filter apps…";
            AllOnButton.Content = L.StudioAllOn ?? "Turn all on";
            AllOffButton.Content = L.StudioAllOff ?? "Turn all off";
            SupportedHint.Text = L.StudioSupportedHint ?? "Click a card to switch it on or off. That's it — changes apply instantly.";
            SuggestionsHint.Text = L.StudioSuggestionsHint
                ?? "Richcord has no special artwork for these yet, but it can still show them. Click to add.";
            ScanTitle.Text = L.StudioScanTitle ?? "Scanning your PC…";
            DoneButton.Content = firstRun ? (L.StudioStart ?? "Start sharing") : (L.StudioDone ?? "Done");
            EditorResetButton.Content = L.ManageResetOverride ?? "Reset to default";
            EditorDoneButton.Content = L.StudioDone ?? "Done";

            _presets = PresencePresets.All.Select(p => new PresetChipViewModel(p)).ToList();
            PresetList.ItemsSource = _presets;
            SelectPreset(_host.ActivePreset, apply: false);

            IconsLabel.Text = L.StudioIconsLabel ?? "ICON FOR APPS WITHOUT THEIR OWN ARTWORK";
            CustomIconApply.Content = L.StudioIconApply ?? "Use";
            ModernWpf.Controls.Primitives.ControlHelper.SetPlaceholderText(CustomIconBox, L.StudioIconUrlPlaceholder ?? "https://… image URL (PNG / JPG / GIF)");
            _icons = FallbackIcons.All
                .Select(i => new FallbackIconChipViewModel(i.Id, i.Name, i.Url, i.Url == null ? "RPC" : null))
                .ToList();
            _icons.Add(new FallbackIconChipViewModel(CustomIconId, L.StudioIconCustom ?? "Your own image URL…", null, "URL"));
            IconList.ItemsSource = _icons;
            SelectIcon(_host.FallbackIcon, apply: false);
            _ = LoadIconChipsAsync();

            _supportedView = new ListCollectionView(_supported);
            _suggestionsView = new ListCollectionView(_suggestions);
            SupportedList.ItemsSource = _supportedView;
            SuggestionsList.ItemsSource = _suggestionsView;

            _searchTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(120) };
            _searchTimer.Tick += (s, e) => { _searchTimer.Stop(); ApplyFilter(); };

            try { Icon = GetWindowIcon(); } catch { }

            Loaded += (s, e) =>
            {
                try { WindowActivation.ForceForeground(this); } catch { }
                ScanTask = RunScanAsync();
            };
            PreviewKeyDown += OnPreviewKeyDown;
            Closed += (s, e) => PresenceImages.TrimMemory();
        }

        private static ImageSource GetWindowIcon()
        {
            if (_windowIcon != null) return _windowIcon;
            string iconPath = Utils.AppPaths.IconPath;
            if (File.Exists(iconPath))
            {
                using var icon = new System.Drawing.Icon(iconPath);
                _windowIcon = Imaging.CreateBitmapSourceFromHIcon(icon.Handle, Int32Rect.Empty,
                    BitmapSizeOptions.FromEmptyOptions());
                if (_windowIcon.CanFreeze) _windowIcon.Freeze();
            }
            return _windowIcon;
        }

        // ------------------------------------------------------------------
        // Scan
        // ------------------------------------------------------------------
        private async Task RunScanAsync()
        {
            if (_scanning) return;
            _scanning = true;
            var L = LanguageManager.Current;
            CloseEditor();
            ScanOverlay.Visibility = Visibility.Visible;
            ScanOverlay.Opacity = 1;
            RescanButton.IsEnabled = false;
            int dbCount = _host.Apps?.Count ?? 0;
            var progress = new Progress<string>(step =>
            {
                ScanStep.Text = step switch
                {
                    "running" => L.StudioScanRunning ?? "Looking at what's running…",
                    "startmenu" => L.StudioScanStartMenu ?? "Reading your Start menu…",
                    "installed" => L.StudioScanInstalled ?? "Checking installed programs…",
                    _ => string.Format(L.StudioScanMatching ?? "Matching against {0} supported apps…", dbCount),
                };
            });

            ScanResult result;
            try
            {
                result = await AppScanner.ScanAsync(_host.Apps, _host.CustomProcesses, progress);
            }
            catch (Exception ex)
            {
                LogService.Log($"Presence Studio scan failed: {ex.Message}", "ERROR", "PresenceStudio");
                result = AppScanner.Compose(Array.Empty<DetectedProgram>(), _host.Apps, _host.CustomProcesses);
            }
            if (!IsLoaded) { _scanning = false; return; }

            _supported.Clear();
            _suggestions.Clear();
            foreach (var m in result.Supported) _supported.Add(Track(new PresenceCardViewModel(_host, m)));
            foreach (var p in result.Suggestions) _suggestions.Add(Track(new PresenceCardViewModel(_host, p)));

            HeaderSubtitle.Text = string.Format(
                _firstRun
                    ? (L.StudioWelcomeSubtitle ?? "We found {0} apps on your PC that Richcord can show on Discord — they're already on. Pick a style, click any card to switch it off, and you're done.")
                    : (L.StudioSubtitle ?? "{0} supported apps found on this PC. Click a card to switch it on or off."),
                _supported.Count);
            ApplyFilter();
            UpdateSummary();

            // Reveal: overlay fades out, cards slide up into place.
            var fade = new DoubleAnimation(0, TimeSpan.FromMilliseconds(220));
            fade.Completed += (s, e) => ScanOverlay.Visibility = Visibility.Collapsed;
            ScanOverlay.BeginAnimation(OpacityProperty, null);
            ScanOverlay.BeginAnimation(OpacityProperty, fade);
            var shift = new TranslateTransform(0, 24);
            CardsScroll.RenderTransform = shift;
            shift.BeginAnimation(TranslateTransform.YProperty,
                new DoubleAnimation(0, TimeSpan.FromMilliseconds(320)) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } });
            CardsScroll.ScrollToTop();

            RescanButton.IsEnabled = true;
            _scanning = false;
            _ = LoadImagesAsync(_supported.Concat(_suggestions).ToList());
        }

        private PresenceCardViewModel Track(PresenceCardViewModel vm)
        {
            vm.PropertyChanged += OnCardPropertyChanged;
            return vm;
        }

        private void OnCardPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(PresenceCardViewModel.AssetKey) && sender is PresenceCardViewModel vm)
                _ = LoadLargeImageAsync(vm);
        }

        private async Task LoadImagesAsync(List<PresenceCardViewModel> cards)
        {
            // Local exe icons first (instant), then Discord art over the network.
            foreach (var c in cards)
            {
                if (!IsLoaded) return;
                if (c.Program?.ExePath != null) c.ExeIcon = await PresenceImages.GetExeIconAsync(c.Program.ExePath);
            }
            await Task.WhenAll(cards.Select(LoadLargeImageAsync));
        }

        private async Task LoadLargeImageAsync(PresenceCardViewModel c)
        {
            string appId = c.AssetApplicationId, key = c.AssetKey;
            var img = FallbackIcons.IsImageUrl(key)
                ? await PresenceImages.GetUrlImageAsync(key)
                : await PresenceImages.GetDiscordAssetAsync(appId, key);
            // A later edit may have changed the key while we were downloading.
            if (appId == c.AssetApplicationId && key == c.AssetKey) c.LargeImage = img;
        }

        // ------------------------------------------------------------------
        // Presets
        // ------------------------------------------------------------------
        private void OnPresetClick(object sender, RoutedEventArgs e)
        {
            if ((sender as FrameworkElement)?.DataContext is PresetChipViewModel chip)
                SelectPreset(chip.Id, apply: true);
        }

        internal void SelectPreset(string id, bool apply)
        {
            var preset = PresencePresets.Get(id);
            foreach (var chip in _presets) chip.IsSelected = chip.Id == preset.Id;
            PresetDescription.Text = preset.Description;
            if (!apply) return;
            _host.SetPreset(preset.Id);
            foreach (var c in _supported.Concat(_suggestions)) c.RefreshPreview();
            UpdateSummary();
            Changed?.Invoke(this, EventArgs.Empty);
        }

        // ------------------------------------------------------------------
        // Fallback icon
        // ------------------------------------------------------------------
        private async Task LoadIconChipsAsync()
        {
            foreach (var chip in _icons)
            {
                if (chip.Url != null) chip.Image = await PresenceImages.GetUrlImageAsync(chip.Url);
                else if (chip.Id == FallbackIcons.DefaultId)
                    chip.Image = await PresenceImages.GetDiscordAssetAsync(
                        _host.Config?.Discord?.ApplicationId, FallbackIcons.DefaultLogoKey);
            }
            await RefreshCustomChipImageAsync();
        }

        private async Task RefreshCustomChipImageAsync()
        {
            var custom = _icons.First(i => i.Id == CustomIconId);
            string url = FallbackIcons.IsImageUrl(_host.FallbackIcon) ? _host.FallbackIcon : null;
            custom.Image = url != null ? await PresenceImages.GetUrlImageAsync(url) : null;
        }

        private void OnIconClick(object sender, RoutedEventArgs e)
        {
            if ((sender as FrameworkElement)?.DataContext is not FallbackIconChipViewModel chip) return;
            if (chip.Id == CustomIconId)
            {
                foreach (var c in _icons) c.IsSelected = c == chip;
                CustomIconPanel.Visibility = Visibility.Visible;
                if (FallbackIcons.IsImageUrl(_host.FallbackIcon)) CustomIconBox.Text = _host.FallbackIcon;
                IconDescription.Text = LanguageManager.Current.StudioIconCustomHint
                    ?? "Paste a direct https link to an image (for example a bot's avatar) and press Use.";
                CustomIconBox.Focus();
                CustomIconBox.SelectAll();
                return;
            }
            SelectIcon(chip.Id, apply: true);
        }

        private void OnCustomIconKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter) return;
            e.Handled = true;
            OnCustomIconApply(sender, e);
        }

        private void OnCustomIconApply(object sender, RoutedEventArgs e)
        {
            string url = CustomIconBox.Text?.Trim();
            if (!FallbackIcons.IsImageUrl(url))
            {
                IconDescription.Text = LanguageManager.Current.StudioIconUrlInvalid
                    ?? "That doesn't look like an https image link (max 256 characters).";
                return;
            }
            SelectIcon(url, apply: true);
        }

        internal void SelectIcon(string setting, bool apply)
        {
            bool custom = FallbackIcons.IsImageUrl(setting);
            string id = custom ? CustomIconId
                : (FallbackIcons.All.Any(i => string.Equals(i.Id, setting, StringComparison.OrdinalIgnoreCase))
                    ? setting.ToLowerInvariant() : FallbackIcons.DefaultId);
            foreach (var c in _icons) c.IsSelected = c.Id == id;
            CustomIconPanel.Visibility = custom ? Visibility.Visible : Visibility.Collapsed;
            if (custom) CustomIconBox.Text = setting;
            var L = LanguageManager.Current;
            string name = _icons.First(c => c.Id == id).Name;
            IconDescription.Text = id == FallbackIcons.DefaultId
                ? (L.StudioIconDefaultHint ?? "Apps without their own Discord artwork show the Richcord logo.")
                : string.Format(L.StudioIconChosenHint ?? "Apps without their own Discord artwork show “{0}” instead of the Richcord logo.", name);
            if (!apply) return;
            _host.SetFallbackIcon(custom ? setting : id);
            foreach (var c in _supported.Concat(_suggestions)) c.RefreshPreview();
            _ = RefreshCustomChipImageAsync();
            Changed?.Invoke(this, EventArgs.Empty);
        }

        // ------------------------------------------------------------------
        // Cards
        // ------------------------------------------------------------------
        private void OnCardClick(object sender, RoutedEventArgs e)
        {
            if (!ReferenceEquals(e.OriginalSource, sender)) return; // inner Customize button
            if (!((sender as FrameworkElement)?.DataContext is PresenceCardViewModel vm)) return;
            vm.Toggle();
            Pulse(sender as Button);
            UpdateSummary();
            Changed?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>Small press "bounce" on the clicked card.</summary>
        private static void Pulse(Button cardButton)
        {
            if (cardButton == null || VisualTreeHelper.GetChildrenCount(cardButton) == 0) return;
            var presenter = VisualTreeHelper.GetChild(cardButton, 0);
            Border card = presenter as Border;
            if (card == null && presenter != null && VisualTreeHelper.GetChildrenCount(presenter) > 0)
                card = VisualTreeHelper.GetChild(presenter, 0) as Border;
            if (card == null) return;
            // Template-instantiated Freezables can be shared + frozen: swap in a
            // private transform before animating.
            if (!(card.RenderTransform is ScaleTransform scale) || scale.IsFrozen)
                card.RenderTransform = scale = new ScaleTransform();
            var anim = new DoubleAnimation(0.96, 1.0, TimeSpan.FromMilliseconds(220))
            { EasingFunction = new BackEase { EasingMode = EasingMode.EaseOut, Amplitude = 0.6 } };
            scale.BeginAnimation(ScaleTransform.ScaleXProperty, anim);
            scale.BeginAnimation(ScaleTransform.ScaleYProperty, anim);
        }

        private void OnAllOnClick(object sender, RoutedEventArgs e) => SetAll(true);
        private void OnAllOffClick(object sender, RoutedEventArgs e) => SetAll(false);

        /// <summary>Bulk switch for the (filtered) supported apps only —
        /// suggestions stay opt-in one by one.</summary>
        private void SetAll(bool on)
        {
            foreach (var c in _supportedView.Cast<PresenceCardViewModel>().ToList()) c.SetOn(on);
            UpdateSummary();
            Changed?.Invoke(this, EventArgs.Empty);
        }

        private void UpdateSummary()
        {
            var L = LanguageManager.Current;
            int on = _supported.Concat(_suggestions).Count(c => c.IsOn);
            var preset = PresencePresets.Get(_host.ActivePreset);
            SummaryText.Text = string.Format(
                L.StudioSummary ?? "{0} apps will show on Discord · Style: {1}",
                on, $"{preset.Emoji} {preset.Name}");
            SupportedHeader.Text = string.Format(L.StudioSupportedHeader ?? "Ready for Discord ({0})", _supported.Count);
            SuggestionsHeader.Text = string.Format(L.StudioSuggestionsHeader ?? "Also found on your PC ({0})", _suggestions.Count);
            bool hasSuggestions = _suggestions.Count > 0;
            SuggestionsHeader.Visibility = SuggestionsHint.Visibility =
                hasSuggestions ? Visibility.Visible : Visibility.Collapsed;
        }

        // ------------------------------------------------------------------
        // Search
        // ------------------------------------------------------------------
        private void OnSearchChanged(object sender, TextChangedEventArgs e)
        {
            SearchPlaceholder.Visibility = string.IsNullOrEmpty(SearchBox.Text) ? Visibility.Visible : Visibility.Collapsed;
            _searchTimer.Stop();
            _searchTimer.Start();
        }

        private void ApplyFilter()
        {
            string key = SearchBox.Text?.Trim().ToLowerInvariant() ?? "";
            Predicate<object> filter = key.Length == 0
                ? null
                : o => o is PresenceCardViewModel c && c.SearchKey.Contains(key, StringComparison.Ordinal);
            _supportedView.Filter = filter;
            _suggestionsView.Filter = filter;
        }

        // ------------------------------------------------------------------
        // Optional editor panel
        // ------------------------------------------------------------------
        private void OnEditClick(object sender, RoutedEventArgs e)
        {
            e.Handled = true; // never toggles the card underneath
            if ((sender as FrameworkElement)?.DataContext is PresenceCardViewModel vm) OpenEditor(vm);
        }

        internal void OpenEditor(PresenceCardViewModel vm)
        {
            // Customizing implies "I want this one on Discord".
            if (!vm.IsOn) { vm.SetOn(true); UpdateSummary(); Changed?.Invoke(this, EventArgs.Empty); }
            _editing = vm;
            EditorTitle.Text = vm.Title;
            EditorPreview.Content = vm;
            EditorFields.Content = vm.Editor;
            EditorLayer.Visibility = Visibility.Visible;
            EditorShift.BeginAnimation(TranslateTransform.XProperty,
                new DoubleAnimation(420, 0, TimeSpan.FromMilliseconds(240))
                { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } });
        }

        internal void CloseEditor()
        {
            if (EditorLayer.Visibility != Visibility.Visible) return;
            _editing = null;
            var anim = new DoubleAnimation(420, TimeSpan.FromMilliseconds(180))
            { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn } };
            anim.Completed += (s, e) =>
            {
                if (_editing != null) return; // re-opened meanwhile
                EditorLayer.Visibility = Visibility.Collapsed;
                EditorPreview.Content = null;
                EditorFields.Content = null;
            };
            EditorShift.BeginAnimation(TranslateTransform.XProperty, anim);
            Changed?.Invoke(this, EventArgs.Empty);
        }

        private void OnEditorResetClick(object sender, RoutedEventArgs e) => _editing?.Editor.ResetOverride();
        private void OnEditorDoneClick(object sender, RoutedEventArgs e) => CloseEditor();
        private void OnEditorBackdropClick(object sender, MouseButtonEventArgs e) => CloseEditor();

        // ------------------------------------------------------------------
        // Window actions
        // ------------------------------------------------------------------
        private async void OnRescanClick(object sender, RoutedEventArgs e) => await RunScanAsync();

        private async void OnLibraryClick(object sender, RoutedEventArgs e)
        {
            CloseEditor();
            _host.OpenFullLibrary?.Invoke();
            // The library can add/remove custom apps or toggle anything: re-scan
            // so the grid reflects it.
            await RunScanAsync();
        }

        private void OnDoneClick(object sender, RoutedEventArgs e) => Close();

        private void OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Escape) return;
            if (EditorLayer.Visibility == Visibility.Visible) CloseEditor();
            else Close();
            e.Handled = true;
        }
    }

    /// <summary>true → Collapsed, false → Visible.</summary>
    public sealed class InverseBoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value is bool b && b ? Visibility.Collapsed : Visibility.Visible;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => value is Visibility v && v != Visibility.Visible;
    }
}

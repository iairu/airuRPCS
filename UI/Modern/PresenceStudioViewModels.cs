/**
 * Richcord - Presence Studio view models
 * Card + preset-chip models behind PresenceStudioWindow. Every card renders a
 * live Discord-style preview computed with the SAME template precedence as
 * the real presence (override > preset > apps.json > config.json), so what
 * the user sees in the grid is what their friends will see.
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
using System.ComponentModel;
using System.Linq;
using System.Windows.Media;
using Richcord.Models;
using Richcord.Services;

namespace Richcord.UI.Modern
{
    /// <summary>Everything the studio needs from the running app. Program
    /// implements it over AppCoordinator; tests can pass a fake.</summary>
    internal interface IPresenceStudioHost
    {
        Config Config { get; }
        IReadOnlyList<AppConfig> Apps { get; }
        ICollection<string> DisabledApps { get; }
        Dictionary<string, AppOverrideConfig> Overrides { get; }
        ICollection<string> CustomProcesses { get; }
        string ActivePreset { get; }
        void SetAppEnabled(string process, bool enabled);
        void SetOverride(string process, AppOverrideConfig ov);
        void AddCustomApp(AppConfig app);
        void RemoveCustomApp(string process);
        void SetPreset(string presetId);
        /// <summary>Fallback icon setting: an id from FallbackIcons.All or an https URL.</summary>
        string FallbackIcon { get; }
        void SetFallbackIcon(string idOrUrl);
        /// <summary>Opens the classic full-library window (modal); may be null.</summary>
        Action OpenFullLibrary { get; }
    }

    internal abstract class NotifyBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected void Raise(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        protected bool Set<T>(ref T field, T value, string name)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            Raise(name);
            return true;
        }
    }

    internal sealed class PresetChipViewModel : NotifyBase
    {
        private bool _isSelected;
        public PresetChipViewModel(PresencePreset preset) { Preset = preset; }
        public PresencePreset Preset { get; }
        public string Id => Preset.Id;
        public string Label => $"{Preset.Emoji}  {Preset.Name}";
        public string Description => Preset.Description;
        public bool IsSelected { get => _isSelected; set => Set(ref _isSelected, value, nameof(IsSelected)); }
    }

    /// <summary>One choice in the "icon for apps without artwork" row.</summary>
    internal sealed class FallbackIconChipViewModel : NotifyBase
    {
        private bool _isSelected;
        private ImageSource _image;
        public FallbackIconChipViewModel(string id, string name, string url, string glyph = null)
        { Id = id; Name = name; Url = url; Glyph = glyph; }
        public string Id { get; }
        public string Name { get; }
        public string Url { get; }
        /// <summary>Text shown when there is no image (app logo / custom URL).</summary>
        public string Glyph { get; }
        public bool IsSelected { get => _isSelected; set => Set(ref _isSelected, value, nameof(IsSelected)); }
        public ImageSource Image
        {
            get => _image;
            set { if (Set(ref _image, value, nameof(Image))) Raise(nameof(HasImage)); }
        }
        public bool HasImage => _image != null;
    }

    internal sealed class PresenceCardViewModel : NotifyBase
    {
        private readonly IPresenceStudioHost _host;
        private AppConfig _app;
        private bool _isOn;
        private bool _isAddedCustom;
        private string _details, _state, _previewName, _button1, _button2, _elapsed;
        private ImageSource _largeImage, _exeIcon;
        private AppItemViewModel _editor;
        private bool _hasOverride;
        private readonly string _searchKey;

        /// <summary>Card for an app the database (or the user's custom list) knows.</summary>
        public PresenceCardViewModel(IPresenceStudioHost host, MatchedApp match)
        {
            _host = host;
            _app = match.Primary;
            Processes = match.Entries.Select(e => e.Process).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            Program = match.Program;
            IsSuggestion = false;
            _isAddedCustom = match.IsCustom;
            var disabled = host.DisabledApps;
            _isOn = Processes.Any(p => disabled == null || !disabled.Contains(p));
            _searchKey = (Title + " " + string.Join(" ", Processes)).ToLowerInvariant();
            RefreshPreview();
        }

        /// <summary>Card for a program the database does not know (off until clicked).</summary>
        public PresenceCardViewModel(IPresenceStudioHost host, DetectedProgram program)
        {
            _host = host;
            _app = AppScanner.CreateCustomApp(program);
            Processes = new List<string> { program.ExeName };
            Program = program;
            IsSuggestion = true;
            _isOn = false;
            _searchKey = (Title + " " + program.ExeName).ToLowerInvariant();
            RefreshPreview();
        }

        public AppConfig App => _app;
        public List<string> Processes { get; }
        public DetectedProgram Program { get; }
        public bool IsSuggestion { get; }
        internal string SearchKey => _searchKey;

        public string Title => string.IsNullOrWhiteSpace(_app.AppName) ? _app.Process : _app.AppName;
        public bool IsRunning => Program?.IsRunning ?? false;
        public string SourceText => IsRunning
            ? (LanguageManager.Current.StudioRunningNow ?? "Running now")
            : Program == null
                ? (LanguageManager.Current.StudioCustomApp ?? "Custom app")
                : Program.Source == ProgramSource.StartMenu
                    ? (LanguageManager.Current.StudioInStartMenu ?? "In Start menu")
                    : (LanguageManager.Current.StudioInstalled ?? "Installed");

        public bool IsOn
        {
            get => _isOn;
            private set { if (Set(ref _isOn, value, nameof(IsOn))) Raise(nameof(StateLabel)); }
        }
        public string StateLabel => _isOn
            ? (LanguageManager.Current.StudioCardOn ?? "ON")
            : (LanguageManager.Current.StudioCardOff ?? "OFF");

        /// <summary>Flips the card and writes through to the host.
        /// Suggestions become custom apps when switched on and are removed
        /// again when switched off, so nothing lingers in settings.json.</summary>
        public void Toggle() => SetOn(!_isOn);

        public void SetOn(bool on)
        {
            if (on == _isOn) return;
            if (IsSuggestion)
            {
                if (on)
                {
                    _host.AddCustomApp(_app);
                    _isAddedCustom = true;
                    foreach (var p in Processes) _host.SetAppEnabled(p, true);
                }
                else if (_isAddedCustom)
                {
                    _host.RemoveCustomApp(_app.Process);
                    _isAddedCustom = false;
                    _editor = null;
                    Raise(nameof(Editor));
                }
            }
            else
            {
                foreach (var p in Processes) _host.SetAppEnabled(p, on);
            }
            IsOn = on;
        }

        // ----- Live preview -----
        public string PreviewName { get => _previewName; private set => Set(ref _previewName, value, nameof(PreviewName)); }
        public string PreviewDetails { get => _details; private set => Set(ref _details, value, nameof(PreviewDetails)); }
        public string PreviewState { get => _state; private set { if (Set(ref _state, value, nameof(PreviewState))) Raise(nameof(HasState)); } }
        public bool HasState => !string.IsNullOrWhiteSpace(_state);
        public string Elapsed { get => _elapsed; private set { if (Set(ref _elapsed, value, nameof(Elapsed))) Raise(nameof(HasElapsed)); } }
        public bool HasElapsed => !string.IsNullOrEmpty(_elapsed);
        public string Button1 { get => _button1; private set { if (Set(ref _button1, value, nameof(Button1))) Raise(nameof(HasButton1)); } }
        public string Button2 { get => _button2; private set { if (Set(ref _button2, value, nameof(Button2))) Raise(nameof(HasButton2)); } }
        public bool HasButton1 => !string.IsNullOrEmpty(_button1);
        public bool HasButton2 => !string.IsNullOrEmpty(_button2);
        public bool HasOverride { get => _hasOverride; private set => Set(ref _hasOverride, value, nameof(HasOverride)); }

        public ImageSource LargeImage
        {
            get => _largeImage;
            set { if (Set(ref _largeImage, value, nameof(LargeImage))) Raise(nameof(HasLargeImage)); }
        }
        public bool HasLargeImage => _largeImage != null;
        public ImageSource ExeIcon
        {
            get => _exeIcon;
            set { if (Set(ref _exeIcon, value, nameof(ExeIcon))) Raise(nameof(HasExeIcon)); }
        }
        public bool HasExeIcon => _exeIcon != null;
        public string Monogram => string.IsNullOrEmpty(Title) ? "?" : Title.Substring(0, 1).ToUpperInvariant();

        /// <summary>Discord application + asset key the preview image comes from.</summary>
        public string AssetApplicationId { get; private set; }
        public string AssetKey { get; private set; }

        internal AppOverrideConfig CurrentOverride
        {
            get
            {
                AppOverrideConfig ov = null;
                _host.Overrides?.TryGetValue(_app.Process, out ov);
                return ov;
            }
        }

        /// <summary>Recomputes every preview line from the current preset,
        /// override and config. Cheap: called for all cards on preset change.</summary>
        public void RefreshPreview()
        {
            var ov = CurrentOverride;
            var preset = PresencePresets.Get(_host.ActivePreset);
            var cfg = _host.Config;
            var eff = AppConfigManager.GetEffectiveApp(_app, ov) ?? _app;

            PreviewName = !string.IsNullOrWhiteSpace(eff.LargeText) ? eff.LargeText : Title;
            PreviewDetails = Expand(PresencePresets.ResolveDetails(ov, _app, preset, cfg));
            PreviewState = Expand(PresencePresets.ResolveState(ov, preset, cfg));
            bool timestamps = eff.ShowTimestamps ?? cfg?.Discord?.ShowTimestamps ?? true;
            Elapsed = timestamps
                ? string.Format(LanguageManager.Current.PreviewElapsed ?? "{0} elapsed", "12:34")
                : null;
            var buttons = (eff.Buttons ?? new List<AppButtonConfig>())
                .Where(b => !string.IsNullOrWhiteSpace(b?.Label) && PresenceBuilder.IsValidUrl(b.Url) && b.Label.Length <= 32)
                .Take(2).ToList();
            Button1 = buttons.Count > 0 ? buttons[0].Label : null;
            Button2 = buttons.Count > 1 ? buttons[1].Label : null;
            HasOverride = ov != null;

            AssetApplicationId = !string.IsNullOrWhiteSpace(eff.ClientId) ? eff.ClientId : cfg?.Discord?.ApplicationId;
            AssetKey = FallbackIcons.ResolveLargeKey(eff, ov, cfg?.Discord?.Assets?.LargeImageKey, _host.FallbackIcon);
            Raise(nameof(AssetKey));
        }

        /// <summary>Placeholder expansion for the preview (no live window):
        /// {window_title} shows a sample, witty/linus texts use the same
        /// rotating source as the real presence.</summary>
        internal string Expand(string template)
        {
            if (string.IsNullOrEmpty(template)) return "";
            string s = template;
            if (s.Contains("{app_name}")) s = s.Replace("{app_name}", Title);
            if (s.Contains("{process_name}")) s = s.Replace("{process_name}", _app.Process ?? "");
            if (s.Contains("{window_title}"))
                s = s.Replace("{window_title}", LanguageManager.Current.StudioSampleWindowTitle ?? "Untitled project");
            if (s.Contains("{witty_text}")) s = s.Replace("{witty_text}", NarrativeService.GetForApp(_app.Process));
            if (s.Contains("{linus_text}")) s = s.Replace("{linus_text}", PresencePresets.GetLinusLine(_app.Process));
            return s;
        }

        // ----- Optional editor -----
        /// <summary>Lazily created editor VM. Its write-through fans out to every
        /// process of the card (FL + FL64 share one card) and re-renders the preview.</summary>
        public AppItemViewModel Editor
        {
            get
            {
                if (_editor == null)
                {
                    _editor = new AppItemViewModel(_app, _isOn, _host.Overrides, _isAddedCustom, null,
                        (proc, ov) =>
                        {
                            foreach (var p in Processes) _host.SetOverride(p, ov);
                            RefreshPreview();
                        });
                }
                return _editor;
            }
        }
    }
}

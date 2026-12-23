/**
 * Richcord - Brand theme
 * The brand book's design tokens (brand/tokens.json) as WPF resources, for
 * the dark and the light theme. Apply() layers them over ModernWpf's own
 * theme dictionaries, so every window, dialog, control template and the
 * tray menu (through ThemePalette) use the same palette, type and shapes.
 *
 *  - Brand keys for XAML: BrandBrush, BrandStrongBrush, BrandInkBrush,
 *    BrandSoftBrush, OnBrandBrush, FloorBrush, SurfaceBrush,
 *    SurfaceRaisedBrush, SurfaceHoverBrush, LineBrush, InkBrush,
 *    InkMutedBrush, Presence{Online,Idle,Dnd,Offline}Brush,
 *    {Success,Danger}Fill{,Strong}Brush, FocusRingBrush (DynamicResource).
 *  - ModernWpf's WinUI keys (TextFillColor*, ControlFillColor*, Accent*,
 *    Card*, SystemFillColor*, ...) and the per-control keys the templates
 *    read (Button*, TextControl*, CheckBox*, ComboBox*, ...) are remapped
 *    onto those tokens.
 *  - Fonts: Figtree for text, Unbounded for display, both embedded from
 *    brand/fonts; Cascadia Mono for code.
 *
 * Change a colour in brand/tokens.json and here together: a test checks
 * that the two agree.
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
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;

namespace Richcord.UI.Modern
{
    internal static class BrandTheme
    {
        /// <summary>Colour tokens: name → (dark, light), as in brand/tokens.json.</summary>
        internal static readonly IReadOnlyDictionary<string, (string Dark, string Light)> Colors =
            new Dictionary<string, (string, string)>
            {
                ["brand"] = ("#5865F2", "#5865F2"),
                ["brand-strong"] = ("#4752C4", "#4752C4"),
                ["brand-ink"] = ("#949CF7", "#4752C4"),
                ["brand-soft"] = ("#3B3F7A", "#E0E3FF"),
                ["on-brand"] = ("#FFFFFF", "#FFFFFF"),
                ["floor"] = ("#1E1F22", "#E3E5E8"),
                ["surface"] = ("#2B2D31", "#F2F3F5"),
                ["surface-raised"] = ("#313338", "#FFFFFF"),
                ["surface-hover"] = ("#3F4147", "#E8E9EC"),
                ["line"] = ("#3F4147", "#D4D7DC"),
                ["ink"] = ("#F2F3F5", "#060607"),
                ["ink-muted"] = ("#B5BAC1", "#4E5058"),
                ["presence-online"] = ("#23A55A", "#23A55A"),
                ["presence-idle"] = ("#F0B232", "#F0B232"),
                ["presence-dnd"] = ("#F23F43", "#D83A42"),
                ["presence-offline"] = ("#80848E", "#80848E"),
                ["success-fill"] = ("#248046", "#248046"),
                ["success-fill-strong"] = ("#1A6334", "#1A6334"),
                ["danger-fill"] = ("#DA373C", "#DA373C"),
                ["danger-fill-strong"] = ("#A12828", "#A12828"),
                ["focus-ring"] = ("#00A8FC", "#00A8FC"),
            };

        // States the brand book leaves to the components: pressed fills, the
        // neutral button greys (Discord's secondary button) and disabled text.
        private static readonly IReadOnlyDictionary<string, (string Dark, string Light)> States =
            new Dictionary<string, (string, string)>
            {
                ["brand-pressed"] = ("#3C45A5", "#3C45A5"),
                ["neutral"] = ("#4E5058", "#E3E5E8"),
                ["neutral-hover"] = ("#6D6F78", "#D4D7DC"),
                ["neutral-pressed"] = ("#80848E", "#C4C9CE"),
                ["surface-pressed"] = ("#43444B", "#DFE1E5"),
                ["ink-disabled"] = ("#6D6F78", "#A4A8AE"),
                ["scroll-thumb"] = ("#1A1B1E", "#C4C9CE"),
            };

        public static FontFamily SansFont { get; } = Embedded("Figtree", "Segoe UI Variable Text, Segoe UI");
        public static FontFamily DisplayFont { get; } = Embedded("Unbounded", "Segoe UI Variable Display, Segoe UI");
        public static FontFamily MonoFont { get; } = new FontFamily("Cascadia Mono, Consolas");

        private static FontFamily Embedded(string family, string fallback)
        {
            try { return new FontFamily(new Uri("pack://application:,,,/Richcord;component/"), $"./Fonts/#{family}, {fallback}"); }
            catch { return new FontFamily(fallback); }
        }

        /// <summary>The dictionary for one theme: brand keys plus ModernWpf overrides.</summary>
        public static ResourceDictionary Build(bool dark)
        {
            Color C(string token) => Parse(Colors.TryGetValue(token, out var v) ? (dark ? v.Dark : v.Light)
                                                                                  : (dark ? States[token].Dark : States[token].Light));
            Color A(string token, byte alpha) { var c = C(token); c.A = alpha; return c; }
            var d = new ResourceDictionary();
            void Set(string key, Color c)
            {
                d[key] = c;
                d[key + "Brush"] = Freeze(new SolidColorBrush(c));
            }
            void Brush(string key, Color c) => d[key] = Freeze(new SolidColorBrush(c));
            void Brushes(Color c, params string[] keys) { foreach (var k in keys) Brush(k, c); }

            // ---- Brand keys ---------------------------------------------------
            foreach (var token in Colors.Keys) Set(PascalCase(token), C(token));

            Color brand = C("brand"), strong = C("brand-strong"), pressed = C("brand-pressed"), onBrand = C("on-brand");
            Color floor = C("floor"), surface = C("surface"), raised = C("surface-raised"), hover = C("surface-hover");
            Color line = C("line"), ink = C("ink"), muted = C("ink-muted"), disabled = C("ink-disabled");
            Color transparent = Color.FromArgb(0, 0, 0, 0);

            // ---- Accent ---------------------------------------------------------
            foreach (var k in new[] { "SystemAccentColor", "SystemAccentColorLight1", "SystemAccentColorDark1" }) Set(k, brand);
            Set("SystemAccentColorLight2", dark ? Parse("#949CF7") : strong);
            Set("SystemAccentColorLight3", dark ? Parse("#B6BCF9") : pressed);
            Set("SystemAccentColorDark2", strong);
            Set("SystemAccentColorDark3", pressed);
            Set("AccentFillColorDefault", brand);
            Set("AccentFillColorSecondary", strong);
            Set("AccentFillColorTertiary", pressed);
            Set("AccentFillColorDisabled", A("brand", 0x66));
            Set("AccentTextFillColorPrimary", C("brand-ink"));
            Set("AccentTextFillColorSecondary", C("brand-ink"));
            Set("AccentTextFillColorTertiary", C("brand-ink"));
            Set("AccentTextFillColorDisabled", disabled);
            Set("TextOnAccentFillColorPrimary", onBrand);
            Set("TextOnAccentFillColorSecondary", onBrand);
            Set("TextOnAccentFillColorSelectedText", onBrand);
            Set("TextOnAccentFillColorDisabled", A("on-brand", 0x99));

            // ---- Text -----------------------------------------------------------
            Set("TextFillColorPrimary", ink);
            Set("TextFillColorSecondary", muted);
            Set("TextFillColorTertiary", muted);
            Set("TextFillColorDisabled", disabled);
            Set("TextFillColorInverse", dark ? Parse("#060607") : Parse("#F2F3F5"));

            // ---- Surfaces (floor → surface → surface-raised) -------------------
            Brush("ApplicationPageBackgroundThemeBrush", raised);
            Set("SolidBackgroundFillColorBase", raised);
            Set("SolidBackgroundFillColorBaseAlt", floor);
            Set("SolidBackgroundFillColorSecondary", surface);
            Set("SolidBackgroundFillColorTertiary", floor);
            Set("SolidBackgroundFillColorQuarternary", hover);
            Set("LayerFillColorDefault", surface);
            Set("LayerFillColorAlt", raised);
            Set("CardBackgroundFillColorDefault", surface);
            Set("CardBackgroundFillColorSecondary", floor);
            Set("SmokeFillColorDefault", Color.FromArgb(0xB3, 0, 0, 0));

            // ---- Control fills: Discord's neutral button / input ---------------
            Set("ControlFillColorDefault", C("neutral"));
            Set("ControlFillColorSecondary", C("neutral-hover"));
            Set("ControlFillColorTertiary", C("neutral-pressed"));
            Set("ControlFillColorDisabled", A("neutral", 0x80));
            Set("ControlFillColorInputActive", floor);
            Set("ControlFillColorTransparent", transparent);
            Set("ControlSolidFillColorDefault", C("neutral"));
            Set("ControlStrongFillColorDefault", muted);
            Set("ControlStrongFillColorDisabled", disabled);
            Set("ControlAltFillColorSecondary", floor);
            Set("ControlAltFillColorTertiary", hover);
            Set("ControlAltFillColorQuarternary", C("surface-pressed"));
            Set("ControlAltFillColorDisabled", transparent);
            Set("SubtleFillColorTransparent", transparent);
            Set("SubtleFillColorSecondary", hover);
            Set("SubtleFillColorTertiary", C("surface-pressed"));
            Set("SubtleFillColorDisabled", transparent);

            // ---- Strokes: depth comes from surface steps, so lines stay quiet ---
            Set("ControlStrokeColorDefault", line);
            Set("ControlStrokeColorSecondary", line);
            Set("ControlStrokeColorOnAccentDefault", transparent);
            Set("ControlStrokeColorOnAccentSecondary", transparent);
            Set("ControlStrongStrokeColorDefault", muted);
            Set("ControlStrongStrokeColorDisabled", disabled);
            Set("CardStrokeColorDefault", dark ? transparent : line);
            Set("CardStrokeColorDefaultSolid", line);
            Set("SurfaceStrokeColorDefault", line);
            Set("SurfaceStrokeColorFlyout", dark ? floor : line);
            Set("DividerStrokeColorDefault", line);
            Set("FocusStrokeColorOuter", C("focus-ring"));
            Set("FocusStrokeColorInner", raised);

            // ---- Status ----------------------------------------------------------
            Set("SystemFillColorSuccess", C("presence-online"));
            Set("SystemFillColorCaution", C("presence-idle"));
            Set("SystemFillColorCritical", C("presence-dnd"));
            Set("SystemFillColorNeutral", C("presence-offline"));
            Set("SystemFillColorAttention", brand);
            Set("SystemFillColorSuccessBackground", A("presence-online", 0x26));
            Set("SystemFillColorCautionBackground", A("presence-idle", 0x26));
            Set("SystemFillColorCriticalBackground", A("presence-dnd", 0x26));
            Set("SystemFillColorAttentionBackground", C("brand-soft"));
            Set("SystemFillColorNeutralBackground", hover);

            // ---- Per-control keys the ModernWpf templates read -----------------
            Brushes(C("neutral"), "ButtonBackground");
            Brushes(C("neutral-hover"), "ButtonBackgroundPointerOver");
            Brushes(C("neutral-pressed"), "ButtonBackgroundPressed");
            Brushes(A("neutral", 0x80), "ButtonBackgroundDisabled");
            Brushes(dark ? Parse("#FFFFFF") : ink, "ButtonForeground", "ButtonForegroundPointerOver", "ButtonForegroundPressed");
            Brushes(disabled, "ButtonForegroundDisabled");
            Brushes(transparent, "ButtonBorderBrush", "ButtonBorderBrushPointerOver", "ButtonBorderBrushPressed", "ButtonBorderBrushDisabled");

            Brushes(brand, "AccentButtonBackground");
            Brushes(strong, "AccentButtonBackgroundPointerOver");
            Brushes(pressed, "AccentButtonBackgroundPressed");
            Brushes(A("brand", 0x66), "AccentButtonBackgroundDisabled");
            Brushes(onBrand, "AccentButtonForeground", "AccentButtonForegroundPointerOver", "AccentButtonForegroundPressed");
            Brushes(A("on-brand", 0x99), "AccentButtonForegroundDisabled");
            Brushes(transparent, "AccentButtonBorderBrush", "AccentButtonBorderBrushPointerOver", "AccentButtonBorderBrushPressed", "AccentButtonBorderBrushDisabled");

            Brushes(transparent, "HyperlinkButtonBackground", "HyperlinkButtonBorderBrush");
            Brushes(C("brand-ink"), "HyperlinkButtonForeground", "HyperlinkForeground");

            // Inputs sit on the floor colour, as Discord's text fields do.
            Brushes(floor, "TextControlBackground", "TextControlBackgroundPointerOver", "TextControlBackgroundFocused");
            Brushes(A("floor", 0x80), "TextControlBackgroundDisabled");
            Brushes(ink, "TextControlForeground", "TextControlForegroundPointerOver", "TextControlForegroundFocused");
            Brushes(disabled, "TextControlForegroundDisabled");
            Brushes(muted, "TextControlPlaceholderForeground", "TextControlPlaceholderForegroundPointerOver",
                "TextControlPlaceholderForegroundFocused", "TextControlHeaderForeground");
            Brushes(transparent, "TextControlBorderBrush", "TextControlBorderBrushPointerOver", "TextControlBorderBrushDisabled");
            Brushes(brand, "TextControlBorderBrushFocused");
            Brushes(muted, "TextControlButtonForeground");
            Brushes(transparent, "TextControlButtonBackground", "TextControlButtonBorderBrush");
            Brushes(Color.FromArgb(0x66, brand.R, brand.G, brand.B), "TextControlSelectionHighlightColor");

            Brushes(floor, "ComboBoxBackground", "ComboBoxBackgroundPointerOver", "ComboBoxBackgroundPressed",
                "ComboBoxBackgroundFocused", "ComboBoxBackgroundUnfocused");
            Brushes(A("floor", 0x80), "ComboBoxBackgroundDisabled");
            Brushes(ink, "ComboBoxForeground", "ComboBoxForegroundPointerOver", "ComboBoxForegroundPressed", "ComboBoxForegroundFocused");
            Brushes(disabled, "ComboBoxForegroundDisabled");
            Brushes(transparent, "ComboBoxBorderBrush", "ComboBoxBorderBrushPointerOver", "ComboBoxBorderBrushPressed", "ComboBoxBorderBrushDisabled");
            Brushes(muted, "ComboBoxDropDownGlyphForeground", "ComboBoxPlaceHolderForeground", "ComboBoxHeaderForeground");
            Brushes(dark ? floor : raised, "ComboBoxDropDownBackground");
            Brushes(dark ? floor : line, "ComboBoxDropDownBorderBrush");
            Brushes(ink, "ComboBoxDropDownForeground", "ComboBoxItemForeground", "ComboBoxItemForegroundPressed", "ComboBoxItemForegroundSelected");
            Brushes(transparent, "ComboBoxItemBackground");
            Brushes(hover, "ComboBoxItemBackgroundPointerOver");
            Brushes(C("surface-pressed"), "ComboBoxItemBackgroundPressed");
            Brushes(C("brand-soft"), "ComboBoxItemBackgroundSelected", "ComboBoxItemBackgroundSelectedPointerOver");
            Brushes(brand, "ComboBoxItemPillFillBrush");

            // CheckBox: the box fills with brand when checked, like Discord's.
            Brushes(transparent, "CheckBoxBackground", "CheckBoxBackgroundUnchecked", "CheckBoxBackgroundChecked", "CheckBoxBackgroundIndeterminate");
            Brushes(ink, "CheckBoxForegroundUnchecked", "CheckBoxForegroundChecked", "CheckBoxForegroundIndeterminate");
            Brushes(brand, "CheckBoxCheckBackgroundFillChecked", "CheckBoxCheckBackgroundFillIndeterminate");
            Brushes(strong, "CheckBoxCheckBackgroundFillCheckedPointerOver", "CheckBoxCheckBackgroundFillIndeterminatePointerOver");
            Brushes(pressed, "CheckBoxCheckBackgroundFillCheckedPressed", "CheckBoxCheckBackgroundFillIndeterminatePressed");
            Brushes(brand, "CheckBoxCheckBackgroundStrokeChecked", "CheckBoxCheckBackgroundStrokeIndeterminate");
            Brushes(muted, "CheckBoxCheckBackgroundStrokeUnchecked", "CheckBoxCheckBackgroundStrokeUncheckedPointerOver");
            Brushes(onBrand, "CheckBoxCheckGlyphForegroundChecked", "CheckBoxCheckGlyphForegroundIndeterminate",
                "CheckBoxCheckGlyphForegroundCheckedPointerOver", "CheckBoxCheckGlyphForegroundCheckedPressed");

            // Toggle switches: presence-online when On, as the brand book says.
            Brushes(C("presence-online"), "ToggleSwitchFillOn", "ToggleSwitchFillOnPointerOver", "ToggleSwitchStrokeOn", "ToggleSwitchStrokeOnPointerOver");
            Brushes(C("success-fill"), "ToggleSwitchFillOnPressed", "ToggleSwitchStrokeOnPressed");
            Brushes(C("presence-offline"), "ToggleSwitchFillOff", "ToggleSwitchFillOffPointerOver", "ToggleSwitchFillOffPressed");
            Brushes(transparent, "ToggleSwitchStrokeOff", "ToggleSwitchStrokeOffPointerOver", "ToggleSwitchStrokeOffPressed");
            Brushes(Parse("#FFFFFF"), "ToggleSwitchKnobFillOn", "ToggleSwitchKnobFillOff", "ToggleSwitchKnobFillOnPressed",
                "ToggleSwitchKnobFillOffPressed", "ToggleSwitchKnobFillOnPointerOver", "ToggleSwitchKnobFillOffPointerOver");

            Brushes(transparent, "ExpanderHeaderBorderBrush", "ExpanderContentBorderBrush");
            Brushes(surface, "ExpanderHeaderBackground");
            Brushes(surface, "ExpanderContentBackground");
            Brushes(ink, "ExpanderHeaderForeground", "ExpanderHeaderForegroundPressed", "ExpanderChevronForeground");

            Brushes(transparent, "ListViewItemBackground", "ListBoxItemBackground");
            Brushes(hover, "ListViewItemBackgroundPointerOver", "ListBoxItemBackgroundPointerOver");
            Brushes(C("surface-pressed"), "ListViewItemBackgroundPressed", "ListBoxItemBackgroundPressed");
            Brushes(C("brand-soft"), "ListViewItemBackgroundSelected", "ListBoxItemBackgroundSelected",
                "ListViewItemBackgroundSelectedPointerOver", "ListBoxItemBackgroundSelectedPointerOver");
            Brushes(brand, "ListViewItemPillFillBrush");
            Brushes(ink, "ListViewItemForeground", "ListBoxItemForeground", "ListViewItemForegroundSelected", "ListBoxItemForegroundSelected");

            Brushes(C("scroll-thumb"), "ScrollBarThumbFill", "ScrollBarThumbFillPointerOver", "ScrollBarThumbFillPressed", "ScrollBarPanningThumbBackground");
            Brushes(transparent, "ScrollBarTrackFill", "ScrollBarTrackStroke");
            Brushes(dark ? surface : C("surface"), "ScrollBarTrackFillPointerOver");

            Brushes(brand, "ProgressBarForeground", "ProgressRingForegroundThemeBrush");
            Brushes(hover, "ProgressBarBackground");

            Brushes(floor, "ToolTipBackground", "ToolTipBackgroundBrush");
            Brushes(ink, "ToolTipForeground", "ToolTipForegroundBrush");
            Brushes(dark ? floor : line, "ToolTipBorderBrush");

            Brushes(dark ? floor : raised, "FlyoutPresenterBackground", "MenuFlyoutPresenterBackground", "ContextMenuBackground");
            Brushes(dark ? floor : line, "FlyoutBorderThemeBrush", "MenuFlyoutPresenterBorderBrush", "ContextMenuBorderBrush");
            Brushes(ink, "ContextMenuForeground", "MenuFlyoutItemForeground");
            Brushes(brand, "MenuFlyoutItemBackgroundPointerOver");
            Brushes(line, "MenuFlyoutSeparatorBackground");

            Brushes(raised, "ContentDialogBackground");
            Brushes(ink, "ContentDialogForeground");
            Brushes(transparent, "ContentDialogBorderBrush");

            // Inside a presence card: the Discord profile preview.
            Brush("PresencePreviewBrush", dark ? floor : raised);
            Brush("PresencePreviewButtonBrush", C("neutral"));
            Brush("PresencePreviewButtonTextBrush", dark ? Parse("#FFFFFF") : ink);

            // Text selection in any TextBox.
            Brushes(Color.FromArgb(0x66, brand.R, brand.G, brand.B), "SystemControlHighlightAccentBrush");
            return d;
        }

        /// <summary>Theme-independent resources: fonts, shapes and sizes.</summary>
        public static ResourceDictionary Shared()
        {
            var d = new ResourceDictionary
            {
                ["ContentControlThemeFontFamily"] = SansFont,
                ["BrandSansFontFamily"] = SansFont,
                ["BrandDisplayFontFamily"] = DisplayFont,
                ["BrandMonoFontFamily"] = MonoFont,
                // radius-md for buttons and fields, radius-md for flyouts.
                ["ControlCornerRadius"] = new CornerRadius(8),
                ["OverlayCornerRadius"] = new CornerRadius(8),
                ["ButtonPadding"] = new Thickness(16, 6, 16, 7),
                ["ControlContentThemeFontSize"] = 14.0,
                ["TextControlThemePadding"] = new Thickness(12, 8, 12, 8),
            };
            return d;
        }

        /// <summary>Makes Figtree the inherited font of every window. Once, before any window exists.</summary>
        public static void ApplyDefaultFont()
        {
            try
            {
                TextElement.FontFamilyProperty.OverrideMetadata(typeof(Window),
                    new FrameworkPropertyMetadata(SansFont, FrameworkPropertyMetadataOptions.Inherits));
            }
            catch (ArgumentException) { /* already set */ }
        }

        internal static string PascalCase(string token)
        {
            var parts = token.Split('-');
            for (int i = 0; i < parts.Length; i++)
                parts[i] = char.ToUpperInvariant(parts[i][0]) + parts[i].Substring(1);
            return string.Concat(parts);
        }

        internal static Color Parse(string hex) => (Color)ColorConverter.ConvertFromString(hex);

        private static SolidColorBrush Freeze(SolidColorBrush b) { b.Freeze(); return b; }
    }
}

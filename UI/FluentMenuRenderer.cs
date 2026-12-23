/**
 * Richcord - Discord-style tray menu renderer
 * Custom ToolStripProfessionalRenderer for the tray context menu and its
 * drop-downs, following the brand book (brand/README.md, "Tray menu"): a
 * floor backdrop, ink item text, ink-muted secondary text and arrows, 1px
 * line separators, and Discord's context-menu hover: a brand (indigo) fill,
 * radius 4, with on-brand text, glyphs and checkmarks. Colours are the brand
 * theme keys (BrandTheme.cs) resolved at paint time, so the WinForms menu
 * follows the app's light/dark theme just like the WPF windows, including
 * live switches.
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

using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace Richcord.UI
{
    /// <summary>Discord-style renderer for the tray menu (floor backdrop, brand hover,
    /// line separators, ink text; colours from the brand theme keys). Drop-down
    /// submenus inherit this renderer automatically from the owning ContextMenuStrip.</summary>
    internal sealed class FluentMenuRenderer : ToolStripProfessionalRenderer
    {
        /// <summary>radius-sm: the item highlight's corner radius.</summary>
        private const int CornerRadius = 4;
        /// <summary>Horizontal inset of the hover highlight from the menu edge.</summary>
        private const int HighlightInset = 4;
        /// <summary>Horizontal inset of separators (Discord's: flush with the item text area).</summary>
        private const int SeparatorInset = 8;

        // ---- Brand palette (BrandTheme keys; fallbacks = the dark theme) -------
        internal static Color Floor => FromKey("FloorBrush", 0x1E, 0x1F, 0x22);
        internal static Color Ink => FromKey("InkBrush", 0xF2, 0xF3, 0xF5);
        internal static Color InkMuted => FromKey("InkMutedBrush", 0xB5, 0xBA, 0xC1);
        internal static Color Brand => FromKey("BrandBrush", 0x58, 0x65, 0xF2);
        internal static Color OnBrand => FromKey("OnBrandBrush", 0xFF, 0xFF, 0xFF);
        internal static Color Line => FromKey("LineBrush", 0x3F, 0x41, 0x47);

        /// <summary>The menu outline: invisible on the dark floor (depth comes from the
        /// flyout shadow), a 1px line on the light floor (as ContextMenuBorderBrush).</summary>
        private static Color Border
        {
            get
            {
                Color floor = Floor;
                return ThemePalette.RelativeLuminance(floor) < 0.4 ? floor : Line;
            }
        }

        public FluentMenuRenderer()
        {
            // Keep the popup window itself OS-shaped (rounded menu corners are a
            // window-level feature; only the item hover gets rounding).
            RoundedEdges = false;
        }

        private static bool IsHighlighted(ToolStripItem item)
            => (item.Selected || item.Pressed) && item.Enabled;

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            using (var brush = new SolidBrush(Floor))
                e.Graphics.FillRectangle(brush, e.AffectedBounds);
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            using (var pen = new Pen(Border))
            {
                var r = new Rectangle(0, 0, e.AffectedBounds.Width - 1, e.AffectedBounds.Height - 1);
                var hole = e.ConnectedArea;
                if (hole.IsEmpty || hole.Height <= 0)
                {
                    e.Graphics.DrawRectangle(pen, r);
                    return;
                }
                // A child dropdown joins its parent along e.ConnectedArea; leave
                // the border open there (like the base professional renderer) so
                // the submenu sits flush with the menu.
                e.Graphics.DrawLine(pen, r.Left, r.Top, r.Right, r.Top);
                e.Graphics.DrawLine(pen, r.Left, r.Bottom, r.Right, r.Bottom);
                if (hole.Left <= 0)
                {
                    e.Graphics.DrawLine(pen, r.Left, r.Top, r.Left, System.Math.Min(hole.Top - 1, r.Bottom));
                    e.Graphics.DrawLine(pen, r.Left, System.Math.Min(hole.Bottom + 1, r.Bottom), r.Left, r.Bottom);
                }
                else
                    e.Graphics.DrawLine(pen, r.Left, r.Top, r.Left, r.Bottom);
                if (hole.Right >= r.Right)
                {
                    e.Graphics.DrawLine(pen, r.Right, r.Top, r.Right, System.Math.Min(hole.Top - 1, r.Bottom));
                    e.Graphics.DrawLine(pen, r.Right, System.Math.Min(hole.Bottom + 1, r.Bottom), r.Right, r.Bottom);
                }
                else
                    e.Graphics.DrawLine(pen, r.Right, r.Top, r.Right, r.Bottom);
            }
        }

        protected override void OnRenderImageMargin(ToolStripRenderEventArgs e)
        {
            // The default image margin draws a light gradient bar; keep the floor.
            using (var brush = new SolidBrush(Floor))
                e.Graphics.FillRectangle(brush, e.AffectedBounds);
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            var item = e.Item;
            if (IsHighlighted(item) && item.Width > HighlightInset * 2 + 2 && item.Height > 2)
            {
                // Discord's context-menu hover: an indigo pill-ish fill, radius 4.
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(HighlightInset, 1, item.Width - HighlightInset * 2, item.Height - 2);
                using (var path = RoundedRect(rect, CornerRadius))
                using (var brush = new SolidBrush(Brand))
                    g.FillPath(brush, path);
            }
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            if (!e.Item.Enabled) e.TextColor = InkMuted;
            else e.TextColor = IsHighlighted(e.Item) ? OnBrand : Ink;
            base.OnRenderItemText(e);
        }

        protected override void OnRenderItemImage(ToolStripItemImageRenderEventArgs e)
        {
            // Menu images are single-colour Segoe Fluent glyphs (ink-muted, or the
            // accent for an ON toggle). On the brand hover they are redrawn in
            // on-brand so an indigo ON glyph does not vanish into the indigo fill.
            if (e.Image != null && IsHighlighted(e.Item) && !e.ImageRectangle.IsEmpty)
            {
                Color c = OnBrand;
                var matrix = new ColorMatrix(new[]
                {
                    new float[] { 0, 0, 0, 0, 0 },
                    new float[] { 0, 0, 0, 0, 0 },
                    new float[] { 0, 0, 0, 0, 0 },
                    new float[] { 0, 0, 0, 1, 0 },
                    new float[] { c.R / 255f, c.G / 255f, c.B / 255f, 0, 1 }
                });
                using (var attrs = new ImageAttributes())
                {
                    attrs.SetColorMatrix(matrix);
                    e.Graphics.DrawImage(e.Image, e.ImageRectangle, 0, 0, e.Image.Width, e.Image.Height,
                        GraphicsUnit.Pixel, attrs);
                }
                return;
            }
            base.OnRenderItemImage(e);
        }

        protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
        {
            // Brand checkmark (replaces the default gray system check); on-brand on hover.
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = e.ImageRectangle;
            float x = r.Left + r.Width / 2f - 4f;
            float y = r.Top + r.Height / 2f - 2f;
            // AccentGlyph: the accent blended until it keeps 3:1 against the menu.
            Color color = IsHighlighted(e.Item) ? OnBrand : ThemePalette.AccentGlyph;
            using (var pen = new Pen(color, 2f))
                g.DrawLines(pen, new[]
                {
                    new PointF(x, y + 2f),
                    new PointF(x + 3f, y + 5f),
                    new PointF(x + 8f, y - 1f)
                });
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            if (e.Vertical) { base.OnRenderSeparator(e); return; }
            // 1px line, inset from the edges like Discord's menu dividers.
            var rect = e.Item.ContentRectangle;
            int y = rect.Top + rect.Height / 2;
            using (var pen = new Pen(Line))
                e.Graphics.DrawLine(pen, rect.Left + SeparatorInset, y, rect.Right - SeparatorInset, y);
        }

        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
        {
            e.ArrowColor = e.Item != null && IsHighlighted(e.Item) ? OnBrand : InkMuted;
            base.OnRenderArrow(e);
        }

        private static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        /// <summary>Reads a brand theme brush (same lookup as ThemePalette.FromKey,
        /// which is private there); falls back to the dark brand colour.</summary>
        private static Color FromKey(string key, byte r, byte g, byte b)
        {
            try
            {
                var brush = System.Windows.Application.Current?.TryFindResource(key)
                    as System.Windows.Media.SolidColorBrush;
                if (brush != null)
                {
                    var c = brush.Color;
                    double alpha = System.Math.Round(c.A * brush.Opacity);
                    return Color.FromArgb((byte)alpha, c.R, c.G, c.B);
                }
            }
            catch { }
            return Color.FromArgb(r, g, b);
        }
    }
}

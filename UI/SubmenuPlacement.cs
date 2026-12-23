/**
 * geetRPCS - Tray submenu placement
 * WinForms places tray submenus with a visible gap from the parent menu
 * (worse with per-monitor DPI and Windows 11's popup chrome). Every submenu
 * is moved to the spot a native menu uses: its edge against the parent
 * menu's edge (sharing the 1px border) and its first item level with the
 * hovered item, flipped to the left when there is no room on the right and
 * kept inside the monitor's work area.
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
using System.Drawing;
using System.Windows.Forms;

namespace geetRPCS.UI
{
    internal static class SubmenuPlacement
    {
        /// <summary>The submenu overlaps the parent by this many pixels so the two
        /// hairline borders become one (no gap, no double line).</summary>
        internal const int BorderOverlap = 1;

        /// <summary>Hooks every submenu (recursively) of a freshly built menu.</summary>
        public static void AttachAll(ToolStrip menu)
        {
            if (menu == null) return;
            foreach (ToolStripItem item in menu.Items)
            {
                if (item is not ToolStripMenuItem mi || !mi.HasDropDownItems) continue;
                Attach(mi);
                AttachAll(mi.DropDown);
            }
        }

        private static void Attach(ToolStripMenuItem item)
        {
            // Opening: fix the position before the window becomes visible (no
            // flicker). Opened: re-apply once the final size is known.
            item.DropDown.Opening += (_, __) => Place(item);
            item.DropDown.Opened += (_, __) => Place(item);
        }

        private static void Place(ToolStripMenuItem item)
        {
            try
            {
                var sub = item.DropDown;
                if (sub == null || sub.IsDisposed || item.Owner is not ToolStripDropDown parent || parent.IsDisposed) return;
                if (!parent.Visible) return;

                Rectangle parentBounds = parent.Bounds;                    // screen coordinates
                Rectangle itemScreen = parent.RectangleToScreen(item.Bounds);
                Size size = sub.Size.Width > 0 ? sub.Size : sub.GetPreferredSize(Size.Empty);
                int firstItemTop = sub.Items.Count > 0 ? Math.Max(0, sub.Items[0].Bounds.Top) : sub.Padding.Top;
                Rectangle work = Screen.FromRectangle(itemScreen).WorkingArea;

                var target = Compute(parentBounds, itemScreen, size, firstItemTop, work);
                if (sub.Location != target) sub.Location = target;
            }
            catch (Exception ex)
            {
                Services.LogService.Log($"Submenu placement failed: {ex.Message}", "DEBUG", "TrayMenu");
            }
        }

        /// <summary>Pure placement math (unit-tested): right of the parent when it
        /// fits, otherwise left; first item level with the hovered item; clamped
        /// to the work area.</summary>
        internal static Point Compute(Rectangle parentBounds, Rectangle itemScreen, Size submenu, int firstItemTop, Rectangle workArea)
        {
            int x = parentBounds.Right - BorderOverlap;
            if (x + submenu.Width > workArea.Right)
                x = parentBounds.Left - submenu.Width + BorderOverlap;
            if (x < workArea.Left) x = workArea.Left;

            int y = itemScreen.Top - firstItemTop;
            if (y + submenu.Height > workArea.Bottom) y = workArea.Bottom - submenu.Height;
            if (y < workArea.Top) y = workArea.Top;
            return new Point(x, y);
        }
    }
}

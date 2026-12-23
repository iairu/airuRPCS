/**
 * Richcord - Presence Assets
 * Manages image assets for Rich Presence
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
using System.Linq;
using DiscordRPC;
using Richcord.Models;
using Richcord.Services;

namespace Richcord.Utils
{
    internal static class PresenceAssets
    {
        public static void Reload() => AppConfigManager.Reload();
        public static Assets ForApp(string processName, Assets fallback)
        {
            // Effective entry so the user's largeKey/largeText override wins
            // over the apps.json value.
            var app = AppConfigManager.GetEffectiveApp(processName);
            AppOverrideConfig ov = null;
            if (app != null) SettingsService.Instance.AppOverrides.TryGetValue(app.Process, out ov);
            var assets = new Assets
            {
                // Apps with no artwork of their own get the user's chosen
                // fallback icon (an image URL) instead of the generic logo.
                LargeImageKey = FallbackIcons.ResolveLargeKey(app, ov, fallback.LargeImageKey),
                LargeImageText = app?.LargeText ?? fallback.LargeImageText,
                SmallImageKey = FallbackIcons.DefaultSmallKey, // the Richcord badge
                SmallImageText = "Richcord"       // "Patented" text
            };
            return assets;
        }
    }
}

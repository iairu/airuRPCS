/**
 * geetRPCS - Fallback icons for apps without Discord artwork.
 * Many apps (everything added from a PC scan, and the entries that share the
 * default application) only have the generic app logo. Discord accepts an
 * https image URL as the large image key, so the user can pick a fun icon
 * (Linus, Tux, a few Twemoji) or paste any image URL, and it replaces the
 * generic logo for exactly those apps. Apps with real artwork, and apps whose
 * large key the user set by hand, are never touched.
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
using System.Linq;
using geetRPCS.Models;

namespace geetRPCS.Services
{
    internal sealed class FallbackIcon
    {
        public string Id { get; init; }
        public string Name { get; init; }
        /// <summary>Image URL; null = keep the app's default logo.</summary>
        public string Url { get; init; }
    }

    internal static class FallbackIcons
    {
        /// <summary>The generic logo key of the default Discord application.</summary>
        public const string DefaultLogoKey = "geetrpcs-logo";
        public const string DefaultId = "default";

        /// <summary>Files live in assets/presence-icons, served by jsDelivr pinned to
        /// the commit that added them, so the URLs never change under Discord.</summary>
        private const string Base =
            "https://cdn.jsdelivr.net/gh/iairu/airuRPCS@0cd806a942f28f8bb8e030e4cdf26cdb206fed26/assets/presence-icons/";

        /// <summary>Icons added in a later commit, pinned to that commit.</summary>
        private const string Base2 =
            "https://cdn.jsdelivr.net/gh/iairu/airuRPCS@25aa5002f51aea2973473626dc96efaa2523f1cc/assets/presence-icons/";

        public static readonly IReadOnlyList<FallbackIcon> All = new List<FallbackIcon>
        {
            new FallbackIcon { Id = DefaultId, Name = "App logo", Url = null },
            new FallbackIcon { Id = "linus", Name = "Linus (Torvalds)", Url = Base + "linus.jpg" },
            new FallbackIcon { Id = "linus-ltt", Name = "Linus (LTT)", Url = Base2 + "linus-ltt.jpg" },
            new FallbackIcon { Id = "tux", Name = "Tux", Url = Base + "tux.png" },
            new FallbackIcon { Id = "moai", Name = "Moai", Url = Base + "moai.png" },
            new FallbackIcon { Id = "nerd", Name = "Nerd", Url = Base + "nerd.png" },
            new FallbackIcon { Id = "fire", Name = "This is fine", Url = Base + "fire.png" },
            new FallbackIcon { Id = "skull", Name = "Skull", Url = Base + "skull.png" },
            new FallbackIcon { Id = "brain", Name = "Big brain", Url = Base + "brain.png" },
            new FallbackIcon { Id = "coffee", Name = "Coffee", Url = Base + "coffee.png" },
            new FallbackIcon { Id = "duck", Name = "Rubber duck", Url = Base + "duck.png" },
            new FallbackIcon { Id = "frog", Name = "Frog", Url = Base + "frog.png" },
        };

        /// <summary>True for a value Discord accepts as an external image key.</summary>
        public static bool IsImageUrl(string value)
            => !string.IsNullOrWhiteSpace(value)
               && value.Length <= 256
               && value.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
               && Uri.TryCreate(value, UriKind.Absolute, out _);

        /// <summary>Resolves the saved setting (an icon id, or a custom https URL)
        /// to an image URL; null means "keep the default logo".</summary>
        public static string GetUrl(string setting)
        {
            if (string.IsNullOrWhiteSpace(setting)) return null;
            if (IsImageUrl(setting)) return setting.Trim();
            return All.FirstOrDefault(i => string.Equals(i.Id, setting, StringComparison.OrdinalIgnoreCase))?.Url;
        }

        /// <summary>The app shows only the generic logo: no large key of its own
        /// (custom/scanned apps) or the default application's logo.</summary>
        public static bool LacksArtwork(string largeKey, string defaultKey)
            => string.IsNullOrWhiteSpace(largeKey)
               || string.Equals(largeKey, DefaultLogoKey, StringComparison.OrdinalIgnoreCase)
               || (!string.IsNullOrWhiteSpace(defaultKey) && string.Equals(largeKey, defaultKey, StringComparison.OrdinalIgnoreCase));

        /// <summary>Large image key for an app: its own key, unless it lacks
        /// artwork and the user did not set a key by hand, in which case the
        /// chosen fallback icon wins. Pure, so it is unit-testable.</summary>
        public static string ResolveLargeKey(AppConfig effective, AppOverrideConfig ov, string defaultKey, string setting)
        {
            string own = !string.IsNullOrWhiteSpace(effective?.LargeKey) ? effective.LargeKey : defaultKey;
            if (!string.IsNullOrWhiteSpace(ov?.LargeKey)) return own;
            if (!LacksArtwork(effective?.LargeKey, defaultKey)) return own;
            return GetUrl(setting) ?? own;
        }

        /// <summary>Uses the live settings.</summary>
        public static string ResolveLargeKey(AppConfig effective, AppOverrideConfig ov, string defaultKey)
            => ResolveLargeKey(effective, ov, defaultKey, SettingsService.Instance.FallbackIcon);
    }
}

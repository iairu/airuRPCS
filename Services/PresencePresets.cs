/**
 * geetRPCS - Presence Presets
 * One-click presence "styles" applied to every app at once (picked from the
 * chip row in the Presence Studio). A preset only supplies the Details/State
 * TEMPLATES; per-app overrides still win, and the "witty" preset keeps the
 * classic apps.json behavior. Also owns the {linus_text} placeholder used by
 * the Linus preset.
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
    internal sealed class PresencePreset
    {
        public string Id { get; init; }
        public string Emoji { get; init; }
        public string Name { get; init; }
        public string Description { get; init; }
        /// <summary>Details template. null = inherit (apps.json / config.json).</summary>
        public string Details { get; init; }
        /// <summary>State template. null = inherit, "" = no state line.</summary>
        public string State { get; init; }
    }

    internal static class PresencePresets
    {
        public const string DefaultId = "witty";
        public const string LinusId = "linus";

        /// <summary>Lines served by {linus_text}. Classic Linus Torvalds
        /// mailing-list energy, all under Discord's 128-char field limit.</summary>
        internal static readonly IReadOnlyList<string> LinusLines = new[]
        {
            "Talk is cheap. Show me the code.",
            "WE DO NOT BREAK USERSPACE!",
            "NVIDIA, f*** you! 🖕",
            "Bad programmers worry about the code. Good ones worry about data structures.",
            "Only wimps use tape backup. Real men upload it to FTP and let the world mirror it.",
            "Given enough eyeballs, all bugs are shallow.",
            "Just a hobby, won't be big and professional like gnu.",
            "Theory and practice sometimes clash. Theory loses. Every single time.",
            "If you need more than 3 levels of indentation, you're screwed anyway.",
            "Intelligence is the ability to avoid doing work, yet getting the work done.",
            "I'm not a visionary. I'm an engineer.",
        };

        public static IReadOnlyList<PresencePreset> All { get; } = new[]
        {
            new PresencePreset
            {
                Id = DefaultId, Emoji = "✨", Name = "Witty",
                Description = "Rotating jokes tailored to each app (the classic airuRPCS look).",
            },
            new PresencePreset
            {
                Id = "focused", Emoji = "🎯", Name = "Focused",
                Description = "Says what you are working on and shows the open file.",
                Details = "Working on {app_name}", State = "{window_title}",
            },
            new PresencePreset
            {
                Id = "minimal", Emoji = "🪶", Name = "Minimal",
                Description = "Just the app name. Nothing else.",
                Details = "{app_name}", State = "",
            },
            new PresencePreset
            {
                Id = "lockedin", Emoji = "🔥", Name = "Locked in",
                Description = "Let everyone know you are in the zone.",
                Details = "Locked in on {app_name}", State = "Do not disturb, cooking 🔥",
            },
            new PresencePreset
            {
                Id = "incognito", Emoji = "🕶️", Name = "Incognito",
                Description = "Shows that you are busy, never what you are doing.",
                Details = "Busy", State = "Doing important things",
            },
            new PresencePreset
            {
                Id = LinusId, Emoji = "🐧", Name = "Linus",
                Description = "Linus Torvalds quotes, rotating every minute. Talk is cheap.",
                Details = "{linus_text}", State = "{app_name} · Linus mode 🐧",
            },
        };

        public static PresencePreset Get(string id)
            => All.FirstOrDefault(p => string.Equals(p.Id, id, StringComparison.OrdinalIgnoreCase))
               ?? All[0];

        /// <summary>The preset selected in settings.json (falls back to witty).</summary>
        public static PresencePreset Active => Get(SettingsService.Instance.ActivePreset);

        /// <summary>Details template precedence: user override &gt; preset &gt;
        /// apps.json customDetails &gt; config.json activeDetails.</summary>
        internal static string ResolveDetails(AppOverrideConfig ov, AppConfig app, PresencePreset preset, Config cfg)
        {
            if (!string.IsNullOrWhiteSpace(ov?.Details)) return ov.Details;
            if (preset?.Details != null) return preset.Details;
            if (!string.IsNullOrWhiteSpace(app?.CustomDetails)) return app.CustomDetails;
            return cfg?.Discord?.ActiveDetails ?? "";
        }

        /// <summary>State template precedence: user override &gt; preset &gt;
        /// config.json activeState.</summary>
        internal static string ResolveState(AppOverrideConfig ov, PresencePreset preset, Config cfg)
        {
            if (!string.IsNullOrWhiteSpace(ov?.State)) return ov.State;
            if (preset?.State != null) return preset.State;
            return cfg?.Discord?.ActiveState ?? "";
        }

        // ----- {linus_text} rotation (same 60s cadence as witty texts) -----
        private static readonly object _gate = new object();
        private static readonly Random _random = new Random();
        private static readonly Dictionary<string, (string Text, DateTime At)> _linusCache =
            new Dictionary<string, (string, DateTime)>(StringComparer.OrdinalIgnoreCase);
        private static readonly TimeSpan Rotation = TimeSpan.FromSeconds(60);

        public static string GetLinusLine(string processName)
        {
            string key = processName ?? "";
            lock (_gate)
            {
                if (_linusCache.TryGetValue(key, out var hit) && DateTime.Now - hit.At < Rotation)
                    return hit.Text;
                string next;
                int guard = 0;
                do { next = LinusLines[_random.Next(LinusLines.Count)]; }
                while (hit.Text == next && ++guard < 5);
                _linusCache[key] = (next, DateTime.Now);
                return next;
            }
        }
    }
}

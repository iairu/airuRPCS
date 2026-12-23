/**
 * Richcord - Presence image loader for the Presence Studio cards.
 * Two async, cached sources:
 *   - Discord application assets (same CDN + on-disk cache format as the
 *     Presence Preview window: assets_{appId}.json + {appId}_{key}.png), so
 *     the two windows share downloads;
 *   - the program's own exe icon, extracted locally (works offline and for
 *     apps that have no Discord art).
 * Concurrency is capped so a 2-column grid of 60 cards does not fire 60
 * requests at once; failures (offline, 429) quietly return null.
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
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Richcord.Services;

namespace Richcord.UI.Modern
{
    internal static class PresenceImages
    {
        private static readonly HttpClient _http = CreateClient();
        private static readonly SemaphoreSlim _netGate = new SemaphoreSlim(4);
        private static readonly SemaphoreSlim _iconGate = new SemaphoreSlim(2);
        private static readonly ConcurrentDictionary<string, Task<Dictionary<string, string>>> _mappings =
            new ConcurrentDictionary<string, Task<Dictionary<string, string>>>();
        private static readonly ConcurrentDictionary<string, Task<ImageSource>> _assets =
            new ConcurrentDictionary<string, Task<ImageSource>>(StringComparer.OrdinalIgnoreCase);
        private static readonly ConcurrentDictionary<string, Task<ImageSource>> _icons =
            new ConcurrentDictionary<string, Task<ImageSource>>(StringComparer.OrdinalIgnoreCase);
        private static readonly TimeSpan MappingMaxAge = TimeSpan.FromDays(7);

        private static string CacheDir => Utils.AppPaths.ImageCacheDir;

        private static HttpClient CreateClient()
        {
            var c = new HttpClient { Timeout = TimeSpan.FromSeconds(12) };
            c.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "Richcord/1.0");
            return c;
        }

        /// <summary>Frees decoded bitmaps (called when the studio closes).</summary>
        public static void TrimMemory()
        {
            _assets.Clear();
            _icons.Clear();
        }

        // ------------------------------------------------------------------
        // Exe icons
        // ------------------------------------------------------------------
        public static Task<ImageSource> GetExeIconAsync(string exePath)
        {
            if (string.IsNullOrEmpty(exePath)) return Task.FromResult<ImageSource>(null);
            return _icons.GetOrAdd(exePath, p => Task.Run(async () =>
            {
                await _iconGate.WaitAsync().ConfigureAwait(false);
                try
                {
                    if (!File.Exists(p)) return null;
                    using var icon = System.Drawing.Icon.ExtractIcon(p, 0, 48)
                                     ?? System.Drawing.Icon.ExtractAssociatedIcon(p);
                    if (icon == null) return null;
                    var src = Imaging.CreateBitmapSourceFromHIcon(icon.Handle, Int32Rect.Empty,
                        BitmapSizeOptions.FromEmptyOptions());
                    src.Freeze();
                    return (ImageSource)src;
                }
                catch { return null; }
                finally { _iconGate.Release(); }
            }));
        }

        // ------------------------------------------------------------------
        // Discord application assets
        // ------------------------------------------------------------------
        public static Task<ImageSource> GetDiscordAssetAsync(string applicationId, string key)
        {
            if (string.IsNullOrWhiteSpace(applicationId) || string.IsNullOrWhiteSpace(key))
                return Task.FromResult<ImageSource>(null);
            string cacheKey = $"{applicationId}_{key.ToLowerInvariant()}";
            return _assets.GetOrAdd(cacheKey, _ => LoadAssetAsync(applicationId, key.ToLowerInvariant(), cacheKey));
        }

        private static async Task<ImageSource> LoadAssetAsync(string appId, string keyLower, string cacheKey)
        {
            try
            {
                string disk = Path.Combine(CacheDir, cacheKey + ".png");
                if (File.Exists(disk))
                {
                    var cached = Decode(await File.ReadAllBytesAsync(disk).ConfigureAwait(false));
                    if (cached != null) return cached;
                }
                string assetId = keyLower;
                if (!long.TryParse(keyLower, out _))
                {
                    var map = await _mappings.GetOrAdd(appId, LoadMappingAsync).ConfigureAwait(false);
                    if (map == null || !map.TryGetValue(keyLower, out assetId)) return null;
                }
                byte[] bytes;
                await _netGate.WaitAsync().ConfigureAwait(false);
                try
                {
                    using var resp = await _http.GetAsync(
                        $"https://cdn.discordapp.com/app-assets/{appId}/{assetId}.png?size=128").ConfigureAwait(false);
                    if (!resp.IsSuccessStatusCode) return null;
                    bytes = await resp.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
                }
                finally { _netGate.Release(); }
                var img = Decode(bytes);
                if (img != null)
                {
                    try { Directory.CreateDirectory(CacheDir); await File.WriteAllBytesAsync(disk, bytes).ConfigureAwait(false); }
                    catch { }
                }
                return img;
            }
            catch (Exception ex)
            {
                LogService.Log($"Asset load failed ({appId}/{keyLower}): {ex.Message}", "DEBUG", "PresenceStudio");
                return null;
            }
        }

        private static async Task<Dictionary<string, string>> LoadMappingAsync(string appId)
        {
            string file = Path.Combine(CacheDir, $"assets_{appId}.json");
            try
            {
                if (File.Exists(file) && DateTime.Now - File.GetLastWriteTime(file) < MappingMaxAge)
                {
                    var cached = JsonSerializer.Deserialize(await File.ReadAllTextAsync(file).ConfigureAwait(false),
                        Utils.JsonContext.Default.DictionaryStringString);
                    if (cached != null && cached.Count > 0) return cached;
                }
            }
            catch { }

            await _netGate.WaitAsync().ConfigureAwait(false);
            try
            {
                using var resp = await _http.GetAsync(
                    $"https://discord.com/api/v10/oauth2/applications/{appId}/assets").ConfigureAwait(false);
                if (!resp.IsSuccessStatusCode)
                {
                    // Let a later open retry instead of caching the failure forever.
                    _mappings.TryRemove(appId, out _);
                    return null;
                }
                var assets = JsonSerializer.Deserialize(await resp.Content.ReadAsStringAsync().ConfigureAwait(false),
                    Utils.JsonContext.Default.ListDiscordAsset);
                var map = new Dictionary<string, string>();
                if (assets != null)
                    foreach (var a in assets)
                        if (!string.IsNullOrEmpty(a.Name) && !string.IsNullOrEmpty(a.Id))
                            map[a.Name.ToLowerInvariant()] = a.Id;
                try
                {
                    Directory.CreateDirectory(CacheDir);
                    await File.WriteAllTextAsync(file,
                        JsonSerializer.Serialize(map, Utils.JsonContext.Default.DictionaryStringString)).ConfigureAwait(false);
                }
                catch { }
                return map;
            }
            catch
            {
                _mappings.TryRemove(appId, out _);
                return null;
            }
            finally { _netGate.Release(); }
        }

        // ------------------------------------------------------------------
        // Plain image URLs (fallback icons, custom URL large keys)
        // ------------------------------------------------------------------
        public static Task<ImageSource> GetUrlImageAsync(string url)
        {
            if (!FallbackIcons.IsImageUrl(url)) return Task.FromResult<ImageSource>(null);
            return _assets.GetOrAdd("url:" + url, _ => LoadUrlAsync(url));
        }

        private static async Task<ImageSource> LoadUrlAsync(string url)
        {
            string disk = Path.Combine(CacheDir, "url_" + Hash(url) + ".img");
            try
            {
                if (File.Exists(disk))
                {
                    var cached = Decode(await File.ReadAllBytesAsync(disk).ConfigureAwait(false));
                    if (cached != null) return cached;
                }
                byte[] bytes;
                await _netGate.WaitAsync().ConfigureAwait(false);
                try
                {
                    using var resp = await _http.GetAsync(url).ConfigureAwait(false);
                    if (!resp.IsSuccessStatusCode) { _assets.TryRemove("url:" + url, out _); return null; }
                    bytes = await resp.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
                }
                finally { _netGate.Release(); }
                var img = Decode(bytes);
                if (img != null)
                {
                    try { Directory.CreateDirectory(CacheDir); await File.WriteAllBytesAsync(disk, bytes).ConfigureAwait(false); }
                    catch { }
                }
                else _assets.TryRemove("url:" + url, out _);
                return img;
            }
            catch (Exception ex)
            {
                _assets.TryRemove("url:" + url, out _);
                LogService.Log($"Image URL load failed ({url}): {ex.Message}", "DEBUG", "PresenceStudio");
                return null;
            }
        }

        private static string Hash(string s)
        {
            var h = System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(s));
            return Convert.ToHexString(h, 0, 12).ToLowerInvariant();
        }

        private static ImageSource Decode(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0) return null;
            try
            {
                using var ms = new MemoryStream(bytes);
                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.DecodePixelWidth = 128;
                bmp.StreamSource = ms;
                bmp.EndInit();
                bmp.Freeze();
                return bmp;
            }
            catch { return null; }
        }
    }
}

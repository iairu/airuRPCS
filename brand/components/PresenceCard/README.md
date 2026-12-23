# PresenceCard

A preview of exactly how an app's Rich Presence will look on a Discord profile, and the tile people click in the Presence Studio to turn that app on or off.

- Layout follows Discord's activity block: an eyebrow heading ("PLAYING A GAME", "USING VISUAL STUDIO CODE"), 80px large art with `radius-md`, an optional 28px round small image in its corner, then title, details, state and elapsed time.
- `selected` (shown on the profile) draws a `brand` border on `brand-soft`; `muted` (switched off) dims the card. No other states.
- Without `largeImage` the card shows the app's initial on `brand`; in the app, apps without art fall back to the user's chosen fallback icon.
- The consumer provides the strings (already filled from presets and placeholders) and image URLs. Long lines truncate with an ellipsis, as on Discord.

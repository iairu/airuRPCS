# Richcord brand book

<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="previews/cover-dark.png">
    <img src="previews/cover-light.png" alt="Richcord: rich presence for Discord." width="100%">
  </picture>
</p>

**Rich presence for Discord.**

Richcord is a Windows tray app that shows what you are doing (the game, editor or tool in front of you) as a Discord Rich Presence. It scans your PC, previews each app's presence as a Discord-style card, and lets you switch them on with a click. The brand borrows the feel of Discord's own software (dark-first surfaces, one bright indigo, round friendly shapes, presence-dot colours) so Richcord looks at home next to it, while keeping its own name, mark and voice.

> Richcord is an independent project and is not affiliated with or endorsed by Discord Inc. "Discord" is used only to say what Richcord works with. Never use Discord's logo, the Clyde mascot or Discord's wordmark in Richcord material.

## Name and tagline

- The name is **Richcord**: one word, capital R, never "RichCord", "Rich Cord" or "richCord". The lowercase **richcord** form exists only inside the wordmark artwork.
- The tagline is **Rich presence for Discord.** Sentence case, with the full stop. Use it under the name on the installer, the About screen, the README header and release banners.
- The program is `Richcord.exe` and its data lives in `%LOCALAPPDATA%\Richcord`. The project began as geetRPCS by geetcr4ck: credit it as "based on geetRPCS", never as a second name.

## Voice

Friendly, quick and a little playful, like a friend telling you what's on in the server. Short sentences, plain verbs, second person.

- Do: "Pick what shows on your profile." "Steam is now visible." "Paused: nothing is shared."
- Do: one joke at most per screen, and only in presence lines (the Witty and Linus styles), never in errors or settings.
- Don't: "Successfully enabled the Rich Presence integration module." Don't shout (no ALL CAPS sentences, no "!!!"), no emoji in UI labels or errors.
- Toggles always say their state: "Run on Windows startup: On". Errors say what happened and what to do next: "Discord isn't running. Open Discord and Richcord will connect by itself."

## Logo

The mark is a rich presence card in miniature: an indigo rounded tile (corner radius 28% of its side) holding a white avatar disc with a green **status dot** cut into its corner, and two text lines. It says "what you're up to, on your profile" without words.

The files are in [`logos/`](logos/).

| File | Use |
| --- | --- |
| [`richcord-mark.svg`](logos/richcord-mark.svg) | App icon, tray icon, favicon, avatar of the Discord application. Full colour on any ground. |
| [`richcord-mark-mono.svg`](logos/richcord-mark-mono.svg) | One ink (`currentColor`), cut-outs transparent: watermarks, embossing, single-colour print. |
| [`richcord-wordmark-dark.svg`](logos/richcord-wordmark-dark.svg) | Mark + wordmark for dark grounds (`floor`, `surface`, `surface-raised` dark). |
| [`richcord-wordmark-light.svg`](logos/richcord-wordmark-light.svg) | Mark + wordmark for light grounds. |
| [`richcord-wordmark-mono.svg`](logos/richcord-wordmark-mono.svg) | One-ink lockup, for example in `brand` on white. |

- Clear space: half the tile's side on every edge. Minimum size: 16px tile on screen (the tray), 24px for the wordmark lockup's height.
- The wordmark is set in Unbounded Bold, lowercase, tracked −2%, and drawn as outlines: do not retype it.
- Don't recolour the tile away from `brand`, don't change the green dot to another status colour, don't add outlines, gradients or shadows, don't rotate it, and don't place the full-colour mark on a `brand` ground (use mono in `on-brand` there).

## Colour

Dark is the primary theme, as in Discord; light is supported everywhere. Colours are semantic tokens; never paste hex values into UI.

- **Indigo (`brand`)** is the one bright colour. It marks the single most important action on a screen (a primary Button), the selected card and the logo tile. Text on it is `on-brand`. Links and brand-coloured words use `brand-ink`, which is tuned to stay readable on every surface.
- **Surfaces stack from deep to raised**: `floor` (window chrome, tray menu), `surface` (side panels), `surface-raised` (main content and cards), with `surface-hover` for hover and `line` for 1px dividers. Depth comes from these steps, not from borders or heavy shadows.
- **Text** is `ink` for primary and `ink-muted` for secondary. Both pass 4.5:1 on every surface in both themes.
- **Presence colours** are status, not decoration: `presence-online` (online, playing, a Toggle that is On), `presence-idle` (paused), `presence-dnd` (private mode, destructive actions, errors) and `presence-offline` (not detected). They appear as dots, toggles and icons, never as text colour. A dot always sits in a ring of the surface it is on, which also keeps idle-yellow visible on white.
- `focus-ring` is reserved for keyboard focus.

| Token | Dark | Light | Use |
| --- | --- | --- | --- |
| `brand` | `#5865F2` | `#5865F2` | Richcord Indigo: the logo tile, primary buttons, selected states. Fills only; never body text. White text on it is 4.6:1. |
| `brand-strong` | `#4752C4` | `#4752C4` | Hover/pressed state of brand fills; also the fill for small white text (6.4:1). |
| `brand-ink` | `#949CF7` | `#4752C4` | Links and brand-coloured text on surface, surface-raised and floor (5.0:1 or better in both themes). |
| `brand-soft` | `#3B3F7A` | `#E0E3FF` | Tint behind a selected card, a 'new' badge or a highlighted row; ink text on it. |
| `on-brand` | `#FFFFFF` | `#FFFFFF` | Text and icons on brand or brand-strong fills. |
| `floor` | `#1E1F22` | `#E3E5E8` | Deepest layer: window chrome, tray menu backdrop, the app's sidebar rail. |
| `surface` | `#2B2D31` | `#F2F3F5` | Panels and secondary columns (Presence Studio sidebar, settings lists). |
| `surface-raised` | `#313338` | `#FFFFFF` | Main content background and cards. The default page ground. |
| `surface-hover` | `#3F4147` | `#E8E9EC` | Hover fill for list rows, menu items and secondary buttons. |
| `line` | `#3F4147` | `#D4D7DC` | Hairline dividers and card outlines (1px). |
| `ink` | `#F2F3F5` | `#060607` | Primary text and headings on every surface and on brand-soft (11:1+). |
| `ink-muted` | `#B5BAC1` | `#4E5058` | Secondary text: presence details, timestamps, helper text (6.3:1+ on every surface). |
| `presence-online` | `#23A55A` | `#23A55A` | Status dot 'online / playing', a Toggle that is on, success. Icon/dot only (3:1+), never text. |
| `presence-idle` | `#F0B232` | `#F0B232` | Status dot 'idle / paused'. Only 1.9:1 on white: always drawn inside a ring of the surface colour, never alone on light grounds. |
| `presence-dnd` | `#F23F43` | `#D83A42` | Status dot 'do not disturb / private mode', destructive buttons, errors. |
| `presence-offline` | `#80848E` | `#80848E` | Status dot 'offline / not detected', disabled icons. |
| `success-fill` | `#248046` | `#248046` | Fill of a success Button ('Turn on all'); on-brand text on it (4.9:1). |
| `success-fill-strong` | `#1A6334` | `#1A6334` | Hover/pressed state of success-fill. |
| `danger-fill` | `#DA373C` | `#DA373C` | Fill of a danger Button ('Remove all shortcuts'); on-brand text on it (4.6:1). |
| `danger-fill-strong` | `#A12828` | `#A12828` | Hover/pressed state of danger-fill. |
| `focus-ring` | `#00A8FC` | `#00A8FC` | Keyboard focus: a 2px ring outside the control with a 2px gap in the ground colour. |

## Type

- **Unbounded** (SIL Open Font License) for display: wide, round and loud, used sparingly for hero titles and banners (`display-xl`, `display-lg`).
- **Figtree** (SIL Open Font License) for everything else: friendly, compact, legible at 12px. Both families ship in [`fonts/`](fonts/) (with [`OFL.txt`](fonts/OFL.txt)) and are embedded in the app; the stack falls back to Segoe UI Variable.
- **Cascadia Mono** for process names (`Code.exe`), placeholders (`{app}`, `{linus_text}`) and log lines.
- Sentence case for titles and buttons. The `eyebrow` style is set in uppercase for section labels ("PLAYING A GAME"), echoing Discord's activity headers.

## Shape, space and depth

- Round, never sharp: `radius-md` (8px) for buttons and art, `radius-lg` (16px) for cards and panels, `radius-pill` only for toggle tracks and dots. Chips and choice buttons are rounded rectangles at `radius-md`, never stretched ellipses. Circles for avatars and dots.
- A 4px base grid: `space-2` inside a card's text stack, `space-4` card padding, `space-6` between cards, `space-8` between sections.
- Shadows only for things that float above the window: `shadow-flyout` for the tray menu and submenus, `shadow-card` on a hovered presence card.

## Iconography

Richcord's app UI uses the Windows **Segoe Fluent Icons** glyph set at 16px, in `ink-muted` and `ink` on hover, so it sits naturally in the Windows tray and settings. Don't mix in Discord's icons. Status is shown with a StatusDot, not an icon.

## Product surfaces

<p><img src="previews/presencecard-dark.png" alt="Presence cards" width="100%"></p>

- **Presence card** (the PresenceCard component): the heart of the product. It mirrors how the presence will look on a Discord profile: large art at 80px with `radius-md`, the small image as a 28px circle in its corner, then title, details, state and elapsed time.
- **Presence Studio**: a two-column grid of presence cards on `surface-raised`, a `surface` sidebar of Quick Styles, one primary Button.
- **Tray menu**: `floor` flyout with `shadow-flyout`, `small` text, toggles labelled ": On" / ": Off", submenus flush with the menu.
- **Installer**: the wordmark on the welcome screen, tagline beneath, `brand` primary button.

## Components

Live previews: open any `components/<Name>/preview.html` in a browser (add `?theme=light` for light).

| Component | Preview |
| --- | --- |
| [Button](components/Button/README.md) | <img src="previews/button-dark.png" alt="Buttons" width="560"> |
| [StatusDot](components/StatusDot/README.md) | <img src="previews/statusdot-dark.png" alt="Status dots" width="560"> |
| [PresenceCard](components/PresenceCard/README.md) | <img src="previews/presencecard-dark.png" alt="Presence cards" width="560"> |
| [Toggle](components/Toggle/README.md) | <img src="previews/toggle-dark.png" alt="Toggles" width="560"> |

Light-theme renders are next to them in [`previews/`](previews/).

## Using this system on the web

Colours are CSS custom properties from [`tokens.css`](tokens.css) (`var(--brand)`, `var(--surface-raised)`); the first theme (`dark`) is the default and `[data-theme="light"]` switches. `tokens.css` also loads the fonts from `fonts/`. Components live in [`components/bundle.js`](components/bundle.js) as `window.Richcord` (Button, StatusDot, PresenceCard, Toggle) and expect React 18 and [`components/bundle.css`](components/bundle.css) on the page. [`tokens.json`](tokens.json) is the source of truth for every value.

## Folder

| Path | What |
| --- | --- |
| `README.md` | This brand book. |
| `tokens.json`, `tokens.css` | Colour, type, spacing, radius and shadow tokens. |
| `logos/` | Mark and wordmark SVGs. |
| `fonts/` | Figtree and Unbounded (OFL). |
| `components/` | Reference components with previews. |
| `previews/` | Rendered previews, dark and light. |

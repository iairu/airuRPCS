# Toggle

An on/off setting that always says its state in words, as Richcord's tray does: "Run on Windows startup: On".

- Track is `presence-offline` when off and `presence-online` when on; the thumb is `on-brand`.
- The whole row is the hit target and highlights with `surface-hover`; label in `ink`, the ": On" / ": Off" suffix in `ink-muted`.
- The consumer provides `label`, `checked` and `onChange`; set `showState={false}` only where the state is announced elsewhere.

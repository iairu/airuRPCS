# StatusDot

A presence status as a coloured dot inside a ring of the ground it sits on, the same language as Discord's avatar dots.

- `online` (presence-online): an app is detected and shown. `idle` (presence-idle): presence paused. `dnd` (presence-dnd): private mode, nothing is shared. `offline` (presence-offline): no app detected or Discord not running.
- The ring takes `--rc-ring` (default `surface-raised`); set it to the colour behind the dot, for example on an avatar.
- Never use the colours alone as text; pair a dot with a word where the meaning matters ("Paused").

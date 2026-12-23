# Button

The one control for actions: **primary** (`brand`) at most once per view, for the thing the screen is for ("Scan my PC", "Save"); **secondary** for everything else; **success** and **danger** only to confirm turning many things on or removing them; **link** for an inline action in running text.

- Labels are verbs in sentence case: "Turn on all", not "OK" or "Yes".
- `md` (38px) in windows and dialogs, `sm` (32px) inside cards and rows.
- The consumer provides the label and `onClick`; disabled buttons keep their label and drop to 50% opacity.

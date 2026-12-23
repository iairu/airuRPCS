import type * as React from 'react';
export interface ButtonProps extends React.ButtonHTMLAttributes<HTMLButtonElement> {
  /** primary = brand, once per view; secondary = neutral; success / danger = confirm / destroy; link = inline text action */
  variant?: 'primary' | 'secondary' | 'success' | 'danger' | 'link';
  size?: 'md' | 'sm';
}
export declare function Button(props: ButtonProps): React.ReactElement;
export interface StatusDotProps {
  status?: 'online' | 'idle' | 'dnd' | 'offline';
  /** dot diameter in px (default 12); the ring is a quarter of it, min 2px */
  size?: number;
  /** accessible name; defaults to the status name */
  label?: string;
}
export declare function StatusDot(props: StatusDotProps): React.ReactElement;
export interface PresenceCardProps {
  /** activity header, e.g. "Playing a game", "Using Visual Studio Code" */
  heading?: string;
  title: string;
  details?: string;
  state?: string;
  /** "12:04" style; rendered as "12:04 elapsed" */
  elapsed?: string;
  largeImage?: string;
  smallImage?: string;
  /** shown on the profile (Presence Studio: toggled on) */
  selected?: boolean;
  /** toggled off: dimmed */
  muted?: boolean;
}
export declare function PresenceCard(props: PresenceCardProps): React.ReactElement;
export interface ToggleProps {
  label: string;
  checked?: boolean;
  disabled?: boolean;
  /** append ": On" / ": Off" to the label (default true) */
  showState?: boolean;
  onChange?: (checked: boolean) => void;
}
export declare function Toggle(props: ToggleProps): React.ReactElement;
declare global { interface Window { Richcord: { Button: typeof Button; StatusDot: typeof StatusDot; PresenceCard: typeof PresenceCard; Toggle: typeof Toggle } } }

# BlazorSugar Design Contract & AI Specification

Use this document as the visual and implementation contract when building with BlazorSugar.

## Design Philosophy

- Modern, calm interfaces with clear semantic hierarchy.
- Prefer whitespace, typography, and surface elevation levels over excessive borders or loud colors.
- Use one strong accent (`--accent`) for primary actions and semantic colors (`--success`, `--warning`, `--danger`) strictly for state.
- Compose interfaces with compound components (`SugarCardHeader`, `SugarCardBody`, `SugarCardFooter`, `SugarButtonGroup`, etc.).

## Semantic Tokens (OKLCH)

All components adapt automatically between light and dark modes via CSS variables:

| Token | Semantic Role |
| :--- | :--- |
| `--background` / `--foreground` | Canvas background and primary text |
| `--surface` / `--surface-foreground` | Cards, panels, non-overlay containers |
| `--surface-secondary` | Nested panels, low-emphasis zones |
| `--surface-tertiary` | Stronger surface separations |
| `--overlay` / `--overlay-foreground` | Popovers, modals, menus, tooltips |
| `--accent` / `--accent-foreground` | Primary brand actions and focus rings |
| `--field-background` | Form field backgrounds |
| `--border` | Subtle component boundaries |
| `--separator` | Structural dividers |
| `--radius` | Base radius (0.5rem / 8px). Field radius is calc(var(--radius) * 1.5) |

## Tailwind CSS v4 Utilities

BlazorSugar maps semantic tokens directly into Tailwind v4 `@theme`:
- `bg-background`, `text-foreground`
- `bg-surface`, `bg-surface-secondary`
- `bg-accent`, `text-accent-foreground`
- `border-border`, `border-separator`
- `rounded-xl`, `shadow-surface`, `shadow-overlay`

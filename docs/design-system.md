# Banking System Design System

## Design Direction

This UI is intentionally positioned between:

- luxury financial software
- executive banking operations tooling
- warm, premium enterprise dashboards

The product should feel:

- precise
- controlled
- premium
- legible under pressure

It should not drift toward:

- cold neon SaaS
- playful consumer fintech
- generic bootstrap admin layouts

## Visual Foundations

Primary visual themes:

- deep green-black command surfaces
- warm ivory content planes
- orange / copper action accents
- serif editorial headlines paired with clean sans-serif body text

Core tokens live in:

- [site.css](/Users/agent47/Desktop/All%20Projects/banking-system/src/BankingSystem.Api/wwwroot/css/site.css:1)

Important variables:

- `--bg`, `--bg-soft`
- `--panel`, `--panel-strong`, `--panel-dark`
- `--accent`, `--accent-deep`, `--accent-warm`
- `--text`, `--text-strong`, `--muted`
- `--radius-*`
- `--shadow-*`

## Typography

Use cases:

- serif headlines for major page identity and executive sections
- sans-serif for controls, tables, labels, and workflow language

Rules:

- hero titles should usually land in 2 lines on desktop
- avoid ultra-narrow stacked headline columns
- eyebrow labels stay uppercase and compact
- body text should stay below `60ch` where practical

## Layout Rules

Authenticated pages should keep this hierarchy:

1. workspace strip
2. page hero
3. command/supporting metrics
4. operational panels
5. tables or workflow forms

Hero layout rule:

- main message left
- signal / summary card right
- no giant unused whitespace columns

Responsive rule:

- desktop favors composed grid balance
- tablet collapses secondary rails earlier
- mobile prioritizes readability and control access over visual theater

## Motion Rules

Motion is allowed when it signals system liveliness, not novelty.

Good motion:

- slow ambient drift
- staggered panel reveal
- active-state sheen
- subtle bar-fill animation

Bad motion:

- constant bouncing
- exaggerated parallax
- looping distractions near form controls

All motion must degrade cleanly under:

- `prefers-reduced-motion`

## Interaction Rules

Buttons:

- primary actions use warm accent gradients
- secondary actions stay quieter and darker

Forms:

- labels always visible
- focus states must be obvious
- error states should be immediate and readable

Navigation:

- active destination must be unmistakable
- hover motion should be subtle and directional

## Accessibility Rules

Minimum expectations:

- keyboard-focus visibility everywhere
- skip link present
- semantic nav landmarks
- strong enough contrast for body and control text
- alert messaging for validation and auth failures

## UI Review Checklist

Before merging visual changes, check:

- does the page still feel warm and premium?
- is the hero balanced on desktop?
- does mobile collapse without awkward overflow?
- are focus states visible?
- did motion stay restrained?
- did a dark panel accidentally inherit weak text contrast?
- are money values prominent but not noisy?

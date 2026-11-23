---
name: Logistics Dispatch & Warehouse Console
colors:
  surface: '#f6faff'
  surface-dim: '#d2dbe4'
  surface-bright: '#f6faff'
  surface-container-lowest: '#ffffff'
  surface-container-low: '#ecf5fe'
  surface-container: '#e6eff8'
  surface-container-high: '#e0e9f2'
  surface-container-highest: '#dbe4ed'
  on-surface: '#141d23'
  on-surface-variant: '#454653'
  inverse-surface: '#293138'
  inverse-on-surface: '#e9f2fb'
  outline: '#757685'
  outline-variant: '#c6c5d6'
  surface-tint: '#4151c8'
  primary: '#3f4fc6'
  on-primary: '#ffffff'
  primary-container: '#5969e0'
  on-primary-container: '#fffbff'
  inverse-primary: '#bcc2ff'
  secondary: '#00668a'
  on-secondary: '#ffffff'
  secondary-container: '#49c4ff'
  on-secondary-container: '#004f6d'
  tertiary: '#006b29'
  on-tertiary: '#ffffff'
  tertiary-container: '#008736'
  on-tertiary-container: '#f7fff2'
  error: '#ba1a1a'
  on-error: '#ffffff'
  error-container: '#ffdad6'
  on-error-container: '#93000a'
  primary-fixed: '#dfe0ff'
  primary-fixed-dim: '#bcc2ff'
  on-primary-fixed: '#000b62'
  on-primary-fixed-variant: '#2637b0'
  secondary-fixed: '#c4e7ff'
  secondary-fixed-dim: '#7cd0ff'
  on-secondary-fixed: '#001e2c'
  on-secondary-fixed-variant: '#004c69'
  tertiary-fixed: '#81fc94'
  tertiary-fixed-dim: '#64df7b'
  on-tertiary-fixed: '#002108'
  on-tertiary-fixed-variant: '#00531e'
  background: '#f6faff'
  on-background: '#141d23'
  surface-variant: '#dbe4ed'
typography:
  headline-xl:
    fontFamily: Nunito Sans
    fontSize: 30px
    fontWeight: '700'
    lineHeight: 38px
  headline-lg:
    fontFamily: Nunito Sans
    fontSize: 24px
    fontWeight: '700'
    lineHeight: 32px
  headline-md:
    fontFamily: Nunito Sans
    fontSize: 20px
    fontWeight: '600'
    lineHeight: 28px
  headline-sm:
    fontFamily: Nunito Sans
    fontSize: 16px
    fontWeight: '600'
    lineHeight: 24px
  body-lg:
    fontFamily: Nunito Sans
    fontSize: 15px
    fontWeight: '400'
    lineHeight: 24px
  body-md:
    fontFamily: Nunito Sans
    fontSize: 13px
    fontWeight: '400'
    lineHeight: 20px
  body-sm:
    fontFamily: Nunito Sans
    fontSize: 12px
    fontWeight: '400'
    lineHeight: 18px
  label-lg:
    fontFamily: Nunito Sans
    fontSize: 14px
    fontWeight: '600'
    lineHeight: 20px
  label-md:
    fontFamily: Nunito Sans
    fontSize: 12px
    fontWeight: '600'
    lineHeight: 16px
    letterSpacing: 0.3px
  label-sm:
    fontFamily: Nunito Sans
    fontSize: 10px
    fontWeight: '700'
    lineHeight: 14px
    letterSpacing: 0.5px
rounded:
  sm: 0.125rem
  DEFAULT: 0.25rem
  md: 0.375rem
  lg: 0.5rem
  xl: 0.75rem
  full: 9999px
spacing:
  gutter: 1.5rem
  gutter-mobile: 0.75rem
  margin: 1.875rem
  margin-mobile: 1rem
  space-xs: 0.25rem
  space-sm: 0.5rem
  space-md: 1rem
  space-lg: 1.5rem
  space-xl: 2rem
---

## Brand & Style

This design system expresses a refined, enterprise-grade admin aesthetic tailored for high-density logistics monitoring, automated warehouse routing, and fleet control. The core personality is orderly, authoritative, agile, and lucid. 

Visual style aligns with modern executive operations:
- **Style Archetype:** Modern Corporate Admin with subtle depth and clean surfaces.
- **Visual Balance:** Cool-tinted slate neutral backdrops paired with crisp white analytical cards, anchored by a deep royal indigo primary accent that guides operational actions.
- **Density:** Medium-compact UI density engineered to reduce cognitive fatigue during continuous 8-hour monitoring cycles while presenting deep statistical tables, tracking timelines, and route maps clearly.

## Colors

The palette establishes immediate functional hierarchy through purposeful chromatic accents set against neutral surfaces.

- **Primary (`#6777ef`):** Deep royal indigo. Used for primary interactive triggers, active navigation items, table focus states, and primary KPI callouts.
- **Secondary / Informational (`#3abaf4`):** Crisp sky cyan. Reserved for telemetry indicators, live route pathways, transit metrics, and informative notification pills.
- **Tertiary / Success (`#47c363`):** Vivid emerald. Signifies optimized paths, completed dispatches, healthy automated guided vehicles (AGV), and dock availability.
- **Warning (`#ffa426`):** Warm amber. Used for queue congestions, dwell-time warnings, and maintenance alerts.
- **Danger (`#fc544b`):** Bright coral crimson. Flags delivery exceptions, route blocks, and inventory variance thresholds.
- **Canvas & Surface Architecture:**
  - Application Canvas: `#f4f6f9` (Cool Slate Neutral)
  - Surface Containers / Cards: `#ffffff` (Pure White)
  - Dividers & Outlines: `#e4e6fc` and `#ebedf2`
  - Typography Primary: `#34395e` (Deep Marine Navy)
  - Typography Muted / Labels: `#868e96` and `#6c757d`

## Typography

The typography system uses **Nunito Sans** uniformly across headlines, interface controls, and numerical data representations. Its balanced proportions and open counters deliver superior legibility in dense admin tables, telemetry listings, and dashboard widgets.

- **Headlines:** Clean and weighted (`600` to `700`) to demarcate module containers and dashboard view headers without overwhelming tabular content.
- **Body:** Standardized at `13px` (`body-md`) for standard data rows and description strings, preserving vertical screen economy.
- **Labels & Microcopy:** Tracked with positive letter-spacing (`0.3px` to `0.5px`) and structured weights (`600` to `700`) for navigation groupings, table headers, and status badges.
- **Numerics:** Use tabular numerals (`font-variant-numeric: tabular-nums`) across all metrics, latency clocks, and warehouse inventory counts to prevent horizontal jitter during real-time data streaming.

## Layout & Spacing

The layout utilizes a structured 12-column responsive fluid grid anchored by a fixed left sidebar navigation and an auxiliary sticky contextual header bar.

- **Grid Architecture:**
  - Desktop (>= 1200px): Fixed sidebar at 250px width, fluid main content area, 12 columns, 24px (`1.5rem`) gutters, 30px (`1.875rem`) outer margin.
  - Tablet (768px – 1199px): Collapsible icon-only mini sidebar (65px width), 16px gutters, 20px margins.
  - Mobile (< 768px): Off-canvas navigation drawer, single-column reflow, 12px gutters, 16px margins.
- **Spacing Rhythm:** Built around an 8px base rhythm with 4px sub-increments for compact admin components:
  - `space-xs` (4px): Micro-spacing between icons and adjoining inline text, badge inner paddings.
  - `space-sm` (8px): Gaps between form labels and inputs, button inner vertical padding, list item gaps.
  - `space-md` (16px): Internal padding for standard table cells, metric tiles, and modal bodies.
  - `space-lg` (24px): Padding within major analytical cards, metric summary containers, and filter bars.
  - `space-xl` (32px): Vertical distance between distinct operational dashboard sections.

## Elevation & Depth

Visual hierarchy uses ultra-subtle, wide-diffusion ambient shadows over high-contrast white card surfaces, avoiding heavy borders or harsh drop shadows.

- **Level 0 (Flat / Canvas):** Applied to the main view canvas (`#f4f6f9`). No shadow.
- **Level 1 (Card / Resting Surface):** Applied to data tables, chart containers, metric tiles, and sidebar modules. 
  - Treatment: `box-shadow: 0 4px 20px 0 rgba(0, 0, 0, 0.05);` with an optional hairline border `1px solid #f2f2f8`.
- **Level 2 (Hover / Interactive Surface):** Applied when hovering over actionable route cards, order list items, or clickable KPI widgets.
  - Treatment: `box-shadow: 0 8px 26px 0 rgba(0, 0, 0, 0.08); transform: translateY(-2px);` with smooth transition (`all 0.25s ease-in-out`).
- **Level 3 (Overlay / Menus):** Applied to user profile drop-downs, date-range pickers, action overflow menus, and floating tooltips.
  - Treatment: `box-shadow: 0 10px 30px 0 rgba(0, 0, 0, 0.1); border: 1px solid #e4e6fc;`
- **Level 4 (Modals & Drawers):** Applied to dispatch confirmation dialogues, truck load editors, and slide-in shipment detail panels.
  - Treatment: `box-shadow: 0 15px 45px 0 rgba(0, 0, 0, 0.15);` accompanied by a semi-opaque neutral backdrop overlay (`rgba(0, 0, 0, 0.4)`).

## Shapes

The interface adopts a refined, soft rectangular geometry (Level 1) that communicates precision and structural efficiency suitable for enterprise enterprise workflows.

- **Standard Elements (0.25rem / 4px):** Form input controls, dropdown select triggers, small action buttons, table row highlights, and tabs.
- **Card Containers (0.5rem / 8px):** Primary analytical cards, warehouse grid panels, KPI blocks, and modals.
- **Special Status Badges & Pills (9999px / Full Round):** Filter chips, dispatch state tags (`In Transit`, `Staged`, `Delayed`), AGV battery indicators, and numerical counters.

## Components

### Buttons
- **Primary:** Background `#6777ef`, foreground `#ffffff`, 0.25rem border-radius, font weight 600, padding `8px 16px`. Active state transitions to `#5a6be8`. Subtle box-shadow: `0 2px 6px rgba(103, 119, 239, 0.3)`.
- **Secondary / Outline:** Background `transparent`, border `1px solid #e4e6fc`, foreground `#34395e`. On hover: background `#f4f6f9`.
- **Icon Actions:** Compact 34px × 34px squares with soft radius, neutral hover tint, used strictly for quick row actions (edit route, print manifest, reorder queue).

### Form Controls & Inputs
- **Text Inputs & Dropdowns:** Height 42px (compact 36px variant for tables), border `1px solid #e4e6fc`, background `#ffffff`, radius 4px, font size 13px. Focus state triggers border `#6777ef` with glow shadow `0 0 0 0.2rem rgba(103, 119, 239, 0.15)`.
- **Checkboxes & Radios:** 18px dimensions, 3px corner radius for checkboxes, border `#dce0ec`. Selected state fills with `#6777ef` with crisp white checkmark vector.

### Status Badges & Chips
- Designed with light tint fills and matching high-contrast text for immediate scanning:
  - *Success (Optimized / Delivered):* Background `rgba(71, 195, 99, 0.15)`, text `#3bb156`.
  - *Info (Staged / In-Hub):* Background `rgba(58, 186, 244, 0.15)`, text `#24a3dc`.
  - *Warning (Capacity Alert):* Background `rgba(255, 164, 38, 0.15)`, text `#e08c19`.
  - *Danger (Critical Block / Delay):* Background `rgba(252, 84, 75, 0.15)`, text `#ea4239`.

### Data Tables
- Crisp, modern administrative tables featuring a subtle light header band (`#f9fafd`), uppercase 11px muted label typography (`#868e96`), cell padding `12px 16px`, fine row borders (`1px solid #f2f2f8`), and soft hover tinting (`#fafbfe`).

### Cards & Metric Tiles
- Pure white surfaces, 8px radius, Level 1 shadow. Header sections feature clean 16px titles, subtle separator lines, and right-aligned card options or date range triggers. KPI cards combine a prominent numeric metric (`24px`, bold), small delta pill (+12.4%), and a 48px rounded icon badge tinted with primary or secondary color alphas.

### Navigation & Breadcrumbs
- **Sidebar:** Crisp off-white (`#ffffff`) or light slate theme with uppercase section dividers (`10px`, bold, `#868e96`). Active links highlighted with left accent border (`3px solid #6777ef`), primary colored icon, and soft `#f4f6f9` background fill.
- **Breadcrumbs:** Flat, minimalist inline links separated by clean `/` glyphs, terminal node in `#34395e` bold.
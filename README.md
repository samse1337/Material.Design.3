<div align="center">

<img src="https://raw.githubusercontent.com/samse1337/Material.Design.3/main/docs/images/icon.png" alt="Material.Design.3 Logo" width="104" height="104" />

# Material.Design.3

**A comprehensive Material Design 3 & Material 3 Expressive UI control library for Avalonia UI**

**English** | [简体中文](https://github.com/samse1337/Material.Design.3/blob/main/README.zh-CN.md)

[![NuGet](https://img.shields.io/nuget/v/Material.Design.3?logo=nuget&color=6750A4&label=NuGet)](https://www.nuget.org/packages/Material.Design.3/)
[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![Avalonia](https://img.shields.io/badge/Avalonia-12.1.5-8B44AC)](https://avaloniaui.net/)
[![Controls](https://img.shields.io/badge/Controls-50%2B-0B57D0)](#component-catalog--previews)
[![Expressive Shapes](https://img.shields.io/badge/Expressive%20Shapes-36-7D5260)](#motion-physics--36-expressive-shapes)
[![License: MIT](https://img.shields.io/badge/License-MIT-386A20)](https://github.com/samse1337/Material.Design.3/blob/main/LICENSE)

</div>

---

`Material.Design.3` brings **Google Material Design 3** and the **Material 3 Expressive** design language natively to desktop **Avalonia UI** (`.NET 10` / `Avalonia 12.1.5`), complete with a VSync-synchronized **2nd-order damped spring physics engine**, **36 pre-sampled 96-point morphing contours**, an **OKLCH perceptual Material You dynamic color engine**, and **50+ production-ready controls** engineered specifically for desktop precision and multi-refresh-rate smoothness.

<table>
  <tr>
    <td align="center" width="50%">
      <strong>Dark Mode (M3 Baseline · Expressive)</strong><br/><br/>
      <img src="https://raw.githubusercontent.com/samse1337/Material.Design.3/main/docs/images/hero-dark.png" alt="Material.Design.3 Dark Mode Hero Preview" width="100%" />
    </td>
    <td align="center" width="50%">
      <strong>Light Mode (Google Blue · Expressive)</strong><br/><br/>
      <img src="https://raw.githubusercontent.com/samse1337/Material.Design.3/main/docs/images/hero-light.png" alt="Material.Design.3 Light Mode Hero Preview" width="100%" />
    </td>
  </tr>
</table>

---

## Table of Contents

- [Highlights](#highlights)
- [Installation](#installation)
- [Quick Start](#quick-start)
- [Dynamic OKLCH Theming & Presets](#dynamic-oklch-theming--presets)
- [Component Catalog & Previews](#component-catalog--previews)
  - [Actions](#1-actions)
  - [Communication & Progress](#2-communication--progress)
  - [Containment & Overlays](#3-containment--overlays)
  - [Navigation](#4-navigation)
  - [Selection & Pickers](#5-selection--pickers)
  - [Text Inputs & Search](#6-text-inputs--search)
  - [Motion Physics & 36 Expressive Shapes](#7-motion-physics--36-expressive-shapes)
  - [Desktop & Extended Controls](#8-desktop--extended-controls)
- [Project Architecture](#project-architecture)
- [Running Demo & Tests](#running-demo--tests)
- [License](#license)

---

## Highlights

- **50+ Controls & Primitives** organized cleanly across 7 functional modules under a unified `MaterialDesign3.Controls` namespace (`https://material.design/avalonia` in XAML).
- **120Hz / 144Hz VSync Spring Physics (`M3SpringSolver` & `M3VsyncLoop`)** — continuous sub-stepped 2nd-order damped spring physics preserving momentum across mid-flight interrupts, switching dynamically between **Expressive** and **Standard** motion schemes.
- **36 Official M3 Expressive Morphing Shapes (`M3ExpressiveShapes`)** — every shape (`Circle`, `Cookie4`–`Cookie12`, `SoftBurst`, `Clover4`, `Heart`, `PixelCircle`, etc.) is normalized to a **96-point closed contour**, enabling arbitrary shape-to-shape spring morphing inside `M3MorphShape`, `M3Avatar`, and `M3ShapeLoadingIndicator`.
- **Material You OKLCH Dynamic Palette Engine (`M3ThemeManager`)** — generate complete dark/light palettes with Accent, Fixed (`PrimaryFixed`, `SecondaryFixed`, `TertiaryFixed`), 5-step Surface Container elevation tones, and `Standard` / `Medium` / `High` contrast levels from any hex seed or 12 official presets.
- **Desktop Ergonomics Built-In**:
  - Chromeless `TextBox.m3-bare` integration eliminating double Fluent focus frames inside `M3TextField`, `M3SearchBar`, and `M3SearchView`.
  - `M3ScrollGuard` preventing nested `ScrollViewer` wheel bleed inside `M3DataTable`, `M3DatePicker`, `M3Menu`, `M3SearchView`, `M3SideSheet`, and `M3BottomSheet`.
  - Shadow-bleed decoupled visual hosts ensuring rounded elevation shadows never clip to rectangular bounds.
  - Hover-bridged `M3Tooltip` rich popups and full keyboard/pointer interaction.

---

## Installation

### Prerequisites

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) or later
- Avalonia `12.1.5` (pulled automatically as a transitive package dependency)

### Install via .NET CLI

```bash
dotnet add package Material.Design.3
```

Or add directly to your `.csproj`:

```xml
<ItemGroup>
  <PackageReference Include="Material.Design.3" Version="1.0.0" />
</ItemGroup>
```

---

## Quick Start

### 1. Register `MaterialTheme` in `App.axaml`

Add the `xmlns:m3="https://material.design/avalonia"` namespace and drop `<m3:MaterialTheme />` into `Application.Styles`:

```xml
<Application xmlns="https://github.com/avaloniaui"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:m3="https://material.design/avalonia"
             x:Class="YourApp.App"
             RequestedThemeVariant="Dark">
    <Application.Styles>
        <FluentTheme />
        <m3:MaterialTheme PresetId="m3-baseline"
                          ThemeMode="Dark"
                          MotionScheme="Expressive" />
    </Application.Styles>
</Application>
```

Initialize `M3ThemeManager` in `App.axaml.cs`:

```csharp
using Avalonia;
using Avalonia.Markup.Xaml;
using MaterialDesign3.Theming;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
        M3ThemeManager.Instance.Initialize();
    }
}
```

### 2. Build Views in XAML or C#

```xml
<Window xmlns="https://github.com/avaloniaui"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:m3="https://material.design/avalonia"
        x:Class="YourApp.MainWindow"
        Background="{DynamicResource M3Surface}"
        Width="960" Height="640">

    <StackPanel Margin="24" Spacing="16">
        <m3:M3Banner Title="Material 3 Ready"
                     Message="Dynamic OKLCH palettes and 120Hz spring animations are active."
                     Tone="Info"
                     PrimaryActionText="Explore"
                     IsDismissible="True" />

        <m3:M3Card Variant="Elevated" CardCornerRadius="16">
            <StackPanel Spacing="12">
                <m3:M3TextField Label="Project Name"
                                PlaceholderText="Enter your app name..."
                                LeadingIcon="Sparkle" />

                <StackPanel Orientation="Horizontal" Spacing="12">
                    <m3:M3Button Variant="Filled" IconKind="Bolt" Text="Get Started" />
                    <m3:M3Button Variant="Tonal" IconKind="Palette" Text="Switch Theme" />
                    <m3:M3Button Variant="Outlined" Text="Documentation" />
                </StackPanel>
            </StackPanel>
        </m3:M3Card>
    </StackPanel>
</Window>
```

---

## Dynamic OKLCH Theming & Presets

All tokens update live across the entire visual tree without recreating windows:

```csharp
using MaterialDesign3.Theming;

// Switch Dark / Light / System
M3ThemeManager.Instance.SetThemeMode(M3ThemeMode.Light);
M3ThemeManager.Instance.ToggleDarkLight();

// Apply any built-in official preset
M3ThemeManager.Instance.ApplyPreset("google-blue", M3ThemeMode.Dark);

// Generate a perceptual OKLCH palette from any custom hex color
M3ThemeManager.Instance.SetCustomSeed("#006E4B");

// Tune motion scheme, accessibility contrast, and color scheme variant
M3ThemeManager.Instance.SetMotionScheme(M3MotionScheme.Expressive); // or Standard
M3ThemeManager.Instance.SetContrastLevel(M3ContrastLevel.High);    // Standard, Medium, High
M3ThemeManager.Instance.SetSchemeVariant(M3SchemeVariant.Vibrant);   // TonalSpot, Expressive, Vibrant, Neutral, Monochrome
```

### Built-in Seed Presets (`M3ThemeManager.Presets`)

| Preset ID | Display Name | Seed Hex | Preset ID | Display Name | Seed Hex |
| :--- | :--- | :---: | :--- | :--- | :---: |
| `m3-baseline` | M3 Baseline | `#6750A4` | `pixel-sakura` | Sakura | `#D81B60` |
| `google-blue` | Google Blue | `#0B57D0` | `pixel-amber` | Amber | `#C25700` |
| `pixel-sage` | Pixel Sage | `#386A20` | `pixel-emerald` | Emerald | `#006E4B` |
| `pixel-rose` | Pixel Rose | `#984061` | `pixel-indigo` | Indigo | `#3B5BA9` |
| `pixel-sand` | Pixel Sand | `#7D5700` | `pixel-mint` | Mint | `#006B5E` |
| `pixel-lagoon` | Pixel Lagoon | `#006874` | `pixel-slate` | Slate | `#4A6278` |

---

## Component Catalog & Previews

All controls live in namespace **`MaterialDesign3.Controls`** (`xmlns:m3="https://material.design/avalonia"`).

### 1. Actions

| Control | Description & Highlights |
| :--- | :--- |
| `M3Button` | 6 variants (`Filled`, `Tonal`, `Elevated`, `Outlined`, `Text`, `Danger`), 5 sizes (`ExtraSmall`–`ExtraLarge`), 120Hz spring shape morph on press, optional leading icon & loading state |
| `M3ButtonGroup` | `Standard` & `Connected` layouts, `Single` / `Multi` selection modes, neighbor spring-squeeze physics on interaction |
| `M3Fab` | Expressive Floating Action Button (`Small`, `Medium`, `Large`, `Extended`) with `Surface`, `Primary`, `Secondary`, `Tertiary` color roles |
| `M3FabMenu` | Morphs a rounded-square FAB into a circular close trigger while cascading 2–6 pill actions upward with staggered springs |
| `M3IconButton` | `Standard`, `Filled`, `Tonal`, `Outlined` icon actions with toggleable selection & rounded-square morphing |
| `M3SegmentedButton` | Multi-option pill group with animated sliding selection indicator & checkmarks |
| `M3SplitButton` | Paired primary action button + expressive dropdown menu trigger with rotating chevron |

<p align="center">
  <img src="https://raw.githubusercontent.com/samse1337/Material.Design.3/main/docs/images/actions.png" alt="Actions Showcase" width="96%" />
</p>

---

### 2. Communication & Progress

| Control | Description & Highlights |
| :--- | :--- |
| `M3Badge` | Small dot indicator and large numeric pill badge (`MaxCount` overflow `99+`) with positive overhang layout |
| `M3Banner` | In-page persistent notification banner (`Neutral`, `Info`, `Warning`, `Error`, `Success`) with smooth spring expand/collapse |
| `M3LinearProgressBar` | Determinate & indeterminate linear progress with optional track stop indicator and smooth value springs |
| `M3WavyProgressBar` | Expressive animated sinusoidal progress wave with phase propagation and amplitude envelope |
| `M3LoadingIndicator` / `M3CircularProgressIndicator` | Determinate & continuous indeterminate ring indicators adhering to M3 stroke weights |
| `M3ShapeLoadingIndicator` | Official 7-shape morphing Expressive loader with subtle spring rotation and optional container backdrop |
| `M3Snackbar` / `M3SnackbarHost` | Toast queue manager with single/multi-line copy, optional action button, and close trigger |
| `M3Tooltip` | Plain & Rich multi-line M3 tooltips with hover-bridge tracking, action link, and zero-flicker close debouncing |

<p align="center">
  <img src="https://raw.githubusercontent.com/samse1337/Material.Design.3/main/docs/images/communication.png" alt="Communication and Progress Showcase" width="96%" />
</p>

---

### 3. Containment & Overlays

| Control | Description & Highlights |
| :--- | :--- |
| `M3Card` | `Elevated`, `Filled`, `Outlined`, `Tonal`, and `Hero` surfaces with clickable radial ripple and lifted state layer |
| `M3ExpressiveCarousel` | `MultiBrowse`, `Hero`, `CenterAligned`, and `Uncontained` modes with mouse-wheel & click spring width reallocation + parallax |
| `M3DialogHost` | Async Material 3 modal alerts (`ShowAsync(M3DialogRequest)`) with optional hero icon, body content, and scrim fade |
| `M3BottomSheet` | Modal & non-modal draggable bottom sheet with 120Hz spring drag handle and snap-back/dismiss physics |
| `M3SideSheet` | Left/Right sliding inspector panel (`M3SideSheetPlacement`) with header, footer slot, and `M3ScrollGuard` protection |
| `M3ListItem` | 1-, 2-, and 3-line Material 3 list rows with leading icon/avatar, headline, supporting copy, and trailing controls |
| `M3Divider` | Full-width, inset, and middle-inset tonal hairlines (`Horizontal` & `Vertical`) |

<p align="center">
  <img src="https://raw.githubusercontent.com/samse1337/Material.Design.3/main/docs/images/containment.png" alt="Containment and Overlays Showcase" width="96%" />
</p>

---

### 4. Navigation

| Control | Description & Highlights |
| :--- | :--- |
| `M3TopAppBar` | `Small`, `Medium`, `Large`, and `CenterAligned` app bars responding smoothly to `IsScrolled` tonal surface lift |
| `M3BottomAppBar` | Bottom bar hosting contextual icon actions and an integrated FAB slot |
| `M3Toolbar` | Expressive floating & docked pill toolbars (`Vibrant`, `Standard`) with decoupled elevation shadow host |
| `M3NavigationBar` | Bottom destination bar with active pill spring translation and integrated `M3Badge` counts |
| `M3NavigationRail` | Adaptive desktop rail smoothly spring-interpolating between `84dp` collapsed icons and `220dp` expanded drawer mode with integrated FAB |
| `M3NavigationDrawer` | Full modal/standard desktop drawer supporting grouped section headers and trailing count labels |
| `M3TabBar` | `Primary` & `Secondary` tab strips with animated indicator sliding & sizing |
| `M3SegmentedTabs` | Sliding capsule pill tab switcher with 120Hz spring pill tracking |

<p align="center">
  <img src="https://raw.githubusercontent.com/samse1337/Material.Design.3/main/docs/images/navigation.png" alt="Navigation Showcase" width="96%" />
</p>

---

### 5. Selection & Pickers

| Control | Description & Highlights |
| :--- | :--- |
| `M3Checkbox` | Checked, Unchecked, and Indeterminate tri-state box with spring checkmark path drawing |
| `M3Chip` | `Assist`, `Filter`, `Input`, and `Suggestion` chips with animated leading checkmark and closable trailing icon |
| `M3RadioButton` | Accessible single-choice radio control with outer ring transition and inner dot spring |
| `M3Switch` | Expressive M3 thumb scaling (grows cleanly on toggle/press) with optional check/close thumb icons |
| `M3Slider` / `M3RangeSlider` | Continuous & discrete stepped sliders (`ShowTickMarks`, active value tooltip) plus dual-thumb range selection |
| `M3Menu` | Cascading popup context/dropdown menus supporting icons, keyboard shortcut hints, dividers, and nested scroll guard |
| `M3DatePicker` | Interactive calendar & year-grid picker supporting single-date and highlighted date-range selection + direct keyboard entry |
| `M3TimePicker` | Interactive radial 12h/24h clock dial with pointer drag angle tracking and keyboard input toggle |

<p align="center">
  <img src="https://raw.githubusercontent.com/samse1337/Material.Design.3/main/docs/images/selection.png" alt="Selection and Pickers Showcase" width="96%" />
</p>

---

### 6. Text Inputs & Search

| Control | Description & Highlights |
| :--- | :--- |
| `M3TextField` | `Outlined` (floating label notch) & `Filled` (bottom active bar) modes, leading/trailing icons, prefix/suffix text, password toggle, validation error state, multi-line `AcceptsReturn`, and live character counter |
| `M3SearchBar` | Persistent pill search bar with leading icon, clear action, trailing avatar/action slot, and chromeless inner input |
| `M3SearchView` | Full expandable live-filtering search overlay (`Docked` / `FullScreen`) with scrollable suggestion list |
| Style Classes | Native styling for Avalonia `ComboBox` (`m3-combobox`) plus 15-step Roboto typography (`m3-display-l` through `m3-label-s`) |

<p align="center">
  <img src="https://raw.githubusercontent.com/samse1337/Material.Design.3/main/docs/images/inputs.png" alt="Text Inputs and Search Showcase" width="96%" />
</p>

---

### 7. Motion Physics & 36 Expressive Shapes

| Primitive / API | Description & Highlights |
| :--- | :--- |
| `M3ExpressiveShapes` | Complete 36-shape catalog (`Circle`, `Square`, `Slanted`, `Arch`, `Fan`, `Arrow`, `SemiCircle`, `Oval`, `Pill`, `Triangle`, `Diamond`, `ClamShell`, `Pentagon`, `Gem`, `Sunny`, `VerySunny`, `Cookie4`–`Cookie12`, `Ghostish`, `Clover4`, `Clover8`, `Burst`, `SoftBurst`, `Boom`, `SoftBoom`, `Flower`, `Puffy`, `PuffyDiamond`, `PixelCircle`, `PixelTriangle`, `Bun`, `Heart`) on a 96-point closed contour |
| `M3MorphShape` | Decorator clipping or filling any child control and morphing smoothly on hover, state change, or continuous ambient cycles |
| `M3TransitionContentControl` | `SharedAxisX`, `SharedAxisY`, `SharedAxisZ`, and `FadeThrough` spring-driven page transitions |
| `M3RollingNumber` | Vertically rolling odometer digit counter for telemetry & live badges |
| `M3HelloSplash` | Expressive calligraphic SVG/stroke reveal splash primitive |
| `M3RippleLayer` | GPU-friendly radial pointer ripple overlay for any custom interactive container |

<p align="center">
  <img src="https://raw.githubusercontent.com/samse1337/Material.Design.3/main/docs/images/motion-lab.png" alt="Motion Physics and 36 Expressive Shapes Showcase" width="96%" />
</p>

---

### 8. Desktop & Extended Controls

| Control | Description & Highlights |
| :--- | :--- |
| `M3DataTable` | Sortable desktop data table (`None` → `Ascending` → `Descending`) with tri-state header checkbox, row selection, dense mode, and internal scroll guard |
| `M3Expander` / `M3Accordion` | Spring chevron rotation + clipped reveal body with optional single-open coordination and segmented container corners |
| `M3Stepper` | Multi-step workflow indicator (`Horizontal` & `Vertical`) with `Pending`, `Active`, `Completed`, `Error` badges and spring connector bar |
| `M3Avatar` / `M3AvatarGroup` | Shape-clipped avatars with hover morphing, status dots, and stacked overlap rings + `+N` overflow badge |
| `M3Skeleton` | Diagonal 1.4s shimmer placeholder (`Circle`, `Text`, `Rounded`, `Pill`) |
| `M3PullToRefreshIndicator` | Interactive drag-to-pull threshold arc transitioning smoothly into a 120Hz spinner puck |

<p align="center">
  <img src="https://raw.githubusercontent.com/samse1337/Material.Design.3/main/docs/images/desktop-extended.png" alt="Desktop and Extended Controls Showcase" width="96%" />
</p>

---

## Project Architecture

```text
Material.Design.3/
├── src/Material.Design.3/
│   ├── Controls/
│   │   ├── Actions/          # M3Button, M3ButtonGroup, M3Fab, M3FabMenu, M3IconButton, M3SegmentedButton, M3SplitButton
│   │   ├── Communication/    # M3Badge, M3Banner, ProgressBars, Loaders, M3PullToRefreshIndicator, M3Skeleton, M3Snackbar, M3Tooltip
│   │   ├── Containment/      # M3Avatar, M3BottomSheet, M3Card, M3DataTable, M3Dialog, M3Divider, M3Expander, Carousel, M3ListItem, M3SideSheet
│   │   ├── Inputs/           # M3SearchBar, M3SearchView, M3TextField
│   │   ├── Navigation/       # TopAppBar, BottomAppBar, NavBar, NavRail, NavDrawer, Tabs, Stepper, Toolbar
│   │   ├── Primitives/       # M3Icon, M3MorphShape, M3RippleLayer, M3RollingNumber, M3HelloSplash, M3ScrollGuard, M3StateLayerHelper
│   │   └── Selection/        # M3Checkbox, M3Chip, M3DatePicker, M3Menu, M3RadioButton, M3Slider, M3Switch, M3TimePicker
│   ├── Motion/               # M3SpringSolver, M3VsyncLoop, M3Easings, M3MotionBehavior, M3TransitionContentControl
│   ├── Shapes/               # 36 Expressive 96-point closed contours & M3ShapeScale tokens
│   ├── Styles/               # Modular AXAML resource & style sheets aggregated via M3Controls.axaml
│   └── Theming/              # M3ThemeManager, MaterialTheme, OKLCH M3ColorPalette, M3BrushBind
├── samples/Material.Design.3.Demo/   # Interactive 9-page Gallery + HiDPI Preview Exporter
├── tests/Material.Design.3.Tests/    # xUnit automated test suite
└── docs/images/                      # Rendered 2x HiDPI component previews
```

---

## Running Demo & Tests

```bash
# Restore and build the entire solution
dotnet build Material.Design.3.sln -c Release

# Run the xUnit test suite
dotnet test tests/Material.Design.3.Tests/Material.Design.3.Tests.csproj -c Release

# Launch the interactive 9-page Showcase Gallery
dotnet run --project samples/Material.Design.3.Demo/Material.Design.3.Demo.csproj -c Release

# Pack the NuGet library (.nupkg + .snupkg)
dotnet pack src/Material.Design.3/Material.Design.3.csproj -c Release -o artifacts/nupkg

# Re-export crisp HiDPI component previews from the Demo
dotnet run --project samples/Material.Design.3.Demo/Material.Design.3.Demo.csproj -c Release -- --export-previews docs/images
```

---

## License

`Material.Design.3` is open-source software licensed under the [MIT License](https://github.com/samse1337/Material.Design.3/blob/main/LICENSE).

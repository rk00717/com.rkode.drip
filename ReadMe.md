<div align="center">

# DRIP
## Distributed Random Instance Placer
### `com.rkode.drip` · v0.1.0-alpha · Unity 2021.3+

**A Unity Editor tool for fast, controllable scene object placement.**  
Grid, Bezier curve path, surface alignment, randomization, and heatmap debug — all in one window.

[![Unity](https://img.shields.io/badge/Unity-2021.3+-0a0c08?style=flat-square&logo=unity&logoColor=c9933a)](https://unity.com)
[![Status](https://img.shields.io/badge/Status-Alpha-0a0c08?style=flat-square&logoColor=c9933a)]()
[![Version](https://img.shields.io/badge/Version-0.1.0--alpha-0a0c08?style=flat-square&logoColor=c9933a)]()

</div>

---

## The Problem

Manually placing environment assets — rocks, fences, walls, trees — in the Unity scene view is slow. Grid snap exists but it's not art-directable. Terrain tools exist but they're paint-only. There's no tool that lets you define a shape, populate it with prefabs from a palette, and control how they land.

This toolkit reduces environment dressing from hours to minutes.

---

## What It Does

### Placement Modes

**Grid Placement**  
Define an origin, spacing, and grid dimensions. The tool calculates a uniform grid of spawn positions. Hollow grid option leaves the interior empty — useful for walls and borders.

**Bezier Curve Path Placement**  
Define a cubic Bezier curve in the Scene view by manipulating 4 control points. Objects are distributed along the curve at configurable resolution. Useful for roads, fences, rivers, any linear feature.

### Per-Object Controls

Both modes support per-spawn property randomization:

- **Position influence** — XYZ random offset range
- **Rotation variation** — random Y rotation range
- **Scale variation** — uniform random scale range
- **Surface normal alignment** — objects orient to the surface they land on
- **Y-limit clamping** — constrain spawn height

### Prefab Palette

Prefabs are organized into `PrefabPalette` ScriptableObjects — named asset groups you create and save in your project. Switch palettes without reopening the tool.

### Heatmap Debug

Visualize spawn density directly in the Scene view. Shows where objects will land before you commit to spawning. Professional-grade debug feature — useful for catching clustering issues.

---

## Installation

### Via Git URL (recommended)

Add to your project's `Packages/manifest.json`:

```json
{
  "dependencies": {
    "com.rkode.drip": "https://github.com/rk00717/com.rkode.drip.git",
    "com.rkode.utils": "https://github.com/rk00717/com.rkode.utils.git",
    "com.unity.nuget.newtonsoft-json": "3.0.2"
  }
}
```

### Open the Window

`RKode → DRIP → Placement Toolkit`

---

## Quick Start

1. Open the Placement Toolkit window
2. Create or assign a `PrefabPalette` asset — add your prefabs to it
3. Choose placement mode: **Grid** or **Bezier Curve**
4. Configure grid size / curve control points in the Scene view
5. Adjust randomization and surface settings
6. Click **Place** — objects spawn with full Undo support

---

## Architecture

```
PlacementToolkit.cs                   ← Core: mode dispatch, position calc, spawn
IPlacableMethod                       ← Interface for placement modes
  ├── GridPlacement.cs                ← Grid position calculation
  └── BezierCurvePathPlacement.cs     ← Bezier curve position calculation
PlacementBase.cs                      ← Shared placement logic

PlacementToolkitEditor.cs             ← EditorWindow UI
PlacementToolkitOverlay.cs            ← Scene view overlay
PrefabPaletteEditor.cs                ← Custom inspector for PrefabPalette
SpawnPositionEditor.cs                ← Scene view handle drawing

Data/
  PlacementSettingBase.cs             ← Shared settings
  GridSetting.cs                      ← Grid-specific config
  BezierCurvePathSetting.cs           ← Bezier-specific config
  SpawnProperty.cs                    ← Per-spawn position + rotation + scale
  DebugSetting.cs                     ← Heatmap and debug visualization config

ScriptableObject/
  PlacementToolkitSettingSO.cs        ← Persistent tool settings asset
  PrefabPalette.cs                    ← Named prefab group asset

Enum/
  PlacementMode.cs                    ← Place / Erase / Preview
  PlacementType.cs                    ← Grid / BezierCurvePath
  YLimitMode.cs                       ← None / Clamp / ClampAndAlign
```

**`IPlacableMethod` — how placement modes work:**

```csharp
public interface IPlacableMethod {
    object GetData { get; }
    bool CanEdit { get; set; }
    Action<string> OnChangedUndoable { get; set; }

    List<Vector3> OnCalculatePositions();  // returns spawn points
    void OnEditorGUI();                    // draws mode-specific settings
    void OnSceneGUI(PlacementToolkitEditor window, DebugSetting setting);
}
```

New placement modes implement this interface and register in `PlacementToolkit._typeLookup`. No changes to existing code.

---

## Known Issues (v0.1)

- Undo is commented out in several placement operations — artists can lose work. Fix targeted for v0.2
- `UpdateRotation()` crashes on a single spawn point — avoid single-point configurations until fixed

> This is alpha software. Use in Editor only. Not production-safe for runtime builds in current state.

---

## Dependencies

| Package | Version |
|---|---|
| `com.rkode.utils` | 0.4.0 |

---

## Part of the RKode Ecosystem

| Package | Description | Status |
|---|---|---|
| [`com.rkode.utils`](https://github.com/rk00717/com.rkode.utils) | Foundation utilities | v0.4.0 |
| [`com.rkode.vero`](https://github.com/rk00717/com.rkode.vero) | Build versioning tool | v0.1.0-alpha |
| [`com.rkode.glad`](https://github.com/rk00717/com.rkode.glad) | Grid-based level design editor | v0.1.0-alpha |
| **`com.rkode.drip`** | This package — scene placement | v0.1.0-alpha |

---

<div align="center">
<sub>Built by <a href="https://ronik.dev">RKode Studio</a> · <a href="https://github.com/rk00717">rk00717</a></sub>
</div>

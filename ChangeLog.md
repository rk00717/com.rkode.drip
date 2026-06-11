# Changelog
All notable changes to `com.rkode.drip` will be documented here.

Format follows [Keep a Changelog](https://keepachangelog.com/en/1.0.0/).
Versioning follows [SemVer](https://semver.org/spec/v2.0.0.html).

---

## [0.1.0-alpha] — 2026-06-11

### Added

**Placement Modes**
- `GridPlacement` — uniform grid position calculation with hollow grid support
- `BezierCurvePathPlacement` — cubic Bezier path with evenly spaced point distribution, interactive scene handles, shift-click to add points, right-click to remove
- `IPlacableMethod` — interface for placement modes; implement to add custom types without modifying core
- `PlacementBase<T>` — generic abstract base for placement modes

**Core**
- `PlacementToolkit` — orchestrates placement dispatch, spawn property calculation, Y-position adjustment, rotation alignment, and prefab spawning with full Undo support
- `PlacementToolkitSettingSO` — persistent ScriptableObject for all tool settings
- `AssetLoader` — auto-creates settings and palette assets on first use

**Prefab Palette System**
- `PrefabPalette` — named ScriptableObject prefab groups with create, rename, save, and delete
- `PrefabPaletteEditor` — working-copy editor with Save / Save & Close / Cancel / Delete workflow

**Placement Properties**
- Surface normal alignment — raycasts from above to align objects to terrain
- Y-limit modes — None, Clamp, OnlyInRange
- Per-spawn randomization — position influence, rotation variation, scale variation
- Face normals toggle

**Editor UI**
- `PlacementToolkitEditor` — main EditorWindow: prefab palette grid, basic settings, advanced panel
- `PlacementToolkitOverlay` — Scene view overlay showing mouse position, selected point, spawn count
- `SpawnPositionEditor` — secondary window for manual spawn point editing
- Heatmap debug visualization with gradient, percentage labels, gizmo size controls
- Bezier curve debug controls — anchor/control point colors, line width, line color

**Docs**
- `README.md` — feature overview, installation, quick start, architecture reference
- `CHANGELOG.md` — this file
- `LICENSE` — MIT

**Chore**
- `.gitignore` — Unity package standard ignore rules

### Known Issues
- `UpdateRotation()` crashes on a single spawn point — avoid single-point configurations until fixed
- Undo is partially implemented — some placement operations do not fully register with Unity's Undo system

### Compatibility
- Unity 2021.3 LTS and above
- Requires `com.rkode.utils` 0.4.0
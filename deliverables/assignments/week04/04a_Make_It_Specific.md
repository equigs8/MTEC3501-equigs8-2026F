# Make It Specific — HexTileGame

## Student / Team

Ethan Quigley (`equigs8`)  
Fall 2026 (Revised Week 5)

## Working Title

**HexTileGame**

## Project Format

A single-player, 3D desktop strategy and city-building game built in **Unity 6 (`6000.4.6f1`)** using the **Universal Render Pipeline (URP 17.4.0)** and **C#**, targeting Windows PC with mouse-and-keyboard controls.

## Project Description

HexTileGame is a 3D hexagonal-grid city builder and survival strategy game in Unity 6 where players shape a procedurally generated medieval landscape by placing hub-and-spoke buildings, auto-connecting roads, and fortifications to sustain a growing settlement's food and material supply chains.

## User / Integrator Experience

When the player launches HexTileGame, they view a procedurally generated 20×20 3D hexagonal island composed of stepped grass plateaus, ocean water, shaped coastal edges, carved downhill rivers, and three-tier forested and rocky mountains. The player opens a tabbed parchment-styled build palette at the bottom of the screen to switch between terrain, road, wall, and building categories and selects an item—such as a Road, Wall, Farm House, Crop Field, or Hunting Tent—with a left mouse click. Moving the cursor over the 3D terrain and left-clicking places the chosen structure snapped to the exact center and elevation of the targeted hex tile, while right-clicking cancels the current selection and selecting the Bulldozer clears an occupied tile. When the player places adjacent road tiles, the game automatically swaps and rotates the 3D road meshes into straight segments, gentle or sharp curves, Y-junctions, T-junctions, and 4-to-6-way intersections while hiding the underlying grass mesh; clicking an existing wall tile cycles its geometry between standard exterior corner/straight segments, interior corners, and fortified gates. When a player places a Farm House with linked Crop Fields, the Farm House windmill blades rotate continuously while each Field counts down its growth timer, incrementing the Food counter in the top HUD as harvests complete. Over a full session (in the ENT 4501 LVP), the player balances spatial adjacency bonuses—anchoring fields beside farmsteads and rivers, lumber mills beside forests, and houses within well hydration range—to survive seasonal resource shortages.

## System Description

HexTileGame operates as a modular, four-layer Unity 6 C# architecture built on Unity's `Grid` component configured for pointy-top, odd-row hexagonal coordinates (`Vector3Int`):

1. **Procedural Terrain Generation (`HexMapGenerator.cs` & `HexMapGeneratorEditor.cs`):**
   - **Inputs:** Map dimensions (`mapWidth`, `mapHeight`), Perlin noise scale (`noiseScale`), water and mountain thresholds (`waterThreshold`, `mountainThreshold`), maximum discrete elevation (`maxElevation`), river count (`numberOfRivers`), and canonical terrain/coast/river prefab mappings.
   - **Processing:** Executes four sequential passes: (1) samples `Mathf.PerlinNoise` to assign water, discrete land elevation levels (`1..3`), and mountain flags; (2) scans 6-neighbor odd/even row offsets to flag coast tiles bordering sea-level water; (3) spawns `numberOfRivers` paths from high-altitude peaks using downhill descent and dot-product directional momentum on flat tiles, forming inland lakes in pits; and (4) computes 6-bit neighbor masks rotated across six 60° increments to match canonical coast and river prefabs while stacking underground filler tiles (`hexHeightOffset = 0.5f`) beneath elevated hexes.
   - **Outputs:** A populated 3D scene hierarchy of terrain hexes (`TileData`), mountains, coasts, and rivers, regenerable at runtime or in Edit Mode via custom Inspector buttons.

2. **Interactive Grid Construction & Auto-Tiling (`HexBuilder.cs`, `TileData.cs`, `Building.cs`):**
   - **Inputs:** Mouse clicks filtered through `EventSystem.current.IsPointerOverGameObject()`, screen-to-world physics raycasts against `groundLayer`, and prefab selections from `TabMenu`.
   - **Processing:** Converts hit world positions via `hexGrid.WorldToCell(hit.point)`, validates tile occupancy (`builtTiles` dictionary and `TileData.isOccupied`) and terrain type (`TileType.Land` for buildings), instantiates structures at tile elevation plus `yOffset` and per-prefab `heightCorrection`, and recalculates 6-bit neighbor masks for placed and adjacent roads (14 canonical topologies) or walls (straight/corner + `WallVariant` overrides).
   - **Outputs:** Snapped 3D structures, updated neighbor mesh topologies, restored grass meshes on road bulldoze, and tracked occupancy state.

3. **Hub-and-Spoke Production & Event-Driven Economy (`Farm.cs`, `Field.cs`, `Resource.cs`, `Food.cs`, `ResourceAmountText.cs`):**
   - **Inputs:** Delta time (`Time.deltaTime`) ticks on placed `Field` instances and resource mutation calls (`AddAmount`, `RemoveAmount`, `SetAmount`).
   - **Processing:** `Field` decrements `currentGrowthTime` until `isGrown == true`; `Farm` checks its `List<Field>` each frame, resets grown fields, and increments the `Food` `Resource`. `Resource` invokes a `UnityEvent` (`onResourceChanged`), which `ResourceAmountText` listens to for decoupled HUD updates.
   - **Outputs:** Real-time HUD resource totals and animated building feedback (`FarmHouseAnimation.cs`).

4. **Known vs. Uncertain / Unfinished Components:**
   - **Known & Verified in PoC:** Procedural terrain/elevation/coast/river/mountain generation, custom Editor regeneration, 6-bit rotational auto-tiling for 14 road and wall topologies, wall gate/inside variant cycling, tabbed Paper UI build palette, and `UnityEvent`-driven Food counter updates.
   - **Currently Unwired / Open for Remediation & ENT 4501 LVP:** Automatic adjacency registration between newly placed `Field` and neighboring `Farm` instances inside `HexBuilder.AttemptPlacement()`; null-safe bulldoze handling for non-building tiles (Roads/Walls); deducting `Building` resource costs (`goldCost`, `woodCost`, `foodCost`, `populationCost`) upon placement; parameterized random seeds for procedural maps; camera pan/zoom controls; and Phase 1–2 survival loops (population needs, seasonal weather, multiple refined resources).

## Explicit Dependency

This project depends on **deterministic 6-neighbor hex coordinate consistency (`evenRowOffsets` / `oddRowOffsets`) paired with accurate Physics raycasting onto the top surface of multi-elevation terrain tiles (`groundLayer`)**. If the offset coordinate mapping diverges from Unity's `Grid` cell layout or if raycasts hit stacked underground filler colliders instead of the surface tile, road/wall/river bitmask auto-tiling breaks visually, neighbor adjacency checks (such as linking a `Field` to an adjacent `Farm`) fail silently, and players cannot reliably place structures on elevated hexes.

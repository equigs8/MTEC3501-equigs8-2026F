# Prototype — HexTileGame (Unity 6 PoC)

**Active Prototype Repository:** [github.com/equigs8/HexTileGame](https://github.com/equigs8/HexTileGame)  
**Engine Version:** Unity 6 (`6000.4.6f1`) — Universal Render Pipeline (`URP 17.4.0`)  
**Language:** C# (`Assembly-CSharp`)  
**Main Scene:** `Assets/Scenes/SampleScene.unity`  
**PoC Documentation & Test Evidence:** [01_PoC_Implementation_and_Testing.md](../docs/04_production/01_PoC_Implementation_and_Testing.md)

*(The Unity 6 source project—`Assets/`, `Packages/`, and `ProjectSettings/`—is included directly inside `/prototype/` in this repository with generated `Library/`, `Temp/`, and build artifacts excluded by `.gitignore`, and is also mirrored in the dedicated [`equigs8/HexTileGame`](https://github.com/equigs8/HexTileGame) prototype repository.)*

---

## What the PoC Demonstrates

The MTEC 3501 Proof of Concept demonstrates the technical core of **HexTileGame** across four working Unity 6 subsystems:

1. **Multi-Pass Procedural Hex Terrain Generation (`HexMapGenerator.cs`, `HexMapGeneratorEditor.cs`):**
   - Generates a 20×20 pointy-top, odd-row hexagonal island using 2D Perlin noise (`Mathf.PerlinNoise`).
   - Assigns discrete elevation levels (`1..maxElevation`) with solid stacked underground earth pillars (`hexHeightOffset = 0.5f`).
   - Detects coastal edges adjacent to sea-level water and matches 5 canonical coast prefabs using 6-bit rotational bitmasking.
   - Carves downhill rivers with flat-tile momentum meandering and inland pit-lake formation, matching 13 canonical river prefabs.
   - Spawns altitude-tiered 3D mountains (forested foothills → grassy slopes → bare peaks) within a tuned `0.1` noise gradient band.
   - Includes custom Unity Inspector buttons (**Clear & Regenerate Map**, **Clear Map**) for rapid Edit Mode iteration.

2. **Interactive Hex Placement, Bulldozing & Rotational Bitmask Auto-Tiling (`HexBuilder.cs`, `TileData.cs`, `Building.cs`):**
   - Raycasts screen clicks against `groundLayer` while filtering UI interactions via `EventSystem.current.IsPointerOverGameObject()`.
   - Supports Terrain Painting (Land/Water swap), Structure Placement (Roads, Walls, Buildings with per-prefab `heightCorrection`), and Bulldozing.
   - Auto-tiles **14 canonical Road topologies** (dead ends, straights, sharp/gentle curves, Y/T/3-way/4-way/5-way/6-way junctions) via 6-bit clockwise mask rotation and hides/restores underlying grass `MeshRenderer`s.
   - Auto-tiles **Walls** (straight, corners, isolated) and allows clicking an existing wall tile to cycle `WallVariant` (`Default → Inside → Gate`).

3. **Hub-and-Spoke Production & Event-Driven Resource Architecture (`Farm.cs`, `Field.cs`, `Resource.cs`, `Food.cs`, `ResourceAmountText.cs`, `FarmHouseAnimation.cs`):**
   - `Field` counts down `growthTime` to set `isGrown = true`.
   - `Farm` tracks linked `Field`s and harvests grown fields into the `Food` `Resource`.
   - `Resource` broadcasts `UnityEvent onResourceChanged` so `ResourceAmountText` updates the TextMesh Pro HUD cleanly without polling.
   - `FarmHouseAnimation` continuously rotates the Farm House windmill blades.

4. **Categorized Parchment Build Palette (`TabMenu.cs`):**
   - Uses `ToggleGroup` + `CanvasGroup` pages skinned with `Humble Gift - Paper UI System v1.1` and `ThaleahFat` / `Blackwood Castle` fonts to switch placement categories and invoke `HexBuilder.SelectTileFromMenu()` / `SelectBulldozer()`.

---

## Complete Script Inventory (`HexTileGame/Assets/`)

| File Path | Lines | Role |
|---|---:|---|
| `Assets/Scripts/Map/HexMapGenerator.cs` | 503 | 4-pass Perlin elevation, coast detection, momentum rivers/lakes, 3-tier mountains, 6-bit coast/river auto-tiling |
| `Assets/Scripts/Map/HexBuilder.cs` | 523 | Raycast input, terrain painting, building/road/wall placement, bulldozing, 14-topology road & wall variant auto-tiling |
| `Assets/Scripts/Map/HexGridGenerator.cs` | 56 | Early iteration flat hex grid spawner (superseded by `HexMapGenerator.cs`) |
| `Assets/Scripts/Map/TileData.cs` | 28 | `TileType` enum (`Land`, `Water`, `Building`, `Road`, `Coast`, `River`, `Mountain`, `Wall`), height correction & occupancy state |
| `Assets/Scripts/Map/Building.cs` | 28 | `BuildingType` enum (`Farm`, `Mine`, `Barracks`, `Hunting`, `Field`) and resource cost fields (`gold`, `wood`, `food`, `population`) |
| `Assets/Scripts/Map/Resource.cs` | 53 | Event-driven integer resource container (`UnityEvent onResourceChanged`) |
| `Assets/Scripts/Map/FarmHouseAnimation.cs` | 17 | Continuous windmill blade rotation feedback |
| `Assets/Scripts/Buildings/Farm.cs` | 57 | Hub component managing `List<Field>` and crediting harvested Food to `Resource` |
| `Assets/Scripts/Buildings/Field.cs` | 26 | Spoke component handling `growthTime` countdown and `isGrown` state |
| `Assets/Scripts/Resources/Food.cs` | 6 | `Food` resource subclass inheriting from `Resource` |
| `Assets/Scripts/UI/TabMenu.cs` | 104 | `ToggleGroup` + `CanvasGroup` tabbed build menu controller |
| `Assets/Scripts/UI/ResourceAmountText.cs` | 35 | Observer binding `Resource.onResourceChanged` to `TextMeshProUGUI` |
| `Assets/Editor/HexMapGeneratorEditor.cs` | 35 | Custom Inspector with **Clear & Regenerate Map** and **Clear Map** buttons |

### Third-Party Assets Used
- **3D Models:** `KayKit_Medieval_Hexagon_Pack_1.0_EXTRA` (CC0 1.0 Universal) — modular hex grass, water, coasts A–E, rivers A–C + crossings, mountains A–C (trees/grass/empty), roads A–M, walls/gates, and buildings (`Farm House`, `Field`, `Hunting Tent`, etc.).
- **UI & Fonts:** `Humble Gift - Paper UI System v1.1`, `Blackwood Castle`, `ThaleahFat`.

---

## How to Run the Prototype

1. Install **Unity Hub** and **Unity 6 (`6000.4.6f1`)** with URP support.
2. Clone `https://github.com/equigs8/HexTileGame.git` locally.
3. Open the folder in Unity Hub and load `Assets/Scenes/SampleScene.unity`.
4. *(Optional — Edit Mode)* Select the GameObject containing `HexMapGenerator` in the Hierarchy and click **Clear & Regenerate Map** in the Inspector.
5. Press **Play** in the Unity Editor:
   - **Left-Click UI Tab / Slot:** Switch category and choose a Road, Wall, Terrain, Building, or Bulldozer.
   - **Left-Click Hex Tile:** Place the selected prefab, cycle an existing Wall (`Default → Inside → Gate`), or bulldoze an occupied tile.
   - **Right-Click:** Cancel the current build/bulldoze selection.

---

## Prototype Commit History (Evidence of Iteration)

| Commit | Date | Milestone / Change |
|---|---|---|
| `c020010` | 2026-05-07 | Initial Unity 6 project commit and base flat hex grid (`HexGridGenerator.cs`) |
| `0f572a0` | 2026-05-31 | Added UI palette and procedural Perlin noise map generation (`HexMapGenerator.cs`) |
| `0104868` | 2026-05-31 | Refined UI layout and build slot bindings |
| `c661da5` | 2026-05-31 | Paper UI tweaks and tab styling (`TabMenu.cs`) |
| `9789653` | 2026-06-03 | Added coastal bitmasking, downhill momentum rivers/lakes, and mountain spawning |
| `1d22f85` | 2026-06-03 | Fixed mountain altitude gradient distribution using a tight `0.1` noise band |
| `26f88ca` | 2026-06-03 | Fixed wall auto-tiling height offsets and `Default / Inside / Gate` variant cycling |
| `28e3a49` | 2026-06-08 | Added Hub-and-Spoke resource production (`Farm`, `Field`, `Resource`, `Food`), windmill animation, and event-driven HUD |

# PoC Implementation Documentation, Testing Protocol & Results — HexTileGame

**Student:** Ethan Quigley (`equigs8`)  
**Course:** MTEC 3501 — Culmination Project Development (Fall 2026)  
**Prototype Repository:** [github.com/equigs8/HexTileGame](https://github.com/equigs8/HexTileGame) (Unity `6000.4.6f1`, URP `17.4.0`, commit `28e3a49`)

---

## 1. PoC Question & Core Assumptions Tested

### Central Technical Question
> **Can a single-developer Unity 6 (C# / URP) architecture procedurally generate multi-elevation 3D hexagonal islands with coherent coastlines and downhill rivers, dynamically auto-tile player-built roads and walls across 64 neighbor states using 6-bit rotational bitmasking, and connect placed buildings to an event-driven Hub-and-Spoke resource HUD?**

### Specific Assumptions Tested
1. **Bitmask Compression Assumption:** Rotating a 6-bit neighbor mask in 60° increments maps all 64 hex neighbor combinations onto 13–14 canonical KayKit 3D prefabs without visual seams or manual rotation controls.
2. **Hydrology Plausibility Assumption:** Launching downhill paths from high-altitude Perlin peaks with flat-tile dot-product momentum produces believable meandering rivers and inland lakes on a discrete 20×20 hex grid.
3. **Elevation Raycast & Placement Assumption:** Unity's `Physics.Raycast` against `groundLayer` combined with `Grid.WorldToCell()` and `EventSystem.IsPointerOverGameObject()` allows accurate structure placement across stacked elevations without UI click-through.
4. **Decoupled Economy Assumption:** A `UnityEvent`-based `Resource` observer (`Resource.cs` → `ResourceAmountText.cs`) keeps resource HUD updates clean and decoupled from `Farm`/`Field` production ticks.

---

## 2. Implementation Summary & Evidence of Iteration

Rather than a single static build, the prototype evolved through **four documented technical iterations** visible in the `HexTileGame` Git history:

1. **Iteration 1 — Flat Grid Proof (`c020010`, `HexGridGenerator.cs`):**
   - Verified Unity's pointy-top `Grid.GetCellCenterWorld()` math by spawning a flat 10×10 dictionary of hex nodes.
   - *Limitation surfaced:* A flat uniform grid lacked geographic strategy and terrain variety.
2. **Iteration 2 — Procedural Elevation, Coasts, Rivers & Mountains (`0f572a0`, `9789653`, `1d22f85`, `HexMapGenerator.cs`, `HexMapGeneratorEditor.cs`):**
   - Replaced the flat spawner with a 4-pass procedural generator: Perlin elevation + solid underground earth pillars (`hexHeightOffset = 0.5f`), coast detection, downhill momentum rivers, and 3-tier mountains.
   - *Revision triggered by observation (`1d22f85`):* Standard 2D Perlin noise rarely approached `1.0`, leaving high-altitude bare mountain peaks unspawned. Compressing the three mountain tiers (`mountainTrees`, `mountainGrass`, `mountainEmpty`) into a `0.1` noise band above `mountainThreshold = 0.8f` resolved the flat gradient immediately.
3. **Iteration 3 — Interactive Auto-Tiling & Wall Variants (`26f88ca`, `HexBuilder.cs`):**
   - Implemented 6-bit rotational bitmask matching for 14 road shapes (hiding underlying grass `MeshRenderer` on placement and restoring it on bulldoze) and 4 base wall topologies plus click-to-cycle `WallVariant` overrides (`Default → Inside → Gate`).
   - *Revision triggered by observation (`26f88ca`):* Removed `yOffset` from `UpdateSingleWallVisual()` so auto-tiled walls sit flush on terrain tiles without floating.
4. **Iteration 4 — Hub-and-Spoke Production & Parchment UI (`0104868`, `c661da5`, `28e3a49`, `Farm.cs`, `Field.cs`, `Resource.cs`, `TabMenu.cs`):**
   - Integrated `Humble Gift - Paper UI System v1.1` with a `ToggleGroup` + `CanvasGroup` build menu (`TabMenu.cs`), rotating windmill animation (`FarmHouseAnimation.cs`), and an observer-driven Food counter (`Resource.cs` + `ResourceAmountText.cs`).

---

## 3. Testing Protocol & Verification Results

The following test plan evaluates every PoC subsystem through **static code verification** (line-by-line inspection of all 13 scripts in `HexTileGame/Assets/`) and establishes the exact checklist for **live Unity Editor Play Mode verification** prior to Week 15 presentation.

| Test ID | Subsystem | Test Procedure | Expected Result | Observed Status (Commit `28e3a49`) |
|---|---|---|---|---|
| **TC-01** | `HexMapGenerator` (Pass 1–2) | Generate 20×20 map at `waterThreshold = 0.3`, `mountainThreshold = 0.8`, `maxElevation = 3`. | Stepped grass plateaus with stacked pillars, sea-level water, coast edges oriented toward adjacent water. | **PASS** — Pass 1–2 & Pass 4 pillar stacking + 5 canonical coast masks (`{1,3,7,15,5,9,31}`) verified. |
| **TC-02** | `HexMapGenerator` (Pass 3 Rivers) | Generate `numberOfRivers = 3` from peaks (`GetHighAltitudeStart`). | Rivers descend downhill, meander via dot-product momentum on flats, reach water/coast or form pit lakes, and match 13 river prefabs. | **PASS** — Minimum 4-tile validation, pit-lake fallback, and 6-bit rotational matching verified. |
| **TC-03** | `HexMapGenerator` (Mountain Tiers) | Inspect mountain spawns above `mountainThreshold = 0.8`. | All 3 visual tiers (`mountainTrees`, `mountainGrass`, `mountainEmpty`) spawn smoothly across `0.80–0.90+`. | **PASS** — Fixed in commit `1d22f85` using `tightMountainRange = 0.1f`. |
| **TC-04** | `HexMapGeneratorEditor` | Click **Clear & Regenerate Map** and **Clear Map** in Unity Inspector. | Old child tiles destroyed cleanly via `DestroyImmediate` and map rebuilt without duplicates. | **PASS** — Reverse-loop child cleanup verified in `ClearMap()`. |
| **TC-05** | `HexBuilder` (Road Auto-Tiling) | Place adjacent roads forming straight, curve, Y, T, and 4-to-6-way junctions; then bulldoze one road. | All 14 canonical road shapes orient correctly; underlying grass hides on placement and restores on bulldoze; neighbors re-tile. | **PARTIAL FAIL (Bulldoze Defect)** — Placement & 14-topology rotational auto-tiling **PASS**; however, `AttemptBulldoze()` line 262 calls `tileToDestroy.GetComponent<Building>().buildingType` without a null check, which throws a `NullReferenceException` on Roads (which lack a `Building` component) before reaching grass restoration! |
| **TC-06** | `HexBuilder` (Wall Auto-Tiling & Variants) | Place connected walls, then left-click an existing wall tile repeatedly with Wall selected. | Straight and corner walls join flush on terrain; clicking cycles `Default → Inside → Gate → Default`. | **PARTIAL FAIL (Bulldoze Defect)** — Placement, flush height (`26f88ca`), and variant cycling **PASS**; bulldozing a Wall hits the same line-262 `GetComponent<Building>()` null-check bug as TC-05. |
| **TC-07** | `TabMenu` & Click Guard | Switch between build tabs and click UI buttons over the 3D map. | Active `CanvasGroup` becomes visible/interactable (`alpha = 1`), inactive pages hidden (`alpha = 0`), and `IsPointerOverGameObject()` blocks accidental map placement. | **PASS** — `ToggleGroup` + `CanvasGroup` state transitions and UI raycast guard verified. |
| **TC-08** | Hub-and-Spoke `Farm` + `Field` Wiring | Place a `Farm House`, then place a `Field` on an adjacent grass hex, wait `growthTime` seconds. | `HexBuilder` validates adjacency to a `Farm`, registers `Farm.AddField(newField)`, `Field` matures, and `Farm` increments `Food` HUD. | **FAIL (Incomplete Wiring)** — `Farm.cs` and `Field.cs` work when `fields` are populated in the Inspector, **but** `HexBuilder.AttemptPlacement()` (line 229) still contains only a `// TODO` comment and does not yet check for an adjacent `Farm` or call `AddField()`. |
| **TC-09** | `Resource` + `ResourceAmountText` | Configure starting `Food` amount in Inspector or call `AddAmount(1)` at runtime. | HUD displays exact current value on Start and updates instantaneously via `UnityEvent` on change. | **PARTIAL FAIL (Init Order)** — Runtime `AddAmount(1)` updates HUD cleanly (**PASS**); however, `Resource.Start()` (lines 16–17) invokes `onResourceChanged` *before* setting `amount = 0`, causing initial value mismatch if non-zero starting funds are set in the Inspector. |
| **TC-10** | Terrain Reproducibility & Performance | Regenerate map multiple times; inspect `Underground_*` filler tiles. | Randomized seed option produces fresh islands; filler pillars carry no unnecessary physics colliders. | **KNOWN LIMITATION** — `HexMapGenerator.cs` uses a hardcoded `+ 1000` Perlin offset (static terrain noise) and leaves colliders/`TileData` on underground pillar fillers (noted in code comment line 353). |

---

## 4. What Worked

- **Unified 6-Bit Rotational Bitmask Architecture:** The exact same 60° bitwise-rotation algorithm cleanly powers **coasts, rivers, 14-topology roads, and walls**, proving that complex 3D hexagonal connectivity does not require brute-force prefab explosion.
- **Multi-Pass Procedural Landscape Aesthetics:** Combining Perlin elevation pillars, coast edge matching, momentum-driven downhill rivers, and 3-tier mountains with CC0 KayKit assets produces an immediately recognizable, cohesive 3D medieval hex world.
- **Event-Driven UI Decoupling:** `Resource.cs` (`UnityEvent`) + `ResourceAmountText.cs` + `TabMenu.cs` (`CanvasGroup`) establish a clean separation between gameplay data and TextMesh Pro rendering.
- **Fast Editor Iteration Tooling:** `HexMapGeneratorEditor.cs` enables instant map regeneration and inspection directly inside the Unity Editor.

---

## 5. What Did Not Work & Identified Technical Defects

Conducting a rigorous code-level audit of `HexTileGame` surfaced **four concrete defects** that are already scoped as Milestone 1 tasks for ENT 4501:

1. **Missing Runtime Farm–Field Adjacency Registration (`HexBuilder.cs:229`):** Placement logic for `TileType.Building` spawns the `Field` prefab but does not yet query `GetNeighbors(cellIndex)` to enforce Farm adjacency or invoke `adjacentFarm.AddField(newField)`.
2. **NullReferenceException & Wrong Target on Bulldoze (`HexBuilder.cs:262–265`):**
   - Line 262 calls `tileToDestroy.GetComponent<Building>().buildingType` without checking whether `GetComponent<Building>()` is null, which fails when bulldozing Roads or Walls.
   - Line 264 attempts `baseTile.occupyingObject.GetComponent<Farm>().RemoveField(...)` on the *field's own tile* rather than finding the neighboring `Farm` that owns that `Field`.
3. **Resource Initialization Order Bug (`Resource.cs:16–17`):** Calling `onResourceChanged?.Invoke()` *before* `amount = 0;` overwrites Inspector-configured starting amounts after updating the UI text.
4. **Hardcoded Noise Offset & Duplicated Neighbor Math (`HexMapGenerator.cs:120` & `HexBuilder.cs:70–78`):** `evenRowOffsets` / `oddRowOffsets` are duplicated across both scripts, and the Perlin offset is hardcoded to `+ 1000`, preventing randomized map seeds without editing code.

---

## 6. Known Limitations (PoC Scope Boundaries)

- **No Cost Deduction Yet:** `Building.cs` defines `goldCost`, `woodCost`, `foodCost`, and `populationCost`, but `HexBuilder` does not yet check or subtract them on placement.
- **No Camera Controller or Hover Preview Yet:** `Hex_Preview.prefab` exists in `Assets/Prefabs/Grass/`, but runtime camera pan/zoom/orbit and cursor hover highlighting are deferred to ENT 4501 Milestone 1.
- **No Survival Pressure / Seasons Yet:** Population consumption, winter dormancy, firewood heating, and Win/Loss states belong to the ENT 4501 LVP.
- **Underground Pillar Colliders:** Stacked filler tiles beneath high elevations currently retain default colliders and `TileData` components, which should be stripped before scaling beyond 20×20 grids.

---

## 7. Lessons Learned

1. **Test Negative Paths Early (Bulldozing Non-Buildings):** Writing `AttemptBulldoze()` assuming every destroyed tile had a `Building` component taught me to always test deletion across *every* tile type (Road, Wall, Field, Farm) immediately after adding a new subsystem.
2. **Shared Spatial Utilities Prevent Drift:** Duplicating `evenRowOffsets` / `oddRowOffsets` in two 500-line scripts works in a quick PoC, but extracting a single `HexGridMath` utility before ENT 4501 will eliminate coordinate bugs as multi-ring queries (Wells, Marketplaces) are added.
3. **Audit Reveals Clear Next Steps:** Instead of hiding unfinished wiring (`HexBuilder.cs:229`), documenting the exact gap between the working `Farm`/`Field` scripts and the placement validator turned a hidden defect into a crystal-clear, testable Sprint 1 priority for ENT 4501.

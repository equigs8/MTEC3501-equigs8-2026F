# ENT 4501 Least Viable Product (LVP) Design Document — HexTileGame

**Student:** Ethan Quigley (`equigs8`)  
**Prepared In:** MTEC 3501 (Fall 2026) for continuation in **ENT 4501 — Culmination Project (Spring 2027)**  
**PoC Evidence Link:** [01_PoC_Implementation_and_Testing.md](../../docs/04_production/01_PoC_Implementation_and_Testing.md) | [HexTileGame Repo](https://github.com/equigs8/HexTileGame)

---

## 1. LVP Definition & Scope Boundary

### What Is the ENT 4501 LVP?
The **HexTileGame Least Viable Product (LVP)** is a self-contained, single-player, 3D medieval survival city builder on Windows PC built in Unity 6 (`6000.4.6f1`, URP). It represents the smallest complete game a representative player can launch, learn without instructor intervention, play through a full multi-year seasonal survival arc (10–20 minutes), and either win (reaching **Town Tier / Surviving Year 3**) or lose (settlement collapse from starvation or winter freezing).

### Target Audience
Fans of tactile hex-grid strategy games (*Civilization VI*, *Dorfromantik*) and compact survival city builders (*Banished*, *Frostpunk*) who enjoy clear spatial adjacency puzzles without multi-hour 4X bloat.

### Scope Boundary: In-Scope (LVP) vs. Out-of-Scope (Deferred to NSV)

| Included in ENT 4501 LVP (Must Ship) | Explicitly Excluded (Deferred to North Star Vision) |
|---|---|
| Seeded procedural hex island generation (20×20 / 30×30) with Plains, Forest, River/Coast, and Mountain biomes | Infinite chunked world maps & fog-of-war exploration |
| Smooth RTS camera controls (WASD pan, scroll zoom, Q/E or middle-mouse orbit, map bounds clamping) | Cinematic camera replays & photo mode |
| Hover ghost-tile preview (`Hex_Preview`) showing valid/invalid placement & live adjacency bonuses | Full drag-to-paint road/wall spline splines (single-click remains baseline) |
| Full **Phase 1 (Survival)** & **Core Phase 2 (Production Chains)**: Farmstead + Crop Fields (+25% river bonus), Hunting Cabin, Well (1-hex hydration aura), Lumber Mill (Forest adjacency), Quarry/Mine (Mountain adjacency), Thatch Shack & Timber House, Granary, Roads, Walls | **Phase 3 (Sovereign Nation)**: Rival AI nations, diplomacy screens, trade caravans, Watchtower vision rings, Barracks, standing armies, bandit raids, and tactical sieges |
| Resource economy with building cost deduction & net rate HUD: **Food, Water, Wood, Stone, Population, Firewood** | Tier-3 luxury goods (Ale/Mead, Fine Clothes, Cultural Shrines, Gold markets, Metallurgy/Tools wear) |
| 4-Season cycle (Spring, Summer, Autumn harvest, Winter dormancy + firewood heating demand) | Epidemics, droughts, fire hazards, multi-story brick upgrades |
| Win condition (Survive 3 Winters + 25 Pop) & Loss condition (0 Pop / Starvation Collapse) + Pause/Speed (`1x / 2x`) + Title/Restart flow | Full JSON multi-slot save/load cloud sync (single local quick-save is a stretch goal) |
| Basic medieval ambient loop + placement/bulldoze/harvest UI SFX + Player Quick-Start Guide | Original orchestral soundtrack & voice acting |

---

## 2. Bridge from MTEC 3501 Proof of Concept (PoC)

| Capability | Proven in MTEC 3501 PoC? | What Remains to Build / Verify in ENT 4501 |
|---|---|---|
| Multi-pass procedural hex terrain (Perlin elevation, coasts, downhill rivers, 3-tier mountains) | **Yes** (`HexMapGenerator.cs`, commits `0f572a0`, `9789653`, `1d22f85`) | Add configurable `mapSeed`, Forest biome spawning, and strip colliders/`TileData` from `Underground_*` filler pillars. |
| 6-bit rotational bitmask auto-tiling (14 road shapes, wall shapes + `Default/Inside/Gate` cycling) | **Yes** (`HexBuilder.cs`, commit `26f88ca`) | Refactor duplicated neighbor math into shared `HexCoordinates.cs`; add null-safe bulldoze cleanup. |
| Hub-and-Spoke Farmstead + Crop Field harvest loop & `UnityEvent` HUD | **Partially** (`Farm.cs`, `Field.cs`, `Resource.cs`, commit `28e3a49`) | Wire automatic adjacent `Farm` detection & `Farm.AddField()` inside `HexBuilder.AttemptPlacement()`, fix `Resource.Start()` order, add cost deduction and river +25% yield bonus. |
| Categorized parchment UI palette | **Yes** (`TabMenu.cs` + Humble Gift Paper UI) | Add tooltips showing building costs, adjacency rules, net per-season production rates, and Season/Year HUD banner. |
| Camera controls, hover previews, survival pressure, win/loss loop, audio, playtest validation | **No (Planned for LVP)** | Primary engineering focus of ENT 4501 Milestones 1–4. |

---

## 3. LVP Subsystem Specifications

### 3.1 Architecture Refactor & Shared Hex Math (`HexCoordinates.cs`, `BuildingDefinition.cs`)
- **Shared Coordinate Utility:** Extract `evenRowOffsets` / `oddRowOffsets` out of both `HexMapGenerator.cs` and `HexBuilder.cs` into a static `HexGridMath` class, adding offset↔cube coordinate conversions to support multi-hex radius queries (e.g., 1–2 hex Well hydration, radial housing buffs).
- **Data-Driven Buildings (`ScriptableObject`):** Replace inspector-only cost fields in `Building.cs` with `BuildingDefinition` ScriptableObjects containing `displayName`, `icon`, `prefab`, `TileType`, `ResourceCost[]`, `requiredTerrain`, `requiredAdjacentBuilding` (e.g., `Field` → `Farm`), `adjacencyBonusBiome` (e.g., `River` → +25%), and `description`.
- **Central `ResourceManager`:** Replace `FindObjectsByType<Resource>()` inside `Farm.cs` with a singleton/service `ResourceManager` storing dictionary-indexed resources (`Food`, `Wood`, `Stone`, `Water`, `Firewood`, `Population`) with `CanAfford(cost)`, `TrySpend(cost)`, `Add(type, amount)`, and per-resource `OnChanged` events.

### 3.2 Player Controls, Camera & Placement Affordance
- **Camera Controller (`CameraController.cs` using Unity Input System 1.19.0):** Smooth WASD/Arrow panning, mouse-wheel zoom clamped between close village view and full island overview, Q/E or right-drag orbit, and clamping within map bounds.
- **Ghost Hover Preview (`PlacementPreview.cs`):** Moves the existing `Hex_Preview` prefab to the hovered hex surface every frame, coloring it **Green** when affordable and placement/adjacency rules pass, or **Red** with a concise tooltip reason (e.g., *"Must be placed adjacent to a Farmstead"*, *"Requires 6 Wood"*, *"Cannot build on Water"*) when invalid.

### 3.3 LVP Building & Economy Matrix

| Building | Cost | Placement / Adjacency Rule | Function / Output |
|---|---|---|---|
| **Town Hearth (Starting Hub)** | Pre-placed | Center fertile grass hex | Houses initial 4 Pop; stores 50 Food & 30 Wood. |
| **Well** | 3 Wood, 2 Stone | Any Land hex | Radiates 1-hex Water hydration aura for Houses. |
| **Farmstead** | 6 Wood | Land hex | Hub for up to 6 adjacent Crop Fields; animated windmill. |
| **Crop Field** | 1 Wood | Must touch a **Farmstead** | Produces +2 Food/harvest (+25% if touching River); dormant in Winter. |
| **Hunting Cabin** | 5 Wood | Adjacent to **Forest** | Produces steady +1 Food/tick year-round (winter resilience). |
| **Lumber Mill** | 8 Wood | Adjacent to **Forest** | Produces Wood & converts Wood → Firewood for winter heating. |
| **Quarry / Mine** | 8 Wood | Adjacent to **Mountain** | Produces Stone for Wells, Granaries, Timber Houses, and Walls. |
| **Thatch Shack** | 5 Wood | Land hex (within Well aura) | +4 Pop capacity; higher winter firewood need. |
| **Timber House** | 8 Wood, 2 Stone | Land hex (within Well aura) | +6 Pop capacity; 50% lower winter firewood need. |
| **Granary** | 10 Wood, 5 Stone | Land hex | Raises Food storage cap (+200) and prevents seasonal spoilage. |
| **Dirt / Stone Road** | 1 Wood / 1 Stone | Land hex (auto-tiles) | Connects hubs; +15% output efficiency for road-linked producers. |
| **Stone Wall & Gate** | 2 Stone | Land hex (auto-tiles + variant cycle) | Aesthetic/structural settlement perimeter & LVP-ready defense anchor. |

### 3.4 Seasonal Survival Loop & Win/Loss Conditions
- **Season Clock (`SeasonManager.cs`):** 1 Year = 4 Seasons (~45–60 seconds per season at `1x` speed; `2x` toggle supported).
  - **Spring / Summer:** Normal crop growth (`Field` timers active); standard Food/Water consumption.
  - **Autumn:** Harvest bonus window; HUD warning icon alerts player to stock Firewood & Food before Winter.
  - **Winter:** Crop Fields pause (`isDormant = true`), directional light shifts to cool blue tint, and each House consumes Firewood. Unheated houses or zero Food reduce settlement morale and trigger population loss.
- **Win Condition:** Survive to **Spring of Year 4** with at least **20 Population** (with option to continue playing in Endless Mode).
- **Loss Condition:** Population drops to **0** due to sustained starvation or winter exposure, triggering a clean Summary / Retry modal showing days survived and cause of collapse.

---

## 4. Backward-Planned ENT 4501 GitHub Milestones & Dependencies

Following the course guide ([`MTEC3501_Student_Guide_ENT4501_GitHub_Roadmap.md`](https://github.com/entertainmenttechnology/Smith-MTEC3501-2026F/blob/main/documents-Class/Timelines%20and%20issues/MTEC3501_Student_Guide_ENT4501_GitHub_Roadmap.md)), dates below are **provisional** pending the confirmed Spring 2027 ENT 4501 calendar anchor (estimated Final Presentation: **May 13, 2027**):

| Milestone (Provisional Due Date) | Core Outcome | Evidence of Completion (Definition of Done) | Blocked By |
|---|---|---|---|
| **M1: PoC Fixes & Core Infrastructure** *(Feb 15, 2027 — provisional)* | All 4 PoC defects fixed; shared `HexGridMath`, seeded maps, RTS camera, and ghost hover preview working. | Zero `NullReferenceException`s when bulldozing roads/walls/fields; `Field` auto-links to adjacent `Farm`; same seed regenerates identical map; camera & green/red preview verified in playtest. | MTEC 3501 PoC (Complete) |
| **M2: Core Economy & Hub-and-Spoke Loop** *(Mar 15, 2027 — provisional)* | `ResourceManager` + `BuildingDefinition` ScriptableObjects + all 10 LVP buildings functional with cost deduction and adjacency bonuses. | Placing buildings deducts resources; unaffordable items blocked cleanly; River-adjacent Fields yield +25%; Forest-adjacent Lumber Mills & Wells operate accurately. | M1 |
| **M3: LVP Functions Under Intended Conditions** *(Apr 5, 2027 — provisional)* | Complete 4-season survival loop, population needs, HUD rates, and Win/Loss screens functional end-to-end. | At least 5 representative players complete a full 10–15 min playtest session without developer intervention, recording observations in `docs/06_assessment/`. | M2 |
| **M4: User/Operator Guide & Release Build Verified** *(Apr 26, 2027 — provisional)* | Balance tuned from playtests, audio/SFX integrated, standalone Windows build exported, and Quick-Start Guide verified. | An external tester downloads the standalone Windows build, follows the User Guide to launch, build, survive Year 1, and reset without assistance. | M3 |
| **M5: Final Presentation Rehearsed & Ready** *(May 11, 2027 — provisional)* | Timed 10-minute ENT 4501 presentation, live LVP build, and recorded backup demo video complete. | Full timed rehearsal (<10 min) completed with working live build and tested offline video backup ahead of May 13 jury. | M4 |

---

## 5. Verification & Success Metrics

The ENT 4501 LVP will be evaluated as successful when:
1. **Stability:** Zero unhandled exceptions across a full 15-minute playthrough including rapid placement, wall cycling, and bulldozing.
2. **Legibility:** ≥80% of first-time playtesters successfully place a linked Farmstead + Field and survive their first Winter using only in-game hover previews, HUD cues, and the Quick-Start Guide.
3. **Performance:** Stable ≥60 FPS on a standard Windows desktop PC on a 25×25 procedurally generated map after removing underground filler colliders.
4. **Portfolio Completeness:** Clean, modular C# repository, standalone playable build, documented playtest metrics, and a cohesive visual demonstration.

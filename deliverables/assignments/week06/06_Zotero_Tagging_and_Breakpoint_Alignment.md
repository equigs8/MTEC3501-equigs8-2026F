# Research Bibliography & Synthesis — HexTileGame

**Student:** Ethan Quigley (`equigs8`)  
**Course:** MTEC 3501 — Culmination Project Development (Fall 2026)  
**Shared Zotero Group Library:** [MTEC 3501 Zotero Library](https://www.zotero.org/groups/5864194/mtec-3501)  
**Personal Zotero Collection:** `Students / MTEC3501-QuigleyEthan` *(importable BibTeX archive provided at [`mtec3501_references.bib`](../../../docs/02_research/mtec3501_references.bib))*

---

## Zotero Tagging Standard

Per Week 6 course guidelines, each entry carries **exactly one** required research-type tag (`precedent-research`, `inspirational-research`, `technical-research`, or `resource-research` for ethically licensed assets) plus optional system tags (`Unity`, `C#`, `3D`, `UI`, `Design`) where directly relevant.

---

## 1. Technical Research (`technical-research`)

### [T1] Patel, Amit. "Hexagonal Grids." *Red Blob Games*, 2013 (continuously updated).
- **URL:** [https://www.redblobgames.com/grids/hexagons/](https://www.redblobgames.com/grids/hexagons/)
- **Tags:** `technical-research`, `C#`, `Unity`
- **Annotation:** This interactive reference is the industry-standard mathematical guide for hexagonal grid systems, detailing odd-row/even-row offset coordinates, axial and cube coordinates, ring traversal, distance metrics, and neighbor lookups. It directly informs `HexMapGenerator.cs` and `HexBuilder.cs`, which currently use pointy-top odd-row offset tables (`evenRowOffsets` and `oddRowOffsets`) aligned with Unity's `Grid` component. Studying Patel's comparison of offset versus cube coordinates revealed why offset lookups are sufficient for 1-ring bitmasking (roads, walls, coasts, rivers) in the PoC, while cube-coordinate conversion helpers will be essential in ENT 4501 for multi-hex radii (such as 2-hex Marketplace auras, 3-hex Watchtower vision rings, and A* trade-route pathfinding).

### [T2] Flick, Jasper. "Hex Map Tutorial Series (Unity)." *Catlike Coding*, 2016–2020.
- **URL:** [https://catlikecoding.com/unity/tutorials/hex-map/](https://catlikecoding.com/unity/tutorials/hex-map/)
- **Tags:** `technical-research`, `Unity`, `C#`, `3D`
- **Annotation:** Flick's 27-part Unity tutorial series examines procedural hex terrain generation, elevation terraces, rivers, cell data dictionaries, raycast cell picking, and performance management for large hex maps. Comparing Flick's custom mesh-triangulation approach against modular prefab instancing clarified a major architectural decision for HexTileGame: using modular 3D hex prefabs paired with 6-bit rotational bitmask matching lets a solo developer achieve detailed medieval silhouettes immediately, while highlighting the performance ceiling of GameObject-per-hex spawning (such as underground filler pillar colliders in `HexMapGenerator.cs`) that must be optimized before scaling beyond 20×20 maps in ENT 4501.

### [T3] Unity Technologies. "Unity 6 Manual: Hexagonal Tilemaps, Grid Component, Input System, and Universal Render Pipeline (URP)." *Unity Documentation*, 2025–2026.
- **URL:** [https://docs.unity3d.com/Manual/](https://docs.unity3d.com/Manual/)
- **Tags:** `technical-research`, `Unity`, `C#`
- **Annotation:** Official Unity 6 (`6000.4`) documentation detailing `Grid.WorldToCell()`, `Grid.GetCellCenterWorld()`, `Physics.Raycast`, `EventSystem.IsPointerOverGameObject()`, `UnityEvent`, and URP 17 rendering workflows. This documentation grounds the core input-to-world mediation pipeline in `HexBuilder.cs` and the decoupled observer pattern connecting `Resource.cs` to `ResourceAmountText.cs`. It also documents migrating legacy `Input.GetMouseButtonDown` calls to the project's already-installed `com.unity.inputsystem` (`1.19.0`) package for robust camera and hotkeys in ENT 4501.

### [T4] Perlin, Ken. "Improving Noise." *ACM Transactions on Graphics (SIGGRAPH)*, Vol. 21, No. 3, July 2002, pp. 681–682.
- **URL:** [https://mrl.cs.nyu.edu/~perlin/paper445.pdf](https://mrl.cs.nyu.edu/~perlin/paper445.pdf)
- **Tags:** `technical-research`, `C#`
- **Annotation:** Perlin's foundational paper on coherent gradient noise explains the statistical properties of smooth procedural heightfields implemented in Unity's `Mathf.PerlinNoise`. Understanding that standard 2D Perlin noise concentrates values around `0.2–0.8` rather than uniformly spanning `[0.0, 1.0]` directly explained why early mountain-tier generation in `HexMapGenerator.cs` failed to spawn upper peak meshes and guided the `0.1` tight-band mountain gradient fix (commit `1d22f85`). It also guides multi-octave (fractal Brownian motion) terrain and biome moisture noise planned for ENT 4501.

### [T5] Nystrom, Robert. *Game Programming Patterns*. Genever Benning, 2014 (specifically "Observer" and "Component" chapters).
- **URL:** [https://gameprogrammingpatterns.com/](https://gameprogrammingpatterns.com/)
- **Tags:** `technical-research`, `C#`, `Unity`
- **Annotation:** Nystrom's architectural handbook outlines practical C# / OOP design patterns for keeping gameplay simulation decoupled from UI presentation and scene hierarchy. Applying the Observer pattern directly shaped `Resource.cs` (`UnityEvent onResourceChanged`) and `ResourceAmountText.cs`, avoiding per-frame string allocations in `Update()`. His Component and Type Object guidance also shapes the ENT 4501 refactor plan: moving building definitions (`goldCost`, `woodCost`, `foodCost`, adjacency rules) into Unity `ScriptableObject` data assets rather than hardcoding type checks inside `HexBuilder.cs`.

---

## 2. Precedent Research (`precedent-research`)

### [P1] Firaxis Games. *Sid Meier's Civilization VI* (District Adjacency System). 2K Games, 2016.
- **URL:** [https://civilization.2k.com/](https://civilization.2k.com/)
- **Tags:** `precedent-research`, `Design`
- **Annotation:** *Civilization VI* pioneered "unstacking cities" across a hexagonal map so each district's output depends directly on its six adjacent hexes (mountains, rivers, forests, other districts). Analyzing this precedent showed that hex-grid strategy becomes memorable when terrain geography creates permanent layout puzzles rather than passive stat modifiers. This directly informed HexTileGame's **Hub-and-Spoke adjacency system** (e.g., Farmsteads managing up to 6 adjacent Crop Fields with +25% river bonuses, and Wells radiating 1–2 hex hydration rings).

### [P2] Toukana Interactive. *Dorfromantik*. Toukana Interactive, 2022.
- **URL:** [https://toukana.com/dorfromantik/](https://toukana.com/dorfromantik/)
- **Tags:** `precedent-research`, `3D`, `Design`
- **Annotation:** *Dorfromantik* is a Unity-built 3D hexagonal tile-placement strategy game celebrated for tactile diorama aesthetics, instant edge-matching visual transitions, and zero-friction spatial readability. Studying *Dorfromantik* demonstrated how stylized low-poly hex geometry and clean hover/edge feedback make tile placement intrinsically rewarding even without combat. It directly motivated HexTileGame's 14-topology auto-tiling roads, auto-joining walls, and animated rotating windmills (`FarmHouseAnimation.cs`).

### [P3] Shining Rock Software. *Banished*. Shining Rock Software, 2014.
- **URL:** [https://www.shiningrocksoftware.com/game/](https://www.shiningrocksoftware.com/game/)
- **Tags:** `precedent-research`, `Design`
- **Annotation:** Developed by a solo programmer, *Banished* proves that a medieval survival city builder with zero military combat can maintain high tension solely through food production, firewood heating, seasonal winters, tool wear, and population logistics. Its solo-dev scope is an essential precedent for ENT 4501: rather than implementing rival nations and warfare, anchoring the LVP on survival pressure and supply chains produces a tighter, more realistic, and fully playable culmination game.

### [P4] 11 bit studios. *Frostpunk*. 11 bit studios, 2018.
- **URL:** [https://www.frostpunkgame.com/](https://www.frostpunkgame.com/)
- **Tags:** `precedent-research`, `Design`, `UI`
- **Annotation:** *Frostpunk* organizes city layout around radial heat hubs (the central Generator and Steam Hubs) paired with transparent UI meters showing supply versus demand before a crisis hits. Its radial hub architecture directly validates HexTileGame's radial utility mechanics (Wells radiating clean water, Marketplaces radiating happiness, Bloomeries radiating smoke penalties) and informs our ENT 4501 HUD design, which must surface net production/consumption rates clearly so players can anticipate winter shortages.

---

## 3. Inspirational Research (`inspirational-research`)

### [I1] Polymorph Games. *Foundation*. Polymorph Games, 2019–2025.
- **URL:** [https://www.polymorph.games/](https://www.polymorph.games/)
- **Tags:** `inspirational-research`, `3D`, `Design`
- **Annotation:** *Foundation* inspires HexTileGame's warm medieval visual tone, organic village silhouettes, and multi-stage resource refinement chains (raw wood → sawn planks; grain → bread). While *Foundation* intentionally abandons grids for free-form zoning, HexTileGame deliberately retains a strict hexagonal grid to fuse that welcoming medieval charm with crisp, deterministic adjacency tactics.

### [I2] Mechanistry. *Timberborn*. Mechanistry, 2021.
- **URL:** [https://mechanistry.com/](https://mechanistry.com/)
- **Tags:** `inspirational-research`, `Design`
- **Annotation:** *Timberborn* uses physical hydrology—rivers, drought cycles, and river-fed green fertile land—as the central strategic driver of settlement placement. Its direct link between flowing water and arable soil inspired Pass 3 of `HexMapGenerator.cs` (carving elevation-driven rivers and inland lakes) as well as the design rule granting +25% fertility bonuses to Crop Fields bordering river hexes.

---

## 4. Resource & Asset Research (`resource-research`)

### [R1] Lousberg, Kay ("KayKit"). *KayKit: Medieval Hexagon Pack 1.0 EXTRA*. Creative Commons Zero (CC0 1.0 Universal), 2023–2024.
- **URL:** [https://kaylousberg.itch.io/kaykit-medieval-hexagon](https://kaylousberg.itch.io/kaykit-medieval-hexagon)
- **Tags:** `resource-research`, `3D`, `Unity`
- **Annotation:** A cohesive, modular set of low-poly 3D medieval hex terrain tiles, coasts, rivers, roads, fortified walls, mountains, and faction buildings released under CC0 (public domain, free for commercial and academic use without restrictive attribution traps). Using this verified CC0 pack enables rapid visual prototyping of 13 river topologies, 5 coast variants, 14 road shapes, and 7 wall variants while keeping my intellectual and engineering contribution focused on procedural generation, bitmask matching, and gameplay systems.

### [R2] Humble Gift. *Paper UI System v1.1*. itch.io / Unity Asset Resource.
- **URL:** [https://humblegift.itch.io/](https://humblegift.itch.io/)
- **Tags:** `resource-research`, `UI`, `Unity`
- **Annotation:** A parchment-themed 2D UI sprite pack (9-sliced panels, icons, tabbed slots, and player HUD elements) integrated with TextMesh Pro (`ThaleahFat` and `Blackwood Castle` fonts) to build HexTileGame's `TabMenu` build palette and resource counters. Pairing tactile parchment UI with stylized 3D tabletop hex terrain unifies the medieval presentation without requiring bespoke 2D illustration work during the PoC phase.

---

## Breakpoint-to-Research Alignment Table (Week 6 Requirement)

Every major technical or design breakpoint ("Miracle Question") from [02_Make_It_Specific.md](../../../docs/01_speculation/02_Make_It_Specific.md) and [01_Project_Proposal.md](../../../docs/03_design/01_Project_Proposal.md) is tied to at least one tagged Zotero source, an explicit action change, and at least one tracked GitHub Issue in [03_GitHub_Issues_and_Roadmap_Spec.md](../../../docs/04_production/03_GitHub_Issues_and_Roadmap_Spec.md):

| Breakpoint / Miracle Question | Research Source & Tag | How Research Changed / Informed Next Action | Linked GitHub Issue(s) |
|---|---|---|---|
| **BP-1:** How to map 64 hex neighbor combinations for roads, walls, coasts, and rivers without 64 bespoke 3D meshes? | [T1] Patel (`technical-research`), [R1] KayKit (`resource-research`) | Implemented 6-bit clockwise bitmask rotation (`(firstBit << 5) \| (currentMask >> 1)`) in `HexBuilder.cs` & `HexMapGenerator.cs`, collapsing 64 states into 13–14 canonical prefabs. | `#S1-01`, `#S1-02` *(Verified in PoC)*; `#T-03` *(Extract shared `HexGridMath`)* |
| **BP-2:** Why did Perlin noise fail to populate all three mountain altitude tiers? | [T4] Perlin (`technical-research`) | Recognized Perlin's clustered distribution near `0.5–0.85`; tightened the 3 mountain tiers into a `0.1` band above `mountainThreshold = 0.8` (commit `1d22f85`). | `#S1-02` *(TC-03 PASS)*; `#T-03` *(Add configurable `mapSeed`)* |
| **BP-3:** How to support multi-hex radii (Wells, Marketplaces, Watchtowers) and Hub-and-Spoke queries cleanly in ENT 4501? | [T1] Patel (`technical-research`), [P1] *Civ VI* (`precedent-research`), [P4] *Frostpunk* (`precedent-research`) | Keep odd-row offset lookups for 1-ring PoC bitmasking; add axial/cube coordinate utility class (`HexGridMath.cs`) and Farm–Field adjacency wiring in ENT 4501 Milestone 1. | `#T-01`, `#T-03`, `#T-06` |
| **BP-4:** How to keep economy simulation decoupled from HUD updates and scalable across 15+ buildings? | [T5] Nystrom (`technical-research`), [T3] Unity Docs (`technical-research`) | Built `Resource.cs` with `UnityEvent onResourceChanged` + `ResourceAmountText.cs` observer in PoC; planned `ResourceManager` + `ScriptableObject` `BuildingDefinition` refactor for ENT 4501. | `#T-02`, `#T-05` |
| **BP-5:** How to create strategic tension in a solo-dev culmination project without overbuilding combat/diplomacy AI? | [P3] *Banished* (`precedent-research`), [P4] *Frostpunk* (`precedent-research`), [I2] *Timberborn* (`inspirational-research`) | Scoped ENT 4501 LVP strictly to Phase 1 (Survival) + Core Phase 2 (Production Chains + 4 Seasons), deferring Phase 3 geopolitics/warfare to the North Star Vision. | `#S1-04`, `#T-07`, `#T-08` |
| **BP-6:** How to keep tile placement tactile, legible, and free of hidden-rule frustration? | [P2] *Dorfromantik* (`precedent-research`), [R2] Paper UI (`resource-research`) | Built `TabMenu` parchment palette + `Hex_Preview` prefab scaffolding; prioritized green/red ghost-tile adjacency highlighting and RTS camera controls in ENT 4501 Milestone 1. | `#T-04`, `#T-08` |
| **BP-7:** How to prevent performance bottlenecks and raycast conflicts when scaling beyond 20×20 elevated hex maps? | [T2] Flick (`technical-research`) | Identified collider overhead on stacked `Underground_*` filler pillars in `HexMapGenerator.cs`; planned stripping filler colliders/`TileData` and profiling 25×25–30×30 maps in ENT 4501. | `#T-03`, `#T-09` |

---

## Research Synthesis: How Research Shaped Project Decisions

Synthesizing precedent, inspirational, technical, and resource research produced four decisive shifts between early speculation and the final MTEC 3501 architecture:

1. **Algorithmic Elegance Over Asset Bloat:** Combining Patel's hex neighbor indexing [T1] with KayKit's canonical hex pack [R1] proved that rotational 6-bit bitmasking handles coasts, rivers, roads, and walls through one reusable mathematical principle.
2. **Scope Discipline Informed by Solo-Dev Precedents:** Studying *Banished* [P3] and *Frostpunk* [P4] proved that seasonal survival pressure and Hub-and-Spoke adjacency [P1] deliver a complete, emotionally tense strategy game without needing rival AI nations or siege warfare—justifying the clean separation between the **ENT 4501 LVP** and the **North Star Vision**.
3. **Architecture Designed for Iteration:** Nystrom's Observer/Component principles [T5] and Flick's Unity Hex Map lessons [T2] directly guided both the event-driven `Resource` / HUD implementation in the PoC and the exact refactors needed next (extracting shared hex math, `ScriptableObject` building configs, and stripping underground pillar colliders).
4. **Ethical Asset Sourcing:** Verifying CC0 licensing on KayKit [R1] and transparent attribution for Paper UI [R2] ensures clean academic and portfolio compliance while concentrating engineering hours where they matter most.

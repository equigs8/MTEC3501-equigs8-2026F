# MTEC 3501 Project Proposal — HexTileGame

**Student:** Ethan Quigley (`equigs8`)  
**Course:** MTEC 3501 — Culmination Project Development (Fall 2026, Section H01)  
**Instructor:** David B. Smith  
**Project Repository:** [github.com/equigs8/MTEC3501-equigs8-2026F](https://github.com/equigs8/MTEC3501-equigs8-2026F)  
**Prototype Repository:** [github.com/equigs8/HexTileGame](https://github.com/equigs8/HexTileGame)  
**Full Game Design Reference:** [HexTileGameDesignDoc.md](../../../HexTileGameDesignDoc.md)

---

## 1. Executive Summary & Purpose

**HexTileGame** is a 3D open-map, hexagonal-grid city builder and survival strategy game developed in **Unity 6 (`6000.4.6f1`, URP)** and **C#**. Beginning with an isolated band of settlers on a procedurally generated medieval landscape of stepped plateaus, coasts, downhill rivers, and mountains, the player guides a fragile camp toward a resilient settlement through **Hub-and-Spoke spatial placement**, auto-connecting infrastructure, and resource logistics.

Rather than treating geography as decorative backdrop, every hex tile carries distinct elevation, hydrological, and adjacency rules: Farmsteads act as hubs tending up to six surrounding Crop Fields (boosted by rivers), Lumber Mills harvest adjacent Forests, Wells hydrate surrounding Houses, and Roads and Walls dynamically reshape their 3D topology as the settlement grows.

---

## 2. Situational Awareness & Distinct Contribution

HexTileGame sits at the intersection of two established strategy traditions—**hex-grid spatial puzzles** and **medieval survival city builders**—bridging a specific design gap documented in [research_bibliography.md](../../../docs/02_research/research_bibliography.md):

| Existing Precedent | What It Does Well | What HexTileGame Does Differently |
|---|---|---|
| ***Civilization VI*** (Firaxis, 2016) | Deep hex-tile district adjacency puzzles on a strategic map. | Moves from turn-based 4X abstraction to tactile, real-time 3D settlement building and survival logistics. |
| ***Dorfromantik*** (Toukana, 2022) | Satisfying low-poly 3D hex snapping and automatic visual edge continuity. | Replaces passive score-chasing with deliberate building choice, resource economies, and survival pressure. |
| ***Banished*** (Shining Rock, 2014) & ***Frostpunk*** (11 bit, 2018) | Intense seasonal scarcity, firewood/food balancing, and radial hub layouts. | Replaces square grids or fixed craters with procedurally generated, multi-elevation hexagonal islands where 6-neighbor geometry governs every placement decision. |
| ***Foundation*** (Polymorph, 2025) | Cozy medieval production chains and readable village charm. | Enforces crisp hexagonal adjacency rules so spatial trade-offs remain transparent and strategic. |

**Value & Professional Contribution:** As a solo Emerging Media / Entertainment Technology culmination project, HexTileGame demonstrates production-grade Unity 6 C# systems engineering—specifically multi-pass procedural terrain/hydrology generation, 6-bit rotational bitmask auto-tiling, spatial raycast placement across stacked elevations, and decoupled event-driven economy/UI architecture.

---

## 3. Three-Tier Scope Ladder (PoC → LVP → NSV)

In accordance with MTEC 3501 course methodology, the project is strictly separated into three distinct, nested scopes:

### 3.1 MTEC 3501 Proof of Concept (PoC) — *Current Semester Deliverable*
- **Goal:** Prove that a Unity 6 C# hex-grid architecture can procedurally generate multi-elevation medieval landscapes (coasts, downhill rivers, 3-tier mountains), support responsive raycast placement/bulldozing with 6-bit rotational auto-tiling for roads and walls, and run a decoupled event-driven Hub-and-Spoke resource loop (`Farm` + `Field` → `Food` HUD).
- **What Is Tested:** Coordinate consistency (`evenRowOffsets` / `oddRowOffsets`), 6-bit rotational prefab matching (reducing 64 neighbor states to 13–14 canonical prefabs), UI click-blocking, and `UnityEvent` HUD binding.
- **Explicitly Out of PoC Scope:** Full survival failure states, resource cost deduction, seasonal weather, population simulation, save/load, sound design, diplomacy, and combat.

### 3.2 ENT 4501 Least Viable Product (LVP) — *Next Semester Deliverable*
- **Goal:** Deliver a complete, playable, portfolio-ready **single-map medieval survival hex city builder** implementing **Phase 1 (Survival)** and **Core Phase 2 (Production Chains)** from [HexTileGameDesignDoc.md](../../../HexTileGameDesignDoc.md).
- **Minimum Complete Experience:** A player generates a seeded 20×20–30×30 island, navigates with smooth pan/zoom/orbit camera controls, builds a balanced settlement (Farmsteads + Fields, Hunting Cabins, Wells, Lumber Mills, Mines, Houses, Roads, Walls, Granaries), manages Food/Water/Wood/Stone/Population across a 4-season cycle (including harsh Winter food/firewood pressure), receives clear hover previews and adjacency feedback, and reaches a clear Win (Survive Year 3 / Town Tier) or Loss (Starvation/Collapse) state.
- **Full Specification:** See [03_ENT4501_LVP_Design_Document.md](../../../docs/03_design/03_ENT4501_LVP_Design_Document.md).

### 3.3 North Star Vision (NSV) — *Aspirational Long-Term Direction*
- **Goal:** The complete 3-phase open-map grand city builder outlined in [HexTileGameDesignDoc.md](../../../HexTileGameDesignDoc.md): **Phase 1 (Settlement)** → **Phase 2 (Town & Metallurgy)** → **Phase 3 (Sovereign Nation)**, adding Watchtowers & fog of war, Border Outposts claiming territory, navigable river & land Trade Caravans, AI rival nations, border friction, raids, elevation-based tactical combat, and sieges.
- **Role in MTEC 3501 / ENT 4501:** Provides thematic coherence and ensures our ENT 4501 C# architecture (`ScriptableObject` building definitions, axial/cube coordinate utilities, modular systems) does not close off future expansion—without threatening semester completion.

---

## 4. Technology Stack & Competency Inventory

### 4.1 Technology Stack

| Layer | Technology / Asset | Status in PoC | Role in Project |
|---|---|---|---|
| **Game Engine** | Unity 6 (`6000.4.6f1`) | Verified & Active | Core runtime, 3D scene graph, `Grid` hex layout, Physics raycasting. |
| **Render Pipeline** | Universal Render Pipeline (`URP 17.4.0`) | Verified & Active | Stylized lighting, performant 3D rendering on standard Windows PCs. |
| **Language & IDE** | C# (`Assembly-CSharp`), Visual Studio / VS Code | Verified & Active | Procedural generation, bitmask auto-tiling, simulation, and UI scripts. |
| **Input & UI** | `uGUI 2.0.0`, TextMesh Pro, `Input System 1.19.0` | Partially Verified | Categorized `TabMenu`, HUD counters (`UnityEvent`), migrating legacy mouse clicks to Input System in LVP. |
| **3D Assets** | KayKit Medieval Hexagon Pack 1.0 EXTRA (CC0) | Verified & Active | Canonical terrain, coast, river, mountain, road, wall, and building FBX prefabs. |
| **2D UI Assets** | Humble Gift Paper UI System v1.1 + `ThaleahFat` / `Blackwood Castle` fonts | Verified & Active | 9-sliced parchment menus, build slots, resource HUD icons. |
| **Version Control** | Git & GitHub (`HexTileGame` + `MTEC3501-equigs8-2026F`) | Verified & Active | Source code history, documentation, Issues, Milestones, Roadmap. |
| **Research Tooling** | Zotero + BibTeX (`mtec3501_references.bib`) | Configured | Source cataloging, category tagging, citation management. |

### 4.2 Competency Inventory

- **Demonstrated Existing Competencies (Evidenced in PoC):**
  - Unity 6 scene setup, prefab architecture, URP pipeline configuration, and custom Editor tooling (`HexMapGeneratorEditor.cs`).
  - Procedural terrain generation using 2D Perlin noise, discrete elevation pillars, and momentum-based downhill river carving (`HexMapGenerator.cs`).
  - Bitwise mathematics for 6-bit rotational hex auto-tiling across coasts, rivers, 14 road topologies, and wall variants (`HexBuilder.cs`).
  - Event-driven UI programming (`UnityEvent`, `ToggleGroup`, `CanvasGroup`, TextMesh Pro).
- **Competencies to Develop for ENT 4501 LVP:**
  - Data-driven Unity architecture using `ScriptableObject` building/resource definitions to replace hardcoded `enum` branching.
  - Axial/cube hex coordinate math for multi-ring radius queries (Wells, Marketplaces) and hex hover ghost previews.
  - RTS camera controller design (smooth pan, zoom, orbit, bounds clamping) using Unity's New Input System.
  - Economic systems balancing (production/consumption curves, seasonal modifiers, playtesting telemetry) and JSON save/load serialization.

---

## 5. Miracle Questions / Key Unknowns (Week 5)

| Category | Unknown / Miracle Question | Why It Matters (Project Impact) | First Test / Research Step |
|---|---|---|---|
| **Technical** | **TQ-1:** How do we wire Hub-and-Spoke adjacency validation (e.g., `Field` requiring an adjacent `Farm`) and safe bulldoze cleanup across arbitrary building types without tightly coupling `HexBuilder.cs`? | Without reliable neighbor registration and null-safe bulldozing, the core Hub-and-Spoke gameplay loop breaks silently and deleting Roads or Walls throws runtime `NullReferenceException`s. | Extract a shared `HexGridMath` utility + `ScriptableObject` building config; add playmode tests covering placement and bulldozing of every tile type (`#T-01`, `#T-03`). |
| **Technical** | **TQ-2:** Will spawning stacked `Underground_*` filler GameObjects with colliders degrade frame rate or intercept raycasts on larger 30×30 maps? | Excess colliders can both drop frame rates below 60 FPS on larger islands and hijack physics raycasts on stepped elevation edges, breaking tile selection. | Strip colliders and `TileData` from underground filler tiles in `HexMapGenerator.SpawnWorld()` and profile frame times in Unity Profiler on 20×20 vs. 30×30 maps (`#T-03`). |
| **Technical** | **TQ-3:** How do we make procedural maps both replayable and demonstrably repeatable for grading and playtesting? | Hardcoded noise offsets prevent replayability while purely unseeded randomness makes bug reproduction and jury demonstration unpredictable. | Replace the hardcoded `+ 1000` Perlin offset with an exposed integer `mapSeed` driving `System.Random` for noise offsets and river origins (`#T-03`). |
| **Design / UX** | **DUX-1:** Can first-time players immediately tell where a Crop Field or Farmstead is valid to build and what adjacency bonuses they will get? | If spatial placement rules stay hidden in C# code, players feel frustrated when clicks fail and miss the strategic heart of Hub-and-Spoke city planning. | Implement a cursor-tracking ghost tile (`Hex_Preview` prefab already exists in `Assets/Prefabs/Grass/`) tinted green (valid) / red (invalid) with tooltip reasons, then test with 3–5 peers (`#T-04`). |
| **Design / UX** | **DUX-2:** What resource tick rate and winter consumption rate creates engaging tension within a 10-minute session without feeling punishing or tedious? | Poorly tuned survival curves either collapse settlements unfairly in Winter 1 or remove all strategic urgency, undermining the core survival pillar. | Prototype a spreadsheet balance model in ENT 4501 Week 3, expose balance parameters in a `BalanceConfig` ScriptableObject, and iterate through timed playtests (`#T-07`, `#T-08`). |
| **Narrative / Content** | **NC-1:** Without combat or story dialogue, what gives a player a clear emotional arc and sense of accomplishment across a session? | Because Phase 3 warfare is intentionally deferred to the NSV, the LVP must generate authentic drama and satisfaction purely through settlement growth and seasonal survival. | Frame progression through visible settlement tiers (Camp → Hamlet → Town), seasonal lighting shifts (warm Autumn → cold Winter), and diegetic feedback (spinning windmills, surviving Year 3) (`#T-07`). |

---

## 6. Resource Plan & Budget

| Resource Category | Item | Source / License | Cost |
|---|---|---|---|
| **Software** | Unity 6 (`6000.4.6f1`), VS Code / Visual Studio Community, Git, GitHub, Zotero | Free Personal / Academic / Open-Source Licenses | $0 |
| **3D Models** | KayKit Medieval Hexagon Pack 1.0 EXTRA | CC0 1.0 Universal (Public Domain) | $0 |
| **2D UI & Fonts** | Humble Gift Paper UI System v1.1; `ThaleahFat` & `Blackwood Castle` fonts | Free / Asset Pack License (already acquired) | $0 |
| **Audio (ENT 4501)** | Free CC0 medieval ambient & UI SFX (Kenney.nl / Freesound CC0) | CC0 / Creative Commons | $0 |
| **Hardware** | Personal Windows development PC (already owned) | Student-owned | $0 |
| **Total Direct Budget** | | | **$0** |

---

## 7. High-Level Timeline & Milestones

### MTEC 3501 (Fall 2026 — Completed / Current)
- **Weeks 1–3:** Speculation, 8-technique brainstorming expansion, inspirational references.
- **Weeks 4–5:** `Make It Specific`, Game Design Document, Zotero research bibliography, NSV/LVP/PoC scope ladder.
- **Weeks 6–9:** System architecture & mediation pathway diagrams, Unity 6 PoC technical audit, GitHub milestone/issue framework.
- **Weeks 10–11:** Agile Sprint 1 (PoC validation protocol, defect identification, ENT 4501 LVP Design Document).
- **Weeks 12–15:** Final presentation deck, SRDMPA self-assessment, AI Collaboration Statement, final repository package & Week 15 juried demonstration.

### ENT 4501 (Spring 2027 — Provisional LVP Schedule)
- **Milestone 1 (Weeks 1–3):** `[MILESTONE] LVP Architecture & PoC Defect Remediation` — Fix PoC bugs (`HexBuilder` Farm–Field registration, null-safe bulldoze, `Resource.Start()` order), add seeded maps, strip filler colliders, implement camera controller & ghost hover previews.
- **Milestone 2 (Weeks 4–7):** `[MILESTONE] Core Survival Economy` — Building cost deduction, Wood/Stone/Water/Food/Population resources, Lumber Mill, Well, Thatch Shack/Timber House, Granary, Hub-and-Spoke river/forest adjacency bonuses.
- **Milestone 3 (Weeks 8–10):** `[MILESTONE] Functional Seasonal Loop & Playtest` — 4-season cycle (crop dormancy & winter firewood/food pressure), win/loss conditions, HUD production rate indicators, external playtesting with 5+ testers.
- **Milestone 4 (Weeks 11–13):** `[MILESTONE] Pre-Final Polish & Operator Guide` — Audio/SFX, visual polish, balance tuning from playtests, verified player setup/controls guide, standalone Windows build.
- **Milestone 5 (Weeks 14–15):** `[MILESTONE] Final Culmination Presentation` — Timed rehearsal, frozen build, backup video, final jury demo.

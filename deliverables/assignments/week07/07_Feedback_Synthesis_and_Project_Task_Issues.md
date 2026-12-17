# GitHub Project Management, Issues, Milestones & Roadmap Specification

**Student:** Ethan Quigley (`equigs8`)  
**Repository:** [github.com/equigs8/MTEC3501-equigs8-2026F](https://github.com/equigs8/MTEC3501-equigs8-2026F)  
**Prototype Repository:** [github.com/equigs8/HexTileGame](https://github.com/equigs8/HexTileGame)  
**Task Template Installed:** [`.github/ISSUE_TEMPLATE/Project_Task_Template.yml`](../../../.github/ISSUE_TEMPLATE/Project_Task_Template.yml)

This document fulfills Assignments 04b, 05, 06, 07, 08/09, 10, and the Week 11 ENT 4501 GitHub Roadmap Guide, serving as the authoritative specification for repository Labels, Milestones, structured Issues, and Project Board / Roadmap configuration.

---

## 1. Repository Label Taxonomy

Recommended SRDMPA + Functional labels to configure under **Issues → Labels**:

- **SRDMPA Stage Labels:** `01_speculative`, `02_research-precedent`, `02_research-inspirational`, `02_research-technical`, `02_research-resource`, `03_design`, `04_produce-make`, `05_present-publish`, `06_assess`
- **Functional & Governance Labels:** `milestone`, `task`, `bug`, `experiment`, `documentation`, `blocked`

---

## 2. Kanban Board, Roadmap & Discussions Configuration

- **Project Name:** `HexTileGame — MTEC 3501 / ENT 4501 Project`
- **Board View Columns (State Representation — Assignments 04b, 05 & 07):** `Backlog` | `Ready` | `In Progress` | `Blocked` | `In Review` | `Done`
- **Table & Roadmap Date Fields (Assignment 08/09):** `Start Date` (Date), `Target Date` (Date), with **Dependencies** enabled (`Blocked by` / `Blocking` relationships) and **Milestone markers** enabled on the Roadmap view.

### Current Kanban Board Snapshot (Equivalent Roadmap State Table)

| Column (State) | Active / Completed Issues | Notes |
|---|---|---|
| **Done** | `#S1-01` (Audit 13 Unity C# scripts), `#S1-02` (10-case PoC Test Protocol `TC-01`–`TC-10`), `#S1-03` (System Architecture, Mediation & Bitmask SVG/Mermaid diagrams), `#S1-04` (ENT 4501 LVP Design Document), `[MILESTONE] LVP Defined`, Week 1–11 Assignments & Final Submission Package | Completed & verified in MTEC 3501 (Fall 2026). |
| **In Review** | Final Week 15 Presentation Rehearsal, Backup MP4 Walkthrough Video, Zotero Web Import (`mtec3501_references.bib`), GitHub Online Board Sync | Final pre-presentation manual checks prior to Week 15 jury demo. |
| **Ready (ENT 4501 Sprint 1)** | `#T-01` (Fix `HexBuilder` Farm–Field wiring & null-safe bulldoze), `#T-02` (Fix `Resource.Start()` & `ResourceManager`), `#T-03` (Extract `HexGridMath`, `mapSeed` & strip filler colliders) | Unblocked, immediately executable at the start of ENT 4501 Milestone 1 (Jan 25, 2027). |
| **Blocked (Dependency-Gated)** | `#T-04` *(Blocked by `#T-03`)*, `#T-05` *(Blocked by `#T-01`, `#T-02`)*, `#T-06` *(Blocked by `#T-03`, `#T-05`)*, `#T-07` *(Blocked by `#T-06`)*, `#T-08` *(Blocked by `#T-07`)*, `#T-09` *(Blocked by `#T-08`)*, `#T-10` *(Blocked by `#T-09`)* | Sequenced automatically via `Blocked by` dependencies on the ENT 4501 Roadmap (see Gantt chart in [`02_System_Architecture_and_Mediation_Pathways.md`](../../../docs/03_design/02_System_Architecture_and_Mediation_Pathways.md#4-end-to-end-development-roadmap-mtec-3501--ent-4501)). |
| **Backlog (NSV / Post-LVP)** | Phase 3 Geopolitics (Border Outposts, Watchtower Fog of War, Trade Caravans, AI Rival Nations, Tactical Sieges) | Explicitly deferred to North Star Vision ([`HexTileGameDesignDoc.md`](../../../HexTileGameDesignDoc.md)) to protect ENT 4501 LVP completion. |

- **GitHub Discussions (Assignments 04b & 05 — Ready-to-Post Prompt):**
  - *Category:* Q&A / Ideas (`Settings → General → Enable Discussions`)
  - *Title:* `UX Question: Communicating Hub-and-Spoke Hex Adjacency Without Text Manuals`
  - *Body:* *"In HexTileGame, Crop Fields must be placed adjacent to a Farmstead (with +25% bonus next to Rivers), and Wells hydrate Houses within a 1-hex radius. Right now `HexBuilder.cs` has no hover preview, so a first-time player wouldn't know why a click fails. I am planning a green/red `Hex_Preview` ghost tile with a short floating reason/bonus label. For players of games like Civ VI or Dorfromantik, what visual cues make spatial adjacency rules click immediately without cluttering a medieval parchment UI?"*

---

## 2b. Week 6 Activity 06 — Repository Milestone & Reflection

Per Week 6 Activity 06 (`06_activity_github_milestone.md`), the GitHub **Repository Milestone** (`Issues → Milestones`) groups midterm preparation issues separately from the Week 9 `[MILESTONE]` state issues below:

- **Exact Repository Milestone Title:** `Midterm Expert-Feedback Presentation`
- **Description:** *"Group and track the project work needed to explain the current HexTileGame direction (scope ladder, tagged Zotero research, architecture/process diagrams, and open technical decisions) for Weeks 7–8."*
- **Due Date:** *(Intentionally left blank per Activity 06 instructions; calendar Start/Target dates begin in Assignment 08/09.)*
- **Assigned Issues:** Project description & scope (`01_Project_Proposal.md`), Zotero bibliography & Breakpoint alignment (`BP-1`–`BP-7`), Practice Presentation & Unresolved Decisions (`01_Week06_Practice_Presentation_and_Decisions.md`), Architecture/Process Diagrams (`02_System_Architecture_and_Mediation_Pathways.md`).

### Activity 06 Quick Reflection
1. **How does the milestone help you see the work for the presentation as a group?** Grouping all presentation-related research, diagramming, and scope issues under `Midterm Expert-Feedback Presentation` turns scattered documentation tasks into a single visible progress bar, making it obvious which prerequisites (like linking Zotero sources to breakpoints) still need to finish before presenting.
2. **How is the milestone different from an Issue card on your Kanban board?** An Issue card on the Kanban board represents one concrete, actionable task moving through workflow states (`Backlog → In Progress → Done`), whereas a GitHub Milestone is a container aggregating multiple related Issues toward a shared checkpoint or deliverable state.

---

## 2c. Week 7 Assignment 07 — `[FEEDBACK SYNTHESIS] Project Direction Update` Issue Spec

Per Assignment 07 Part 1 (`mtec_3501_git_hub_milestones_and_issues_assignment.md`), this Issue synthesizes available project feedback—specifically **self-reflection, Week 6 unresolved-decision review, and systematic static code auditing of the Unity 6 prototype** *(no external midterm evaluation feedback is included or fabricated)*—and converts every actionable insight into a tracked `Project TASK` Issue (`#T-01`–`#T-10`):

- **Exact Issue Title:** `[FEEDBACK SYNTHESIS] Project Direction Update`
- **Labels:** `06_assess`, `documentation`
- **Confirmed Strengths:**
  - Unified 6-bit rotational bitmask engine cleanly solves 64 neighbor combinations across Coasts (5 shapes), Rivers (13 shapes), Roads (14 shapes), and Walls (4 shapes × 3 `Default/Inside/Gate` variants).
  - Multi-pass procedural terrain (`HexMapGenerator.cs` + Editor buttons) with CC0 KayKit 3D models and Humble Gift Paper UI establishes a cohesive medieval tabletop diorama aesthetic.
  - Decoupled `UnityEvent` observer (`Resource.cs` → `ResourceAmountText.cs`) sets up clean UI/simulation separation.
- **Critical Issues or Risks Identified:**
  - `HexBuilder.cs:229` still lacks runtime Farm–Field neighbor validation and `Farm.AddField()` registration (`#T-01`).
  - `HexBuilder.cs:262–265` throws a `NullReferenceException` when bulldozing non-building tiles (Roads/Walls) and queries `Farm` on the Field's own tile instead of neighboring tiles (`#T-01`).
  - `Resource.cs:16–17` invokes `onResourceChanged` before `amount = 0` (`#T-02`).
  - `HexMapGenerator.cs` hardcodes a `+ 1000` Perlin offset, retains colliders on underground filler pillars, and duplicates `evenRowOffsets`/`oddRowOffsets` with `HexBuilder.cs` (`#T-03`).
  - No RTS camera controller or hover ghost preview exists yet, leaving Hub-and-Spoke adjacency rules invisible to first-time players (`#T-04`).
- **Required Changes:**
  - Strictly bound ENT 4501 LVP to **Phase 1 (Survival) + Core Phase 2 (Production Chains + 4 Seasons)**; defer Phase 3 geopolitics/warfare to the North Star Vision (`#S1-04`).
  - Refactor building costs and adjacency rules into `BuildingDefinition` ScriptableObjects + central `ResourceManager` before adding 10 LVP buildings (`#T-02`, `#T-05`, `#T-06`).
- **Open Questions:**
  - What seasonal tick length (45–60s) and Winter Firewood/Food consumption ratios create fair, engaging survival pressure inside a 10–15 minute playtest (`#T-07`, `#T-08`)?
  - Does stripping underground filler colliders keep 25×25–30×30 maps smoothly above 60 FPS without needing mesh chunking (`#T-03`, `#T-09`)?
- **New Opportunities:**
  - Adding a configurable integer `mapSeed` enables both infinite replayability and a guaranteed repeatable canonical seed for live jury demos and A/B playtesting (`#T-03`).
  - Leveraging the already-present `Hex_Preview.prefab` in `Assets/Prefabs/Grass/` accelerates green/red placement affordance work (`#T-04`).

---

## 3. Required Milestone Issues (`label: milestone`)

Each Milestone represents a validated system state with ≥3 concrete System State conditions and ≥3 testable Validation checks (Assignment 08/09 + ENT 4501 Roadmap Guide):

### `[MILESTONE] LVP Defined` *(Target: Dec 7, 2026 — Completed in MTEC 3501)*
- **Experience:** A single player launches a 3D medieval hex survival city builder, surveys a seeded procedural island, places Hub-and-Spoke buildings, auto-connecting roads, and walls with live hover previews, balances Food/Wood/Stone/Water/Firewood across 4 seasons, and reaches a clear Win (Survive Year 3 + 20 Pop) or Loss (Collapse) outcome.
- **System Behavior:** Mouse/Keyboard Input → `CameraController` / `EventSystem` → `PlacementPreview` & `HexBuilder` (validated via `BuildingDefinition` & `HexGridMath`) → `ResourceManager` & `SeasonManager` simulation ticks → URP 3D world + `UnityEvent` HUD feedback.
- **Scope and Limitations:** Includes Phase 1 (Survival) + Core Phase 2 (Production Chains + Seasons) on a single 20×20–30×30 map. Excludes Phase 3 geopolitics (rival nations, diplomacy, caravans, sieges) and Tier-3 luxury chains.
- **Components:** `HexMapGenerator`, `HexGridMath`, `HexBuilder`, `PlacementPreview`, `CameraController`, `ResourceManager`, `SeasonManager`, `TabMenu` / HUD.
- **LVP vs Final Version (NSV):** NSV expands the bounded LVP with Border Outposts, Watchtower fog of war, Trade Caravans, AI Rival Nations, and elevation-based warfare.
- **System State:**
  1. Complete ENT 4501 LVP Design Document committed in `docs/03_design/03_ENT4501_LVP_Design_Document.md`.
  2. Explicit PoC / LVP / NSV scope boundaries documented and discoverable from `README.md`.
  3. All PoC defects audited and linked to Milestone 1 prerequisite issues.
- **Validation:**
  1. Reviewer can trace every LVP building and survival rule to a subsystem and GitHub issue.
  2. Excluded NSV features are explicitly listed so scope boundaries are unambiguous.
  3. All 5 milestones have provisional Start/Target dates and valid dependency chains.

### `[MILESTONE] Prototype v0 (MTEC 3501 PoC & Defect Remediation)` *(Start: Jan 25, 2027 | Target: Feb 15, 2027 — provisional)*
- **System State:**
  1. All 4 audited MTEC 3501 PoC defects resolved (`HexBuilder` Farm–Field registration, null-safe bulldoze, `Resource.Start()` init order, seeded Perlin noise & stripped filler colliders).
  2. Shared `HexGridMath` utility replaces duplicated offset tables in `HexMapGenerator` and `HexBuilder`.
  3. RTS `CameraController` and Green/Red `PlacementPreview` hover ghost operational in Unity 6.
- **Validation:**
  1. Bulldozing 10 consecutive Roads, Walls, Farms, and Fields produces zero console errors.
  2. Placing a Field next to a Farm automatically increments Food after `growthTime`; placing a Field away from a Farm is blocked with red preview feedback.
  3. Entering seed `42` twice generates identical terrain, river, and mountain layouts.

### `[MILESTONE] Functional System (LVP Core Economy & Seasons)` *(Start: Feb 16, 2027 | Target: Apr 5, 2027 — provisional)*
- **System State:**
  1. `ResourceManager` enforces building cost deduction across Food, Wood, Stone, Water, Firewood, and Population.
  2. All 10 LVP buildings function with Hub-and-Spoke adjacency bonuses (River +25% Farm, Forest Lumber/Hunting, Mountain Quarry, 1-hex Well aura).
  3. 4-Season cycle (`SeasonManager`) enforces Winter crop dormancy, firewood heating consumption, and Win/Loss end-state triggers.
- **Validation:**
  1. Attempting to build without sufficient Wood/Stone is blocked and clearly communicated in the HUD.
  2. Entering Winter halts Field growth, changes scene lighting, and drains Firewood per House.
  3. Full end-to-end playthrough reaches either Win (Spring Year 4, ≥20 Pop) or Loss (0 Pop) cleanly and restarts without lingering state.

### `[MILESTONE] Pre-Final Integration (Playtesting, Polish & Operator Guide)` *(Start: Apr 6, 2027 | Target: Apr 26, 2027 — provisional)*
- **System State:**
  1. At least 5 external playtest sessions completed and documented with quantitative/qualitative balance revisions.
  2. Ambient medieval audio, placement/harvest SFX, and standalone Windows `.exe` build packaged.
  3. Player Quick-Start / Operator Guide verified by an independent tester.
- **Validation:**
  1. ≥80% of playtesters survive Year 1 using only in-game previews and the Quick-Start Guide.
  2. Standalone Windows build launches on a clean machine at ≥60 FPS on a 25×25 map.
  3. Zero unhandled exceptions across three full 15-minute test runs.

### `[MILESTONE] Final Presentation` *(Start: Apr 27, 2027 | Target: May 13, 2027 — provisional)*
- **System State:**
  1. Timed 10-minute presentation deck completed and linked from `README.md`.
  2. Live LVP build and offline backup demonstration video verified on presentation hardware.
  3. Repository frozen 24 hours prior with completed deliverables checklist, Zotero bibliography, and final reflection.
- **Validation:**
  1. Timed rehearsal runs ≤9:30 leaving buffer for live Q&A.
  2. Backup video plays smoothly offline and clearly shows all core LVP mechanics.
  3. Every link in `README.md` resolves with zero broken references.

---

## 4. Actionable Task Issues & Dependency Chain (`Project_Task_Template` Format — Assignments 07 & 08/09)

Every active issue below follows `.github/ISSUE_TEMPLATE/Project_Task_Template.yml` (Verb–Object Title, Description What+Why, Task Type, Priority, Acceptance Criteria, Dependencies, Milestone, Component/Subsystem, Source) and includes provisional **Start Date** and **Target Date** values for GitHub Projects Roadmap view:

| ID | Issue Title (Verb–Object) | Description (What + Why) | Type | Priority | Component | Source | Milestone | Start Date | Target Date | Blocked By | Acceptance Criteria (Definition of Done) |
|---|---|---|---|---|---|---|---|---|---|---|---|
| `#T-01` | Fix null-safe bulldozing and Farm–Field adjacency registration in `HexBuilder` | Wire runtime Field↔Farm neighbor validation (`HexBuilder.cs:229`) and guard `GetComponent<Building>()` (`HexBuilder.cs:262`) so bulldozing Roads/Walls stops throwing NREs and core Hub-and-Spoke farming works at runtime. | Make | High | HexBuilder | Code audit / Self-assessment | Prototype v0 | 2027-01-25 | 2027-02-01 | None | `TryGetComponent<Building>()` guards Road/Wall bulldoze; placing Field checks 6 neighbors for `Farm` and calls `AddField()`; bulldozing Field unregisters from neighbor `Farm`; zero NREs in 10-tile bulldoze test. |
| `#T-02` | Fix `Resource.Start()` initialization order and centralize `ResourceManager` | Set starting resource amounts before invoking `onResourceChanged` (`Resource.cs:16–17`) and replace `FindObjectsByType<Resource>()` in `Farm.cs` with a clean `ResourceManager` service so multi-resource scaling is deterministic. | Make | High | Economy | Code audit / System requirement | Prototype v0 | 2027-01-25 | 2027-02-03 | None | Starting amounts set before firing `onResourceChanged`; `ResourceManager` exposes `CanAfford`, `TrySpend`, `Add`, and per-resource events; `Farm.cs` uses `ResourceManager` with zero scene scans. |
| `#T-03` | Extract shared `HexGridMath` utility and add seeded map generation | Consolidate duplicated `evenRowOffsets`/`oddRowOffsets` from `HexMapGenerator` and `HexBuilder` into static `HexGridMath` with cube conversions, replace hardcoded `+ 1000` Perlin offset with `int mapSeed`, and strip colliders from `Underground_*` pillars. | Make | High | MapGen | Code audit / Technical research (`[T1]`, `[T2]`) | Prototype v0 | 2027-01-27 | 2027-02-07 | None | Single static `HexGridMath` owns offset neighbors + cube conversion; entering seed `42` twice produces identical terrain/rivers/mountains; zero colliders/`TileData` remain on underground fillers. |
| `#T-04` | Implement Unity Input System RTS `CameraController` and ghost `PlacementPreview` | Give players smooth island navigation (WASD pan, scroll zoom, orbit, bounds clamp) via installed Input System `1.19.0` and tint `Hex_Preview.prefab` green/red on hover with placement rule tooltips so Hub-and-Spoke rules are self-evident. | Make | High | UX / Input | Self-assessment / Precedent research (`[P2]`) | Prototype v0 | 2027-02-08 | 2027-02-15 | `#T-03` | Camera pans/zooms/orbits smoothly within map bounds; `Hex_Preview` tracks hovered hex surface and turns green (valid) or red (invalid) with contextual tooltip reason. |
| `#T-05` | Refactor building metadata into `BuildingDefinition` ScriptableObjects and enforce cost deduction | Move building costs, terrain rules, and adjacency bonuses out of hardcoded `HexBuilder` checks into `BuildingDefinition` ScriptableObjects and deduct costs via `ResourceManager` so economic scarcity actually constrains expansion. | Design / Make | High | Economy | Technical research (`[T5]`) / System requirement | Functional System | 2027-02-16 | 2027-02-26 | `#T-01`, `#T-02` | All 10 LVP buildings configured as ScriptableObject assets; `HexBuilder` blocks unaffordable clicks cleanly and deducts Wood/Stone/Food on valid placement. |
| `#T-06` | Implement Hub-and-Spoke LVP buildings (Well, Lumber Mill, Quarry, Houses, Granary) and River/Forest bonuses | Build the complete Phase 1 + Core Phase 2 building roster with real terrain and neighbor rules (River +25% Farm yield, Forest Lumber/Hunting, Mountain Quarry, 1-hex Well hydration, Granary cap) to realize the core design pillar. | Make | High | Economy / Map | Design doc / Precedent research (`[P1]`, `[I2]`) | Functional System | 2027-02-27 | 2027-03-15 | `#T-03`, `#T-05` | River-adjacent Fields yield +25%; Lumber Mill & Hunting require Forest adjacency; Quarry requires Mountain; Well hydrates 1-hex Houses; Granary expands Food cap (+200). |
| `#T-07` | Build 4-Season `SeasonManager`, winter consumption, HUD rates, and Win/Loss screens | Implement Spring/Summer/Autumn/Winter progression with Winter crop dormancy, Firewood heating consumption, lighting shifts, net rate HUD indicators, and Year-4 Win / 0-Pop Loss screens to deliver complete survival stakes. | Make | High | Simulation / UI | Precedent research (`[P3]`, `[P4]`) / LVP spec | Functional System | 2027-03-16 | 2027-04-05 | `#T-06` | 4-season cycle halts crops and drains Firewood in Winter; HUD displays net production/consumption rates; Win (Spring Year 4, ≥20 Pop) and Loss (0 Pop) modals trigger and restart cleanly. |
| `#T-08` | Run end-to-end external playtests (5+ testers) and tune economic balance | Observe ≥5 representative players playing without developer hints to validate UX legibility and tune `BalanceConfig` production/winter curves based on real player failure modes. | Testing | Medium | Balance / UX | System requirement / LVP verification | Pre-Final Integration | 2027-04-06 | 2027-04-16 | `#T-07` | ≥5 structured playtest observation logs committed in `docs/06_assessment/`; top 3 friction/balance issues resolved and re-verified in `BalanceConfig`. |
| `#T-09` | Integrate CC0 medieval audio/SFX, export Windows build, and verify Quick-Start Guide | Add CC0 ambient/UI audio, package a clean standalone Windows `.exe`, profile ≥60 FPS on a 25×25 map, and have an external tester validate the Quick-Start Guide so the LVP ships as a self-contained product. | Integration | Medium | Audio / Build | LVP milestone criteria | Pre-Final Integration | 2027-04-17 | 2027-04-26 | `#T-08` | Ambient loop + build/bulldoze/harvest SFX active; standalone Windows `.exe` runs ≥60 FPS on 25×25 map; independent tester completes Year 1 using only the Quick-Start Guide. |
| `#T-10` | Rehearse final presentation, record backup demo video, and freeze repository | Conduct timed <10-minute rehearsals, capture offline backup demo video, audit every repository link, and freeze repository 24 hours prior to the ENT 4501 jury presentation. | Presentation | High | Deliverables | Course final deliverable requirement | Final Presentation | 2027-04-27 | 2027-05-11 | `#T-09` | Timed rehearsal ≤9:30; offline backup video verified; `README.md` and final deliverables checklist 100% verified with zero broken links. |

---

## 5. Assignment 08 Submission: Timeline and Issue Tracking (Ready-to-Post GitHub Issue)

Per Week 9 Assignment 08 (`09_assignment_timeline_and_issue_tracking.md`), create one GitHub Issue titled **`Assignment 08 Submission: Timeline and Issue Tracking`** with the following body once the GitHub Project Board views are configured online:

- **Repository Link:** [https://github.com/equigs8/MTEC3501-equigs8-2026F](https://github.com/equigs8/MTEC3501-equigs8-2026F)
- **Prototype Repository Link:** [https://github.com/equigs8/HexTileGame](https://github.com/equigs8/HexTileGame)
- **Project Board Link (Roadmap View):** *(Paste GitHub Projects Roadmap URL after creating Project `HexTileGame — MTEC 3501 / ENT 4501 Project` online)*

### Evidence Checklist
- [x] `Start Date` and `Target Date` fields specified for every Milestone and active Task Issue (`#T-01`–`#T-10`)
- [x] Realistic sequential dates assigned across all active issues (Jan 25 – May 13, 2027 provisional ENT 4501 schedule)
- [x] `Blocked by` dependency chains defined and ready for Roadmap Dependencies view
- [x] All 5 required `[MILESTONE]` Issues defined with `milestone` label, ≥3 System State conditions, and ≥3 testable Validation checks (plus 5-section `[MILESTONE] LVP Defined` spec)
- [x] Additional MTEC 3501 Sprint 1 tasks (`#S1-01`–`#S1-04`) and Week 6 `Midterm Expert-Feedback Presentation` repository milestone documented
- [x] Every milestone explicitly connected to its supporting task issues

### Timeline Risk & Sequencing Reflection (Assignment 08/09 — ~210 Words)

The first critical issue that must be completed for HexTileGame to advance from a technical sandbox into a functional survival city builder is **`#T-01` (Fix null-safe bulldozing and Farm–Field adjacency registration in `HexBuilder`)**, paired immediately with **`#T-03` (Extract shared `HexGridMath` utility and seeded maps)**. Right now, `HexBuilder.cs` demonstrates strong 6-bit road and wall auto-tiling, but because runtime-placed Fields do not yet register with neighboring Farms and bulldozing non-building tiles triggers a `NullReferenceException`, the core Hub-and-Spoke feedback loop cannot be playtested reliably.

Three dependencies most strongly shape the ENT 4501 timeline: first, **`#T-03` (`HexGridMath`) unlocks `#T-04` (`PlacementPreview`) and `#T-06` (multi-hex Well/Forest/River adjacency)** because radial checks and hover validation rely on consistent coordinate queries. Second, **`#T-05` (`BuildingDefinition` ScriptableObjects + cost deduction) gates `#T-06` and `#T-07` (Seasons)** because economic scarcity cannot be balanced until resources are actually spent. Third, **`#T-07` gates `#T-08` (External Playtesting)**.

If `#T-01` and `#T-03` slip by even two weeks, every downstream milestone shifts: economy implementation (`#T-06`) compresses into mid-semester, leaving insufficient time for seasonal balance playtesting (`#T-08`) before the May presentation—resulting in an unverified economy rather than a playable LVP. Completing `#T-01`–`#T-03` in Weeks 1–2 eliminates that cascade risk early.

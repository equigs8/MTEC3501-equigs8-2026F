# Week 8 — Post-Presentation Self-Audit, Tech Stack Lock & Seven-Week PoC Action Plan

**Student:** Ethan Quigley (`equigs8`)  
**Course:** MTEC 3501 — Culmination Project Development (Fall 2026)  
**Assignment:** Week 8 Async — Post-Presentation Feedback & PoC Development  
**Prototype Reference:** [`prototype/README.md`](../../../prototype/README.md) | [github.com/equigs8/HexTileGame](https://github.com/equigs8/HexTileGame)

*(Note: Per project documentation policy, no external midterm jury evaluation is fabricated in this record. Part 1 below applies the course `2–1–0` formative repository checklist and critical self-audit to drive concrete repository and PoC improvements.)*

---

## 1. Repository Self-Audit (`2–1–0` Rubric) & Adopt / Adapt / Investigate / Decline Decisions

Evaluating the repository state as of Week 8 against MTEC 3501's `2–1–0` indicators (`2` = meets expectations, `1` = exists/needs improvement, `0` = absent):

| Audit Area / Finding | Week 8 Status (`2–1–0`) | Decision | Rationale & Action Taken |
|---|---|---|---|
| **README Navigation & Scope Clarity** (PoC vs. LVP vs. NSV clearly distinguished on landing page) | `1` *(Needed unified map)* | **Adopt** | Restructure root [`README.md`](../../../README.md) with an explicit PoC / LVP / NSV table and direct links to every SRDMPA stage and `/deliverables/final/`. |
| **Formal PoC Testing & Defect Evidence** (Verify what works and what breaks in Unity 6 scripts rather than relying on informal observation) | `0` *(Absent at Week 8)* | **Adopt** | Create a formal 10-case technical verification protocol (`TC-01`–`TC-10`) auditing all 13 C# scripts in `HexTileGame/Assets/` (`01_PoC_Implementation_and_Testing.md`). |
| **Separate ENT 4501 LVP Design Doc** (Bound Spring 2027 to Phase 1 Survival + Core Phase 2 Chains instead of attempting Phase 3 geopolitics) | `1` *(Broad GDD only)* | **Adopt** | Author dedicated [`03_ENT4501_LVP_Design_Document.md`](../../../docs/03_design/03_ENT4501_LVP_Design_Document.md) cutting Phase 3 warfare/diplomacy cleanly into the North Star Vision. |
| **Visual Architecture & Mediation Diagrams** (Commit inspectable diagrams in `/assets/diagrams/` alongside Mermaid blocks) | `1` *(Mermaid only)* | **Adapt** | Maintain editable Mermaid diagrams in Markdown **and** export static SVG visuals (`mediation_pathway.svg`, `system_architecture_and_bitmask.svg`, `working_mind_map.svg`) into `/assets/diagrams/` so they render reliably in every viewer. |
| **Runtime Farm–Field Wiring & Bulldoze Patch Timing** (Should MTEC 3501 modify Unity scripts immediately or freeze code after audit?) | `1` *(Unwired TODO at `HexBuilder.cs:229`)* | **Investigate** | Audit exact failure lines first (`HexBuilder.cs:229`, `HexBuilder.cs:262`, `Resource.cs:16`) and schedule clean remediation + shared `HexGridMath` refactor as the opening blocking milestone (`#T-01`–`#T-03`) of ENT 4501 Milestone 1 rather than rushing unverified patches before final freeze. |
| **Phase 3 Geopolitics, Trade Caravans & Sieges in MTEC 3501 / ENT 4501** | `N/A` *(Scope check)* | **Decline (for PoC & LVP)** | Preserved exclusively in the North Star Vision ([`HexTileGameDesignDoc.md`](../../../HexTileGameDesignDoc.md)). Solo-dev precedents (*Banished*, *Frostpunk*) confirm seasonal survival + spatial adjacency carry a complete game without combat AI. |

### Clarified PoC Demonstration Boundary vs. LVP / NSV
- **What the MTEC 3501 PoC Demonstrates:** (1) 4-pass procedural hex terrain (`HexMapGenerator` + Editor buttons), (2) 6-bit rotational bitmask auto-tiling for coasts, rivers, 14 road shapes, and walls with `Default / Inside / Gate` cycling (`HexBuilder`), (3) categorized Paper UI palette (`TabMenu` + click guard), and (4) event-driven `Resource` / `Food` HUD observer + animated Farm House windmill.
- **Reserved for ENT 4501 LVP:** PoC bug fixes (`#T-01`–`#T-03`), seeded maps, RTS camera, green/red `PlacementPreview`, building cost deduction, 10 Phase 1–2 buildings, 4-season Winter pressure, Win/Loss states, audio, and playtesting.
- **Reserved for NSV:** Watchtower fog of war, Border Outposts, Trade Caravans, AI rival nations, diplomacy, and sieges.

---

## 2. Technology Stack & Component Relationships

### Explicitly Categorized Stack Status

| Status Category | Component / Technology | Role in HexTileGame | Explicit Decision & Notes |
|---|---|---|---|
| **(a) Available & Tested** | **Unity 6 (`6000.4.6f1`) + URP `17.4.0`** | 3D rendering, `Grid` hex layout, Physics raycasting, Editor scripting | **Locked.** Confirmed running cleanly in `prototype/` (`SampleScene.unity`). |
| **(a) Available & Tested** | **C# (`Assembly-CSharp`) — 13 PoC Scripts** | Terrain gen, 6-bit auto-tiling, `TabMenu`, `Farm`/`Field`/`Resource` | **Locked.** Core algorithms verified across 8 commits (`c020010`–`28e3a49`). |
| **(a) Available & Tested** | **KayKit Medieval Hexagon Pack 1.0 EXTRA (CC0)** | Canonical 3D hex terrain, coast, river, road, wall, mountain & building prefabs | **Locked.** Public domain (CC0); eliminates custom modeling bottleneck. |
| **(a) Available & Tested** | **Humble Gift Paper UI System v1.1 + TMP Fonts** | Parchment build palette (`TabMenu`) and resource HUD | **Locked.** Integrated with `uGUI 2.0.0` and TextMesh Pro. |
| **(a) Available & Tested** | **Git / GitHub + Zotero** | Version control, Issues/Milestones, research archive (`mtec3501_references.bib`) | **Locked.** Dual-repo workflow (`MTEC3501-equigs8-2026F` + `HexTileGame`). |
| **(b) Proposed / Unverified** | **Unity New Input System (`com.unity.inputsystem 1.19.0`)** | Smooth RTS camera pan/zoom/orbit & build hotkeys (`CameraController.cs`) | **Selected (Provisional Decision).** Package is already installed in `prototype/Packages/manifest.json`; will replace legacy `Input.GetMouseButtonDown` in ENT 4501 M1 (`#T-04`). |
| **(b) Proposed / Unverified** | **Unity `ScriptableObject` Data Pipeline** | `BuildingDefinition` & `BalanceConfig` data assets for 10 LVP buildings | **Selected (Provisional Decision).** Chosen over expanding `HexBuilder` `switch` statements to keep data decoupled (`#T-05`). |
| **(b) Proposed / Unverified** | **Cursor Ghost Preview (`Hex_Preview.prefab`)** | Green/Red valid-placement hover feedback & adjacency bonus indicator | **Selected (Provisional Decision).** Prefab already exists in `Assets/Prefabs/Grass/`; controller script planned for ENT 4501 M1 (`#T-04`). |
| **(c) Unresolved Requirements** | **CC0 Medieval Audio / SFX Source** | Ambient background loop + build/bulldoze/harvest UI SFX | **Decision Made:** Source exclusively from verified CC0 libraries (Kenney.nl / Freesound CC0) during ENT 4501 Milestone 4 (`#T-09`) to preserve $0 budget and clean licensing. |
| **(c) Unresolved Requirements** | **30×30 Map Performance Ceiling (Filler Colliders)** | Maintain ≥60 FPS with stacked underground terrain pillars | **Decision Made:** Strip `Collider` and `TileData` components from `Underground_*` filler GameObjects in `HexMapGenerator.SpawnWorld()` first (`#T-03`); only introduce mesh-combining/chunking if Profiler drops below 60 FPS. |

### Component Interaction & Dependencies
Complete signal-flow and class relationships are illustrated in [`assets/diagrams/mediation_pathway.svg`](../../../assets/diagrams/mediation_pathway.svg) and [`assets/diagrams/system_architecture_and_bitmask.svg`](../../../assets/diagrams/system_architecture_and_bitmask.svg).  
**Primary Dependency:** Deterministic 6-neighbor hex coordinate consistency (`evenRowOffsets`/`oddRowOffsets`) paired with top-surface `groundLayer` Physics raycasting (`docs/01_speculation/02_Make_It_Specific.md`).

---

## 3. Practical PoC Development & Verification Activity (Week 8 Hands-On Log)

- **What I Attempted:** Conducted a full hands-on code and prefab verification pass across the Unity 6 (`6000.4.6f1`) prototype (`HexTileGame/Assets/Scripts/` & `Assets/Editor/`), tracing every active gameplay loop from mouse click (`HexBuilder.Update()`) through terrain raycasting (`HexMapGenerator` → `TileData`), 6-bit bitmask matching (`UpdateRoadConnections`, `UpdateWallConnections`), bulldozing (`AttemptBulldoze`), and economic HUD updates (`Field` → `Farm` → `Resource` → `ResourceAmountText`).
- **What Happened:**
  - Confirmed all four terrain generation passes (Perlin elevation pillars, 5 canonical coast masks, momentum downhill rivers + 13 canonical river prefabs, and commit `1d22f85`'s tightened 3-tier mountain gradient) execute cleanly and regenerate via `HexMapGeneratorEditor`.
  - Confirmed 14-topology road placement, grass-mesh hiding, wall flush alignment (commit `26f88ca`), `Default → Inside → Gate` wall variant cycling, `TabMenu` page toggling, and `EventSystem.IsPointerOverGameObject()` click-blocking.
  - **Unexpected Finding:** Discovered four latent defects hidden along negative/unwired paths:
    1. `HexBuilder.cs:229` still holds a `// TODO` stub for checking adjacent `Farm` instances when placing a `Field`.
    2. `HexBuilder.cs:262–265` calls `tileToDestroy.GetComponent<Building>().buildingType` without a null check (throwing a `NullReferenceException` when bulldozing Roads or Walls) and looks for `Farm` on the field's own tile instead of neighboring tiles.
    3. `Resource.cs:16–17` invokes `onResourceChanged` before resetting `amount = 0`.
    4. `HexMapGenerator.cs:120` hardcodes a `+ 1000` Perlin offset and keeps colliders on `Underground_*` filler pillars.
- **What I Learned:** Verifying negative interaction paths (deleting Roads/Walls, initializing non-zero starting resources, tracing runtime-placed vs. Inspector-wired Fields) is far more revealing than happy-path placement demos. Surfacing these exact line numbers now turns vague technical risk into crisp, testable ENT 4501 Milestone 1 tickets.
- **What I Intend to Try Next:** Formalize the GitHub Project Roadmap with Start/Target dates and 5 `[MILESTONE]` Issues (Week 9), run a focused Week 10 Check-In & Sprint to lock down the architecture diagrams and LVP scope, and execute Week 11 Agile Sprint 1 to produce the full 10-case PoC testing protocol (`TC-01`–`TC-10`) and ENT 4501 LVP Design Document.
- **Linked Evidence:** [`prototype/README.md`](../../../prototype/README.md) (13-script inventory & 8-commit history `c020010`–`28e3a49`) and [`01_PoC_Implementation_and_Testing.md`](../../../docs/04_production/01_PoC_Implementation_and_Testing.md).

---

## 4. Seven-Week Action Plan / Roadmap (Weeks 9–15 to Final Presentation)

| Week | Target Focus | Concrete Deliverables & Linked Issues | Dependencies | Key Risk / Unknown & Mitigation |
|---|---|---|---|---|
| **Week 9** *(Oct 29 – Nov 5)* | Timeline, Milestones & Issue Tracking (Assignment 08/09) | Configure Project `Start Date` / `Target Date` fields & Dependencies; define 5 `[MILESTONE]` Issues (`LVP Defined`, `Prototype v0`, `Functional System`, `Pre-Final Integration`, `Final Presentation`) and task chain `#T-01`–`#T-10` in [`03_GitHub_Issues_and_Roadmap_Spec.md`](../../../docs/04_production/03_GitHub_Issues_and_Roadmap_Spec.md). | Week 8 Tech Stack Lock & Audit | *Risk:* Arbitrary dates without dependency logic. *Mitigation:* Backward-plan from final presentation and enforce `Blocked by` links. |
| **Week 10** *(Nov 5 – Nov 12)* | Progress Check-In & One-Week Sprint (Assignment 10) | Complete 5-part Check-In, run 1-week sprint finalizing System Architecture & Mediation Pathway visuals (`mediation_pathway.svg`, `system_architecture_and_bitmask.svg`) and script inventory (`prototype/README.md`), and record sprint review in [`01b_Week10_Progress_CheckIn_and_Sprint.md`](../../../docs/04_production/01b_Week10_Progress_CheckIn_and_Sprint.md). | Week 9 Milestones & Issues | *Risk:* Diagrams drifting from actual Unity C# classes. *Mitigation:* Cross-check every method/field directly against `prototype/Assets/Scripts/`. |
| **Week 11** *(Nov 12 – Nov 19)* | Agile Sprint 1: Plan, Develop, Assess (Assignment 11) | Execute Sprint 1 (`#S1-01`–`#S1-04`): complete 10-case PoC Test Protocol (`TC-01`–`TC-10`), document 4 audited defects, finalize bounded [`03_ENT4501_LVP_Design_Document.md`](../../../docs/03_design/03_ENT4501_LVP_Design_Document.md), and classify sprint as Iteration + Increment in [`02_Agile_Sprint_1.md`](../../../docs/04_production/02_Agile_Sprint_1.md). | Week 10 Architecture & Inventory | *Risk:* Scope creep leaking Phase 3 geopolitics into LVP. *Mitigation:* Explicit In-Scope vs. Out-of-Scope boundary table. |
| **Week 12** *(Nov 19 – Nov 26)* | Presentation Prep I — Framing Research → Design → PoC | Draft 7-slide 10-minute final presentation deck (`docs/05_presentation/final_presentation.html`) and timed speaker notes (`final_presentation_slides.md`) aligned to `03-Final-Presentation-Deliverables.md`. | Week 11 PoC Evidence & LVP Doc | *Risk:* Slides exceeding 10 minutes or hiding PoC limits. *Mitigation:* Time each slide (0:30–3:00) and dedicate Slide 6 to honest defects & lessons. |
| **Week 13** *(Nov 26 – Dec 3)* | Presentation Prep II — Critique, Revision & Assessment | Complete [`01_Final_Self_Assessment_and_Reflection.md`](../../../docs/06_assessment/01_Final_Self_Assessment_and_Reflection.md) across all 6 SRDMPA stages and transparent [`02_AI_Collaboration_Statement.md`](../../../docs/06_assessment/02_AI_Collaboration_Statement.md); refine demo run-of-show and Q&A prep. | Week 12 Draft Deck | *Risk:* Unclear attribution of CC0 assets or AI documentation support. *Mitigation:* Explicit licensing & verification sections in AI Statement. |
| **Week 14** *(Dec 3 – Dec 10)* | Rehearsal, Backup Media & Final Package Assembly | Assemble [`deliverables/final/`](../../final/README.md) submission package, verify [`REPOSITORY_DELIVERABLES_CHECKLIST.md`](../../final/REPOSITORY_DELIVERABLES_CHECKLIST.md), polish root [`README.md`](../../../README.md), verify all links, and record 2–3 min offline Unity 6 backup walkthrough video. | Week 13 Revisions & Assessments | *Risk:* Live classroom Unity failure or broken repo links. *Mitigation:* Automated relative-link verification + offline HTML deck + MP4 backup. |
| **Week 15** *(Dec 10 – Dec 17)* | Repository Freeze & Final Juried Presentation | Freeze repository 24 hours prior, confirm Zotero import (`mtec3501_references.bib`) & GitHub Discussion #1 links, and deliver 10-minute juried PoC presentation & live Unity 6 demonstration. | Week 14 Rehearsal & Freeze | *Risk:* Time overrun during live demo. *Mitigation:* Strict 4-beat 3:00 demo script with instant fallback to recorded video. |

# Week 6 Practice Presentation Plan, Unresolved Decisions & Forward Roadmap (Assignment 06)

**Student:** Ethan Quigley (`equigs8`)  
**Course:** MTEC 3501 — Culmination Project Development (Fall 2026)  
**Assignment:** 06 — Research Structuring & Practice Presentation (Parts II, III & IV)  
**Supporting Artifacts:**  
- Tagged Research & Breakpoint Alignment Table: [`docs/02_research/research_bibliography.md`](../../../docs/02_research/research_bibliography.md)  
- Architecture, Mediation & Process Diagrams: [`docs/03_design/02_System_Architecture_and_Mediation_Pathways.md`](../../../docs/03_design/02_System_Architecture_and_Mediation_Pathways.md)  
- GitHub Milestone & Issues Spec: [`docs/04_production/03_GitHub_Issues_and_Roadmap_Spec.md`](../../../docs/04_production/03_GitHub_Issues_and_Roadmap_Spec.md)  
- Final Week 15 Interactive Deck: [`final_presentation.html`](../../../docs/05_presentation/final_presentation.html)

*(Note: This document records the Week 6 practice presentation structure, unresolved design/engineering decisions, process diagram, and forward roadmap prepared ahead of Weeks 7–8. Per project record guidelines, no external midterm jury feedback is fabricated or appended here.)*

---

## Part II — Timed 10-Minute Practice Presentation Outline (5 Required Sections)

| Section | Time Budget | Cumulative | Speaking Focus (No Slide Reading) | Key Visuals on Slide |
|---|---:|---:|---|---|
| **1. Introduction** | 1:30 | 1:30 | Project name (**HexTileGame**), one-sentence summary, project type (interactive 3D desktop game / spatial systems prototype), purpose (fusing hex spatial adjacency with survival logistics). | Title card, 1-sentence concept, clickable repo links, tabletop diorama preview. |
| **2. Research & Precedents** | 2:30 | 4:00 | Walk through how tagged Zotero research resolved concrete breakpoints: Patel hex math `[T1]`, Perlin noise distribution `[T4]`, Nystrom Observer `[T5]`, *Civilization VI* `[P1]`, *Dorfromantik* `[P2]`, *Banished* `[P3]`, *Frostpunk* `[P4]`, KayKit CC0 `[R1]`. | 4-category research grid + Breakpoint-to-Research alignment callouts (`BP-1`–`BP-7`). |
| **3. Project Breakdown** | 3:00 | 7:00 | Distinguish **NSV** (3-phase geopolitics), **LVP** (Phase 1 Survival + Core Phase 2 Chains + 4 Seasons), and **PoC** (4-pass procedural hex terrain, 6-bit rotational road/wall auto-tiling, Farm/Field/HUD); summarize Unity 6 stack, demonstrated vs. developing competencies, and major unresolved decisions. | Three-tier scope ladder + Architecture & 6-Bit Bitmask diagram ([`system_architecture_and_bitmask.svg`](../../../assets/diagrams/system_architecture_and_bitmask.svg)). |
| **4. Milestones & Feasibility** | 1:45 | 8:45 | Show Process Diagram (Part III) and End-of-Semester Roadmap (Part IV) mapped to GitHub Milestones and Issues; explain risk mitigation for solo-dev scope and PoC testing. | Process decomposition flowchart + Gantt / Milestone roadmap mapped to Issues. |
| **5. Questions for Feedback** | 1:15 | 10:00 | Pose focused, actionable questions about Hub-and-Spoke UX legibility, scope cuts (cutting Phase 3 warfare for ENT 4501), and coordinate/performance architecture. | 4 crisp open questions tied directly to unresolved decisions below. |

---

## Explicit Unresolved Decisions Log (Week 6 Non-Negotiable Format)

Rather than leaving blank placeholders, every unresolved engineering or design choice at Week 6 is documented using the five required criteria:

### Decision 1 — Hex Coordinate Representation for Multi-Ring Auras (`BP-3`)
1. **Options:**
   - *Option A:* Keep Unity odd-row offset coordinates (`evenRowOffsets` / `oddRowOffsets`) everywhere and write manual 2-ring/3-ring offset tables.
   - *Option B:* Keep odd-row offset storage for Unity `Grid` alignment, and add a static `HexGridMath` helper providing `OffsetToCube` / `CubeToOffset` for multi-ring queries (Well 1–2 hex hydration, Marketplace 2-hex radius, Watchtower 3-hex vision).
2. **Decision Criteria:** Mathematical reliability (zero odd/even parity bugs), code maintainability across 10+ LVP buildings, and seamless compatibility with Unity's `Grid.WorldToCell()`.
3. **Test / Research Needed:** Verify Patel's (*Red Blob Games* `[T1]`) odd-r pointy-top cube conversion formulas against `HexMapGenerator.cs` and `HexBuilder.cs` cell indices in a Unity Edit Mode test.
4. **Where It Appears in Process Diagram:** Step 5 (*ENT 4501 Sprint 1: Shared HexMath Refactor*) unlocking Step 7 (*Hub-and-Spoke LVP Buildings*).
5. **Provisional Selection:** **Option B** — Retain Unity `Vector3Int` odd-row storage for zero breaking changes in the PoC, and wrap cube-coordinate distance/ring math inside a shared static `HexGridMath` class (`#T-03`).

### Decision 2 — Building Definition & Cost Architecture (`BP-4`)
1. **Options:**
   - *Option A:* Expand the existing `BuildingType` enum and `switch` blocks directly inside `HexBuilder.cs`.
   - *Option B:* Refactor building properties (costs, terrain requirements, adjacency rules, yield bonuses) into Unity `ScriptableObject` `BuildingDefinition` assets managed alongside a central `ResourceManager`.
2. **Decision Criteria:** Ease of balancing 10 LVP buildings without recompiling C#, preventing `HexBuilder.cs` (already 523 lines) from becoming monolithic, and keeping UI tooltips synchronized with cost data.
3. **Test / Research Needed:** Review Nystrom's *Type Object / Component* patterns (`[T5]`) and verify Inspector workflow for `ScriptableObject` references in Unity 6.
4. **Where It Appears in Process Diagram:** Step 7 (*Full Phase 1–2 Economy & Cost Deduction*).
5. **Provisional Selection:** **Option B** — Migrate to `BuildingDefinition` ScriptableObjects + `ResourceManager` (`#T-02`, `#T-05`) after PoC verification completes.

### Decision 3 — Communicating Hub-and-Spoke Placement Rules Without Text Manuals (`BP-6`)
1. **Options:**
   - *Option A:* Static UI panel listing text placement rules next to the build menu.
   - *Option B:* Dynamic cursor-tracking 3D ghost hex (`Hex_Preview.prefab`) tinted **Green** (valid) or **Red** (invalid) with a concise floating reason/bonus label (e.g., *"Adjacent to River: +25% Yield"* or *"Requires adjacent Farmstead"*).
2. **Decision Criteria:** Time-to-comprehension for first-time players (<5 seconds), minimal UI clutter, and visual coherence with *Dorfromantik* (`[P2]`) and the parchment UI aesthetic.
3. **Test / Research Needed:** Prototype cursor raycast tracking on `Hex_Preview.prefab` and observe 3–5 first-time testers placing a Farmstead + Field without verbal explanation.
4. **Where It Appears in Process Diagram:** Step 6 (*Camera Controller & Ghost Tile Adjacency Preview*).
5. **Provisional Selection:** **Option B** — Green/Red `PlacementPreview` ghost hex with short contextual tooltip (`#T-04`).

### Decision 4 — Solo-Developer ENT 4501 LVP Scope Boundary (`BP-5`)
1. **Options:**
   - *Option A:* Attempt a thin vertical slice of all 3 GDD phases (Survival + Production + Rival Nations/Combat) in ENT 4501.
   - *Option B:* Ship a complete, deeply playtested **Phase 1 (Survival) + Core Phase 2 (Production Chains + 4 Seasons)** game for the ENT 4501 LVP and preserve Phase 3 (geopolitics, trade caravans, sieges) as the North Star Vision.
2. **Decision Criteria:** Likelihood of shipping a genuinely playable, balanced, bug-free standalone build in 15 weeks as a solo developer.
3. **Test / Research Needed:** Compare solo-dev scope benchmarks (*Banished* `[P3]`) against remaining 15-week ENT 4501 capacity and backward-planned milestones.
4. **Where It Appears in Process Diagram:** Transition from *MTEC 3501 PoC Milestone* into *ENT 4501 LVP Milestones 1–5*.
5. **Provisional Selection:** **Option B** — Lock ENT 4501 LVP strictly to Phase 1 + Core Phase 2 Survival (`#S1-04`), keeping architecture clean for future NSV expansion.

---

## Part III — Process Diagram (Derived from `Make It Specific`)

The full interactive Mermaid process decomposition flowchart—showing sequential build steps, dependencies, research inputs (`[T1]–[T5]`, `[P1]–[P4]`, `[I2]`, `[R1]–[R2]`), resolved PoC breakpoints, and the path through PoC to LVP—is maintained in [`docs/03_design/02_System_Architecture_and_Mediation_Pathways.md` Section 3](../../../docs/03_design/02_System_Architecture_and_Mediation_Pathways.md#3-production-process--breakpoint-decomposition-flowchart-week-6-part-iii):

```mermaid
flowchart LR
    MIS["Make It Specific<br/>(Week 4–5 Spec)"] --> R["Tagged Zotero Research<br/>(BP-1 to BP-7)"]
    R --> POC1["PoC Core Verified<br/>4-Pass Map + 6-Bit Tiling + TabMenu"]
    POC1 --> AUD["Weeks 8–11: Code Audit<br/>10-Case Test Protocol (TC-01..TC-10)<br/>Issues #S1-01..#S1-04"]
    AUD --> PRES["Weeks 12–15: Final PoC Demo,<br/>LVP Design Doc & Repo Freeze"]
    PRES --> LVP["ENT 4501 LVP Roadmap<br/>M1 Fixes (#T-01..#T-04) → M2 Economy (#T-05..#T-06)<br/>→ M3 Seasons (#T-07) → M4 Playtest (#T-08..#T-09) → M5 Jury (#T-10)"]
```

---

## Part IV — End-of-Semester Roadmap (Week 6 → Week 15 Final Presentation)

| Phase / Weeks | Milestone | Key Deliverables & Linked GitHub Issues | Risk Point & Mitigation |
|---|---|---|---|
| **Week 6** | `Midterm Expert-Feedback Presentation` *(Practice)* | Tagged Zotero library (`BP-1`–`BP-7`), Practice Deck, Unresolved Decisions Log, Process Diagram & Roadmap. | *Risk:* Scope creep from NSV geopolitics. *Mitigation:* Lock Phase 3 into NSV early. |
| **Weeks 7–8** | Post-Presentation Audit & Technical Stack Lock | Feedback/Self-Audit Synthesis Issue, `Project_Task_Template.yml`, Tech Stack decision matrix, 7-Week Action Plan (`00_Week08_PoC_Development_and_7Week_Plan.md`). | *Risk:* Hidden runtime bugs in existing Unity scripts. *Mitigation:* Audit all 13 scripts line-by-line before expanding features. |
| **Weeks 9–10** | Timeline, Milestones & One-Week Check-In Sprint | 5 Required `[MILESTONE]` Issues with Start/Target dates & dependencies (`#T-01`–`#T-10`); Week 10 Check-In & Sprint (`01b_Week10_Progress_CheckIn_and_Sprint.md`). | *Risk:* Unordered backlog stalls ENT 4501. *Mitigation:* Map explicit `Blocked by` chains (`#T-01`/`#T-03` first). |
| **Week 11** | Agile Sprint 1 — PoC Verification & LVP Spec | Complete 10-case Test Protocol (`TC-01`–`TC-10`), C# Architecture & Mediation Diagrams, bounded ENT 4501 LVP Design Doc (`#S1-01`–`#S1-04`). | *Risk:* Rushing untested code changes right before freeze. *Mitigation:* Document exact file/line defects transparently for ENT 4501 M1. |
| **Weeks 12–15** | Final Presentation & Repository Freeze | 7-slide offline HTML Deck (`final_presentation.html`), Speaker Notes, SRDMPA Self-Assessment, AI Collaboration Statement, `/deliverables/final/` package, backup demo video. | *Risk:* Live Unity crash during jury presentation. *Mitigation:* Rehearse 4-beat live demo + prepare 2–3 min offline MP4 backup walkthrough. |

---

## Questions for Peer / Expert Feedback (Slide 5)

1. **Scope Validation:** Does locking the ENT 4501 LVP strictly to **Phase 1 (Survival) + Core Phase 2 (Production Chains + 4 Seasons)**—and deferring Phase 3 diplomacy/warfare to the North Star Vision—strike the right balance of ambition and solo-developer feasibility?
2. **Spatial UX Affordance:** Beyond a green/red ghost hex preview (`Hex_Preview.prefab`) and tooltip text, what lightweight diegetic cues best teach players Hub-and-Spoke adjacency rules (e.g., Farmstead ↔ Field + River bonus) without adding heavy tutorial screens?
3. **Architecture Timing:** Should I refactor `HexBuilder.cs` into `HexGridMath` + `ScriptableObject` `BuildingDefinition` assets at the very start of ENT 4501 Milestone 1 before building Lumber Mills, Wells, and Houses, or prove one more building first?
4. **Demo Focus:** For the Week 15 10-minute jury presentation, which PoC capability carries the strongest visual impact in a 3-minute live demo—live procedural map/river regeneration, 14-topology road & wall-gate auto-tiling, or the Farm/Field/HUD loop?

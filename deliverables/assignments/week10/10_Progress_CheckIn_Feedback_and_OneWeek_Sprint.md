# Week 10 — Progress Check-In, Feedback Response & One-Week Sprint (Assignment 10)

**Student:** Ethan Quigley (`equigs8`)  
**Course:** MTEC 3501 — Culmination Project Development (Fall 2026)  
**Assignment:** 10 — Progress Check-In, Feedback Response, and One-Week Sprint (Nov 5 – Nov 12, 2026)  
**Associated Roadmap Spec:** [`03_GitHub_Issues_and_Roadmap_Spec.md`](../../../docs/04_production/03_GitHub_Issues_and_Roadmap_Spec.md)  
**Follow-Up Sprint (Week 11):** [`02_Agile_Sprint_1.md`](../../../docs/04_production/02_Agile_Sprint_1.md)

---

## Part 1 — Progress Check-In (5 Required Prompts)

1. **Current Direction:**  
   **HexTileGame** is a 3D medieval hex-grid city builder and survival strategy game in Unity 6 (`6000.4.6f1`, URP / C#). The MTEC 3501 Proof of Concept demonstrates four core engineering capabilities: 4-pass procedural hex terrain (Perlin elevation pillars, coasts, downhill momentum rivers, 3-tier mountains), 6-bit rotational bitmask auto-tiling for 14 road topologies and auto-joining walls (`Default / Inside / Gate`), a categorized parchment UI palette (`TabMenu`), and an event-driven Hub-and-Spoke `Farm` / `Field` / `Food` HUD foundation.

2. **Recent Progress (Backed by Visible Evidence):**
   - Completed the full Week 8 hands-on code audit across all 13 C# scripts in `prototype/Assets/` (`00_Week08_PoC_Development_and_7Week_Plan.md`) and cataloged the 8-commit prototype evolution (`c020010` → `28e3a49`) in [`prototype/README.md`](../../../prototype/README.md).
   - Installed the structured GitHub Issue form ([`.github/ISSUE_TEMPLATE/Project_Task_Template.yml`](../../../.github/ISSUE_TEMPLATE/Project_Task_Template.yml)) and authored the 5 required `[MILESTONE]` Issues and 10-task dependency chain (`#T-01`–`#T-10`) in [`03_GitHub_Issues_and_Roadmap_Spec.md`](../../../docs/04_production/03_GitHub_Issues_and_Roadmap_Spec.md).
   - Consolidated 13 tagged Zotero research references into [`research_bibliography.md`](../../../docs/02_research/research_bibliography.md) and [`mtec3501_references.bib`](../../../docs/02_research/mtec3501_references.bib) with Breakpoint-to-Research alignment (`BP-1`–`BP-7`).

3. **Feedback / Repository Self-Audit Response:**  
   *(No external midterm evaluation forms or private comments are reproduced here; response addresses our Week 8–9 repository & code self-audit.)*
   - **Finding A (Repository Visual Documentation):** Mermaid code blocks alone are helpful in GitHub Markdown, but standalone visual assets in `/assets/diagrams/` make the player mediation pathway and 6-bit bitmask architecture immediately scannable across viewers and slides.  
     - **Decision:** **Adopt.** Export clean SVG diagrams (`mediation_pathway.svg`, `system_architecture_and_bitmask.svg`) into `/assets/diagrams/` and embed them directly in `02_System_Architecture_and_Mediation_Pathways.md`.
   - **Finding B (Latent Code Defects Found During Audit):** `HexBuilder.cs` has an unguarded `GetComponent<Building>()` call during `AttemptBulldoze()` (line 262) and an unwired `// TODO` for runtime `Field` → `Farm` registration (line 229).  
     - **Decision:** **Adapt (Document Transparently & Queue for ENT 4501 M1).** Rather than making hasty unverified edits to Unity scripts before building a formal test matrix, log exact file/line defect evidence in the Week 11 PoC Testing Protocol and elevate `#T-01`–`#T-03` as the mandatory blocking gate of ENT 4501 Milestone 1.
   - **Finding C (Phase 3 Geopolitics Scope Creep):** Keeping rival AI nations, caravans, and sieges inside ENT 4501 risks an unfinished game.  
     - **Decision:** **Decline for ENT 4501 LVP (Defer to NSV).** Lock ENT 4501 strictly to Phase 1 (Survival) + Core Phase 2 (Production Chains + 4 Seasons).

4. **Current Obstacle or Uncertainty:**  
   Because `HexMapGenerator.cs` (503 lines) and `HexBuilder.cs` (523 lines) each duplicate the pointy-top odd-row neighbor tables (`evenRowOffsets` / `oddRowOffsets`) and `HexBuilder` currently lacks a runtime `Field` ↔ `Farm` handshake, we need an exact class/mediation blueprint and formal 10-case test protocol (`TC-01`–`TC-10`) before finalizing the ENT 4501 LVP Design Document so Milestone 1 refactoring estimates are grounded in code reality.

5. **Next-Week Outcome (Target for Week 11 Check-In):**  
   Deliver complete, code-verified System Architecture & Mediation Pathway diagrams (both Mermaid and SVG in `/assets/diagrams/`), finish the 13-script inventory in `prototype/README.md`, and stage the Sprint 1 backlog (`#S1-01`–`#S1-04`) ready to execute Week 11 Agile Sprint 1.

---

## Part 2 — One-Week Sprint Plan (Nov 5 – Nov 12, 2026)

### Sprint Goal (One Outcome-Oriented Sentence)
> **Produce code-accurate System Architecture, Mediation Pathway, and 6-Bit Bitmask diagrams alongside a verified 13-script Unity 6 inventory and complete Milestone/Task dependency specification so Week 11 Agile Sprint 1 can immediately validate every PoC subsystem and lock the ENT 4501 LVP specification.**

### Actionable Sprint Tasks (Tracked on GitHub Project Board)

| Task Ref | Actionable Work Item | Completion Check (Evidence of Done) | Dependencies | Planned Check-In Evidence |
|---|---|---|---|---|
| **W10-T1** | Inventory all 13 C# scripts & 8 Git commits in `HexTileGame` | Every script under `Assets/Scripts/` and `Assets/Editor/` listed with exact line counts, responsibilities, and commit timeline (`c020010`–`28e3a49`). | None | [`prototype/README.md`](../../../prototype/README.md) |
| **W10-T2** | Author Player-to-Engine Mediation Pathway & C# Class Architecture Diagrams | Exact class fields/methods (`HexMapGenerator`, `HexBuilder`, `TileData`, `Building`, `Farm`, `Field`, `Resource`, `TabMenu`) mapped in Mermaid + standalone SVG assets in `assets/diagrams/`. | W10-T1 | [`02_System_Architecture_and_Mediation_Pathways.md`](../../../docs/03_design/02_System_Architecture_and_Mediation_Pathways.md) & [`assets/diagrams/`](../../../assets/README.md) |
| **W10-T3** | Map Breakpoint-to-Research alignment to GitHub Issues (`BP-1`–`BP-7`) | Every breakpoint in `research_bibliography.md` explicitly links to a tagged Zotero source, next action, and tracked GitHub Issue (`#T-01`–`#T-09` / `#S1-01`–`#S1-04`). | W10-T1 | [`research_bibliography.md`](../../../docs/02_research/research_bibliography.md) |
| **W10-T4** | Stage Week 11 Agile Sprint 1 Goal, Acceptance Criteria & Backlog (`#S1-01`–`#S1-04`) | Sprint 1 goal and 4 testable acceptance criteria recorded before Sprint 1 execution, with clear link to defect audit and LVP doc tasks. | W10-T2, W10-T3 | [`02_Agile_Sprint_1.md`](../../../docs/04_production/02_Agile_Sprint_1.md) |

---

## Part 3 & 4 — Sprint Review & Project Record (Completed Before Week 11 Class)

### Completed Work (With Linked Evidence)
- **`W10-T1` — Done:** Complete 13-script inventory with line counts (`HexMapGenerator.cs`: 503 lines; `HexBuilder.cs`: 523 lines; `TabMenu.cs`: 104 lines; etc.), third-party asset attributions, run instructions, and 8-commit iteration history documented in [`prototype/README.md`](../../../prototype/README.md).
- **`W10-T2` — Done:** Full Mediation Pathway, C# Class Diagram, Process Decomposition Flowchart, and MTEC 3501 → ENT 4501 Gantt roadmap authored in [`02_System_Architecture_and_Mediation_Pathways.md`](../../../docs/03_design/02_System_Architecture_and_Mediation_Pathways.md), backed by standalone visuals in [`assets/diagrams/mediation_pathway.svg`](../../../assets/diagrams/mediation_pathway.svg) and [`assets/diagrams/system_architecture_and_bitmask.svg`](../../../assets/diagrams/system_architecture_and_bitmask.svg).
- **`W10-T3` — Done:** All seven breakpoints (`BP-1`–`BP-7`) mapped to tagged Zotero sources and GitHub Issues in [`research_bibliography.md`](../../../docs/02_research/research_bibliography.md).
- **`W10-T4` — Done:** Week 11 Agile Sprint 1 goal and acceptance criteria recorded cleanly before Sprint 1 execution in [`02_Agile_Sprint_1.md`](../../../docs/04_production/02_Agile_Sprint_1.md).

### Unfinished / Deferred Work & Why
- **Live GitHub Web UI Synchronization & Zotero Web Import:** Although every Milestone, Label, Issue specification, and `.bib` entry is complete in the repository, creating the live GitHub Project Board views and importing `mtec3501_references.bib` into the shared Zotero web group (`Students/MTEC3501-QuigleyEthan`) remain manual web-browser tasks tracked on the pre-presentation checklist.
- **Fixing the 4 Audited Unity C# Defects (`#T-01`–`#T-03`):** Intentionally kept out of Week 10 scope until formal 10-case test verification (`TC-01`–`TC-10`) completes in Week 11, preventing unverified last-minute code regressions.

### Reflection: What I Learned & Next Step
- **What I Learned:** Mapping every existing C# class into a visual diagram (`system_architecture_and_bitmask.svg`) immediately clarified both the project's strongest technical asset (reusing a single 6-bit rotational bitmask loop across Coasts, Rivers, 14 Road shapes, and Walls) and its sharpest architectural debt (duplicated offset neighbor tables and unguarded bulldoze checks).
- **Next Step (Week 11 Agile Sprint 1):** Execute [`02_Agile_Sprint_1.md`](../../../docs/04_production/02_Agile_Sprint_1.md) to complete the formal 10-case PoC testing protocol (`01_PoC_Implementation_and_Testing.md`) and lock down the bounded Spring 2027 [`03_ENT4501_LVP_Design_Document.md`](../../../docs/03_design/03_ENT4501_LVP_Design_Document.md).
- **Next Check-In Evidence (Week 11):** Show the completed `TC-01`–`TC-10` verification table, the 4 audited defect citations, and the 5 backward-planned ENT 4501 milestones.

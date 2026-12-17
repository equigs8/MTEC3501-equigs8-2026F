# Final Self-Assessment & SRDMPA Reflection — HexTileGame

**Student:** Ethan Quigley (`equigs8`)  
**Course:** MTEC 3501 — Culmination Project Development (Fall 2026)  
**Prototype Repository:** [github.com/equigs8/HexTileGame](https://github.com/equigs8/HexTileGame)  
**Course Repository:** [github.com/equigs8/MTEC3501-equigs8-2026F](https://github.com/equigs8/MTEC3501-equigs8-2026F)

---

## 1. Overall Semester Self-Assessment

Over MTEC 3501, **HexTileGame** matured from an ambitious, unbounded game design vision and an undocumented Unity 6 sandbox into a rigorously scoped, technically audited culmination project with a clear, realistic blueprint for **ENT 4501**.

My strongest technical growth came from proving the mathematical and visual core of the game in Unity 6 (`6000.4.6f1`, URP): multi-pass procedural Perlin terrain with elevation pillars, downhill momentum rivers, 3-tier mountains, and a unified **6-bit rotational bitmask engine** that collapses 64 hex-adjacency states into 13–14 canonical 3D prefabs for coasts, rivers, roads, and walls. Equally important was shifting away from a "make-first" habit by documenting the system's architecture, researching precedent and technical solutions, and performing an honest code-level audit that surfaced concrete defects before scaling the codebase.

*(Note: No midterm presentation feedback is included in this record; all revisions and evaluations below are grounded in self-assessment, iterative prototyping commits, and systematic code/testing audits.)*

---

## 1b. Progress Made Since Mid-Semester (Weeks 7–15)

Between the mid-semester checkpoint (Weeks 6–7) and final submission (Week 15), the project advanced from an early conceptual proposal and unaudited Unity sandbox into a fully documented, audited, and roadmap-ready culmination package:

- **Week 7–8 (Structured Execution & Tech Stack Lock):** Installed the course `Project_Task_Template.yml`, synthesized self-audit and architectural findings into `[FEEDBACK SYNTHESIS] Project Direction Update`, locked the Unity 6 / URP / CC0 KayKit / Paper UI technology stack in [`00_Week08_PoC_Development_and_7Week_Plan.md`](../../docs/04_production/00_Week08_PoC_Development_and_7Week_Plan.md), and mapped out a 7-week plan to Week 15.
- **Week 9–10 (Architecture Visuals, Roadmap & One-Week Sprint):** Defined all 5 required `[MILESTONE]` Issues and 10 dependency-linked ENT 4501 tasks (`#T-01`–`#T-10`) with provisional Start/Target dates ([`03_GitHub_Issues_and_Roadmap_Spec.md`](../../docs/04_production/03_GitHub_Issues_and_Roadmap_Spec.md)), inventoried all 13 C# scripts in [`prototype/README.md`](../../prototype/README.md), and produced standalone SVG mediation and 6-bit bitmask architecture diagrams in [`assets/diagrams/`](../../assets/README.md) ([`01b_Week10_Progress_CheckIn_and_Sprint.md`](../../docs/04_production/01b_Week10_Progress_CheckIn_and_Sprint.md)).
- **Week 11 (Agile Sprint 1 — Formal PoC Audit & LVP Spec):** Executed a 10-case technical verification protocol (`TC-01`–`TC-10`) in [`01_PoC_Implementation_and_Testing.md`](../../docs/04_production/01_PoC_Implementation_and_Testing.md) uncovering four exact file/line defects (`HexBuilder.cs:229`, `HexBuilder.cs:262–265`, `Resource.cs:16–17`, `HexMapGenerator.cs:120`), finalized the bounded Spring 2027 [`03_ENT4501_LVP_Design_Document.md`](../../docs/03_design/03_ENT4501_LVP_Design_Document.md), and documented the sprint as both an iteration and increment in [`02_Agile_Sprint_1.md`](../../docs/04_production/02_Agile_Sprint_1.md).
- **Weeks 12–15 (Presentation & Formal Packaging):** Built the timed 10-minute, 7-slide offline HTML presentation deck ([`final_presentation.html`](../../docs/05_presentation/final_presentation.html)) with speaker notes and live demo run-of-show, completed this SRDMPA self-assessment and the transparent [`02_AI_Collaboration_Statement.md`](../../docs/06_assessment/02_AI_Collaboration_Statement.md), and assembled every assignment and final deliverable into [`deliverables/`](../README.md).

---

## 2. Reflection Across All Six SRDMPA Stages

### 1. Speculate (`docs/01_speculation/`)
- **What I did:** Completed [01_Initial_Project_Speculation.md](../../docs/01_speculation/01_Initial_Project_Speculation.md), Assignment 1.2 [01b_Speculative_Reflection_V1.md](../../docs/01_speculation/01b_Speculative_Reflection_V1.md), expanded the conceptual space using all 8 brainstorming techniques in [03_Brainstorming_Expansion.md](../../docs/01_speculation/03_Brainstorming_Expansion.md) and the 12-card Activity 03a Working Mind Map ([04_Directed_Brainstorming_Mind_Map.md](../../docs/01_speculation/04_Directed_Brainstorming_Mind_Map.md)), and distilled operational system boundaries into [02_Make_It_Specific.md](../../docs/01_speculation/02_Make_It_Specific.md).
- **Reflection:** *Kill Your Idea*, *What If NOT…?*, and *Extreme Constraint* were the most valuable exercises of the semester. They exposed that Phase 3 geopolitics (rival nations, trade caravans, sieges) was unnecessary to prove whether the core hex-placement and survival loop is fun, directly preventing scope collapse.

### 2. Research (`docs/02_research/`)
- **What I did:** Consolidated 13 tagged sources across technical, precedent, inspirational, and resource categories in [research_bibliography.md](../../docs/02_research/research_bibliography.md) with an importable BibTeX archive ([mtec3501_references.bib](../../docs/02_research/mtec3501_references.bib)) and a Breakpoint-to-Research alignment table.
- **Reflection:** Connecting technical research directly to engineering decisions paid off immediately—Amit Patel's hex math validated odd-row offset indexing and planned cube conversions, Ken Perlin's noise characteristics explained why my initial mountain tiers failed to spawn peaks, and solo-dev precedents like *Banished* validated scoping ENT 4501 around survival logistics rather than combat AI.

### 3. Design (`docs/03_design/` & `HexTileGameDesignDoc.md`)
- **What I did:** Authored the full [HexTileGameDesignDoc.md](../../HexTileGameDesignDoc.md), the three-tier scoped [01_Project_Proposal.md](../../docs/03_design/01_Project_Proposal.md), Mermaid architecture/mediation/process diagrams in [02_System_Architecture_and_Mediation_Pathways.md](../../docs/03_design/02_System_Architecture_and_Mediation_Pathways.md), and the bounded [03_ENT4501_LVP_Design_Document.md](../../docs/03_design/03_ENT4501_LVP_Design_Document.md).
- **Reflection:** Drawing the exact class diagram of my Unity scripts alongside the player mediation pathway made architectural bottlenecks obvious—particularly the duplicated neighbor tables across two 500-line scripts and the need for `ScriptableObject` building definitions before adding 10 LVP buildings.

### 4. Make / Produce (`prototype/` & `docs/04_production/`)
- **What I did:** Developed the Unity 6 PoC across 8 commits (`c020010` → `28e3a49`), documented the complete 13-script inventory in [prototype/README.md](../../prototype/README.md), completed the Week 8 self-audit & 7-week plan ([00_Week08_PoC_Development_and_7Week_Plan.md](../../docs/04_production/00_Week08_PoC_Development_and_7Week_Plan.md)) and Week 10 check-in sprint ([01b_Week10_Progress_CheckIn_and_Sprint.md](../../docs/04_production/01b_Week10_Progress_CheckIn_and_Sprint.md)), executed the 10-case verification audit in [01_PoC_Implementation_and_Testing.md](../../docs/04_production/01_PoC_Implementation_and_Testing.md), and completed [02_Agile_Sprint_1.md](../../docs/04_production/02_Agile_Sprint_1.md) plus [03_GitHub_Issues_and_Roadmap_Spec.md](../../docs/04_production/03_GitHub_Issues_and_Roadmap_Spec.md).
- **Reflection:** Auditing my own code with a formal test protocol (`TC-01`–`TC-10`) uncovered four real bugs I had overlooked while focusing on happy-path placement (missing Farm–Field runtime registration in `HexBuilder.cs:229`, an unguarded `GetComponent<Building>()` NRE when bulldozing Roads/Walls in `HexBuilder.cs:262`, inverted `Resource.Start()` initialization order, and hardcoded Perlin offsets). Finding these now makes ENT 4501 Milestone 1 crisp and concrete.

### 5. Present / Publish (`docs/05_presentation/` & `deliverables/final/`)
- **What I did:** Documented the Week 6 practice presentation plan and unresolved decisions log ([01_Week06_Practice_Presentation_and_Decisions.md](../../docs/05_presentation/01_Week06_Practice_Presentation_and_Decisions.md)), built the timed 10-minute, 7-slide final presentation ([final_presentation.html](../../docs/05_presentation/final_presentation.html) and [final_presentation_slides.md](../../docs/05_presentation/final_presentation_slides.md)), curated the formal submission package in [`deliverables/final/`](README.md), and reorganized the root [README.md](../../README.md) as a complete jury map.
- **Reflection:** Framing the presentation around a single testable technical question—and being upfront about both proven capabilities and audited defects—communicates genuine engineering readiness far better than hiding unfinished code behind polish claims.

### 6. Assess (`docs/06_assessment/`)
- **What I did:** Synthesized project revisions, honest defect assessments, SRDMPA reflections, and transparent AI documentation ([02_AI_Collaboration_Statement.md](../../docs/06_assessment/02_AI_Collaboration_Statement.md)).
- **Reflection:** Keeping working history intact while separating curated deliverables into `/deliverables/final/` made the whole arc of the project legible to an external reviewer.

---

## 3. Evidence of Project Revisions

| Revision | Before | After | Trigger / Evidence |
|---|---|---|---|
| **Terrain Architecture** | Flat 10×10 hex grid (`HexGridGenerator.cs`, `c020010`) | 4-pass Perlin elevation, solid earth pillars, coasts, downhill momentum rivers, and 3-tier mountains (`HexMapGenerator.cs`, `0f572a0`, `9789653`) | Flat grids lacked geographic strategy and visual depth |
| **Mountain Gradient Tuning** | Bare upper mountain peaks rarely spawned because 2D Perlin noise rarely reaches `1.0` | Compressed 3 tiers (`mountainTrees`, `mountainGrass`, `mountainEmpty`) into a tight `0.1` noise band above `0.8` (`1d22f85`) | Visual inspection + Perlin noise distribution research [T4] |
| **Wall Auto-Tiling Polish** | Auto-tiled walls inherited `yOffset` and lacked flexible interior/gate geometry | Removed `yOffset` so walls sit flush; added click-to-cycle `WallVariant` (`Default → Inside → Gate`) (`26f88ca`) | Visual playtest inspection of connected walls |
| **Scope Boundary (ENT 4501)** | Broad GDD encompassing survival, production chains, diplomacy, caravans, and sieges | Strictly bounded ENT 4501 LVP to Phase 1 (Survival) + Core Phase 2 (Production + 4 Seasons); deferred Phase 3 to NSV | *Kill Your Idea* / *Extreme Constraint* + *Banished* solo-dev precedent [P3] |
| **PoC Audit → M1 Backlog** | Assumed placement/bulldoze/resource pipeline was ready for new buildings | Logged 4 concrete code defects (`HexBuilder.cs:229`, `HexBuilder.cs:262`, `Resource.cs:16`, static Perlin seed) as blocking Milestone 1 issues | Agile Sprint 1 static code verification (`TC-01`–`TC-10`) |

---

## 4. Plans for Continued Development (ENT 4501 — Spring 2027)

1. **Immediate Pre-Presentation Actions (MTEC 3501 Week 14–15):**
   - Record a 2–3 minute backup video walkthrough of `HexTileGame` running in Unity 6 Editor.
   - Import [mtec3501_references.bib](../../docs/02_research/mtec3501_references.bib) into the shared Zotero library under `Students/MTEC3501-QuigleyEthan`.
   - Sync the Milestones, Labels, and Issues in [03_GitHub_Issues_and_Roadmap_Spec.md](../../docs/04_production/03_GitHub_Issues_and_Roadmap_Spec.md) to GitHub Issues/Projects and submit repository info to class Discussion #1.
2. **ENT 4501 Milestone 1 (Weeks 1–3):** Resolve all 4 audited PoC defects (`#T-01`–`#T-03`), extract shared `HexGridMath`, strip underground filler colliders, and implement RTS camera + green/red `PlacementPreview` (`#T-04`).
3. **ENT 4501 Milestones 2–5 (Weeks 4–15):** Build the `ScriptableObject` building & cost-deduction economy, implement all 10 LVP buildings and 4-season survival loop, run external playtests with ≥5 representative players, verify the standalone Windows build and Quick-Start Guide, and present the finished LVP.

# Project Log — HexTileGame

**Student:** Ethan Quigley (`equigs8`)  
**Course:** MTEC 3501 — Culmination Project Development (Fall 2026)  
**Prototype Repository:** [github.com/equigs8/HexTileGame](https://github.com/equigs8/HexTileGame)

This log records the chronological development of **HexTileGame** across speculation, research, design, Unity 6 Proof of Concept prototyping, testing, and ENT 4501 planning.

---

## Pre-Semester Technical Exploration (May–June 2026)

**Completed:**
- Initialized the Unity 6 (`6000.4.6f1`, URP 17.4.0) prototype repository (`HexTileGame`, commit `c020010`) with a basic flat hex grid generator (`HexGridGenerator.cs`) and initial placement scaffolding.
- Built procedural terrain generation (`HexMapGenerator.cs`) with Perlin noise elevation, discrete land levels, water thresholds, coastal bitmasking, momentum-driven downhill river carving, and 3-tier mountain peaks (commits `0f572a0`, `9789653`, `1d22f85`).
- Implemented interactive raycast placement, bulldozing, and 6-bit rotational bitmask auto-tiling for 14 canonical road topologies and auto-connecting walls with toggleable `Default / Inside / Gate` variants (`HexBuilder.cs`, commit `26f88ca`).
- Integrated KayKit Medieval Hexagon Pack 1.0 EXTRA (CC0) 3D models, Humble Gift Paper UI System v1.1, categorized build palette (`TabMenu.cs`), custom rotating windmill animation (`FarmHouseAnimation.cs`), and an event-driven resource tracking/production loop (`Resource.cs`, `Food.cs`, `Farm.cs`, `Field.cs`, `ResourceAmountText.cs`, commit `28e3a49`).

**What changed in my thinking:**
- Early flat-grid placement felt like a generic tile painter; adding elevation pillars, coasts, rivers, and automatic road/wall topology connections immediately made the hex board feel like a living medieval settlement space.

**Discovery:**
- Rotating a 6-bit neighbor bitmask across six 60° steps reduces 64 possible hex adjacency states down to 13–14 canonical 3D prefabs for both rivers and roads, drastically cutting asset and maintenance complexity.
- Perlin noise values rarely reach `1.0`, which initially starved higher mountain tiers; compressing the 3 mountain tiers into a tight `0.1` noise band above `mountainThreshold` (`0.8`) fixed visual variety (`1d22f85`).

---

## Week 1 — Course Launch & Initial Speculation (September 3, 2026)

**Completed:**
- Created personal MTEC 3501 repository (`MTEC3501-equigs8-2026F`) from the Student Template and linked it to the Fall 2026 class repository (`Smith-MTEC3501-2026F`).
- Completed [01_Initial_Project_Speculation.md](docs/01_speculation/01_Initial_Project_Speculation.md), framing the project through SRDMPA and separating North Star Vision (NSV), Least Viable Product (LVP), and Proof of Concept (PoC).
- Authored Assignment 1.2 [01b_Speculative_Reflection_V1.md](docs/01_speculation/01b_Speculative_Reflection_V1.md) detailing the one-sentence concept, 211-word experience scenario, speculative value, personal grounding, 6 concrete challenges/unknowns, Version 2 revision plan, and Week 2 oral framing notes.

**What changed in my thinking:**
- Applying the SRDMPA framework showed that jumping straight into Unity coding ("make-first") left core gameplay loops, user experience clarity, and scope boundaries undocumented. Treating the full city-builder/geopolitics vision as the NSV while bounding MTEC 3501 to a focused PoC makes the project achievable.

**Discovery:**
- Separating **content** (spatial survival strategy and settlement growth) from **system** (Unity 6 hex coordinate math, bitmask auto-tiling, and event-driven resource architecture) clarifies what I am actually being evaluated on as a technical game developer.

**Question or problem:**
- How much of the 3-phase design (Settlement → Town → Nation) realistically fits into ENT 4501 as an LVP versus remaining in the NSV?

**Next steps:**
- Run full structured brainstorming across all 8 course techniques before locking down scope.

---

## Weeks 2–3 — Speculative Expansion & Inspirational Research (September 10–17, 2026)

**Completed:**
- Applied all 8 brainstorming techniques (`What If…?`, `Rapid Ideation`, `Yes, And…`, `Forced Juxtaposition`, `Kill Your Idea`, `What If NOT…?`, `Role-Shift`, `Extreme Constraint`), confirmed Zotero setup, and documented inspirational influences in [03_Brainstorming_Expansion.md](docs/01_speculation/03_Brainstorming_Expansion.md).
- Completed Activity 03a Directed Brainstorming & Working Mind Map ([04_Directed_Brainstorming_Mind_Map.md](docs/01_speculation/04_Directed_Brainstorming_Mind_Map.md) & [working_mind_map.svg](assets/diagrams/working_mind_map.svg)) applying all 12 Brainstorming Deck cards and capturing open questions in the required `Questions / Unknowns` branch.
- Identified core inspirational references (*Civilization VI*, *Dorfromantik*, *Banished*, *Frostpunk*, *Foundation*) and analyzed what mechanics should and should not translate into **HexTileGame**.

**What changed in my thinking:**
- `Kill Your Idea` and `Extreme Constraint` revealed that diplomacy, armies, and rival nations are completely unnecessary to prove whether the core game is fun. If tile placement, adjacency bonuses, and survival pressure aren't compelling on a single 20×20 map, adding geopolitics only multiplies complexity without fixing the core loop.

**Discovery:**
- The **"Hub-and-Spoke" adjacency model** (Farmstead hubs managing up to 6 adjacent Crop Fields, Wells radiating hydration rings, Lumber Mills anchored to Forests) is the single strongest differentiating design hook.

**Question or problem:**
- How do players intuitively understand which tiles are valid for Hub-and-Spoke buildings (like a Field requiring an adjacent Farmstead) without reading a manual?

**Next steps:**
- Distill the concept into a strict, placeholder-free `Make It Specific` document and formalize precedent/technical research.

---

## Weeks 4–5 — Specificity, Research Consolidation & Scope Definition (September 24–October 1, 2026)

**Completed:**
- Authored [02_Make_It_Specific.md](docs/01_speculation/02_Make_It_Specific.md) defining exact player actions, operational Unity 6 input→process→output behavior, and explicit technical dependencies.
- Authored [HexTileGameDesignDoc.md](HexTileGameDesignDoc.md) capturing the full premise, 3 core pillars, Mermaid gameplay loop, biome table, hub-and-spoke adjacency rules, resource hierarchy, building tables, and NSV geopolitics.
- Consolidated precedent, inspirational, technical, and resource research in [research_bibliography.md](docs/02_research/research_bibliography.md) along with an importable BibTeX archive ([mtec3501_references.bib](docs/02_research/mtec3501_references.bib)).
- Defined the 3-tier scope ladder (PoC / LVP / NSV) and Miracle Questions in [01_Project_Proposal.md](docs/03_design/01_Project_Proposal.md).

**What changed in my thinking:**
- Reviewing Amit Patel's *Red Blob Games* hex math reference and Jasper Flick's *Catlike Coding* Unity Hex Map series confirmed that offset coordinates (`evenRowOffsets` / `oddRowOffsets`) work cleanly for 1-ring neighbor bitmasking, while cube/axial conversion helpers will make multi-ring queries (e.g., 2-hex Marketplace or 3-hex Watchtower radius in ENT 4501) much cleaner.

**Discovery:**
- Documenting "Miracle Questions" exposed concrete engineering gaps in the existing Unity code rather than vague fears (specifically: Farm–Field adjacency validation, resource cost deduction, and seeded terrain generation).

**Next steps:**
- Diagram the full system architecture and mediation pathway, and formalize the PoC testing protocol.

---

## Weeks 6–9 — System Architecture, Technical Audit & Roadmapping (October 8–29, 2026)

**Completed:**
- Created [02_System_Architecture_and_Mediation_Pathways.md](docs/03_design/02_System_Architecture_and_Mediation_Pathways.md) and standalone SVG assets ([mediation_pathway.svg](assets/diagrams/mediation_pathway.svg), [system_architecture_and_bitmask.svg](assets/diagrams/system_architecture_and_bitmask.svg)) detailing the player-to-engine mediation pathway, C# class architecture diagram, process flowchart, and build roadmap.
- Completed Week 6 Practice Presentation & Unresolved Decisions Log ([01_Week06_Practice_Presentation_and_Decisions.md](docs/05_presentation/01_Week06_Practice_Presentation_and_Decisions.md)) and Week 8 Post-Presentation Self-Audit, Tech Stack Lock & Seven-Week Action Plan ([00_Week08_PoC_Development_and_7Week_Plan.md](docs/04_production/00_Week08_PoC_Development_and_7Week_Plan.md)).
- Audited every script in `HexTileGame/Assets/Scripts/` and `Assets/Editor/` to map current PoC capabilities against design requirements.
- Authored the GitHub Project Management specification—including Week 6 `Midterm Expert-Feedback Presentation` Milestone reflection, Week 7 `[FEEDBACK SYNTHESIS] Project Direction Update`, full `Project_Task_Template` backlog (`#T-01`–`#T-10`) with Start/Target dates, and Assignment 08/09 Timeline Reflection—in [03_GitHub_Issues_and_Roadmap_Spec.md](docs/04_production/03_GitHub_Issues_and_Roadmap_Spec.md).

**What changed in my thinking:**
- Treating each GitHub Issue as a Source → Vector → Destination transformation with testable Acceptance Criteria makes it obvious which fixes unblock the rest of the project.

**Discovery:**
- Static code inspection of `HexBuilder.cs`, `Farm.cs`, `Field.cs`, and `Resource.cs` uncovered four specific technical defects in the PoC:
  1. `HexBuilder.AttemptPlacement()` contains a placeholder comment for Farm–Field adjacency validation but does not yet check neighbors or invoke `Farm.AddField()`.
  2. `HexBuilder.AttemptBulldoze()` calls `GetComponent<Building>()` without a null check (throwing a `NullReferenceException` when bulldozing Roads or Walls) and looks for `Farm` on the field tile instead of neighboring tiles.
  3. `Resource.Start()` invokes `onResourceChanged` *before* setting `amount = 0`, which causes initial HUD state mismatch if starting resources are configured in the Inspector.
  4. `HexMapGenerator.cs` uses a hardcoded `+ 1000` Perlin offset and retains colliders on underground filler pillars.

**Question or problem:**
- Should the MTEC 3501 PoC expand to add new buildings, or should it focus strictly on validating and documenting the core hex-grid generation, auto-tiling, and hub-and-spoke foundation while planning the full survival economy for ENT 4501?

**Next steps:**
- Execute Agile Sprint 1 focusing on PoC validation, systematic test protocol execution, and ENT 4501 LVP architectural specification.

---

## Weeks 10–11 — Agile Sprint 1 & ENT 4501 LVP Specification (November 5–12, 2026)

**Completed:**
- Completed Week 10 Progress Check-In, Feedback Response & One-Week Sprint ([01b_Week10_Progress_CheckIn_and_Sprint.md](docs/04_production/01b_Week10_Progress_CheckIn_and_Sprint.md)), locking the 13-script inventory and standalone architecture visuals ahead of Sprint 1.
- Planned, executed, and assessed Week 11 Agile Sprint 1 in [02_Agile_Sprint_1.md](docs/04_production/02_Agile_Sprint_1.md), establishing the PoC test protocol, verifying subsystem behaviors against the actual Unity 6 implementation, and cataloging exact remediation tasks for ENT 4501.
- Authored the complete [03_ENT4501_LVP_Design_Document.md](docs/03_design/03_ENT4501_LVP_Design_Document.md) scoping ENT 4501 to **Phase 1 (Survival) + Core Phase 2 (Production Chains)** on a single playable map, with backward-planned milestones and dependency chains.
- Updated [prototype/README.md](prototype/README.md) with complete Unity 6 technical inventory, controls, and reproduction steps.

**What changed in my thinking:**
- Explicitly cutting Phase 3 geopolitics (rival nations, diplomacy, sieges) from the ENT 4501 LVP and preserving it in the North Star Vision ensures that ENT 4501 delivers a genuinely playable, balanced, polished survival city builder instead of an unfinished sprawl of half-wired systems.

**Next steps:**
- Build the 10-minute final presentation deck, complete the SRDMPA self-assessment and AI Collaboration Statement, and package `/deliverables/final/`.

---

## Weeks 12–15 — Presentation Preparation, Final Assessment & Repository Freeze (November 19–December 17, 2026)

**Completed:**
- Built the 10-minute final presentation deck ([final_presentation.html](docs/05_presentation/final_presentation.html) and [final_presentation_slides.md](docs/05_presentation/final_presentation_slides.md)) aligned to the 7-slide sequence in `03-Final-Presentation-Deliverables.md`.
- Completed [01_Final_Self_Assessment_and_Reflection.md](docs/06_assessment/01_Final_Self_Assessment_and_Reflection.md) across all six SRDMPA stages and documented AI usage transparently in [02_AI_Collaboration_Statement.md](docs/06_assessment/02_AI_Collaboration_Statement.md).
- Assembled the formal final submission package in [`deliverables/final/`](deliverables/final/README.md) with the completed [REPOSITORY_DELIVERABLES_CHECKLIST.md](deliverables/final/REPOSITORY_DELIVERABLES_CHECKLIST.md).
- Updated the root [README.md](README.md) as a single navigable map to every required course deliverable.

**Remaining Pre-Presentation Actions (Manual):**
- Record a 2–3 minute backup video walkthrough of `HexTileGame` running in Unity 6 Editor in case live demo hardware fails during Week 15 presentation.
- Import [mtec3501_references.bib](docs/02_research/mtec3501_references.bib) into the shared MTEC 3501 Zotero group library under `Students/MTEC3501-QuigleyEthan` and paste the direct collection URL into `README.md`.
- Create the documented Milestones, Labels, and Issues from [03_GitHub_Issues_and_Roadmap_Spec.md](docs/04_production/03_GitHub_Issues_and_Roadmap_Spec.md) on GitHub and post repository/Zotero/Discord details to class Discussion #1 so `Student_Record.md` is updated.

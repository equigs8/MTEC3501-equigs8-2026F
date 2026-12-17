# MTEC 3501 Culmination Project Development — HexTileGame

This repository is the individual project-development workspace for **MTEC 3501: Culmination Project Development** (continuing into **ENT 4501: Culmination Project**).

➡️ **Main class repository:** [entertainmenttechnology/Smith-MTEC3501-2026F](https://github.com/entertainmenttechnology/Smith-MTEC3501-2026F)  
➡️ **This project repository:** [github.com/equigs8/MTEC3501-equigs8-2026F](https://github.com/equigs8/MTEC3501-equigs8-2026F)  
➡️ **Unity 6 Proof of Concept repository:** [github.com/equigs8/HexTileGame](https://github.com/equigs8/HexTileGame)

---

## Project Overview

- **Student:** Ethan Quigley (`equigs8`)
- **Project Title:** **HexTileGame** *(Open-Map 3D Hex-Grid City Builder & Survival Strategy Game)*
- **Current Project Description:** A single-player 3D desktop city builder and survival strategy game built in **Unity 6 (`6000.4.6f1`, URP)** and **C#**, where players shape a procedurally generated medieval hexagonal island using **Hub-and-Spoke spatial adjacency**, 6-bit rotational bitmask auto-tiling (coasts, rivers, 14 road shapes, walls/gates), and survival supply chains.
- **MTEC 3501 Semester:** Fall 2026 (Section H01)
- **Instructor:** David B. Smith

---

## Three-Tier Project Scope (PoC → LVP → NSV)

| Scope Level | Target Course | Summary |
|---|---|---|
| **Proof of Concept (PoC)** | **MTEC 3501 (Fall 2026 — Current)** | Functional Unity 6 (`6000.4.6f1`) prototype proving 4-pass procedural hex terrain (Perlin elevation pillars, coasts, downhill momentum rivers, 3-tier mountains), 6-bit rotational auto-tiling for 14 road shapes and walls with `Default / Inside / Gate` cycling, categorized Paper UI (`TabMenu`), and an event-driven Farm/Field/Food HUD foundation. |
| **Least Viable Product (LVP)** | **ENT 4501 (Spring 2027 — Planned)** | Complete, playable single-map medieval survival city builder implementing **Phase 1 (Survival)** + **Core Phase 2 (Production Chains)**: seeded maps, RTS camera, green/red ghost hover previews, building cost deduction, 10 Hub-and-Spoke buildings, 4-season cycle (Winter dormancy + Firewood pressure), Win/Loss states, audio, and playtesting. |
| **North Star Vision (NSV)** | **Post-Degree Aspirational** | Full 3-phase geopolitical strategy game ([HexTileGameDesignDoc.md](HexTileGameDesignDoc.md)): Border Outposts, Watchtower fog of war, navigable river & land Trade Caravans, AI rival nations, border friction, raids, elevation-based combat, and castle sieges. |

---

## Deliverables & Final Submission Map (`/deliverables/`)

For formal jury evaluation and complete assignment inspection, start here:

- **Deliverables Master Index:** [`deliverables/README.md`](deliverables/README.md)
- **All Weekly Assignments (Weeks 01–11):** [`deliverables/assignments/README.md`](deliverables/assignments/README.md) (`week01/` through `week11/`)
- **Formal Final Submission Package:** [`deliverables/final/README.md`](deliverables/final/README.md)
  - **Final Project Proposal:** [`deliverables/final/Final_Project_Proposal.md`](deliverables/final/Final_Project_Proposal.md)
  - **ENT 4501 LVP Design Document:** [`deliverables/final/ENT4501_LVP_Design_Document.md`](deliverables/final/ENT4501_LVP_Design_Document.md)
  - **Final 10-Minute Presentation Deck (Interactive HTML):** [`deliverables/final/Final_Presentation.html`](deliverables/final/Final_Presentation.html)
  - **Presentation Speaker Notes & Demo Run-of-Show:** [`deliverables/final/Final_Presentation_Notes.md`](deliverables/final/Final_Presentation_Notes.md)
  - **PoC Demonstration & Testing Evidence:** [`deliverables/final/PoC_Demonstration_and_Evidence.md`](deliverables/final/PoC_Demonstration_and_Evidence.md)
  - **System Architecture, Mediation Pathways & Diagrams:** [`deliverables/final/System_Architecture_and_Mediation_Pathways.md`](deliverables/final/System_Architecture_and_Mediation_Pathways.md)
  - **Research Bibliography & Zotero BibTeX:** [`deliverables/final/Research_Bibliography_and_Synthesis.md`](deliverables/final/Research_Bibliography_and_Synthesis.md) • [`mtec3501_references.bib`](deliverables/final/mtec3501_references.bib)
  - **Assignment 11 Agile Sprint 1 & GitHub Roadmap:** [`deliverables/final/Agile_Sprint_1.md`](deliverables/final/Agile_Sprint_1.md) • [`deliverables/final/GitHub_Issues_Milestones_and_Roadmap.md`](deliverables/final/GitHub_Issues_Milestones_and_Roadmap.md)
  - **Final Self-Assessment & AI Collaboration Statement:** [`deliverables/final/Final_Self_Assessment_and_Reflection.md`](deliverables/final/Final_Self_Assessment_and_Reflection.md) • [`deliverables/final/AI_Collaboration_Statement.md`](deliverables/final/AI_Collaboration_Statement.md)
  - **Deliverables Verification Checklist:** [`deliverables/final/REPOSITORY_DELIVERABLES_CHECKLIST.md`](deliverables/final/REPOSITORY_DELIVERABLES_CHECKLIST.md)

---

## Complete Repository Navigation (SRDMPA Record)

| Stage / Area | Primary Artifacts |
|---|---|
| **01 — Speculate** | [01 Initial Project Speculation](docs/01_speculation/01_Initial_Project_Speculation.md) • [01b Speculative Reflection V1 (Asgn 1.2)](docs/01_speculation/01b_Speculative_Reflection_V1.md) • [02 Make It Specific](docs/01_speculation/02_Make_It_Specific.md) • [03 Brainstorming Expansion (8 Techniques)](docs/01_speculation/03_Brainstorming_Expansion.md) • [04 Directed Brainstorming & Working Mind Map (Activity 03a)](docs/01_speculation/04_Directed_Brainstorming_Mind_Map.md) |
| **02 — Research** | [Research Bibliography, Breakpoint Alignment & Synthesis](docs/02_research/research_bibliography.md) • [Importable Zotero BibTeX (`mtec3501_references.bib`)](docs/02_research/mtec3501_references.bib) • [Shared MTEC 3501 Zotero Group Library](https://www.zotero.org/groups/5864194/mtec-3501) (`Students / MTEC3501-QuigleyEthan`) |
| **03 — Design** | [Full Game Design Document (`HexTileGameDesignDoc.md`)](HexTileGameDesignDoc.md) • [Project Proposal](docs/03_design/01_Project_Proposal.md) • [System Architecture, Mediation Pathways & Gantt Roadmap](docs/03_design/02_System_Architecture_and_Mediation_Pathways.md) • [ENT 4501 LVP Design Document](docs/03_design/03_ENT4501_LVP_Design_Document.md) |
| **04 — Make / Produce** | [Prototype Technical README & Unity 6 Project](prototype/README.md) • [Week 8 Self-Audit, Tech Stack & 7-Week Action Plan](docs/04_production/00_Week08_PoC_Development_and_7Week_Plan.md) • [PoC Implementation, 10-Case Test Protocol & Defect Audit](docs/04_production/01_PoC_Implementation_and_Testing.md) • [Week 10 Progress Check-In & One-Week Sprint](docs/04_production/01b_Week10_Progress_CheckIn_and_Sprint.md) • [Assignment 11: Agile Sprint 1](docs/04_production/02_Agile_Sprint_1.md) • [GitHub Issues, Milestones & Roadmap Spec](docs/04_production/03_GitHub_Issues_and_Roadmap_Spec.md) |
| **05 — Present / Publish** | [Week 6 Practice Presentation & Unresolved Decisions](docs/05_presentation/01_Week06_Practice_Presentation_and_Decisions.md) • [Interactive 10-Min HTML Slide Deck](docs/05_presentation/final_presentation.html) • [Speaker Notes, Demo Plan & Q&A Prep](docs/05_presentation/final_presentation_slides.md) |
| **06 — Assess** | [Final Self-Assessment & SRDMPA Reflection](docs/06_assessment/01_Final_Self_Assessment_and_Reflection.md) • [AI Collaboration Statement](docs/06_assessment/02_AI_Collaboration_Statement.md) |
| **Visual Diagrams (`/assets`)** | [Assets & Diagrams Index](assets/README.md) • [Working Mind Map SVG](assets/diagrams/working_mind_map.svg) • [Mediation Pathway SVG](assets/diagrams/mediation_pathway.svg) • [System Architecture & 6-Bit Bitmask SVG](assets/diagrams/system_architecture_and_bitmask.svg) |
| **Chronological Log** | [Project Log (`project-log.md`)](project-log.md) |

---

## Working Mind Map

The expanded Week 3 Directed Brainstorming Mind Map (Activity 03a, including all 12 Brainstorming Deck expansions and the required `Questions / Unknowns` branch) is archived at [`docs/01_speculation/04_Directed_Brainstorming_Mind_Map.md`](docs/01_speculation/04_Directed_Brainstorming_Mind_Map.md) with a standalone SVG export at [`assets/diagrams/working_mind_map.svg`](assets/diagrams/working_mind_map.svg).

---

## GitHub Project Management

Work is structured around GitHub Issues (using the installed [Project Task Template](.github/ISSUE_TEMPLATE/Project_Task_Template.yml)), SRDMPA stage labels ([`docs/README-labels.md`](docs/README-labels.md)), backward-planned ENT 4501 Milestones, and explicit `Blocked by` dependencies documented in [`docs/04_production/03_GitHub_Issues_and_Roadmap_Spec.md`](docs/04_production/03_GitHub_Issues_and_Roadmap_Spec.md).

---

## AI Collaboration Statement (Summary)

**HexTileGame** contains **no runtime generative AI**—all procedural generation, bitmask auto-tiling, and resource mechanics are deterministic C# scripts authored by the student in Unity 6. An AI coding/documentation assistant (Antigravity) was used solely as a supporting tool to audit class requirements, run static code verification across the Unity scripts, and help structure SRDMPA Markdown documentation, diagrams, BibTeX entries, and the HTML slide deck, with all factual and technical claims verified directly against the student's Unity 6 codebase and Game Design Document. See the full [AI Collaboration Statement](docs/06_assessment/02_AI_Collaboration_Statement.md) for complete disclosures, asset licensing (CC0 KayKit & Humble Gift Paper UI), and academic-integrity notes.

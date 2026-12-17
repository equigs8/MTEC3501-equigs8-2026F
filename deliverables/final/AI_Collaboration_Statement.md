# AI Collaboration Statement — HexTileGame

**Student:** Ethan Quigley (`equigs8`)  
**Course:** MTEC 3501 — Culmination Project Development (Fall 2026)  
**Policy Reference:** MTEC 3501 Syllabus Section 9 (Collaborative AI Policy)

---

## 1. Role of AI in This Project

In this project, AI served strictly as a **supporting development, analysis, and documentation tool**—not as an autonomous game component or replacement for student authorship. **HexTileGame itself does not embed generative AI at runtime**; all procedural terrain generation (`HexMapGenerator.cs`), 6-bit rotational bitmask auto-tiling (`HexBuilder.cs`), and simulation systems (`Farm.cs`, `Field.cs`, `Resource.cs`) are deterministic C# algorithms running locally in Unity 6.

---

## 2. AI Tools, Versions & Purpose of Use

| AI Tool / System | Version / Environment | Purpose of Use |
|---|---|---|
| **Antigravity AI Coding & Documentation Assistant** (Google DeepMind) | CLI Agentic Assistant (December 2026) | Auditing the class repository (`Smith-MTEC3501-2026F`) requirements against the student repository; performing static code inspection across the 13 Unity 6 C# scripts in `HexTileGame`; structuring SRDMPA Markdown documentation, Mermaid diagrams, BibTeX entries, and the offline HTML slide deck. |

---

## 3. Significant Prompts / Inputs Provided by Student

1. Provided the student-authored [HexTileGameDesignDoc.md](../../HexTileGameDesignDoc.md) defining the game premise, three core pillars, Mermaid gameplay loop, biome table, Hub-and-Spoke adjacency system, resource hierarchy, building tables, and geopolitical North Star Vision.
2. Provided direct access to the student-built Unity 6 prototype repository (`C:\Users\Ethan\Desktop\MyStuff\HexTileGame`, commits `c020010`–`28e3a49`) so all technical documentation, architecture diagrams, and defect reports reflect actual implemented code rather than generic placeholders.
3. Directed the assistant to review the Fall 2026 class repository (`entertainmenttechnology/Smith-MTEC3501-2026F`), complete all outstanding SRDMPA documentation and final deliverables, and explicitly omit any midterm feedback (`"Give no Midterm feedback"`).

---

## 4. Outputs Used vs. Student Contributions & Decisions

### Student Contributions & Authorship
- Conceived the **HexTileGame** premise, Hub-and-Spoke spatial strategy mechanics, survival progression arc, and complete [HexTileGameDesignDoc.md](../../HexTileGameDesignDoc.md).
- Designed, configured, and programmed the entire **Unity 6 (`6000.4.6f1`, URP)** prototype (`equigs8/HexTileGame`), including `HexMapGenerator.cs`, `HexBuilder.cs`, `Farm.cs`, `Field.cs`, `Resource.cs`, `TabMenu.cs`, `FarmHouseAnimation.cs`, `HexMapGeneratorEditor.cs`, prefab assembly, and asset integration across 8 commits.
- Selected all 3D and UI asset packs (`KayKit Medieval Hexagon Pack 1.0 EXTRA` and `Humble Gift - Paper UI System v1.1`) and made all final scoping decisions separating the MTEC 3501 PoC, ENT 4501 LVP, and North Star Vision.

### AI-Assisted Outputs Used (Reviewed & Integrated)
- Structural drafting and formatting of course documentation files across `docs/01_speculation/` through `docs/06_assessment/` (including weekly assignments 1.2 through 11), `project-log.md`, `README.md`, and `deliverables/final/`.
- Automated static code audit of `HexTileGame/Assets/Scripts/` that identified four specific defects (`HexBuilder.cs:229`, `HexBuilder.cs:262–265`, `Resource.cs:16–17`, and `HexMapGenerator.cs:120` / filler colliders) and translated them into the 10-case test protocol (`TC-01`–`TC-10`) and ENT 4501 Milestone 1 backlog.
- Generation of Mermaid and SVG system/mediation/mind-map diagrams (`assets/diagrams/`), BibTeX bibliography formatting ([mtec3501_references.bib](../../docs/02_research/mtec3501_references.bib)), and the standalone offline HTML presentation deck ([final_presentation.html](../../docs/05_presentation/final_presentation.html)).

---

## 5. Verification & Evaluation of AI-Generated Material

Consistent with Syllabus Section 9, every AI-assisted output is evaluated against primary evidence:
- **Code & Technical Claims Verified Against Source Files:** Every class name, method signature, line number, commit hash (`c020010`–`28e3a49`), Unity package version (`6000.4.6f1`, URP `17.4.0`, Input System `1.19.0`), and defect description was cross-checked directly against the local `HexTileGame` repository files.
- **No Fabricated Evidence or Feedback:** No synthetic midterm feedback, fake playtest quotes, or unverified live performance numbers were accepted; static code findings are clearly distinguished from live Unity Editor playtests and manual pre-presentation actions (such as recording the backup video and syncing Zotero/GitHub).
- **Research Sources Verified:** Every citation in [research_bibliography.md](../../docs/02_research/research_bibliography.md) references real, established, verifiable technical manuals, peer-reviewed literature (Perlin 2002), published books (Nystrom 2014), commercial games (*Civilization VI*, *Dorfromantik*, *Banished*, *Frostpunk*, *Foundation*, *Timberborn*), and actual asset packs present in the Unity project.

---

## 6. Attribution, Licensing & Ethical Considerations

- **Third-Party 3D Assets:** *KayKit: Medieval Hexagon Pack 1.0 EXTRA* by Kay Lousberg — licensed under **Creative Commons Zero (CC0 1.0 Universal)** (public domain; ethically free for academic, portfolio, and commercial use).
- **Third-Party UI & Fonts:** *Paper UI System v1.1* by Humble Gift, plus `ThaleahFat` and `Blackwood Castle` fonts — used strictly within their provided asset/font licenses and attributed in both [prototype/README.md](../../prototype/README.md) and [research_bibliography.md](../../docs/02_research/research_bibliography.md).
- **Privacy & Data Protection:** No personal student credentials, private LMS data, or third-party private user data were exposed or uploaded to public repositories or external training datasets.
- **Academic Integrity:** All borrowed assets, external research sources, and AI documentation assistance are transparently disclosed in this statement and linked directly from the root [README.md](../../README.md). The student retains full responsibility for the accuracy, technical integrity, and presentation defense of all submitted materials.

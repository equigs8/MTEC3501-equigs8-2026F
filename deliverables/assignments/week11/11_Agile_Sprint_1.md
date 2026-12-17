# Assignment 11 — Agile Sprint 1: Plan, Develop, Assess

**Student:** Ethan Quigley (`equigs8`)  
**Course:** MTEC 3501 — Culmination Project Development (Fall 2026)  
**Sprint Focus:** PoC Verification, Architecture Audit & ENT 4501 LVP Transition  
**Associated GitHub Tracking Reference:** [03_GitHub_Issues_and_Roadmap_Spec.md](../../../docs/04_production/03_GitHub_Issues_and_Roadmap_Spec.md) *(Sprint 1 Issue Spec `#S1-01`–`#S1-04`)*

---

## 1. Sprint Goal (Recorded Before Execution)

> **Produce a complete, code-verified technical audit and formal 10-case testing protocol for the Unity 6 `HexTileGame` Proof of Concept, map every active script to an explicit system architecture diagram, and translate all discovered PoC defects and scope gaps into a bounded, dependency-linked ENT 4501 LVP Design Document and GitHub roadmap.**

### Acceptance Criteria (Definition of Done — Recorded Before Execution)
- [x] Every C# script (`13` files across `Assets/Scripts/` and `Assets/Editor/`) in `equigs8/HexTileGame` is inventoried and mapped into a class/architecture diagram and mediation pathway ([02_System_Architecture_and_Mediation_Pathways.md](../../../docs/03_design/02_System_Architecture_and_Mediation_Pathways.md)).
- [x] A concrete 10-case testing protocol (`TC-01` through `TC-10`) documents what works, what fails, and exact file/line defect locations ([01_PoC_Implementation_and_Testing.md](../../../docs/04_production/01_PoC_Implementation_and_Testing.md)).
- [x] Every discovered PoC defect is converted into an actionable, template-compliant GitHub Issue specification with testable Acceptance Criteria and dependencies ([03_GitHub_Issues_and_Roadmap_Spec.md](../../../docs/04_production/03_GitHub_Issues_and_Roadmap_Spec.md)).
- [x] The ENT 4501 LVP scope boundary (explicitly cutting Phase 3 geopolitics/warfare into the NSV) and 5 backward-planned milestones are finalized ([03_ENT4501_LVP_Design_Document.md](../../../docs/03_design/03_ENT4501_LVP_Design_Document.md)).

---

## 2. Sprint Backlog & Relevant GitHub Issues

| Issue Ref | Task Title | Board Status | Linked Deliverable / Evidence |
|---|---|---|---|
| `#S1-01` | Audit all 13 Unity 6 C# scripts & commit history in `HexTileGame` | **Done** | [prototype/README.md](../../../prototype/README.md) |
| `#S1-02` | Author PoC Testing Protocol (`TC-01`–`TC-10`) and Defect Log | **Done** | [01_PoC_Implementation_and_Testing.md](../../../docs/04_production/01_PoC_Implementation_and_Testing.md) |
| `#S1-03` | Create System Architecture, Mediation Pathway & Process Diagrams | **Done** | [02_System_Architecture_and_Mediation_Pathways.md](../../../docs/03_design/02_System_Architecture_and_Mediation_Pathways.md) |
| `#S1-04` | Finalize ENT 4501 LVP Design Document & Milestone Dependencies | **Done** | [03_ENT4501_LVP_Design_Document.md](../../../docs/03_design/03_ENT4501_LVP_Design_Document.md) |
| `#LVP-01` | Fix `HexBuilder` Farm–Field runtime adjacency registration & null-safe bulldoze | **Ready (Next Sprint / ENT 4501 M1)** | Scoped in [03_GitHub_Issues_and_Roadmap_Spec.md](../../../docs/04_production/03_GitHub_Issues_and_Roadmap_Spec.md) |

---

## 3. Development Record (What Actually Happened via SRDMPA)

1. **Assess → Research:** Inspected the complete `equigs8/HexTileGame` local Unity 6 (`6000.4.6f1`) repository across all 8 commits (`c020010` → `28e3a49`) and 13 C# files. Cross-checked the implemented `evenRowOffsets`/`oddRowOffsets` math and 6-bit mask rotation against Amit Patel's *Red Blob Games* reference and Robert Nystrom's Observer/Component patterns.
2. **Assess (Unexpected Technical Findings):** Static line-by-line testing revealed **four specific defects** that had not been documented previously:
   - `HexBuilder.cs:229` left Farm–Field adjacency validation as a placeholder comment, so runtime-placed Fields are not yet registered with adjacent `Farm` instances.
   - `HexBuilder.cs:262–265` calls `tileToDestroy.GetComponent<Building>().buildingType` without a null check (breaking Road/Wall bulldoze) and calls `.GetComponent<Farm>()` on the Field's own tile instead of a neighboring Farm tile.
   - `Resource.cs:16–17` invokes `onResourceChanged` before resetting `amount = 0`.
   - `HexMapGenerator.cs:120` hardcodes a `+ 1000` Perlin offset and retains colliders on underground filler pillars.
3. **Design → Produce (Documentation & Planning Artifacts):** Rather than rushing unverified patches into the Unity project right before final repo freeze, I documented all 4 defects transparently in `01_PoC_Implementation_and_Testing.md`, built exact Mermaid class/mediation/process diagrams reflecting reality, and made every defect a high-priority blocking prerequisite for ENT 4501 Milestone 1.

---

## 4. Intent vs. Actual Outcome

- **Intended Outcome:** Validate the existing Unity 6 prototype against the MTEC 3501 PoC goals, establish clear visual documentation, and produce an actionable ENT 4501 LVP plan.
- **Actual Outcome:** All four acceptance criteria were met. More importantly, the audit exposed concrete runtime edge cases (`AttemptBulldoze` NRE on roads/walls and unwired runtime `Farm.AddField`) that an idealized summary would have missed. Documenting both what works (multi-pass terrain/river/mountain generation, 6-bit road/wall auto-tiling, wall variant cycling, `TabMenu` UI, `UnityEvent` HUD) and what needs fixing gives ENT 4501 an accurate, risk-aware starting line.

---

## 5. Learning & Conclusions

1. **Distinguishing Observations from Conclusions:**
   - *Observation:* `HexMapGenerator.cs` (503 lines) and `HexBuilder.cs` (523 lines) each define identical `evenRowOffsets`/`oddRowOffsets` arrays and handle multiple responsibilities.
   - *Conclusion:* Adding 10+ LVP buildings directly into `HexBuilder.cs` will create brittle coupling; extracting `HexGridMath` and `BuildingDefinition` ScriptableObjects in ENT 4501 Milestone 1 is essential before expanding gameplay features.
2. **Scope Clarity:** Comparing the working PoC against the full [HexTileGameDesignDoc.md](../../../HexTileGameDesignDoc.md) confirmed that **Phase 1 (Survival) + Core Phase 2 (Production Chains)** is a rigorous, achievable solo-dev LVP for ENT 4501, whereas **Phase 3 (Rival Nations, Caravans, Sieges)** belongs strictly in the North Star Vision.

---

## 6. Classification: Iteration, Increment, or Both?

**Classification: BOTH an Increment and an Iteration.**

- **Why It Is an Increment:** It added brand-new, inspectable project artifacts required for MTEC 3501 completion and ENT 4501 readiness—the formal 10-case PoC testing protocol (`TC-01`–`TC-10`), exact C# architecture and mediation pathway diagrams, the bounded ENT 4501 LVP Design Document, and the dependency-linked GitHub issue/milestone roadmap.
- **Why It Is an Iteration:** It revisited and critically reassessed existing Unity 6 prototype code (`HexBuilder.cs`, `HexMapGenerator.cs`, `Farm.cs`, `Resource.cs`) and earlier broad GDD ambitions, refining our technical understanding of the prototype's actual state and tightening the ENT 4501 scope based on evidence.

---

## 7. Justified Next Step

Based directly on Sprint 1 findings, the **first technical sprint of ENT 4501 (Milestone 1)** will immediately resolve the three blocking PoC defects in `equigs8/HexTileGame` before adding any new buildings:
1. Refactor `HexBuilder.AttemptBulldoze()` with null-safe `TryGetComponent<Building>()` and neighbor lookup for `Farm.RemoveField()`.
2. Wire `HexBuilder.AttemptPlacement()` to validate Farm adjacency for `BuildingType.Field` and call `adjacentFarm.AddField(newField)`.
3. Fix `Resource.Start()` initialization order and extract shared `HexGridMath` + parameterized `mapSeed`.

Before the Week 15 MTEC 3501 presentation, the immediate presentation-readiness step is recording a 2–3 minute backup video walkthrough of `SampleScene.unity` demonstrating map regeneration, road/wall auto-tiling, wall gate cycling, and the Paper UI palette.

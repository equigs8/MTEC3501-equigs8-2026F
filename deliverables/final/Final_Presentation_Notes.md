# Final Presentation Script, Slide Outline & Demo Run-of-Show — HexTileGame

**Presenter:** Ethan Quigley (`equigs8`)  
**Course:** MTEC 3501 — Final Jury Presentation (Week 15, December 17, 2026)  
**Interactive Slide Deck:** [`Final_Presentation.html`](Final_Presentation.html) *(open in any browser; Arrow keys / Space to navigate; Ctrl+P to export PDF)*  
**Total Budget:** **10:00** (7 slides + live/recorded Unity 6 PoC demonstration)  
**Course Repo:** [github.com/equigs8/MTEC3501-equigs8-2026F](https://github.com/equigs8/MTEC3501-equigs8-2026F)  
**Prototype Repo:** [github.com/equigs8/HexTileGame](https://github.com/equigs8/HexTileGame)

---

## Timed Slide-by-Slide Plan (Aligned with `03-Final-Presentation-Deliverables.md`)

| Slide | Title | Target Time | Cumulative | Key Focus |
|---|---|---:|---:|---|
| 1 | Project & Presenter | 0:30 | 0:30 | Working title, format, clickable repo links |
| 2 | Project & Three-Tier Scope | 1:00 | 1:30 | Experience + sharp PoC / LVP / NSV distinction |
| 3 | Research & Design Decisions | 1:00 | 2:30 | Precedents & technical sources tied directly to engineering choices |
| 4 | PoC Question & Demonstration | 3:00 | 5:30 | Central technical question + live/recorded Unity 6 demo |
| 5 | System & Implementation | 1:30 | 7:00 | 4-pass map gen, 6-bit rotational bitmasking, event-driven UI |
| 6 | Evidence, Limits & Learning | 1:30 | 8:30 | 10-case test audit, what worked, 4 honest code defects, lessons |
| 7 | From PoC to ENT 4501 LVP | 1:30 | 10:00 | Bounded LVP scope, 5 milestones, Sprint 1 immediate next steps |

---

## Speaker Notes & Visual Cues

### Slide 1 — Project & Presenter *(0:30)*
- **On Slide:** Title (**HexTileGame**), subtitle (*Open-Map 3D Hex-Grid City Builder & Survival Strategy Game*), Presenter (Ethan Quigley — MTEC 3501, Fall 2026), Platform (Unity 6 `6000.4.6f1` / URP / C#), clickable links to both GitHub repositories.
- **Talking Points:**
  - Introduce yourself and **HexTileGame**, a 3D medieval hex-grid city builder and survival strategy game built in Unity 6 and C#.
  - Note that the complete course documentation, design docs, research archive, and prototype source links are live in the GitHub repository shown on screen.

### Slide 2 — Project & Three-Tier Scope *(1:00)*
- **On Slide:** One-sentence concept, target player experience, and visual 3-tier Scope Ladder (**MTEC 3501 PoC** → **ENT 4501 LVP** → **North Star Vision**).
- **Talking Points:**
  - Explain the core hook: **Hub-and-Spoke spatial strategy** on a procedurally generated 3D hex island—Farmsteads manage surrounding Crop Fields, Wells hydrate Houses, and auto-connecting Roads/Walls shape the settlement.
  - Clearly separate the three scopes:
    - **MTEC 3501 PoC (Today):** Proves procedural multi-elevation hex terrain, downhill rivers, 6-bit rotational auto-tiling for roads/walls, and the event-driven Farm/Field/HUD foundation.
    - **ENT 4501 LVP (Next Semester):** A complete, playable single-map survival city builder (Phase 1 Survival + Core Phase 2 Production Chains + 4 Seasons + Win/Loss).
    - **North Star Vision (Beyond Degree):** Phase 3 geopolitics—Border Outposts, Trade Caravans, AI rival nations, and sieges.

### Slide 3 — Research & Design Decisions *(1:00)*
- **On Slide:** 4-quadrant mapping of Technical, Precedent, Inspirational, and Resource sources with citations (`[T1]–[T5]`, `[P1]–[P4]`, `[I1]–[I2]`, `[R1]–[R2]`).
- **Talking Points:**
  - **Amit Patel (*Red Blob Games*) & Ken Perlin:** Informed pointy-top odd-row offset math, 6-bit rotational auto-tiling, and fixing Perlin's clustered mountain noise range (`1d22f85`).
  - ***Civilization VI* & *Dorfromantik*:** Inspired the Hub-and-Spoke hex adjacency model and tactile low-poly edge snapping.
  - ***Banished* & *Frostpunk*:** Proved a solo-developed survival city builder creates real tension through seasonal logistics alone—justifying cutting Phase 3 warfare out of the ENT 4501 LVP.
  - **KayKit Medieval Hexagon Pack (CC0) & Nystrom's *Game Programming Patterns*:** Ethically sourced CC0 3D models let me focus 100% on C# systems engineering and decoupled `UnityEvent` architecture.

### Slide 4 — PoC Question & Live Demonstration *(3:00)*
- **On Slide:** Central PoC Question + 4-Step Live Demo Checklist.
- **Central Question:** *Can a single-developer Unity 6 architecture procedurally generate multi-elevation 3D hex islands with coasts and downhill rivers, auto-tile 64 neighbor states using 6-bit rotation, and connect buildings to an event-driven resource HUD?*
- **Live Demo Run-of-Show (`HexTileGame` → `Assets/Scenes/SampleScene.unity`):**
  1. **Procedural World Regeneration (0:45):** In Unity Inspector (`HexMapGeneratorEditor`), click **Clear & Regenerate Map** to show multi-pass Perlin plateaus, stacked earth pillars, auto-oriented coasts, downhill rivers/lakes, and 3-tier mountains.
  2. **14-Topology Road Auto-Tiling (0:45):** Press **Play**. Open the Paper UI `TabMenu`, select Road, and click adjacent hexes to form straights, curves, T-junctions, and intersections—pointing out automatic grass-mesh hiding and UI click-blocking.
  3. **Wall Auto-Tiling & Variant Cycling (0:45):** Select Wall, build a perimeter segment, then click an existing wall hex to cycle `Default → Inside → Gate`.
  4. **Hub-and-Spoke Building & HUD (0:45):** Select Farm House & Field, place them on grass hexes, point out the animated rotating windmill (`FarmHouseAnimation.cs`), and show the `Resource` / `ResourceAmountText` HUD counter driven by `UnityEvent`.
- **Backup Plan:** If Unity crashes or classroom projection stalls, immediately play the pre-recorded 2:30 MP4 backup walkthrough (record prior to Week 15 and store locally + link from `deliverables/final/`).

### Slide 5 — System & Implementation *(1:30)*
- **On Slide:** System Architecture visual + 6-bit Rotational Bitmask Compression (`64 combinations → 13–14 canonical prefabs`) + 4-stage commit evolution (`c020010` → `28e3a49`).
- **Talking Points:**
  - Walk through the 4-pass `HexMapGenerator` pipeline (Perlin Elevation → Coast Detection → Momentum Downhill Rivers → World Spawning + Bitmask Matching).
  - Highlight the engineering centerpiece: **6-bit rotational bitmasking** (`(firstBit << 5) | (currentMask >> 1)` across 6 × 60° steps) reused across Coasts, Rivers, 14 Road shapes, and Walls.
  - Explain how `Resource.cs` uses `UnityEvent` so `ResourceAmountText.cs` stays completely decoupled from gameplay ticks.
  - Note the iterative fixes recorded in Git: `1d22f85` (mountain noise gradient band) and `26f88ca` (wall height flush fix).

### Slide 6 — Evidence, Limitations & Learning *(1:30)*
- **On Slide:** Summary of 10-case Test Audit (`TC-01`–`TC-10`), What Worked vs. 4 Identified Defects, and Key Lessons.
- **Talking Points:**
  - Be completely transparent about what code-level testing revealed:
    - **What Worked:** Procedural terrain/rivers/coasts/mountains (`TC-01`–`TC-04`), 14-topology road & wall variant placement (`TC-05`/`TC-06` placement), `TabMenu` & UI click guard (`TC-07`).
    - **4 Honest Defects Caught by Audit:**
      1. `HexBuilder.cs:229` still needs runtime Farm–Field neighbor registration (`AddField()`).
      2. `HexBuilder.cs:262` calls `GetComponent<Building>()` without a null check when bulldozing Roads/Walls (NRE risk) and looks for `Farm` on the field tile instead of neighboring tiles.
      3. `Resource.cs:16–17` fires `onResourceChanged` before `amount = 0`.
      4. `HexMapGenerator.cs` uses a hardcoded `+ 1000` noise offset and leaves colliders on underground filler pillars.
  - **Key Lesson:** Auditing negative paths (like bulldozing non-buildings) and decoupling duplicated hex math *before* adding 10+ LVP buildings prevents technical debt from stalling ENT 4501.

### Slide 7 — From PoC to ENT 4501 LVP *(1:30)*
- **On Slide:** 5 Backward-Planned ENT 4501 Milestones (Jan–May 2027, provisional) + Remaining Competencies + Call to Action / Q&A.
- **Talking Points:**
  - Show how the MTEC 3501 PoC gives ENT 4501 a running head start on the hardest math (hex terrain & bitmask auto-tiling).
  - Walk through the 5 milestones:
    1. **M1 (Feb 15):** Fix all 4 PoC defects, extract `HexGridMath`, add seeded maps, RTS camera, and green/red `Hex_Preview` ghost.
    2. **M2 (Mar 15):** `BuildingDefinition` ScriptableObjects, cost deduction, and all 10 Phase 1–2 LVP buildings.
    3. **M3 (Apr 5):** 4-Season cycle, winter heating/food pressure, Win/Loss loop, and external playtesting.
    4. **M4 (Apr 26):** Balance tuning, CC0 audio/SFX, standalone Windows build, and verified Quick-Start Guide.
    5. **M5 (May 13):** ENT 4501 Final Jury Presentation.
  - Thank the panel and invite questions.

---

## Anticipated Jury Q&A Preparation

1. **Q: Why use third-party KayKit 3D models instead of modeling your own?**
   - *A:* KayKit Medieval Hexagon Pack is CC0 (public domain) and gives me 13+ consistent river/road/wall topologies immediately. My core professional contribution is game systems engineering—procedural generation, 6-bit rotational bitmasking, spatial architecture, and economic simulation—so using CC0 assets ensures I build a deep, playable system rather than spending a semester modeling road variants.
2. **Q: Why cut diplomacy, trade caravans, and warfare from ENT 4501?**
   - *A:* Precedents like *Banished* and *Frostpunk* prove that seasonal survival and spatial adjacency create deep tension on their own. Cutting Phase 3 into the North Star Vision guarantees a polished, playtested, complete game in 15 weeks rather than half-built combat AI.
3. **Q: Why does `HexBuilder` still have a bulldoze NRE and unwired Field–Farm check?**
   - *A:* Our Agile Sprint 1 code audit caught those exact defects right as we froze documentation for MTEC 3501. Rather than hiding them, we logged them as Milestone 1 blocking issues (`#T-01`–`#T-03`) with testable Acceptance Criteria so ENT 4501 begins with a clean refactor.

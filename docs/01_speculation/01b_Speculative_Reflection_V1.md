# Speculative Reflection — Version 1 (Assignment 1.2)

**Student:** Ethan Quigley (`equigs8`)  
**Course:** MTEC 3501 — Culmination Project Development (Fall 2026)  
**Assignment:** 1.2 — Speculative Reflection (Version 1)  
**Format:** Speculative Concept & User Experience Framing (Pre-Research Baseline)

---

## 1. Working Title & One-Sentence Concept

**Working Title:** **HexTileGame** *(Open-Map 3D Hex-Grid City Builder & Survival Strategy Game)*

**One-Sentence Concept:** **HexTileGame** is a 3D desktop city-building and survival strategy game for strategy fans in which players transform a procedurally generated medieval hexagonal island from a fragile wilderness camp into a resilient settlement through hub-and-spoke spatial placement, auto-connecting infrastructure, and seasonal resource management.

---

## 2. Experience Scenario

Seated at a Windows PC with mouse and keyboard, the player opens onto a sunlit, stylized 3D hexagonal island rising from ocean water in stepped plateaus, carved by winding downhill rivers and crowned by forested and rocky mountain peaks. Before clicking a single build button, the player reads the geography like a miniature tabletop diorama—identifying a flat grassland clearing bordered by a freshwater river and sheltered below a wooded ridge. Opening a parchment-styled tabbed build palette at the bottom of the screen, the player selects a Farmstead and places it onto a central grass hex; the wooden windmill immediately snaps to the tile's exact elevation and begins turning steadily in the breeze. Next, the player clicks surrounding river-adjacent tiles to lay down Crop Fields and connects them with roads that automatically curve, branch, and form clean intersections across neighboring hexes without manual rotation. As the settlement expands, the player raises defensive stone walls that snap together seamlessly and cycles key segments into fortified gates. Over the course of play, tactile spatial satisfaction—watching terrain, roads, walls, and working buildings interlock organically—gives way to mounting logistical tension as a growing population demands reliable food, clean water, and winter firewood before seasonal scarcity threatens the community's survival.

*(Word count: 211 words)*

---

## 3. Speculative Value Statement

Most medieval city builders fall into one of two saturated templates: sprawling square-grid spreadsheets where buildings can be stamped anywhere with minor stat tweaks, or hyper-complex 4X strategy epics that bury players under hours of menus before spatial geography feels meaningful. **HexTileGame** bridges those extremes by making six-neighbor hexagonal topology the engine of both immediate tactile play and deep survival strategy. Instead of isolated buildings ticking independently, every structure operates through a **Hub-and-Spoke** relationship—Farmsteads tending surrounding Crop Fields, Wells radiating water catchments, Lumber Mills anchored to Forest edges, and roads and walls reshaping dynamically as neighbors connect. Combined with multi-elevation procedural islands and harsh seasonal logistics, every single hex click becomes a visible, high-stakes spatial puzzle.

*(Word count: 126 words)*

---

## 4. Personal Grounding Statement

I have spent years studying how strategy games turn simple geometric rules into memorable decisions—from the district adjacency puzzles of hexagonal strategy maps to the unforgiving seasonal logistics of survival city builders. Through prior game-development and Unity coursework, I built a strong foundation in C# systems programming, 3D spatial math, and modular asset integration, and I began experimenting with a Unity 6 hexagonal grid prototype before this semester started. My long-term goal is to work as a game systems programmer and technical designer. Leading **HexTileGame** allows me to channel my strongest technical skills—procedural generation, bitwise auto-tiling, and event-driven simulation architecture—into a cohesive, portfolio-ready culmination project.

*(Word count: 115 words)*

---

## 5. Challenges & Unknowns

- **Technical — Hex Topology & Auto-Tiling:** How can 6-neighbor hexagonal adjacency (64 possible neighbor combinations per tile) be resolved cleanly in Unity 6 so procedural coasts, downhill rivers, player-built roads, and walls align seamlessly without authoring dozens of redundant 3D meshes?
- **Technical — Multi-Elevation Interaction:** How do we ensure screen-to-world physics raycasting reliably selects the top surface of stepped multi-elevation hex tiles without colliding with underground filler pillars or leaking mouse clicks through UI menus?
- **Experiential — Adjacency Legibility:** How can players immediately understand Hub-and-Spoke placement rules (such as Crop Fields requiring an adjacent Farmstead or gaining fertility bonuses next to Rivers) through visual cues and hover previews rather than memorizing text tutorials?
- **Experiential — Pacing & Survival Tension:** What resource production rates, building costs, and seasonal winter pressures create dramatic, fair survival tension inside a concise 10–15 minute play session rather than feeling either effortless or punishing?
- **Production — Scope Discipline (PoC vs. LVP vs. NSV):** As a solo developer across two semesters (MTEC 3501 and ENT 4501), where should the strict scope line be drawn so that core survival and production loops ship completely polished rather than collapsing under ambitious geopolitical and combat features?
- **Technical — Simulation Decoupling:** How should building costs, resource storage, and HUD counters be architected in C# so expanding from one resource (Food) to a full multi-resource economy does not tangle gameplay logic with UI components?

---

## 6. Version 2 Plan

1. **Run Structured Divergent & Critical Brainstorming (Weeks 2–3):** Stress-test the concept across all eight course brainstorming techniques—specifically using *Kill Your Idea*, *What If NOT…?*, and *Extreme Constraint*—to identify which features belong in the MTEC 3501 Proof of Concept, the ENT 4501 Least Viable Product, and the long-term North Star Vision.
2. **Eliminate Ambiguity via `Make It Specific` (Weeks 4–5):** Convert the speculative scenario into a concrete, placeholder-free operational specification defining exact player inputs, Unity 6 system processing steps, visual outputs, and at least one explicit make-or-break technical dependency.
3. **Ground Every Unknown in Precedent & Technical Research (Weeks 4–6):** Catalog targeted hex-grid math references, procedural noise literature, Unity architecture patterns, and solo-developed survival city-builder precedents in Zotero, tying each technical or design unknown directly to a concrete engineering test or architectural decision.
4. **Audit & Validate the Unity 6 Prototype Core (Weeks 6–11):** Run a structured test protocol against the live Unity 6 prototype (`HexMapGenerator`, `HexBuilder`, `Farm`/`Field`/`Resource`, `TabMenu`) to separate proven capabilities from unfinished wiring and convert every gap into prioritized ENT 4501 milestones.

---

## 7. Week 2 In-Class Oral Framing Notes (2–3 Minutes)

1. **What is the experience?** A 3D medieval hex-grid city builder and survival strategy game in Unity 6 where every tile placement interacts directly with its six hexagonal neighbors across a procedurally generated island.
2. **Who is it for?** Desktop strategy and city-builder players who enjoy tactile spatial puzzles (*Dorfromantik*, *Civilization VI*) paired with tense seasonal resource survival (*Banished*, *Frostpunk*).
3. **What does the participant do and feel?** The player surveys elevations, rivers, and coasts, places Hub-and-Spoke buildings (Farmsteads + Fields, Lumber Mills, Wells) and auto-connecting roads/walls from a parchment UI palette—feeling immediate tactile satisfaction from snapping geometry balanced by rising logistical pressure as their settlement grows.
4. **What are my top unknowns?** Handling 64 hex-neighbor combinations cleanly without mesh bloat, making Hub-and-Spoke placement rules visually self-evident without manuals, balancing seasonal survival pacing, and bounding solo-dev scope across MTEC 3501 and ENT 4501.
5. **What will I revise next?** Expand and stress-test the concept through all eight brainstorming techniques and mind-mapping, lock down a strict PoC / LVP / NSV scope boundary, and verify every technical assumption against precedent and engineering research.

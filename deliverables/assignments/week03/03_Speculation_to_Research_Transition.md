# Speculative Brainstorming Expansion — HexTileGame

**Student:** Ethan Quigley (`equigs8`)  
**Course:** MTEC 3501 — Weeks 2–3 (Assignments 2.1 & 03)  
**Working Title:** HexTileGame  
**Archival Filename Reference:** `Brainstorming_1_Quigley_Ethan` (archived in repository as `docs/01_speculation/03_Brainstorming_Expansion.md`)

---

## Assignment 2.1 — GitHub Discussions Project Snapshot

> **Ethan Quigley – Brainstorming for HexTileGame**
>
> **HexTileGame** is a single-player 3D open-map hexagonal-grid city builder and survival strategy game developed in Unity 6 (C# / URP). Players begin with a small band of settlers on a procedurally generated medieval island of stepped plateaus, coasts, downhill rivers, and mountains, expanding their settlement through **Hub-and-Spoke spatial adjacency** (such as Farmsteads tending up to six adjacent Crop Fields, Wells hydrating nearby Houses, and Lumber Mills harvesting bordering Forests) alongside auto-connecting roads and fortified walls. I chose this project because it combines my strongest engineering interests—procedural terrain algorithms, 6-bit rotational bitmask auto-tiling, and decoupled C# simulation systems—with the crisp spatial trade-offs of hexagonal strategy games and the logistical tension of survival city builders.
>
> - **Repository:** [github.com/equigs8/MTEC3501-equigs8-2026F](https://github.com/equigs8/MTEC3501-equigs8-2026F)
> - **Unity 6 Prototype:** [github.com/equigs8/HexTileGame](https://github.com/equigs8/HexTileGame)
> - **Full Concept Reference:** [HexTileGameDesignDoc.md](../../../HexTileGameDesignDoc.md)

---

## Part 1 — All Eight Brainstorming Techniques

### 1. What If…? (Speculative Expansion)

- What if the hex map were never static—rivers froze into passable ice roads in winter and flooded adjacent low-elevation crop fields during spring snowmelt?
- What if buildings were *not* permanent upgrades, and abandoning a depleted forest or mine left crumbling ruins that other structures had to build around or scavenge?
- What if every road tile actively changed local land value and pollution—so heavy ore carts past houses lowered morale while grain carts to a bakery raised it?
- What if players could never directly click to move villagers, and instead could only shape the landscape (roads, bridges, walls, hubs) to influence how autonomous settlers flow across hexes?
- What if elevation mattered for everything—windmills gaining double output on high hill hexes, wells failing on high dry plateaus, and cold winds freezing unprotected mountain settlements first?
- What if borders were drawn strictly by physical supply lines rather than arbitrary magical radius circles—meaning an outpost cut off from road supply turns neutral or starves?
- What if the game ran on a single continuous, seamless world map where your settlement's history remained visible in concentric rings from thatch huts at the center to stone walls on the frontier?

---

### 2. Rapid Ideation (Divergent Brainstorming — 10+ Variations)

1. **Cozy Hex Puzzle Builder (*Dorfromantik*-style):** No combat or survival pressure—purely placing medieval hex tiles to maximize Hub-and-Spoke adjacency combos for high scores.
2. **Harsh Winter Survival Settlement:** A small 20×20 frozen valley where every single hex must be optimized for firewood, food storage, and insulation to survive a 10-winter countdown.
3. **River-Trade Logistics Simulator:** A map dominated by branching river deltas where barges, bridges, and wharves form the entire economy.
4. **Fortress Siege Sandbox:** Focus exclusively on wall auto-tiling, elevation advantages, gatehouses, and repelling escalating bandit waves.
5. **Procedural Cartographer Tool:** A standalone Unity map generator where tabletop RPG game masters generate 3D medieval hex realms, paint roads/villages, and export overhead battlemaps.
6. **Turn-Based Micro-4X:** Every tile placement costs 1 action point per season, turning city-building into a crisp tactical board game.
7. **Ecological Rewilding Hex Sim:** Over-harvesting forest hexes triggers landslides and soil erosion that degrade neighboring crop yields until foresters replant them.
8. **Vertical Citadel Builder:** Build upward on stacked hex terraces where elevation pillars become multi-story defensive tiers.
9. **Asymmetric Nomadic Camp:** Instead of permanent capitals, players pack up their Farmstead/Hunting hubs each winter and migrate across hex biomes.
10. **Minimalist 5-Tile Micro-Economy:** A hyper-compressed strategy game played on only 19 hexes (a radius-2 ring) where every single placement decision is agonizing.

---

### 3. Yes, And… (Additive Collaboration)

- *Starting idea:* A Farmstead acts as a hub that harvests up to 6 adjacent Crop Field hexes.
  - **Yes, and** if one of those adjacent hexes is a River tile, the Farmstead gains a +25% irrigation fertility bonus.
  - **Yes, and** connecting the Farmstead to a Granary via auto-tiled Roads cuts spoilage in half by eliminating raw-field transport loss.
  - **Yes, and** upgrading the Farmstead's windmill animates faster when fully staffed with 6 active fields, giving instant diegetic visual feedback without opening a spreadsheet.
  - **Yes, and** during Autumn harvest, field meshes visibly shift from green sprouts to golden wheat before resetting after collection.
  - **Yes, and** surrounding a Farmstead with a defensive Wooden Palisade protects fields from wild beasts or raiders at the cost of occupying buildable adjacency slots.

---

### 4. Forced Juxtaposition (Conceptual Collision)

- **HexTileGame × Electrical Circuit Board:** Treat every hex hub as a circuit node—Farmsteads and Mines are generators, Roads are conductive traces, Warehouses are capacitors storing charge (resources), and Houses are loads that trip a "brownout" (famine/unrest) if demand exceeds network throughput.
- **HexTileGame × Musical Sequencer:** Every production building ticks on a rhythmic seasonal beat; fields harvest on beat 1, mills grind on beat 2, bakeries bake on beat 3, turning a healthy town into a synchronized visual and audio rhythm.
- **HexTileGame × Coral Reef Ecosystem (Random Word: *"Erosion"*):** Instead of infinite resource nodes, every resource hex slowly erodes when harvested—riverbanks shift, forests thin into plains, and quarries sink down one elevation level—forcing the settlement to adapt organically to the scars it leaves behind.
- **HexTileGame × Tabletop Miniatures Board Game:** Present the entire 20×20 hex island on a physical wooden table edge with parchment UI cards (`Paper UI System`), giving the game the tactile charm of a handcrafted wooden tabletop realm.

---

### 5. Kill Your Idea (Critical Stress Testing)

- **Functional Break:** This would break if 6-neighbor odd/even row hex bitmasks produce misaligned 60° rotations on rivers, coasts, roads, or walls—turning the centerpiece visual mechanic into broken floating geometry.
- **Functional Break:** This would break if clicking on elevated tiles hits underground pillar colliders or UI buttons leak clicks onto the 3D grid behind them.
- **Experiential Break:** This would break if the player places buildings and watches numbers tick up with no spatial tension, no resource costs, and no meaningful trade-offs—making it a passive toy rather than a strategy game.
- **Design / Interpretive Break:** This would break if Hub-and-Spoke adjacency rules (e.g., "Fields must touch a Farmstead") are hidden in code without hover previews, highlighted valid hexes, or error cues—leaving players confused about why a click did nothing.
- **Development / Proof Break:** This would break if I try to build Phase 1 (Survival), Phase 2 (Production Chains), *and* Phase 3 (Diplomacy, Trade Caravans, AI Rival Nations, and Sieges) inside a single academic year. Building rival AI nations and combat before the single-settlement economy works guarantees an unfinished, unplayable project.

---

### 6. What If NOT…? (Subtractive Speculation)

- **What if there were NO combat, NO armies, and NO rival nations?** What remains is a pure survival city builder where nature—terrain elevation, limited fertile river hexes, harsh winters, and supply logistics—is the sole antagonist. *Insight:* The game is still completely compelling without warfare!
- **What if there were NO numerical HUD counters at all?** Everything would have to be readable visually on the hexes: full granaries stacked with grain sacks, fast-spinning windmills, green vs. fallow fields, and smoky bloomeries. *Insight:* Even with a HUD, strong diegetic visual cues make the hex board dramatically easier to read.
- **What if there were NO free-form placement anywhere on the map?** What if every new tile had to connect directly to your existing road or claimed border network? *Insight:* Spatial connectivity rules create much sharper strategic decisions than unrestricted painting.
- **What if there were NO procedural map generation?** A single handcrafted map could teach mechanics predictably, whereas procedural generation adds replayability. *Insight:* A seeded generator gives both—a repeatable canonical demo seed *plus* infinite randomized maps.

---

### 7. Role-Shift Brainstorming (Perspective Change)

- **First-Time Player:** "I clicked the Field button and clicked on an empty grass hex, and either nothing happened or it placed without producing food. How am I supposed to know a Field needs to sit next to a Farm House? Also, how do I move the camera around the island, and how much Wood does this cost?"
- **Developer / Implementer:** "Right now `HexBuilder.cs` handles terrain painting, roads, walls, wall variant cycling, and building placement in one 523-line script, and `HexMapGenerator.cs` duplicates the exact same `evenRowOffsets` / `oddRowOffsets` neighbor helper. If we add 15 more building types, save/load, and resource costs without refactoring shared hex math and modularizing placement validation, every new feature will risk breaking bulldozing or bitmask updates."
- **Skeptical Juror / Gatekeeper:** "This looks great visually with KayKit medieval hex tiles, and the bitmask road/wall auto-tiling is genuinely clever. But your design doc promises trade caravans, diplomacy, and medieval sieges—how much of that is real vs. wishful thinking? Show me what your PoC actually proves *today* and prove your ENT 4501 LVP is realistically scoped for one developer."
- **The Hex Grid System Itself:** "I don't know what 'a thriving medieval village' is. I only know `Vector3Int` coordinates, 6-bit integer masks (`0..63`), `bool isOccupied`, and `UnityEvent` callbacks. Every high-level design rule—like river fertility bonuses or wall fortresses—must compile down to a clean neighbor query or state transition."

---

### 8. Extreme Constraint (Compression)

- **Constraint 1 — Only 3 Buildings Allowed:** Farmstead, Crop Field, and Road. *What survives?* The exact core loop of the game: survey fertile terrain, place a Farmstead hub, surround it with Fields, and link tiles with auto-connecting Roads to feed a settlement.
- **Constraint 2 — 10-Minute Playable Session Limit:** A player must experience map survey → expansion → first winter survival crisis → victory or collapse within 10 minutes. *What survives?* Tight starting map (20×20), fast crop growth ticks, immediate readability, and zero slow early-game filler.
- **Constraint 3 — Single Developer, One Semester (ENT 4501):** Zero custom 3D modeling from scratch; lean on CC0 KayKit hex assets and Paper UI so 100% of engineering time goes into C# architecture, adjacency mechanics, survival economy, audio/visual feedback, and playtesting.

---

## Part 2 — Preliminary Evaluation & Emerging Themes

### What Themes or Questions Emerged?
1. **Hub-and-Spoke Adjacency Is the Core Identity:** Across *Yes, And…*, *Forced Juxtaposition*, and *Extreme Constraint*, the strongest mechanic is never generic resource accumulation—it is spatial synergy between a central hub tile and its 6 surrounding hexes (Farmstead + Fields + River bonus; Lumber Mill + Forests; Well + Houses).
2. **Scope Compression Saves the Project:** *Kill Your Idea*, *What If NOT…?*, and *Role-Shift (Skeptical Juror)* all converged on the same conclusion: Phase 3 geopolitics (rival nations, trade caravans, sieges) belongs in the **North Star Vision**, whereas **ENT 4501 (LVP)** should focus relentlessly on making **Phase 1 (Survival) + Phase 2 (Production Chains)** deep, tactile, and complete.
3. **Visual Affordance Matters as Much as Math:** Even when hex bitmasking works under the hood, players need clear placement previews, valid-tile highlights, and diegetic cues (like rotating windmills and crop growth stages) to feel cause and effect.

### What Surprised Me?
Removing combat and diplomacy via *What If NOT…?* did not weaken the concept—it sharpened it. Realizing that the existing Unity prototype already has a strong technical backbone (6-bit rotational bitmasking for coasts, rivers, roads, and walls) while still missing key glue logic (wiring `Field` to adjacent `Farm` in `HexBuilder.cs`, enforcing building costs, and preventing bulldoze null errors) gave me an immediately actionable engineering roadmap.

### What Feels Unclear or Under-Researched?
- Best practices for hexagonal coordinate architecture in Unity (offset vs. axial/cube coordinates for multi-ring queries like 2-hex Marketplaces or 3-hex Watchtowers).
- Balance curves and feedback loops in survival city builders (*Banished*, *Frostpunk*) so winter scarcity feels tense rather than unfair.
- Visual UX patterns for communicating tile adjacency rules before the player clicks.

---

## Part 3 — Zotero Setup Confirmation

- **Zotero Account & Desktop Client:** Installed Zotero Desktop and the Zotero Browser Connector for Chrome/Edge with cloud sync enabled.
- **Course Shared Library Membership:** Joined the shared **MTEC 3501 Zotero Group Library** ([https://www.zotero.org/groups/5864194/mtec-3501](https://www.zotero.org/groups/5864194/mtec-3501)).
- **Personal Sub-Collection Path:** `MTEC 3501 → Students → MTEC3501-QuigleyEthan`.
- **Repository BibTeX Archive & Research Log:** All curated references (Technical, Precedent, Inspirational, and Resource categories with standardized research-type tags and item annotations) are archived in importable BibTeX format at [`docs/02_research/mtec3501_references.bib`](../../../docs/02_research/mtec3501_references.bib) and documented with full annotations in [`docs/02_research/research_bibliography.md`](../../../docs/02_research/research_bibliography.md).
- **Initial Next Project Task Recorded (Assignment 2.2):** Audit `HexMapGenerator.cs` and `HexBuilder.cs` hex-neighbor offset tables against Amit Patel's *Red Blob Games* reference and verify every bitmask rotation across rivers, coasts, roads, and walls.

---

## Part 4 — Initial Inspirational Research

### 1. *Sid Meier's Civilization VI* (Firaxis Games, 2016)
- **What resonates:** The "unstacking cities" district adjacency mechanic—where placing a Campus next to Mountains or a Commercial Hub next to a River permanently turns map geography into a strategic puzzle.
- **Experience / problem addressed:** Makes terrain generation meaningful from Turn 1 instead of merely decorative wallpaper.
- **Assumptions revealed:** I value clear, readable hex rules where geography directly dictates optimal layout.
- **Translate vs. Leave Behind:** *Translate* clear hex adjacency bonuses and district/hub synergies; *leave behind* sprawling 4X tech trees, diplomacy menus, and multi-hour turn-based pacing for the LVP.

### 2. *Dorfromantik* (Toukana Interactive, 2022)
- **What resonates:** Tactile, low-poly stylized 3D hex tiles snapping together effortlessly with seamless edge matching (rivers, forests, villages, tracks) and warm diorama visuals.
- **Experience / problem addressed:** Delivers immediate kinesthetic joy and visual legibility from every single tile placement.
- **Assumptions revealed:** Players stay engaged when every click produces an immediately satisfying visual and topological transformation.
- **Translate vs. Leave Behind:** *Translate* the clean stylized 3D diorama aesthetic and seamless hex edge auto-tiling; *leave behind* deck-drawn tile randomness in favor of deliberate player-chosen buildings and survival management.

### 3. *Banished* (Shining Rock Software, 2014) & *Frostpunk* (11 bit studios, 2018)
- **What resonates:** Unforgiving seasonal survival pressure—food spoilage, firewood depletion during harsh winters, and cascading failures when expansion outpaces logistics.
- **Experience / problem addressed:** Creates authentic drama and stakes without requiring military enemies or combat AI.
- **Assumptions revealed:** I want growth to feel earned and precarious rather than an infinite upward spreadsheet.
- **Translate vs. Leave Behind:** *Translate* Tier-1 survival needs (Food, Water, Shelter, Firewood) and seasonal harvest/winter cycles into the ENT 4501 LVP; *leave behind* heavy narrative lawbooks (*Frostpunk*) and individual citizen pathfinding micromanagement (*Banished*) to keep simulation complexity manageable on a hex grid.

### 4. *Foundation* (Polymorph Games, 2019/2025) & *Timberborn* (Mechanistry, 2021)
- **What resonates:** Organic medieval settlement growth paired with clear resource supply chains (Logs → Planks → Timber Houses; Wheat → Flour → Bread) and terrain/water-driven farming fertility.
- **Experience / problem addressed:** Bridges cozy medieval world-building with concrete industrial logistics.
- **Translate vs. Leave Behind:** *Translate* two-step raw-to-refined supply chains and river-based fertility zones; *leave behind* gridless organic painting (our hexagonal grid is central to spatial clarity).

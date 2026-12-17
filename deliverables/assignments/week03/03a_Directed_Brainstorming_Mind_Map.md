# Directed Brainstorming & Working Mind Map (Activity 03a)

**Student:** Ethan Quigley (`equigs8`)  
**Course:** MTEC 3501 — Week 3 (Activity 03a: Expanding the Possibility Space)  
**Mind Map Title:** `MTEC 3501 — Ethan Quigley — Culmination Project Mind Map`  
**Visual Asset Fallback:** [`assets/diagrams/working_mind_map.svg`](../../../assets/diagrams/working_mind_map.svg)

---

## 1. Working Mind Map (Expanded Possibility Space)

Per Activity 03a, this working mind map preserves the initial project branches alongside directed expansions generated using the 12-Card Brainstorming Deck, with **no brainstorming material deleted** and all open uncertainties routed into the required **`Questions / Unknowns`** branch.

![HexTileGame Working Mind Map](../../../assets/diagrams/working_mind_map.svg)

### Structured Mermaid Representation

```mermaid
mindmap
  root((HexTileGame<br/>3D Medieval Hex<br/>City Builder))
    What Is It?
      Open-map 3D hex strategy
      Hub-and-Spoke adjacency
      Survival city builder
      Unity 6 + C# + URP
    People / Experience
      Tabletop diorama feel
      Tactile tile snapping
      Seasonal survival pressure
      Visual spatial legibility
      CARD: Change Audience -> Casual cozy puzzle mode vs hardcore survival
      CARD: Swap Medium -> Tabletop boardgame / physical hex tiles feel
    Technology / Media
      Perlin 4-pass elevation & rivers
      6-bit rotational bitmasking
      Unity Grid pointy-top odd-row
      KayKit CC0 3D hex pack
      Paper UI System v1.1
      CARD: Remove Tech -> Paper prototype hex cards prove adjacency fun first
    Geography & Mechanics
      Stepped plateaus & coasts
      Downhill momentum rivers
      3-tier altitude mountains
      Auto-tiling roads 14 shapes
      Walls Default/Inside/Gate
      CARD: Forced Juxtaposition "Erosion" -> Harvesting reshapes terrain
      CARD: Invert It -> Nature/seasons as antagonist instead of armies
    Scope & Evolution
      PoC: Terrain + Bitmask + Farm/Field HUD
      LVP: Phase 1 Survival + Phase 2 Chains + 4 Seasons
      NSV: Outposts, Caravans, Rival Nations, Sieges
      CARD: Extreme It -> 19-hex micro-island or 10-minute winter blitz
    Questions / Unknowns
      How to make Hub-and-Spoke rules obvious without text manuals?
      Offset vs Cube coordinates for 2-3 hex radius auras?
      Do underground filler colliders hurt 30x30 raycasts/FPS?
      What winter firewood & food curves feel tense but fair?
      How to prevent Bulldoze NREs across mixed tile types?
      Does the game stay compelling with zero military combat?
      What makes a solo ENT 4501 LVP ship cleanly in 15 weeks?
```

---

## 2. Directed Brainstorming Card Operations Log (12-Card Deck)

| Card # | Brainstorming Card | Prompt Applied to HexTileGame | Expansion Added (Nothing Deleted) | New Question Routed to `Questions / Unknowns` |
|---|---|---|---|---|
| **1** | **YES, AND…** | Farmstead tends 6 adjacent Fields… | …AND bordering a River adds +25% irrigation fertility; connecting via auto-tiled Roads cuts spoilage; spinning windmill speed signals active production. | How do we visualize active adjacency bonuses on hover before the player clicks? |
| **2** | **WHAT IF…?** | Static map hydrology… | What if rivers freeze into passable winter ice roads and flood low-elevation fields in spring snowmelt? | Should seasonal lighting/visual shifts be prioritized over dynamic mesh flooding for the LVP? |
| **3** | **WHAT IF NOT?** | Geopolitical warfare & diplomacy… | Remove combat, armies, and rival nations completely—focus purely on survival logistics, terrain optimization, and winter scarcity. | Does the core loop remain emotionally engaging across 15 minutes with zero combat? |
| **4** | **INVERT IT** | Player conquers nature → Nature tests the settlement | Instead of aggressive expansion across enemy borders, every new hex you build increases logistical vulnerability during Winter. | What balancing curve turns over-expansion into a readable survival trap rather than unfair punishment? |
| **5** | **CHANGE PERSPECTIVE** | View from First-Time Player & Skeptical Juror | First-time player asks why clicking a Field on open grass does nothing; Skeptical Juror asks what is proven *today* vs. aspirational NSV. | How can green/red ghost hover previews explain placement rules in under 2 seconds? |
| **6** | **EXTREME IT** | Compress session & map size | Playable in 10 minutes on a tight 20×20 island where every single fertile river hex is contested by competing building needs (Farm vs. Wharf vs. Clay Pit). | What is the ideal map size (20×20 vs. 30×30) for tight decisions without scrolling tedium? |
| **7** | **FORCED JUXTAPOSITION** | Random Word: **"Erosion"** | Harvested forests thin into plains, quarries lower elevation terraces, and unmaintained roads weather back into grass—leaving visible ecological scars. | Could dynamic tile state changes reuse `HexBuilder`'s existing terrain-swapping logic? |
| **8** | **CHANGE THE CONTEXT** | Standalone Tabletop Cartographer | Reimagine the procedural map + road/wall painter as an interactive diorama/battlemap creator for tabletop RPG groups. | Should the LVP include a "Free-Build / Sandbox" toggle alongside Survival Mode? |
| **9** | **CHANGE THE AUDIENCE** | Cozy Strategy Players vs. Hardcore Survivalists | Offer clear visual feedback and forgiving Autumn warnings so cozy *Dorfromantik* fans can learn organically while *Banished* fans optimize winter survival. | How do we surface net production/consumption rates clearly without cluttering the Paper UI? |
| **10** | **BREAK IT** | Stress-test failure modes | Break raycasting on stacked elevations; break bulldozing on non-building tiles (Roads/Walls); break solo-dev schedule by adding AI nations too early. | Which current PoC scripts hide unhandled edge cases when players click unexpected combinations? |
| **11** | **REMOVE THE TECHNOLOGY** | No Unity 6 engine | Playtest the Hub-and-Spoke economy using printed paper hexagons and resource tokens to verify whether adjacency math is fun before writing C# production code. | Does the mathematical balance of Farm/Field/Well/Lumber ratios hold up on paper? |
| **12** | **SWAP THE MEDIUM** | Physical Board Game / Wooden Diorama | Frame the 3D hex island visually like a handcrafted tabletop miniature realm paired with parchment UI cards (`Paper UI System`). | How can lighting, elevation silhouettes, and UI framing strengthen the tactile tabletop aesthetic? |

---

## 3. Part 3 — Stop and Observe Reflection

Comparing the initial project concept against the expanded working mind map reveals five structural patterns:

1. **What Appeared & Expanded Most:** Two clusters grew disproportionately—**Spatial Adjacency Legibility** (ghost hover previews, diegetic windmills, visual yield cues) and **Survival-First Scope Compression** (*Invert It* and *What If NOT?*). Both point directly to what makes **HexTileGame** distinctive without requiring sprawling 4X systems.
2. **What Repeated Across Independent Cards:** Three different operations (*What If NOT?*, *Break It*, and *Change Perspective*) independently flagged the exact same risk: trying to implement Phase 3 geopolitics, AI nations, and sieges in a single solo-developer academic year will break the project.
3. **What Contradicted Earlier Assumptions:** My initial Game Design Document assumed rival nations and warfare were necessary for late-game drama. *What If NOT?* and *Invert It* contradicted that assumption—demonstrating that **geography + Hub-and-Spoke spatial scarcity + 4-season winter logistics** create complete, self-contained tension on their own.
4. **What Connected Unexpectedly:** *Swap the Medium* (wooden tabletop diorama) connected cleanly with the existing *KayKit* low-poly hex models and *Humble Gift Paper UI* parchment menus—confirming the visual direction already emerging in the Unity prototype.
5. **New Questions That Directly Guided Research:** The expanded `Questions / Unknowns` branch transitioned directly into Weeks 4–6 research: investigating Amit Patel's hex coordinate systems (offset vs. cube for multi-hex auras), Ken Perlin's noise distribution for mountain tiers, *Banished*/*Frostpunk* solo-dev survival pacing, and Unity 6 collider/raycast hygiene.

---

## 4. Activity 03a Verification Checklist

- [x] Initial concept branches preserved alongside directed expansions (no brainstorming material deleted)
- [x] Visual mind map asset (`assets/diagrams/working_mind_map.svg`) and structured Mermaid map recorded in repository and linked from `README.md`
- [x] All 12 Brainstorming Deck operations applied and logged (including Forced Juxtaposition with random word *"Erosion"*)
- [x] Required **`Questions / Unknowns`** branch populated with concrete open questions
- [x] Part 3 Stop-and-Observe reflection completed
- [ ] *Manual External Action (if still open on class Discussions):* Confirm mind map & repository links are posted to the class GitHub Discussion thread and ensure asynchronous peer replies are recorded on classmates' threads.

# 01 Initial Project Speculation

This document records project thinking during Week 1 after completing the course videos and positioning activities. It captures the initial conceptual foundation of **HexTileGame** and how the MTEC 3501 frameworks shape its development.

---

## 1 Initial Project Concept

### 1.1 Working Title

**HexTileGame** *(Open-Map Hex-Grid City Builder & Survival Strategy Game)*

### 1.2 Current Concept

I am designing and building a 3D open-map, hex-grid city builder and survival strategy game developed in Unity 6 (C# / URP). Players begin with a fragile band of settlers on a procedurally generated wilderness hex map composed of distinct biomes, elevations, coastlines, rivers, and mountains. Using a "Hub-and-Spoke" spatial placement model—where central buildings such as Farmsteads, Lumber Mills, Wells, and Marketplaces interact with surrounding hex tiles—players expand their settlement through resource production chains, seasonal survival challenges, infrastructure networks (auto-connecting roads and fortifications), and eventually regional geopolitics.

### 1.3 Participant Experience

A player sits at a desktop computer looking down over a stylized 3D medieval hexagonal landscape featuring raised plateaus, winding rivers, coasts, and forested mountains. Using mouse clicks and a parchment-styled categorized build menu, the player surveys local geography, chooses fertile river-adjacent tiles to place a Farmstead and surrounding Crop Fields, lays roads that snap seamlessly into intersections and curves, and constructs defensive walls with customizable gates. Over time, the player feels a balance of tactile spatial satisfaction—watching roads, walls, and animated windmills come to life on the hex grid—and mounting logistical tension as expanding population demands reliable food, water, firewood, and tools across changing terrain.

### 1.4 Early Unknowns

- How can 6-neighbor hex adjacency (64 possible neighbor combinations) be handled cleanly in Unity so procedural coasts, rivers, player-built roads, and walls connect seamlessly without authoring dozens of redundant 3D meshes?
- What is the right scope boundary between an achievable MTEC 3501 Proof of Concept, a complete ENT 4501 Least Viable Product, and the full long-term geopolitical North Star Vision?
- How do we make "Hub-and-Spoke" placement rules (such as Crop Fields needing to border a Farmstead) immediately legible through visual feedback rather than forcing the player to memorize text instructions?
- How should resource production, building costs, and population needs be modeled in C# so the economy remains balanced and scalable without tightly coupling UI and simulation logic?

---

## 2 SRDMPA: The Architecture of Practice

### 2.1 Video Response

The SRDMPA framework (**Speculate → Research → Design → Make/Produce → Present/Publish → Assess**) directly challenges my natural instinct as a programmer to jump immediately into Unity and write scripts before defining player experience or system boundaries. In my early exploration of this game, a make-first mindset produced working procedural map generation and auto-tiling code, yet left core questions about gameplay loop, scope limits, and user legibility undocumented. Treating SRDMPA as an iterative cycle rather than a one-way checklist reframes coding prototypes as targeted experiments that must feed back into research, design documentation, and honest assessment.

---

## 3 Complex Creative Systems

### 3.1 Video Response

Distinguishing among a **North Star Vision (NSV)**, **Least Viable Product (LVP)**, and **Proof of Concept (PoC)** solves the biggest risk of city-builder projects: uncontrollable feature creep. My full vision includes three escalating eras—survival camp, industrial town, and sovereign nation with trade caravans and sieges—which clearly belongs at the NSV scale. Separating the **MTEC 3501 PoC** (proving procedural hex generation, rotational bitmask auto-tiling, interactive placement, and a basic hub-and-spoke Farm/Field resource loop in Unity 6) from the **ENT 4501 LVP** (a self-contained single-map survival city builder with a complete economy, seasons, and win/loss pressure) gives me realistic, testable targets for each semester.

---

## 4 Project Positioning

### 4.1 Content and System

- **Content:** The strategic, spatial, and survival experience of guiding a fledgling medieval settlement across an untamed hexagonal wilderness—communicating how geography, adjacency, logistics, and scarcity shape human communities.
- **System:** A Unity 6 (`6000.4.6f1`, URP) desktop application built in C# using Unity's pointy-top odd-row `Grid` component, multi-pass Perlin-noise and downhill river terrain generation (`HexMapGenerator`), raycast tile placement with 6-bit rotational bitmask auto-tiling (`HexBuilder`), modular low-poly 3D hex assets (KayKit Medieval Hexagon Pack), and an event-driven UI/resource architecture (`Resource`, `UnityEvent`, `TabMenu`, TextMesh Pro).

### 4.2 Professional Contribution

The core professional work I want evaluated is my **game systems engineering, procedural generation algorithms, spatial grid architecture, and game design**: specifically, the C# architecture for multi-pass hex terrain/river carving, 6-bit rotational bitmask auto-tiling for roads/walls/rivers/coasts, hub-and-spoke adjacency logic, and decoupled event-driven economy/UI systems. Third-party 3D models (`KayKit Medieval Hexagon Pack 1.0 EXTRA`, CC0) and UI skins (`Humble Gift - Paper UI System v1.1`) are intentionally used as acquired, properly licensed visual assets so my engineering effort stays focused on gameplay systems and technical polish rather than modeling every prop from scratch.

### 4.3 Project Type Response

This project is primarily an **interactive game / software systems prototype**, with a secondary dimension as a **procedural world-generation technical tool**. It fits a hybrid game-design and systems-engineering project type because its success depends equally on two disciplines: robust spatial algorithms (hex math, bitmasking, procedural hydrology, clean C# state management) and legible, compelling player-facing design (resource loops, spatial adjacency puzzles, and UI feedback).

### 4.4 Project Origin Response

This project grew out of my long-standing interest in strategy and city-building games—particularly how hexagonal strategy maps (*Civilization*, *Dorfromantik*) create crisp spatial trade-offs while survival builders (*Banished*, *Frostpunk*) create memorable tension around logistics and weather. Prior coursework in game asset development and Unity programming gave me the confidence to begin experimenting with a 3D hex-tile Unity prototype (`HexTileGame`) before the semester began. Selecting it for MTEC 3501 and ENT 4501 lets me transform an early technical sandbox into a rigorously researched, architected, and portfolio-ready culmination project.

---

## 5 Week 1 Checkpoint

- [x] I completed the Initial Project Concept section.
- [x] I completed the SRDMPA response.
- [x] I completed the Complex Creative Systems response.
- [x] I completed the Project Positioning section.
- [x] I committed and pushed this document to my repository.

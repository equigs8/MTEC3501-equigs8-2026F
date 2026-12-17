# System Architecture, Mediation Pathways & Process Diagrams — HexTileGame

**Student:** Ethan Quigley (`equigs8`)  
**Course:** MTEC 3501 — Culmination Project Development (Fall 2026)  
**Prototype Reference:** Unity 6 (`6000.4.6f1`, URP 17.4.0) — `HexTileGame/Assets/Scripts/`

---

## 1. Mediation Pathway & Player Journey

This diagram maps how player intent is mediated through UI controls, Unity's spatial grid and physics raycaster, C# simulation logic, and visual 3D/HUD feedback:

![HexTileGame Mediation Pathway](../../../assets/diagrams/mediation_pathway.svg)

```mermaid
flowchart LR
    subgraph Player["Player / Participant"]
        Intent["Strategic Intent<br/>(Survey map, plan hub-and-spoke layout)"]
        Action["Mouse & Keyboard Input<br/>(Select tab/building, click hex, cycle wall, bulldoze)"]
        Perception["Spatial & Economic Perception<br/>(See 3D topology, windmill animation, Food HUD)"]
    end

    subgraph UILayer["UI & Input Mediation (uGUI + EventSystem)"]
        Palette["TabMenu.cs<br/>(ToggleGroup + CanvasGroup pages)"]
        ClickGuard["EventSystem.IsPointerOverGameObject()<br/>(Blocks UI click-through)"]
        HUD["ResourceAmountText.cs<br/>(TMP Counter via UnityEvent)"]
    end

    subgraph Engine["Unity 6 Spatial & Simulation Layer"]
        Ray["Camera.ScreenPointToRay + Physics.Raycast<br/>(groundLayer → TileData + Grid.WorldToCell)"]
        Builder["HexBuilder.cs<br/>(Validate occupancy/type, spawn prefab,<br/>6-bit rotational auto-tiling)"]
        World["HexMapGenerator.cs<br/>(Perlin elevation, coasts, rivers, mountains)"]
        Sim["Hub-and-Spoke Economy<br/>(Farm.cs + Field.cs → Resource.cs / Food.cs)"]
    end

    subgraph Output["3D Visual & Diegetic Output (URP)"]
        Mesh["KayKit 3D Hex Meshes<br/>(Auto-tiled Roads/Walls/Rivers/Coasts)"]
        Anim["FarmHouseAnimation.cs<br/>(Rotating Windmill Feedback)"]
    end

    Intent --> Action
    Action --> Palette
    Palette -->|SelectTileFromMenu / SelectBulldozer| Builder
    Action --> ClickGuard
    ClickGuard -->|World Click| Ray
    World -.->|Provides Terrain Colliders & Elevation| Ray
    Ray --> Builder
    Builder --> Mesh
    Builder -.->|ENT 4501: Link Adjacent Farm/Field| Sim
    Sim -->|onResourceChanged UnityEvent| HUD
    Sim --> Anim
    Mesh --> Perception
    Anim --> Perception
    HUD --> Perception
    Perception --> Intent
```

---

## 2. Unity 6 C# System Architecture (Implemented PoC vs. Planned LVP Refactor)

This class and module diagram reflects the exact scripts present in `HexTileGame/Assets/Scripts/` and `Assets/Editor/` as of commit `28e3a49`, alongside the planned ENT 4501 modular extensions:

![HexTileGame System Architecture and 6-Bit Bitmask](../../../assets/diagrams/system_architecture_and_bitmask.svg)

```mermaid
classDiagram
    class HexMapGeneratorEditor {
        +OnInspectorGUI()
        <<CustomEditor>>
    }

    class HexMapGenerator {
        +int mapWidth = 20
        +int mapHeight = 20
        +float noiseScale = 0.1f
        +float waterThreshold = 0.3f
        +float mountainThreshold = 0.8f
        +int maxElevation = 3
        +int numberOfRivers = 3
        +Grid hexGrid
        -Dictionary~Vector3Int, CellData~ mapData
        -Dictionary~int, RiverTile~ canonicalRiverPrefabs
        -Dictionary~int, CoastTile~ canonicalCoastPrefabs
        +GenerateMap()
        +ClearMap()
        -GenerateRiverPath()
        -SpawnWorld()
        -CalculateRiverMask(Vector3Int) int
        -CalculateCoastMask(Vector3Int) int
        -GetRiverPrefabAndRotation(int)
        -GetCoastPrefabAndRotation(int)
    }

    class CellData {
        +Vector3Int gridPosition
        +int elevation
        +float rawNoise
        +bool isWater
        +bool isCoast
        +bool isRiver
        +bool isMountain
    }

    class HexBuilder {
        +Grid hexGrid
        +LayerMask groundLayer
        +float yOffset = 1.0f
        -Dictionary~Vector3Int, GameObject~ builtTiles
        -Dictionary~Vector3Int, WallVariant~ wallOverrides
        -Dictionary~int, RoadTile~ canonicalPrefabs
        -Dictionary~int, WallTile~ canonicalWallPrefabs
        +SelectTileFromMenu(GameObject)
        +SelectBulldozer()
        -AttemptPlacement(Vector3Int, TileData)
        -AttemptBulldoze(Vector3Int, TileData)
        -UpdateRoadConnections(Vector3Int)
        -UpdateWallConnections(Vector3Int)
        -CycleWallVariant(Vector3Int)
    }

    class TileData {
        +TileType tileType
        +Mesh[] meshes
        +float heightCorrection
        +bool isOccupied
        +GameObject occupyingObject
    }

    class Building {
        +int goldCost
        +int woodCost
        +int foodCost
        +int populationCost
        +BuildingType buildingType
        +Mesh[] visuals
    }

    class Farm {
        +List~Field~ fields
        +Resource foodResource
        +AddField(Field)
        +RemoveField(Field)
        -GetFoodResource()
    }

    class Field {
        +float growthTime
        +float currentGrowthTime
        +bool isGrown
    }

    class Resource {
        +string resourceName
        -int amount
        +UnityEvent onResourceChanged
        +AddAmount(int)
        +RemoveAmount(int)
        +SetAmount(int)
        +GetAmount() int
    }

    class Food {
    }

    class ResourceAmountText {
        -Resource resource
        -TextMeshProUGUI textField
        -UpdateText()
    }

    class TabMenu {
        -int pageIndex
        -ToggleGroup toggleGroup
        -List~Toggle~ tabs
        -List~CanvasGroup~ pages
        +UnityEvent~int~ OnPageIndexChanged
        +JumpToPage(int)
    }

    class FarmHouseAnimation {
        +GameObject windmill
        +int rotationSpeed
    }

    HexMapGeneratorEditor ..> HexMapGenerator : Clear & Regenerate
    HexMapGenerator *-- CellData : generates 20x20 grid
    HexMapGenerator ..> TileData : instantiates terrain prefabs
    TabMenu ..> HexBuilder : UI Button -> SelectTileFromMenu
    HexBuilder ..> TileData : reads/updates occupancy
    HexBuilder ..> Building : inspects BuildingType
    Farm o-- Field : harvests grown fields
    Farm ..> Resource : AddAmount(1)
    Food --|> Resource : inherits
    ResourceAmountText ..> Resource : listens to onResourceChanged
```

### Key Algorithmic Pattern: 6-Bit Rotational Bitmask Auto-Tiling
Used identically across **Rivers**, **Coasts**, **Roads (14 canonical topologies)**, and **Walls (4 base shapes + 3 `WallVariant` overrides)**:
1. Query the 6 neighbors of `cellIndex` using `evenRowOffsets` or `oddRowOffsets` (depending on `Mathf.Abs(cellIndex.y) % 2 == 0`).
2. Set bit `i` (`mask += 1 << i`) whenever neighbor `i` shares the target connection tag/flag (`Road`, `Wall`, `isRiver || isWater`, or sea-level `isWater`).
3. Rotate the 6-bit mask right up to 6 times (`firstBit = currentMask & 1; currentMask = (currentMask >> 1) | (firstBit << 5);`), testing each rotation against the canonical dictionary.
4. When matched on iteration `i`, spawn the canonical prefab rotated by `(i * 60f) + prefab.yRotationOffset`.

---

## 3. Production Process & Breakpoint Decomposition Flowchart (Week 6 Part III)

This flowchart maps sequential build stages, research inputs, resolved PoC breakpoints, and remaining ENT 4501 dependencies:

```mermaid
flowchart TD
    R1["Research: Patel Hex Math [T1]<br/>& KayKit CC0 Assets [R1]"] --> S1["1. Pointy-Top Hex Grid Setup<br/>(HexGridGenerator → Unity Grid)"]
    R2["Research: Perlin Noise [T4]<br/>& Timberborn Hydrology [I2]"] --> S2["2. Multi-Pass Terrain Generator<br/>(Elevation + Coasts + Downhill Rivers + 3-Tier Mountains)"]
    S1 --> S2

    S2 --> BP1{"Resolved Breakpoint:<br/>64 Neighbor States?"}
    BP1 -->|6-Bit Rotational Mask| S3["3. Interactive HexBuilder<br/>(14-Topology Roads + Wall Variants + Bulldoze)"]

    R3["Research: Nystrom Observer [T5]<br/>& Civ VI Adjacency [P1]"] --> S4["4. Economy & UI Foundation<br/>(Resource UnityEvent + TabMenu + Farm/Field)"]
    S3 --> S4

    S4 --> POC["MTEC 3501 PoC Milestone<br/>(Demonstrable Unity 6 Prototype + Code Audit)"]

    POC --> FIX["5. ENT 4501 Sprint 1: PoC Defect Fixes<br/>- Wire Field↔Farm adjacency in HexBuilder<br/>- Null-safe Bulldoze & Resource.Start() fix<br/>- Seeded maps & strip filler colliders"]

    R4["Research: Dorfromantik UX [P2]<br/>& Unity Input System [T3]"] --> UX["6. Camera Controller &<br/>Ghost Tile Adjacency Preview"]
    FIX --> UX

    R5["Research: Banished / Frostpunk [P3][P4]"] --> ECON["7. Full Phase 1–2 Economy<br/>(Cost Deduction, Wood/Stone/Water/Pop,<br/>Lumber Mill, Well, Housing, Granary)"]
    UX --> ECON

    ECON --> SEAS["8. Seasonal Survival Loop<br/>(4 Seasons, Winter Heating/Food Pressure,<br/>Win/Loss States & HUD Rates)"]
    SEAS --> TEST["9. External Playtesting & Balance<br/>(5+ Testers, Bug Fixes, Audio, Build)"]
    TEST --> LVP["ENT 4501 Final LVP Presentation"]
```

---

## 4. End-to-End Development Roadmap (MTEC 3501 → ENT 4501)

```mermaid
gantt
    title HexTileGame Roadmap — MTEC 3501 (PoC) to ENT 4501 (LVP)
    dateFormat YYYY-MM-DD
    axisFormat %b %Y

    section Pre-Semester & MTEC 3501 PoC
    Unity 6 Grid, Terrain, Rivers & Mountains      :done, poc1, 2026-05-07, 2026-06-03
    Road/Wall Auto-Tiling, Farm/Field & Paper UI   :done, poc2, 2026-05-31, 2026-06-08
    Speculation, Brainstorming & Make It Specific  :done, m1,   2026-09-03, 2026-10-01
    Research Consolidation, Proposal & Diagrams    :done, m2,   2026-09-24, 2026-10-29
    PoC Audit, Agile Sprint 1 & LVP Design Doc     :done, m3,   2026-11-05, 2026-12-03
    Final Presentation Prep & Repo Freeze          :active, m4, 2026-12-03, 2026-12-17

    section ENT 4501 LVP (Provisional Spring 2027)
    M1: PoC Fixes, HexMath Refactor & Camera/Ghost :lvp1, 2027-01-25, 2027-02-15
    M2: Resource Costs, Tier 1-2 Buildings & Hubs  :lvp2, after lvp1, 28d
    M3: Seasons, Population Needs & Win/Loss Loop  :lvp3, after lvp2, 21d
    M4: Playtesting, Balance, Audio & User Guide   :lvp4, after lvp3, 21d
    M5: Final Rehearsal & ENT 4501 Jury Demo       :milestone, lvp5, 2027-05-13, 1d
```

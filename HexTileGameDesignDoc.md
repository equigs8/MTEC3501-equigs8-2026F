
# Premise

An open-map, hex-grid city builder and survival strategy game. 

Players begin with an isolated band of settlers on an untamed wilderness map. Through strategic tile-by-tile placement, resource management, and environmental adaptation, you guide your settlement from a fragile camp into a flourishing regional capital. As your borders expand across the hex map, you must establish trade networks, navigate diplomatic relations, and defend your sovereign territory against rival nations and hostile elements.

---

# Core Design Pillars

1. **Hex-Centric Spatial Strategy**: Every hex tile has a distinct biome, elevation, and resource profile. Building placement relies on local adjacency (the "Hub-and-Spoke" model) to maximize yields.
2. **Survival Under Pressure**: Expansion cannot outpace logistics. Growth introduces harsher demands—seasonal weather (harsh winters, droughts), food spoilage, epidemics, and bandit raids.
3. **From Micro-Camp to Macro-Geopolitics**: The gameplay loop organically scales:
   - *Phase 1 (Settlement)*: Immediate survival, meeting basic physiological needs.
   - *Phase 2 (Town)*: Supply chains, resource refinement, and infrastructure optimization.
   - *Phase 3 (Nation)*: Border expansion, foreign trade caravans, alliances, and territorial warfare.

---

# The Main Loop

```mermaid
flowchart TD
    subgraph Phase 1: Survival
        Pop[Population] -->|Occupies| House[House / Shelter]
        House -->|Consumes| Food[Food]
        House -->|Consumes| Water[Water]
        Well[Well / River] --> Water
        House -->|Births / Attracts| Pop
    end

    subgraph Phase 2: Production Chains
        Pop -->|Labor| Farm[Farmstead / Mill]
        Farm -->|Tends Adjacent Fields| Food
        Pop -->|Labor| Lumber[Lumber Mill]
        Forest[Forest Hex] --> Lumber
        Lumber --> Wood[Wood & Timber]
        Wood --> Construction[Building Construction]
        Pop -->|Labor| Mine[Mine & Quarry]
        Mine --> Ore[Ore & Stone]
        Ore --> Smelter[Smelter & Forge]
        Smelter --> Tools[Tools & Weapons]
        Tools -->|Boosts Yield| Farm
        Tools -->|Boosts Yield| Lumber
    end

    subgraph Phase 3: Sovereign Realm
        Pop -->|Garrison| Outpost[Border Outpost]
        Tools --> Outpost
        Outpost -->|Claims Hexes| Territory[Claimed Territory]
        Territory -->|Secures| Trade[Trade Routes & Caravans]
        Territory -->|Enables| Walls[Fortifications & Towers]
        Walls -->|Defends Against| Threats[Raiders & Rival Nations]
    end
```

### Loop Breakdown

1. **Founding & Basic Needs**:
   - Establish your central Hearth/Town Hall on a fertile tile.
   - Secure immediate survival requirements: **Water** (Well/River), **Food** (Foraging/Hunting/Farms), and **Shelter** (Houses).
   - If basic needs lapse, morale plunges: settlers work slower, succumb to illness, or abandon the settlement.

2. **Expanding the Workforce & Supply Chains**:
   - Housing capacity and food surplus attract migrants and encourage population growth.
   - Allocate population between raw extraction (Wood, Stone, Ore) and secondary processing (Timber, Masonry, Metallurgy).
   - Introduce **Tools** to multiply labor efficiency across all production buildings.

3. **Hex Map Expansion & Territory Control**:
   - Build **Watchtowers** and **Border Outposts** to push back the fog of war and claim neutral hexes.
   - Connect distant resource hubs via dirt roads and stone highways to minimize travel penalties.

4. **Foreign Relations: Trade or War**:
   - Discover neighboring factions across the open map.
   - Establish trade depots to exchange domestic surplus for scarce luxury goods, rare ores, or exotic livestock.
   - Defend border hexes from territorial disputes, barbarian raids, and full-scale military sieges.

---

# Hex Grid & Biome Mechanics

Each hex tile has specific attributes: **Biome**, **Fertility**, **Elevation**, and **Features**.

| Biome | Base Food | Base Resources | Travel Cost | Notes |
| :--- | :---: | :---: | :---: | :--- |
| **Plains / Grassland** | High | Low | Low (1.0x) | Ideal for crop fields, town residential cores, and fast road networks. |
| **Forest** | Medium (Game/Berries) | High (Wood) | Medium (1.5x) | Provides fuel and timber. Can be depleted or sustainably managed with foresters. |
| **Hills & Mountains** | None | High (Stone/Metal) | High (2.5x) | High defensive value; natural choke points. Houses mines and quarries. |
| **River / Wetland** | High (Fish) | Medium (Clay/Reeds) | High (2.0x) | Grants perpetual clean water and farm fertility boost to all 6 adjacent tiles. |
| **Arid / Badlands** | Very Low | High (Rare Minerals) | Medium (1.5x) | Harsh survival conditions; requires deep aqueducts or imported food. |

### The "Hub-and-Spoke" Adjacency System
Buildings do not merely occupy a single tile; central structures interact with their **6 surrounding neighbor hexes**:
- **Farmstead (Windmill)**: Acts as the hub. The player designates adjacent open plains tiles as **Fields**. Each adjacent field worked increases the farm's seasonal harvest.
- **Lumber Camp**: Placed at the edge of woods; harvests timber from adjacent Forest hexes.
- **Well / Cistern**: Radiates a 1–2 hex freshwater catchment aura, fulfilling the water requirement for all houses within range.
- **Marketplace**: Collects goods and boosts happiness for all residential tiles within a 2-hex radius.

---

# Resources

## Population
- **Total Population**: Tracked as working citizens, children/dependents, and specialized soldiers.
- **Needs Hierarchy**:
  - *Tier 1 (Survival)*: Clean Water, Basic Calories (Grain/Meat), Shelter, Firewood (Winter heating).
  - *Tier 2 (Health & Productivity)*: Diet variety (Fish + Vegetables + Bread), Stone Wells (sanitation), Basic Tools.
  - *Tier 3 (Prosperity & Loyalty)*: Ale/Mead, Fine Clothes, Cultural Shrines, Marketplace access.
- **Morale / Happiness**: High morale increases immigration and birth rates. Low morale leads to work strikes, crime, or desertion.

## Food & Water
- **Water**: Fresh water table accessed via Rivers, Natural Springs, or Wells. Droughts lower the water table.
- **Perishable vs. Preserved Food**:
  - *Perishable*: Raw meat, fresh berries, raw vegetables (spoil within 1–2 seasons unless stored in cool cellars).
  - *Preserved*: Grain (stored in Granaries for years), Salted Meat, Smoked Fish, Hard Bread.
- **Winter / Seasonal Cycles**: Crops grow during Spring/Summer, are harvested in Autumn, and lie dormant through Winter.

## Wood
- **Firewood**: The primary fuel source. Running out during freezing months causes hypothermia and deaths.
- **Logs & Sawn Timber**: Raw logs are used for initial palisades and basic shacks; Lumber Mills process logs into Sawn Planks for advanced town structures and siege weaponry.

## Stone & Clay
- **Clay & Bricks**: Dug from riverbanks; fired into bricks for multi-story housing and well-insulated storehouses.
- **Quarried Stone**: Extracted from hills and mountain faces. Critical for stone roadways, granaries, and reinforced castle walls.

## Metal
- **Ore Extraction**: Bog iron found in swamps; deep-vein copper and iron mined from mountainous terrain.
- **Smelting & Smiths**:
  - *Iron Ingots*: Smelted using iron ore and charcoal.
  - *Tools*: Multiplies worker output by 25%–50%. Worn-out tools must be periodically replaced.
  - *Weapons & Armor*: Swords, spears, chainmail, and shields required to equip standing town guards and militia.

---

# Buildings

## Resource Producers

| Name | Input | Output | Build Cost | Adjacency / Mechanic |
| :--- | :--- | :--- | :--- | :--- |
| **Well** | Underground Water | Water | 3 Wood, 2 Stone | Hydrates residential tiles within 1 hex radius. |
| **Farmstead** | Pop (1–3) | Food (Grain) | 6 Wood, 1 Pop | Manages up to 6 adjacent **Field** hexes. |
| **Crop Field** | — | Food (Seasonally) | 1 Wood, 1 Hex Tile | Placed on tiles adjacent to Farmstead. River adjacency adds +25% yield. |
| **Hunting Cabin** | Pop (1) | Meat, Pelts | 5 Wood | Must be placed on or adjacent to Forest hexes. |
| **Fisherman's Wharf** | Pop (1) | Fish | 5 Wood | Must be built on a coastal or riverbank hex. |
| **Lumber Mill** | Pop (2) | Logs / Planks | 8 Wood | Harvests adjacent Forest hexes; converts logs into construction planks. |
| **Clay Pit** | Pop (2) | Clay | 4 Wood, 2 Stone | Must be placed on wetland or river hex. |
| **Mine / Quarry** | Pop (3) | Stone, Iron Ore | 10 Wood, 6 Stone | Must be anchored to a Hill or Mountain hex. |
| **Bloomery / Smelter** | Iron Ore, Charcoal | Iron Ingots | 8 Stone, 4 Clay | Processes raw ore. Produces pollution/smoke (reduces adjacent residential morale). |
| **Blacksmith** | Iron Ingots, Wood | Tools, Weapons | 10 Wood, 6 Stone | Crafts essential worker tools or military arms. |

## Housing & Infrastructure

| Name | Capacity / Function | Build Cost | Notes |
| :--- | :--- | :--- | :--- |
| **Thatch Shack** | Houses 4 Pop | 5 Wood | High fire hazard, poor insulation against cold winters. |
| **Timber House** | Houses 6 Pop | 8 Planks, 2 Stone | Warm shelter; requires regular firewood and water access. |
| **Granary** | Stores 200 Food | 10 Wood, 5 Stone | Keeps grain dry and protected from pests and spoilage. |
| **Warehouse** | Stores 300 Goods | 12 Planks, 8 Stone | Central collection point for timber, stone, ore, and tools. |
| **Dirt Road / Stone Road** | Increases movement speed | 1 Wood (Dirt) / 1 Stone (Stone) | Built along hex edges/centers to speed up worker transit. |
| **Marketplace** | Distributes goods | 15 Planks, 10 Stone | Allows citizens to purchase secondary goods and luxury items. |

## Defense & Sovereignty

| Name | Function | Build Cost | Notes |
| :--- | :--- | :--- | :--- |
| **Border Outpost** | Claims 7 hexes (center + ring) | 15 Wood, 5 Stone, 2 Pop | Extends territorial border; acts as an administrative anchor. |
| **Watchtower** | Vision over 3 hex rings | 8 Wood, 4 Stone, 1 Pop | Uncovers fog of war; garrisoned archers fire on hostile units. |
| **Wooden Palisade** | Slows enemy advance | 2 Wood per hex edge | Basic perimeter barrier. Prevents wild beast incursions. |
| **Stone Wall & Gatehouse**| Heavy fortified barrier | 4 Stone per hex edge | High defense; can be mounted by archers and spearmen. |
| **Barracks / Armory** | Trains Militia & Soldiers | 20 Planks, 15 Stone | Consumes Weapons + Pop to field defensive infantry and archers. |

---

# Trade, Diplomacy, & Nations

### 1. Border Friction & Territorial Expansion
- Unclaimed hexes are wild territory inhabited by hostile fauna, barbarian encampments, or neutral resources.
- Constructing **Outposts** or **Forts** plants your nation's banner, incorporating the hexes into your realm.
- If two nations expand toward the same high-value hex (e.g., an iron-rich mountain pass or fertile river delta), diplomatic tension rises, creating Casus Belli for skirmishes.

### 2. Trade Caravans & Navigable Rivers
- Land routes: Once peaceful contact is established, players can build a **Caravan Guild**. Caravans travel physically along hex paths to neighboring capitals.
- Route Safety: Unpatrolled trade roads through wilderness or forests can be ambushed by bandits.
- Economic Specialization: Your temperate settlement might produce surplus grain and timber, trading with an arid neighbor for gold, gems, and sulfur.

### 3. Warfare & Conflict Resolution
- **Defensive Tactical Advantage**: Hex topography determines combat outcomes:
  - Higher elevation tiles grant ranged units extended range and damage multipliers.
  - River crossings impose heavy movement and combat penalties on attacking forces.
- **Raid vs. Conquest**:
  - *Raids*: Enemy warbands target outlying farm fields, granaries, and lumber mills to pillage resources and burn tiles.
  - *Sieges*: Armies encircle city centers, starving the population out unless stone walls and garrisoned towers repel them.

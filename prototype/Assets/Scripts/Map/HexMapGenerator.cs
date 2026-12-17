using System.Collections.Generic;
using UnityEngine;

// --- TILE CLASSES ---
[System.Serializable]
public class RiverTile
{
    public GameObject prefab;
    public float yRotationOffset = 0f;
}

[System.Serializable]
public class CoastTile
{
    public GameObject prefab;
    [Tooltip("Fix incorrect model rotations. Use multiples of 60")]
    public float yRotationOffset = 0f;
}

public class CellData
{
    public Vector3Int gridPosition;
    public int elevation;
    public float rawNoise;
    public bool isWater;
    public bool isCoast;
    public bool isRiver;
    public bool isMountain;
}

public class HexMapGenerator : MonoBehaviour
{
    [Header("Map Dimensions")]
    public int mapWidth = 20;
    public int mapHeight = 20;

    [Header("Noise Settings")]
    public float noiseScale = 0.1f;
    public float waterThreshold = 0.3f;
    public float mountainThreshold = 0.8f; // NEW: Cutoff for mountain peaks
    public int maxElevation = 3;
    
    [Header("Base Terrain Prefabs")]
    public float hexHeightOffset = 0.5f; 
    public GameObject grassPrefab;
    public GameObject waterPrefab;
    public GameObject[] mountainTrees; 
    public GameObject[] mountainGrass; 
    public GameObject[] mountainEmpty;
    
    [Header("Coast Prefabs (Canonical Models)")]
    public CoastTile coast1Side_A;      
    public CoastTile coast2Sides_B;     
    public CoastTile coast3Sides_C;     
    public CoastTile coast4Sides_D;     
    public CoastTile coastCorner_E;     

    [Header("River Prefabs (Canonical Models)")]
    public int numberOfRivers = 3;
    public RiverTile riverStraight_A;
    public RiverTile riverCurveGentle_B;
    public RiverTile riverCurveSharp_C;
    public RiverTile riverYJunction_D;
    public RiverTile riverTJunction_E; 
    public RiverTile riverTJunction_F; 
    public RiverTile river3Way_G;
    public RiverTile river4WayT_H;
    public RiverTile river4WayCross_I;
    public RiverTile river4WayContig_J;
    public RiverTile river5Way_K;
    public RiverTile river6Way_L;
    public RiverTile riverDeadEnd_M; 
    public RiverTile riverIsolated; 

    [Header("References")]
    public Grid hexGrid; 

    // Internal Memory
    private Dictionary<Vector3Int, CellData> mapData = new Dictionary<Vector3Int, CellData>();
    private Dictionary<int, RiverTile> canonicalRiverPrefabs;
    private Dictionary<int, CoastTile> canonicalCoastPrefabs;

    // --- Neighbor Offsets ---
    private readonly Vector3Int[] evenRowOffsets = {
        new Vector3Int(1, 0, 0), new Vector3Int(0, -1, 0), new Vector3Int(-1, -1, 0),
        new Vector3Int(-1, 0, 0), new Vector3Int(-1, 1, 0), new Vector3Int(0, 1, 0)
    };
    private readonly Vector3Int[] oddRowOffsets = {
        new Vector3Int(1, 0, 0), new Vector3Int(1, -1, 0), new Vector3Int(0, -1, 0),
        new Vector3Int(-1, 0, 0), new Vector3Int(0, 1, 0), new Vector3Int(1, 1, 0)
    };

    void Start()
    {
        canonicalRiverPrefabs = new Dictionary<int, RiverTile> {
            { 1, riverDeadEnd_M }, { 3, riverCurveSharp_C }, { 5, riverCurveGentle_B },
            { 9, riverStraight_A }, { 7, river3Way_G }, { 11, riverTJunction_F },
            { 13, riverTJunction_E }, { 21, riverYJunction_D }, { 15, river4WayContig_J },
            { 23, river4WayT_H }, { 27, river4WayCross_I }, { 31, river5Way_K }, { 63, river6Way_L }
        };

        canonicalCoastPrefabs = new Dictionary<int, CoastTile> {
            { 1, coast1Side_A }, { 3, coast2Sides_B }, { 7, coast3Sides_C }, 
            { 15, coast4Sides_D }, { 5, coastCorner_E }, { 9, coastCorner_E }, 
            { 31, coast4Sides_D }   
        };

        GenerateMap();
    }

    public void GenerateMap()
    {
        mapData.Clear();

        // PASS 1: Calculate raw noise data
        for (int x = 0; x < mapWidth; x++)
        {
            for (int y = 0; y < mapHeight; y++)
            {
                float xCoord = (x + 1000) * noiseScale;
                float yCoord = (y + 1000) * noiseScale;
                
                float noiseValue = Mathf.PerlinNoise(xCoord, yCoord);

                Vector3Int pos = new Vector3Int(x, y, 0);
                CellData cell = new CellData { gridPosition = pos, rawNoise = noiseValue };

                if (noiseValue < waterThreshold)
                {
                    cell.isWater = true;
                    cell.elevation = 0; 
                }
                else
                {
                    float normNoise = (noiseValue - waterThreshold) / (1f - waterThreshold);
                    cell.elevation = Mathf.Max(1, Mathf.CeilToInt(normNoise * maxElevation));

                    // NEW: Mountain Peak Detection
                    if (noiseValue >= mountainThreshold)
                    {
                        cell.isMountain = true;
                        // Bump elevation up by 1 so mountains always tower over the max normal land
                        
                    }
                }

                mapData.Add(pos, cell);
            }
        }

        // PASS 2: Detect Coasts
        foreach (var kvp in mapData)
        {
            CellData cell = kvp.Value;
            if (cell.isWater || cell.isMountain) continue; // Mountains aren't coasts

            List<Vector3Int> neighbors = GetNeighbors(cell.gridPosition);
            foreach (Vector3Int n in neighbors)
            {
                if (mapData.ContainsKey(n) && mapData[n].isWater && mapData[n].elevation == 0)
                {
                    cell.isCoast = true;
                    break; 
                }
            }
        }

        // PASS 3: Generate Rivers & Lakes
        for (int i = 0; i < numberOfRivers; i++)
        {
            GenerateRiverPath();
        }

        // PASS 4: Spawn World
        SpawnWorld();
    }

    private void GenerateRiverPath()
    {
        int maxRetries = 10; // How many times to try generating a valid river
        
        for (int attempt = 0; attempt < maxRetries; attempt++)
        {
            // 1. Force the river to start high up
            Vector3Int startPos = GetHighAltitudeStart();
            if (mapData[startPos].isWater || mapData[startPos].isRiver) continue;

            List<Vector3Int> proposedPath = new List<Vector3Int>();
            HashSet<Vector3Int> visited = new HashSet<Vector3Int>();
            
            Vector3Int currentPos = startPos;
            
            // Give the river a random initial direction to flow
            Vector3 flowDir = new Vector3(Random.Range(-1f, 1f), 0, Random.Range(-1f, 1f)).normalized; 

            bool reachedWater = false;
            int safetyCounter = 0;

            while (safetyCounter < 200)
            {
                safetyCounter++;
                proposedPath.Add(currentPos);
                visited.Add(currentPos);

                CellData currentCell = mapData[currentPos];

                // Stop if we hit an ocean, lake, or merged into an older river
                if (currentCell.isCoast || currentCell.isWater || currentCell.isRiver) 
                {
                    reachedWater = true;
                    break;
                }

                List<Vector3Int> neighbors = GetNeighbors(currentPos);
                List<Vector3Int> lowerNeighbors = new List<Vector3Int>();
                List<Vector3Int> flatNeighbors = new List<Vector3Int>();

                foreach (Vector3Int n in neighbors)
                {
                    if (mapData.ContainsKey(n) && !visited.Contains(n)) 
                    {
                        if (mapData[n].elevation < currentCell.elevation) lowerNeighbors.Add(n);
                        else if (mapData[n].elevation == currentCell.elevation) flatNeighbors.Add(n);
                    }
                }

                Vector3 currentWorldPos = hexGrid.GetCellCenterWorld(currentPos);
                Vector3Int nextPos = currentPos;

                if (lowerNeighbors.Count > 0)
                {
                    // DOWNHILL: Always take the drop
                    nextPos = lowerNeighbors[Random.Range(0, lowerNeighbors.Count)];
                }
                else if (flatNeighbors.Count > 0)
                {
                    // MEANDER (MOMENTUM): Score flat neighbors based on our current flow direction
                    float bestScore = -Mathf.Infinity;
                    
                    foreach (Vector3Int flat in flatNeighbors)
                    {
                        Vector3 neighborWorldPos = hexGrid.GetCellCenterWorld(flat);
                        Vector3 dirToNeighbor = (neighborWorldPos - currentWorldPos).normalized;
                        
                        // Dot product compares the two directions. 1 is straight ahead, -1 is backwards.
                        float score = Vector3.Dot(flowDir, dirToNeighbor);
                        
                        // Add a tiny bit of noise so rivers aren't perfectly straight laser beams
                        score += Random.Range(-0.2f, 0.2f); 

                        if (score > bestScore)
                        {
                            bestScore = score;
                            nextPos = flat;
                        }
                    }
                }
                else
                {
                    // PIT: Surrounded by higher ground
                    break;
                }

                // Update momentum for the next step so the river keeps its speed
                Vector3 nextWorldPos = hexGrid.GetCellCenterWorld(nextPos);
                flowDir = (nextWorldPos - currentWorldPos).normalized;
                
                currentPos = nextPos;
            }

            // 3. Validation: Is the river long enough to look good? (At least 4 tiles)
            if (proposedPath.Count >= 4 || reachedWater) 
            {
                // Approve the path and carve it into the map!
                foreach (Vector3Int pos in proposedPath)
                {
                    mapData[pos].isRiver = true;
                }
                
                // If it ended in a pit and didn't reach water, form a lake
                if (!reachedWater)
                {
                    mapData[currentPos].isWater = true;
                    mapData[currentPos].isRiver = false;
                }
                
                return; // Success, we are done with this river loop
            }
        }
    }

    // Helper method to find mountain peaks or high plateaus
    private Vector3Int GetHighAltitudeStart()
    {
        for (int i = 0; i < 50; i++) // Try 50 times to find a peak
        {
            Vector3Int randomPos = new Vector3Int(Random.Range(0, mapWidth), Random.Range(0, mapHeight), 0);
            if (mapData.ContainsKey(randomPos))
            {
                if (mapData[randomPos].isMountain || mapData[randomPos].elevation >= maxElevation)
                {
                    return randomPos;
                }
            }
        }
        
        // Fallback if the map generated perfectly flat or has no mountains
        return new Vector3Int(Random.Range(0, mapWidth), Random.Range(0, mapHeight), 0);
    }

    private void SpawnWorld()
    {
        foreach (var kvp in mapData)
        {
            CellData cell = kvp.Value;
            Vector3 gridCenter = hexGrid.GetCellCenterWorld(cell.gridPosition);
            
            // 1. Determine Base Terrain & Rotation
            GameObject prefabToSpawn = grassPrefab;
            float baseRotation = 0f;

            if (cell.isWater) 
            {
                prefabToSpawn = waterPrefab;
            }
            
            else if (cell.isCoast) 
            {
                int coastMask = CalculateCoastMask(cell.gridPosition);
                var (coastPrefab, coastRot) = GetCoastPrefabAndRotation(coastMask);
                if (coastPrefab != null)
                {
                    prefabToSpawn = coastPrefab;
                    baseRotation = coastRot;
                }
            }

            int visualElevation = cell.elevation == 0 ? 1 : cell.elevation;

            // ==========================================
            // THE FIX: SOLID EARTH PILLARS
            // ==========================================
            // Loop from the bottom (elevation 1) up to the level just beneath our surface
            for (int e = 1; e < visualElevation; e++)
            {
                float fillerY = e * hexHeightOffset;
                Vector3 fillerPos = new Vector3(gridCenter.x, fillerY, gridCenter.z);
                
                // Spawn a grass tile to act as underground dirt. 
                GameObject filler = Instantiate(grassPrefab, fillerPos, Quaternion.Euler(0, baseRotation, 0), this.transform);
                filler.name = $"Underground_{cell.gridPosition.x}_{cell.gridPosition.y}_Level{e}";
                
                // Optional: Destroy the TileData/Colliders on these filler tiles 
                // here if you want to heavily optimize performance later.
            }

            // ==========================================
            // SPAWN THE SURFACE TILE
            // ==========================================
            float yPos = visualElevation * hexHeightOffset;
            Vector3 spawnPos = new Vector3(gridCenter.x, yPos, gridCenter.z);
            
            // This now successfully spawns a standard grass block at the very top
            GameObject baseTile = Instantiate(prefabToSpawn, spawnPos, Quaternion.Euler(0, baseRotation, 0), this.transform);
            baseTile.name = $"Hex_{cell.gridPosition.x}_{cell.gridPosition.y}";

            // ==========================================
            // SPAWN THE MOUNTAIN OVERLAY
            // ==========================================
            if (cell.isMountain)
            {
                // THE FIX: Stop assuming Perlin noise reaches 1.0. 
                // We will force all 3 tiers to transition within a tight 0.1 noise span.
                float tightMountainRange = 0.1f; 
                float tierSize = tightMountainRange / 3f;

                GameObject[] selectedArray;

                // Sort by altitude (lowest noise to highest noise)
                if (cell.rawNoise < mountainThreshold + tierSize)
                {
                    selectedArray = mountainTrees;
                }
                else if (cell.rawNoise < mountainThreshold + (tierSize * 2f))
                {
                    selectedArray = mountainGrass;
                }
                else
                {
                    // Everything above the grass tier becomes an empty peak
                    selectedArray = mountainEmpty;
                }

                // Failsafe and Spawn
                if (selectedArray != null && selectedArray.Length > 0)
                {
                    int randomIndex = Random.Range(0, selectedArray.Length);
                    GameObject selectedMountain = selectedArray[randomIndex];

                    GameObject newMountain = Instantiate(selectedMountain, spawnPos, Quaternion.Euler(0, Random.Range(0, 6) * 60f, 0), this.transform);
                    newMountain.name = $"Mountain_{cell.gridPosition.x}_{cell.gridPosition.y}";
                }
            }
            // 4. Spawn River Overlays
            if (cell.isRiver)
            {
                int riverMask = CalculateRiverMask(cell.gridPosition);
                var (riverPrefab, riverRot) = GetRiverPrefabAndRotation(riverMask);

                if (riverPrefab != null)
                {
                    GameObject newRiver = Instantiate(riverPrefab, spawnPos, Quaternion.Euler(0, riverRot, 0), this.transform);
                    newRiver.name = $"River_{cell.gridPosition.x}_{cell.gridPosition.y}";
                    
                    MeshRenderer baseRenderer = baseTile.GetComponentInChildren<MeshRenderer>();
                    if (baseRenderer != null) baseRenderer.enabled = false;
                }
            }
        }
    }

    // --- HELPER METHODS ---

    private List<Vector3Int> GetNeighbors(Vector3Int cellIndex)
    {
        List<Vector3Int> neighbors = new List<Vector3Int>();
        bool isEvenRow = Mathf.Abs(cellIndex.y) % 2 == 0;
        Vector3Int[] offsets = isEvenRow ? evenRowOffsets : oddRowOffsets;

        foreach (var offset in offsets)
        {
            neighbors.Add(cellIndex + offset);
        }
        return neighbors;
    }

    private int CalculateRiverMask(Vector3Int cellIndex)
    {
        int mask = 0;
        List<Vector3Int> neighbors = GetNeighbors(cellIndex);
        for (int i = 0; i < 6; i++)
        {
            Vector3Int n = neighbors[i];
            if (mapData.ContainsKey(n) && (mapData[n].isRiver || mapData[n].isWater)) mask += (1 << i);
        }
        return mask;
    }

    private int CalculateCoastMask(Vector3Int cellIndex)
    {
        int mask = 0;
        List<Vector3Int> neighbors = GetNeighbors(cellIndex);
        for (int i = 0; i < 6; i++)
        {
            Vector3Int n = neighbors[i];
            if (mapData.ContainsKey(n) && mapData[n].isWater && mapData[n].elevation == 0) mask += (1 << i);
        }
        return mask;
    }

    private (GameObject, float) GetRiverPrefabAndRotation(int mask)
    {
        if (mask == 0) return (riverIsolated.prefab != null ? riverIsolated.prefab : riverDeadEnd_M.prefab, riverIsolated.yRotationOffset);
        int currentMask = mask;
        for (int i = 0; i < 6; i++)
        {
            if (canonicalRiverPrefabs.ContainsKey(currentMask))
            {
                float finalRotation = (i * 60f) + canonicalRiverPrefabs[currentMask].yRotationOffset;
                return (canonicalRiverPrefabs[currentMask].prefab, finalRotation);
            }
            int firstBit = currentMask & 1;
            currentMask = (currentMask >> 1) | (firstBit << 5); 
        }
        return (riverDeadEnd_M.prefab, riverDeadEnd_M.yRotationOffset);
    }

    private (GameObject, float) GetCoastPrefabAndRotation(int mask)
    {
        if (mask == 0) return (coast1Side_A.prefab, coast1Side_A.yRotationOffset);
        int currentMask = mask;
        for (int i = 0; i < 6; i++)
        {
            if (canonicalCoastPrefabs.ContainsKey(currentMask))
            {
                float finalRotation = (i * 60f) + canonicalCoastPrefabs[currentMask].yRotationOffset;
                return (canonicalCoastPrefabs[currentMask].prefab, finalRotation);
            }
            int firstBit = currentMask & 1;
            currentMask = (currentMask >> 1) | (firstBit << 5); 
        }
        return (coast1Side_A.prefab, coast1Side_A.yRotationOffset);
    }

    public void ClearMap()
    {
        mapData.Clear();
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(transform.GetChild(i).gameObject);
        }
    }
}
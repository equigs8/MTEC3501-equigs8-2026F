using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

[System.Serializable]
public class RoadTile
{
    public GameObject prefab;
    [Tooltip("Fix incorrect model rotations. Use multiples of 60 (e.g., 60, 120, 180, -60)")]
    public float yRotationOffset = 0f;
}

[System.Serializable]
public class WallTile
{
    public GameObject prefab;
    public float yRotationOffset = 0f;
}

// Add this enum inside the HexBuilder class to track manual toggles
public enum WallVariant { Default, Inside, Gate }

public class HexBuilder : MonoBehaviour
{
    [Header("Grid & Environment")]
    public Grid hexGrid;
    public LayerMask groundLayer;

    [Header("Placement Settings")]
    public float yOffset = 1.0f;

    [Header("Road Prefabs (Canonical Models)")]
    public RoadTile prefabStraight_A;
    public RoadTile prefabCurveGentle_B;
    public RoadTile prefabCurveSharp_C;
    public RoadTile prefabYJunction_D;
    public RoadTile prefabTJunction_E; 
    public RoadTile prefabTJunction_F; 
    public RoadTile prefab3Way_G;
    public RoadTile prefab4WayT_H;
    public RoadTile prefab4WayCross_I;
    public RoadTile prefab4WayContig_J;
    public RoadTile prefab5Way_K;
    public RoadTile prefab6Way_L;
    public RoadTile prefabDeadEnd_M;
    public RoadTile prefabIsolated;

    [Header("Wall Prefabs (Canonical Models)")]
    public WallTile wallStraight;
    public WallTile wallStraight_Gate;
    public WallTile wallCornerA_Outside;
    public WallTile wallCornerA_Inside;
    public WallTile wallCornerA_Gate;
    public WallTile wallCornerB_Outside;
    public WallTile wallCornerB_Inside;
    public WallTile wallIsolated;

    // Track user-toggled wall variants (Gates / Inside corners)
    private Dictionary<Vector3Int, WallVariant> wallOverrides = new Dictionary<Vector3Int, WallVariant>();
    private Dictionary<int, WallTile> canonicalWallPrefabs;
    [Header("Placement State")]
    private GameObject selectedTilePrefab;
    private bool isBulldozing = false; 
    
    // Tracks structures (buildings/roads) placed on top of the terrain
    private Dictionary<Vector3Int, GameObject> builtTiles = new Dictionary<Vector3Int, GameObject>();
    private Dictionary<int, RoadTile> canonicalPrefabs;

    // --- Neighbor Offsets for Pointy-Top, Odd-Row Hex Grids ---
    private readonly Vector3Int[] evenRowOffsets = {
        new Vector3Int(1, 0, 0), new Vector3Int(0, -1, 0), new Vector3Int(-1, -1, 0),
        new Vector3Int(-1, 0, 0), new Vector3Int(-1, 1, 0), new Vector3Int(0, 1, 0)
    };

    private readonly Vector3Int[] oddRowOffsets = {
        new Vector3Int(1, 0, 0), new Vector3Int(1, -1, 0), new Vector3Int(0, -1, 0),
        new Vector3Int(-1, 0, 0), new Vector3Int(0, 1, 0), new Vector3Int(1, 1, 0)
    };

    void Awake()
    {
        // Map the 14 base topologies to their mathematical bitmasks
        canonicalPrefabs = new Dictionary<int, RoadTile> {
            { 1, prefabDeadEnd_M }, { 3, prefabCurveSharp_C }, { 5, prefabCurveGentle_B },
            { 9, prefabStraight_A }, { 7, prefab3Way_G }, { 11, prefabTJunction_F },
            { 13, prefabTJunction_E }, { 21, prefabYJunction_D }, { 15, prefab4WayContig_J },
            { 23, prefab4WayT_H }, { 27, prefab4WayCross_I }, { 31, prefab5Way_K }, { 63, prefab6Way_L }
        };
        canonicalWallPrefabs = new Dictionary<int, WallTile> {
            { 1, wallIsolated }, 
            { 3, wallCornerB_Outside }, 
            { 5, wallCornerA_Outside }, 
            { 9, wallStraight }
        };
    }

    // --- UI MENU FUNCTIONS ---

    public void SelectTileFromMenu(GameObject prefabToPlace)
    {
        Debug.Log($"Selected {prefabToPlace.name}");
        selectedTilePrefab = prefabToPlace;
        isBulldozing = false; 
    }

    public void SelectBulldozer()
    {
        selectedTilePrefab = null; 
        isBulldozing = true;       
    }

    // --- INPUT LOGIC ---

    void Update()
    {
        // Right Click: Cancel Action
        if (Input.GetMouseButtonDown(1))
        {
            Debug.Log("Right Click");
            selectedTilePrefab = null;
            isBulldozing = false;
        }

        // Left Click: Execute Action
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("Left Click");
            if (EventSystem.current.IsPointerOverGameObject()) return;

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 1000f, groundLayer))
            {
                TileData clickedBaseTile = hit.collider.GetComponentInParent<TileData>();
                Vector3Int cellIndex = hexGrid.WorldToCell(hit.point);

                if (clickedBaseTile != null)
                {
                    if (isBulldozing) AttemptBulldoze(cellIndex, clickedBaseTile);
                    else if (selectedTilePrefab != null) AttemptPlacement(cellIndex, clickedBaseTile);
                }
            }
        }
    }

    // --- PLACEMENT & BULLDOZE LOGIC ---

    private void AttemptPlacement(Vector3Int cellIndex, TileData baseTile)
    {
        TileData prefabData = selectedTilePrefab.GetComponent<TileData>();
        
        if (prefabData == null) 
        {
            Debug.LogWarning("The prefab you are placing is missing the TileData script!");
            return;
        }

        TileType typeToPlace = prefabData.tileType;

        // ==========================================
        // SCENARIO A: WE ARE PAINTING TERRAIN
        // ==========================================
        if (typeToPlace == TileType.Land || typeToPlace == TileType.Water)
        {
            if (baseTile.tileType == typeToPlace) return;

            // Clear any structure sitting here first
            if (baseTile.isOccupied)
            {
                AttemptBulldoze(cellIndex, baseTile); 
            }

            Vector3 basePosition = hexGrid.GetCellCenterWorld(cellIndex); 
            GameObject newTerrain = Instantiate(selectedTilePrefab, basePosition, Quaternion.identity);
            newTerrain.name = $"Node_{cellIndex.x}_{cellIndex.y}";
            
            Destroy(baseTile.gameObject); 
            return; 
        }

        // ==========================================
        // SCENARIO B: WE ARE PLACING A STRUCTURE
        // ==========================================
        if (baseTile.isOccupied && builtTiles.ContainsKey(cellIndex))
        {
            if (typeToPlace == TileType.Wall && builtTiles[cellIndex].CompareTag("Wall"))
            {
                CycleWallVariant(cellIndex);
            }
            else
            {
                Debug.Log("Tile is already occupied!");
            }
            return;
        }
        if (baseTile.isOccupied || builtTiles.ContainsKey(cellIndex))
        {
            Debug.Log("Tile is already occupied!");
            return;
        }

        if (typeToPlace == TileType.Building && baseTile.tileType != TileType.Land)
        {
            Debug.Log("Buildings can only be placed on land!");
            return;
        }

        Vector3 gridCenter = hexGrid.GetCellCenterWorld(cellIndex);
        float targetY = baseTile.transform.position.y;
        GameObject newStructure = null;

        if (typeToPlace == TileType.Road)
        {
            // ROADS: Spawn flush, hide grass
            Vector3 spawnPosition = new Vector3(gridCenter.x, targetY, gridCenter.z);
            newStructure = Instantiate(selectedTilePrefab, spawnPosition, Quaternion.identity);
            
            MeshRenderer baseRenderer = baseTile.GetComponentInChildren<MeshRenderer>();
            if (baseRenderer != null) baseRenderer.enabled = false;
        }
        else if (typeToPlace == TileType.Wall)
        {
            // WALLS: Spawn flush, DO NOT hide the grass
            Vector3 spawnPosition = new Vector3(gridCenter.x, targetY, gridCenter.z);
            newStructure = Instantiate(selectedTilePrefab, spawnPosition, Quaternion.identity);
        }
        else if (typeToPlace == TileType.Building)
        {

            // Check type of building to see if you can place it here. For example, a field can only be placed next to a tile with a farm on it.
            // BUILDINGS: Spawn with the yOffset
            float specificOffset = prefabData.heightCorrection; // (If you added this earlier)
            Vector3 spawnPosition = new Vector3(gridCenter.x, targetY + yOffset + specificOffset, gridCenter.z);
            newStructure = Instantiate(selectedTilePrefab, spawnPosition, Quaternion.identity);
            
        }
        
        builtTiles.Add(cellIndex, newStructure);
        baseTile.isOccupied = true;
        baseTile.occupyingObject = newStructure;

        if (typeToPlace == TileType.Road || newStructure.CompareTag("Road"))
        {
            newStructure.tag = "Road"; 
            UpdateRoadConnections(cellIndex);
        }
        else if (typeToPlace == TileType.Wall || newStructure.CompareTag("Wall"))
        {
            newStructure.tag = "Wall";
            // Walls start as default
            wallOverrides[cellIndex] = WallVariant.Default; 
            UpdateWallConnections(cellIndex);
        }
    }

    private void AttemptBulldoze(Vector3Int cellIndex, TileData baseTile)
    {
        if (!baseTile.isOccupied || baseTile.occupyingObject == null) return;

        GameObject tileToDestroy = baseTile.occupyingObject;
        bool wasRoad = tileToDestroy.CompareTag("Road");

        if(tileToDestroy.GetComponent<Building>().buildingType == BuildingType.Field)
        {
            baseTile.occupyingObject.GetComponent<Farm>().RemoveField(tileToDestroy.GetComponent<Field>());
        }

        Destroy(tileToDestroy);
        
        builtTiles.Remove(cellIndex);
        baseTile.isOccupied = false;
        baseTile.occupyingObject = null;
        if (wasRoad)
        {
            // RESTORE THE GRASS MESH!
            MeshRenderer baseRenderer = baseTile.GetComponentInChildren<MeshRenderer>();
            if (baseRenderer != null) baseRenderer.enabled = true;

            List<Vector3Int> neighbors = GetNeighbors(cellIndex);
            foreach (Vector3Int neighbor in neighbors)
            {
                if (builtTiles.ContainsKey(neighbor) && builtTiles[neighbor].CompareTag("Road"))
                {
                    UpdateSingleRoadVisual(neighbor);
                }
            }
        }
        if (tileToDestroy.CompareTag("Wall")) 
        {
            wallOverrides.Remove(cellIndex);
            List<Vector3Int> neighbors = GetNeighbors(cellIndex);
            foreach (Vector3Int neighbor in neighbors)
            {
                if (builtTiles.ContainsKey(neighbor) && builtTiles[neighbor].CompareTag("Wall"))
                {
                    UpdateSingleWallVisual(neighbor);
                }
            }
        }
    }

    // Helper method to find the terrain node under a specific grid coordinate
    private TileData GetBaseTile(Vector3Int cellIndex)
    {
        Vector3 center = hexGrid.GetCellCenterWorld(cellIndex);
        // Start raycast at Y=100 and cast 200 units down
        if (Physics.Raycast(new Vector3(center.x, 100f, center.z), Vector3.down, out RaycastHit hit, 200f, groundLayer))
        {
            return hit.collider.GetComponentInParent<TileData>();
        }
        return null;
    }

    // --- AUTO TILING LOGIC ---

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

    private int CalculateRoadMask(Vector3Int cellIndex)
    {
        int mask = 0;
        List<Vector3Int> neighbors = GetNeighbors(cellIndex);

        for (int i = 0; i < 6; i++)
        {
            Vector3Int neighborCell = neighbors[i];
            if (builtTiles.ContainsKey(neighborCell) && builtTiles[neighborCell].CompareTag("Road"))
            {
                mask += (1 << i);
            }
        }
        return mask;
    }

    private void UpdateRoadConnections(Vector3Int placedCell)
    {
        if (!builtTiles[placedCell].CompareTag("Road")) return;

        UpdateSingleRoadVisual(placedCell);

        List<Vector3Int> neighbors = GetNeighbors(placedCell);
        foreach (Vector3Int neighbor in neighbors)
        {
            if (builtTiles.ContainsKey(neighbor) && builtTiles[neighbor].CompareTag("Road"))
            {
                UpdateSingleRoadVisual(neighbor);
            }
        }
    }

    private void UpdateSingleRoadVisual(Vector3Int cell)
    {
        int mask = CalculateRoadMask(cell);
        Destroy(builtTiles[cell]); 

        var (prefab, rotation) = GetPrefabAndRotation(mask);
        
        TileData baseTile = GetBaseTile(cell);
        float targetY = baseTile != null ? baseTile.transform.position.y : 0;
        Vector3 gridCenter = hexGrid.GetCellCenterWorld(cell);
        
        // Spawn auto-tiled roads WITHOUT the yOffset
        Vector3 spawnPosition = new Vector3(gridCenter.x, targetY, gridCenter.z);
        GameObject newVisual = Instantiate(prefab, spawnPosition, Quaternion.Euler(0, rotation, 0));
        newVisual.tag = "Road";
        
        builtTiles[cell] = newVisual;

        if (baseTile != null)
        {
            baseTile.occupyingObject = newVisual;
            
            // Ensure the underlying grass stays hidden
            MeshRenderer baseRenderer = baseTile.GetComponentInChildren<MeshRenderer>();
            if (baseRenderer != null) baseRenderer.enabled = false;
        }
    }

    private (GameObject, float) GetPrefabAndRotation(int mask)
    {
        if (mask == 0) 
        {
            GameObject fallback = prefabIsolated.prefab != null ? prefabIsolated.prefab : prefabDeadEnd_M.prefab;
            return (fallback, prefabIsolated.yRotationOffset);
        }

        int currentMask = mask;
        
        for (int i = 0; i < 6; i++)
        {
            if (canonicalPrefabs.ContainsKey(currentMask))
            {
                RoadTile matchedTile = canonicalPrefabs[currentMask];
                float finalRotation = (i * 60f) + matchedTile.yRotationOffset;
                return (matchedTile.prefab, finalRotation);
            }

            // Bitwise rotation right
            int firstBit = currentMask & 1;
            currentMask = currentMask >> 1;
            if (firstBit == 1) currentMask |= 32; 
        }

        return (prefabDeadEnd_M.prefab, prefabDeadEnd_M.yRotationOffset);
    }
    // --- WALL AUTO-TILING LOGIC ---

    private void CycleWallVariant(Vector3Int cell)
    {
        if (!wallOverrides.ContainsKey(cell)) return;

        // Cycle: Default -> Inside -> Gate -> Default
        WallVariant current = wallOverrides[cell];
        if (current == WallVariant.Default) wallOverrides[cell] = WallVariant.Inside;
        else if (current == WallVariant.Inside) wallOverrides[cell] = WallVariant.Gate;
        else wallOverrides[cell] = WallVariant.Default;

        UpdateSingleWallVisual(cell);
    }

    private int CalculateWallMask(Vector3Int cellIndex)
    {
        int mask = 0;
        List<Vector3Int> neighbors = GetNeighbors(cellIndex);
        for (int i = 0; i < 6; i++)
        {
            Vector3Int n = neighbors[i];
            if (builtTiles.ContainsKey(n) && builtTiles[n].CompareTag("Wall"))
            {
                mask += (1 << i);
            }
        }
        return mask;
    }

    private void UpdateWallConnections(Vector3Int placedCell)
    {
        if (!builtTiles[placedCell].CompareTag("Wall")) return;

        UpdateSingleWallVisual(placedCell);

        List<Vector3Int> neighbors = GetNeighbors(placedCell);
        foreach (Vector3Int neighbor in neighbors)
        {
            if (builtTiles.ContainsKey(neighbor) && builtTiles[neighbor].CompareTag("Wall"))
            {
                UpdateSingleWallVisual(neighbor);
            }
        }
    }

    private void UpdateSingleWallVisual(Vector3Int cell)
    {
        int mask = CalculateWallMask(cell);
        Destroy(builtTiles[cell]); 

        var (prefab, rotation) = GetWallPrefabAndRotation(mask, cell);
        
        Vector3 gridCenter = hexGrid.GetCellCenterWorld(cell);
        TileData baseTile = GetBaseTile(cell);
        float targetY = baseTile != null ? baseTile.transform.position.y : 0;
        
        // REMOVED yOffset FROM HERE:
        Vector3 spawnPosition = new Vector3(gridCenter.x, targetY, gridCenter.z);
        GameObject newVisual = Instantiate(prefab, spawnPosition, Quaternion.Euler(0, rotation, 0));
        newVisual.tag = "Wall";
        
        builtTiles[cell] = newVisual;
        if (baseTile != null) baseTile.occupyingObject = newVisual;
    }

    private (GameObject, float) GetWallPrefabAndRotation(int mask, Vector3Int cell)
    {
        if (mask == 0) return (wallIsolated.prefab, wallIsolated.yRotationOffset);

        WallVariant variant = wallOverrides.ContainsKey(cell) ? wallOverrides[cell] : WallVariant.Default;
        int currentMask = mask;
        
        for (int i = 0; i < 6; i++)
        {
            if (canonicalWallPrefabs.ContainsKey(currentMask))
            {
                float finalRotation = (i * 60f);
                GameObject prefabToReturn = canonicalWallPrefabs[currentMask].prefab;
                float extraRotation = canonicalWallPrefabs[currentMask].yRotationOffset;

                // Handle Overrides based on the exact base shape
                if (currentMask == 9) // Straight
                {
                    if (variant == WallVariant.Gate) prefabToReturn = wallStraight_Gate.prefab;
                }
                else if (currentMask == 3) // Corner A
                {
                    if (variant == WallVariant.Inside) prefabToReturn = wallCornerA_Inside.prefab;
                    else if (variant == WallVariant.Gate) prefabToReturn = wallCornerA_Gate.prefab;
                }
                else if (currentMask == 5) // Corner B
                {
                    if (variant == WallVariant.Inside) prefabToReturn = wallCornerB_Inside.prefab;
                    // Corner B doesn't have a gate in your list, so it stays as Inside or Default
                }

                return (prefabToReturn, finalRotation + extraRotation);
            }

            // Bitwise rotation right
            int firstBit = currentMask & 1;
            currentMask = (currentMask >> 1) | (firstBit << 5); 
        }

        // Fallback for T-Junctions (since 3-way walls don't exist in standard packs)
        return (wallStraight.prefab, wallStraight.yRotationOffset);
    }
}
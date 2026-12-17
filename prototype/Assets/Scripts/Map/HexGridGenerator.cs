using System.Collections.Generic;
using UnityEngine;

public class HexGridGenerator : MonoBehaviour
{
    [Header("Grid Settings")]
    public Grid hexGrid;
    public GameObject hexNodePrefab;
    
    [Header("Grid Size & Position")]
    public int gridWidth = 10;
    public int gridHeight = 10;
    [Tooltip("How high above the grid center the nodes should spawn.")]
    public float yOffset = 1.0f; // <-- Added the offset variable

    // This dictionary remembers every node we spawn, 
    // making it very easy to look up a tile later!
    public Dictionary<Vector3Int, GameObject> gridNodes = new Dictionary<Vector3Int, GameObject>();

    void Start()
    {
        GenerateGrid();
    }

    private void GenerateGrid()
    {
        // Create an empty GameObject to hold all the tiles so your Hierarchy stays clean
        GameObject gridContainer = new GameObject("Hex Nodes");
        gridContainer.transform.SetParent(this.transform);

        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                // 1. Get the coordinate (e.g., [0, 0, 0], [1, 0, 0])
                Vector3Int cellIndex = new Vector3Int(x, y, 0);

                // 2. Ask Unity's Grid component where this coordinate is in 3D space
                Vector3 worldPosition = hexGrid.GetCellCenterWorld(cellIndex);

                // 3. Add the vertical offset
                Vector3 spawnPosition = worldPosition + new Vector3(0, yOffset, 0);

                // 4. Spawn the node at the new offset position
                GameObject newNode = Instantiate(hexNodePrefab, spawnPosition, Quaternion.identity);
                
                // 5. Organize it
                newNode.name = $"Node_{x}_{y}";
                newNode.transform.SetParent(gridContainer.transform);

                // 6. Store it in our dictionary for easy access later
                gridNodes.Add(cellIndex, newNode);
            }
        }
    }
}
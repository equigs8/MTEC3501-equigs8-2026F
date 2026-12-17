using UnityEngine;

public enum TileType 
{ 
    Land, 
    Water, 
    Building,
    Road,
    Coast,
    River,
    Mountain,
    Wall
}

public class TileData : MonoBehaviour
{
    [Header("Core Information")]
    public TileType tileType;
    [Header("Visuals")]
    [Tooltip("If the building has multiple colors list them here. Leave empty for default color.")]
    public Mesh[] meshes;
    [Tooltip("Adjust this if the specific model floats or sinks")]
    public float heightCorrection = 0f;

    [Header("State (For Terrain Tiles Only)")]
    public bool isOccupied = false;
    public GameObject occupyingObject = null;
}
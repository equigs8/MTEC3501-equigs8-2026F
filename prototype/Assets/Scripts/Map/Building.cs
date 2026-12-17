using UnityEngine;


public enum BuildingType
{
    Farm,
    Mine,
    Barracks,
    Hunting,
    Field
}

public class Building : MonoBehaviour
{
    [Header("Building Cost")]
    [Tooltip("The amount of gold required to build this building.")]
    public int goldCost;
    [Tooltip("The amount of wood required to build this building.")]
    public int woodCost;
    [Tooltip("The amount of food required to build this building.")]
    public int foodCost;
    [Tooltip("The amount of population required to build this building.")]
    public int populationCost;
    [Header("Building Type")]
    public BuildingType buildingType;
    [Header("Visuals")]
    public Mesh[] visuals;
}
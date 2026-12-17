using UnityEngine;
using UnityEditor;

// This tells Unity to use this script for the HexMapGenerator's inspector
[CustomEditor(typeof(HexMapGenerator))]
[CanEditMultipleObjects]
public class HexMapGeneratorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        // Draw the default inspector (all your sliders and prefab slots)
        DrawDefaultInspector();

        // Get a reference to the specific script we are inspecting
        HexMapGenerator generator = (HexMapGenerator)target;

        // Add some breathing room
        GUILayout.Space(10);

        // Draw the button and listen for a click
        if (GUILayout.Button("Clear & Regenerate Map", GUILayout.Height(30)))
        {
            // Note: If your prefabs rely on heavy Physics or grid calculations 
            // that only initialize on Start(), they might throw harmless warnings 
            // in Edit Mode, but the visual generation will work perfectly.
            generator.ClearMap();
            generator.GenerateMap();
        }
        
        if (GUILayout.Button("Clear Map", GUILayout.Height(25)))
        {
            generator.ClearMap();
        }
    }
}
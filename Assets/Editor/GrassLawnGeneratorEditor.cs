using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(GrassLawnGeneratorScript))]
public class GrassLawnGeneratorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        GrassLawnGeneratorScript generator = (GrassLawnGeneratorScript)target;

        if (GUILayout.Button("Generate Grass Lawn"))
        {
            generator.GenerateGrassLawn();
        }
    }
}
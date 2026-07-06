using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(GrassMapFillingScript))]
public class GrassMapFillingEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        GrassMapFillingScript generator = (GrassMapFillingScript)target;

        if (GUILayout.Button("Fill Map"))
        {
            generator.FillMap();
        }
    }
}
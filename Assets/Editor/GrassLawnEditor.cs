using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(GrassLawnScript))]
public class GrassLawnEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        GrassLawnScript generator = (GrassLawnScript)target;

        if (GUILayout.Button("Re-generate"))
        {
            generator.GenerateGrassLawn();
        }
    }
}

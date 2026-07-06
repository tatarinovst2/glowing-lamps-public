using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(ShadowBaker))]
public class ShadowBakerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        if (GUILayout.Button("Bake Level Lights"))
        {
            ShadowBaker shadowBaker = (ShadowBaker)target;

            shadowBaker.BakeShadows();
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(LadderScript))]
public class LadderScriptEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        if (GUILayout.Button("Calculate Movement Points"))
        {
            LadderScript ladderScript = (LadderScript)target;

            ladderScript.CalculateMovementTransforms();
        }

        if (GUILayout.Button("Debug Movement Transforms"))
        {
            LadderScript ladderScript = (LadderScript)target;

            ladderScript.DebugMovementTransforms();
        }
    }
}

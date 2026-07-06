using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace Kit.Localization
{
    [CustomEditor(typeof(LocalizerScript))]
    public class LocalizerEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            LocalizerScript localizerScript = (LocalizerScript)target;

            if (GUILayout.Button("Validate"))
            {
                localizerScript.ValidateLocalization();
            }

            if (GUILayout.Button("Update All Localizables"))
            {
                localizerScript.UpdateAllText();
            }
        }
    }
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace Kit.UI
{
    [CustomEditor(typeof(UIStack))]
    public class UIStackEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            if (GUILayout.Button("Update"))
            {
                UIStack stack = (UIStack)target;

                stack.UpdateStackables();
            }
        }
    }
}
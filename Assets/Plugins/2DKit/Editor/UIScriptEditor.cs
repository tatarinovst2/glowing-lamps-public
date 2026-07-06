using UnityEditor;
using UnityEngine;

namespace Kit.UI
{
    [CustomEditor(typeof(UIScript))]
    public class UIScriptEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            UIScript uiScript = (UIScript)target;

            EditorGUILayout.BeginHorizontal();
            GUILayout.Label("Current UIMode : ");
            EditorGUILayout.LabelField(uiScript.CurrentUIModeScript ? uiScript.CurrentUIModeScript.name : "null");
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            GUILayout.Label("MODES");
            EditorGUILayout.EndHorizontal();

            foreach (UIModeScript uiModeScript in uiScript.CurrentUIModeScripts)
            {
                EditorGUILayout.BeginHorizontal();
                GUILayout.Label(uiModeScript.name);
                EditorGUILayout.EndHorizontal();
            }

            Repaint();
        }
    }
}
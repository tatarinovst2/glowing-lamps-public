using UnityEngine;
using System.IO;
using Kit.IO;
using Kit.Localization;
using UnityEditor;
using UnityEngine.Serialization;

namespace Kit.Dialogue
{
    public abstract class BaseGenerator : EditorWindow
    {
        [SerializeField] private TextAsset _yamlFile;
        [SerializeField] private bool _clearFolderIfExists = true;
        [SerializeField] private bool _clearObjectsFolderIfExists = true;

        [FormerlySerializedAs("_formatNames")] [SerializeField]
        private bool _doFormatNames = true;

        [SerializeField] private LanguagesConfig _languagesConfig;
        protected LanguagesConfig LanguagesConfig => _languagesConfig;

        protected TextAsset YamlFile => _yamlFile;
        protected bool DoFormatNames => _doFormatNames;

        private string _rawFolderPath;

        protected string RawFolderPath
        {
            get => _rawFolderPath;
            set => _rawFolderPath = value;
        }

        protected virtual void OnGUI()
        {
            EditorGUILayout.BeginHorizontal();
            GUILayout.Label("Yaml File : ");
            _yamlFile = EditorGUILayout.ObjectField(_yamlFile, typeof(TextAsset), false) as TextAsset;
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            GUILayout.Label("Clear Folder If Exists : ");
            _clearFolderIfExists = EditorGUILayout.Toggle(_clearFolderIfExists);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            GUILayout.Label("Clear Objects Folder If Exists : ");
            _clearObjectsFolderIfExists = EditorGUILayout.Toggle(_clearObjectsFolderIfExists);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            GUILayout.Label("Format Names : ");
            _doFormatNames = EditorGUILayout.Toggle(_doFormatNames);
            EditorGUILayout.EndHorizontal();

            if (GUILayout.Button("Validate YAML"))
            {
                ValidateYaml();
            }

            if (GUILayout.Button("Create Assets"))
            {
                CreateAssets();
            }

            if (GUILayout.Button("Initialize Assets"))
            {
                InitializeAssets();
            }

            EditorGUILayout.BeginHorizontal();
            GUILayout.Label("Languages Config : ");
            _languagesConfig =
                EditorGUILayout.ObjectField(_languagesConfig, typeof(LanguagesConfig), false) as LanguagesConfig;
            EditorGUILayout.EndHorizontal();

            if (GUILayout.Button("Validate Localization"))
            {
                ValidateLocalization();
            }

            if (GUILayout.Button("Localize"))
            {
                Localize();
            }

            EditorGUILayout.BeginHorizontal();
            GUILayout.Label("____________________________________________________________________________________" +
                            "____________________________________________________________________________________" +
                            "____________________________________________________________________________________" +
                            "____________________________________________________________________________________");
            EditorGUILayout.EndHorizontal();

            if (GUILayout.Button("Run Everything"))
            {
                ValidateYaml();
                CreateAssets();
                InitializeAssets();
                ValidateLocalization(throwException: true);
                Localize();
            }
        }

        protected abstract void ValidateYaml();

        protected abstract void CreateAssets();

        protected abstract void InitializeAssets();

        protected abstract void ValidateLocalization(bool throwException = false);

        protected abstract void Localize();

        protected void ValidateDirectoryPath()
        {
            if (Directory.Exists(_rawFolderPath))
            {
                if (_clearFolderIfExists)
                {
                    Debug.Log($"Folder {_rawFolderPath} already exists. " +
                              $"Clearing the folder.");
                    Directory.Delete(_rawFolderPath, true);
                    Directory.CreateDirectory(_rawFolderPath);

                    return;
                }
                else if (_clearObjectsFolderIfExists == false)
                {
                    Debug.LogError($"Folder {_rawFolderPath} already exists. Generating objects here later might result in extra assets." +
                                   $"Please delete it or set the clear dialogue folder if exists flag.");

                    throw new System.Exception();
                }
            }

            Directory.CreateDirectory(_rawFolderPath);
        }

        protected void CreateObjectsDirectory()
        {
            string rawObjectsDirectoryPath = Pathk.CreatePath(_rawFolderPath, "Objects");

            if (Directory.Exists(rawObjectsDirectoryPath) && _clearObjectsFolderIfExists)
            {
                Directory.Delete(rawObjectsDirectoryPath, true);
            }

            if (!Directory.Exists(rawObjectsDirectoryPath))
            {
                Directory.CreateDirectory(rawObjectsDirectoryPath);
            }
        }

        protected string FormatName(string objectName, string ending)
        {
            if (objectName.ToLower().EndsWith(ending.ToLower()))
            {
                return objectName;
            }

            if (objectName.EndsWith("_"))
            {
                objectName = objectName.Substring(0, objectName.Length - 1);
            }

            if (ending.StartsWith("_"))
            {
                ending = ending.Substring(1);
            }

            return objectName + "_" + ending;
        }
    }
}
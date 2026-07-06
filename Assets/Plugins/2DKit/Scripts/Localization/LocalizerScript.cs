using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEditor;
using Kit.IO;
using UnityEngine.Serialization;

namespace Kit.Localization
{
    public class LocalizerScript : MonoBehaviour
    {
        [SerializeField]
        private string _localizableClassName;
        
        [SerializeField]
        private string _localizableNamespace;

        [FormerlySerializedAs("csvFile")]
        [SerializeField]
        private TextAsset _csvFile;

        [FormerlySerializedAs("linesPath")]
        [SerializeField]
        private string _linesPath;

        [SerializeField]
        private LanguagesConfig _languagesConfig;

        private char _separator = ';';
        private char _lineSeparator = '\n';

        private List<ILocalizable> _allLocalizables = new();
        private List<ILocalizable> _updatedLocalizables = new();

#if UNITY_EDITOR
        private void Match(Localize localizedLine)
        {
            foreach (ILocalizable localizable in _allLocalizables)
            {
                if (localizable.LocalizableName == localizedLine.LineName)
                {
                    localizable.Localize(localizedLine);
                    _updatedLocalizables.Add(localizable);
                    return;
                }
            }
        }

        public void ValidateLocalization()
        {
            LoadResources();
            
            string fullClassName = $"{_localizableNamespace}.{_localizableClassName}";
            
            if (String.IsNullOrEmpty(_localizableNamespace))
            {
                fullClassName = _localizableClassName;
            }
            
            Type type = Type.GetType(fullClassName);

            if (type == null)
            {
                Debug.LogError($"Type {_localizableClassName} not found. Please check if the class name is correct.");
                return;
            }

            if (type.GetInterfaces().Contains(typeof(ILocalizable)) == false)
            {
                Debug.LogError($"Type {_localizableClassName} doesn't implement ILocalizable interface.");
                return;
            }

            // Load csv file

            List<List<string>> fileData = CsvReader.Read(_csvFile.text, columnSeparator: ';');
            fileData.RemoveAt(0);

            StringBuilder sb = new StringBuilder();

            sb.AppendLine("Objects not localized:");

            List<string> inputLinesNames = fileData.Select(x => x[0]).ToList();
            inputLinesNames = inputLinesNames.Where(x => x != "").ToList();

            List<string> objectsNames = _allLocalizables.Select(x => x.LocalizableName).ToList();

            List<string> lineNamesMissingLocalizationFromCsv = objectsNames.Except(inputLinesNames).ToList();
            List<string> inputLinesFromCsvMissingObjects = inputLinesNames.Except(objectsNames).ToList();

            sb.AppendLine(
                $"Objects missing localization from the csv file: {lineNamesMissingLocalizationFromCsv.Count}");

            foreach (string lineName in lineNamesMissingLocalizationFromCsv)
            {
                sb.AppendLine(lineName);
            }

            sb.AppendLine(
                $"Localization from the csv file missing game objects: {inputLinesFromCsvMissingObjects.Count}");

            foreach (string lineName in inputLinesFromCsvMissingObjects)
            {
                sb.AppendLine(lineName);
            }

            Debug.Log(sb.ToString());
        }

        private void LoadResources()
        {
            ScriptableObject[] allScriptableObjects = Resources.LoadAll<ScriptableObject>(_linesPath);

            foreach (ScriptableObject scriptableObject in allScriptableObjects)
            {
                if (scriptableObject is ILocalizable localizable)
                {
                    if (_localizableClassName.Length == 0)
                    {
                        Debug.LogError("Please set the localizable class name.");
                        continue;
                    }
                    
                    List<Type> objectTypes = GetAllTypesOfObject(scriptableObject);
                    
                    foreach (Type type in objectTypes)
                    {
                        if (type.Name == _localizableClassName)
                        {
                            _allLocalizables.Add(localizable);
                            break;
                        }
                    }
                }
            }
            
            if (_allLocalizables.Count == 0)
            {
                Debug.LogError($"No localizables found in {_linesPath}. Please check if the path is correct.");
            }
        }

        private void LoadLocalizes()
        {
            List<List<string>> fileData = CsvReader.Read(_csvFile.text, columnSeparator: ';');

            List<string> headers = fileData[0];
            fileData.RemoveAt(0);

            foreach (List<string> lineData in fileData)
            {
                if (lineData[0] == "end")
                {
                    break;
                }

                if (lineData[0].Trim() == "")
                {
                    continue;
                }

                for (int i = 0; i < lineData.Count; i++)
                {
                    lineData[i] = lineData[i].Replace("\r", "");
                    lineData[i] = lineData[i].Replace("\"\"", "\"");

                    lineData[i] = lineData[i].Replace("…", "...");

                    lineData[i] = lineData[i].Replace('“', '"');
                    lineData[i] = lineData[i].Replace('”', '"');
                    lineData[i] = lineData[i].Replace('«', '"');
                    lineData[i] = lineData[i].Replace('»', '"');
                }

                Localize localize = new Localize(lineData, headers, _languagesConfig);

                Match(localize);
            }
        }

        private void SaveLines()
        {
            foreach (ILocalizable localizable in _updatedLocalizables)
            {
                EditorUtility.SetDirty(localizable as UnityEngine.Object);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        public void UpdateAllText()
        {
            _allLocalizables.Clear();
            _updatedLocalizables.Clear();

            LoadResources();

            LoadLocalizes();

            SaveLines();

            Debug.Log($"Localization updated for {_updatedLocalizables.Count} objects.");
        }

        private List<Type> GetAllTypesOfObject(ScriptableObject scriptableObject)
        {
            List<Type> types = new List<Type>();
            
            types.Add(scriptableObject.GetType());
            
            Type baseType = scriptableObject.GetType().BaseType;
            
            while (baseType != null)
            {
                types.Add(baseType);
                baseType = baseType.BaseType;
            }
            
            return types;
        }
#endif
    }
}

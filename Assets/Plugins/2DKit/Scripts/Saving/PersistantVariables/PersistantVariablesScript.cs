using System;
using System.Collections.Generic;
using UnityEngine;
using NaughtyAttributes;
using UnityEngine.Serialization;

namespace Kit.Saving.PersistantVariables
{
    public enum PersistantVariableClass
    {
        Bool,
        Int,
        Float
    }

    [Serializable]
    public class PersistantVariable
    {
        [SerializeField]
        private string _variableName;
        public string VariableName => _variableName;

        [SerializeField]
        private PersistantVariableClass _variableClass;
        public PersistantVariableClass VariableClass => _variableClass;

        [AllowNesting, ShowIf(nameof(_variableClass), PersistantVariableClass.Bool)]
        [SerializeField]
        private bool _boolValue;
        public bool BoolValue => _boolValue;

        [AllowNesting, ShowIf(nameof(_variableClass), PersistantVariableClass.Int)]
        [SerializeField]
        private int _intValue;
        public int IntValue => _intValue;

        [AllowNesting, ShowIf(nameof(_variableClass), PersistantVariableClass.Float)]
        [SerializeField]
        private float _floatValue;
        public float FloatValue => _floatValue;

        public void SetValue(bool value)
        {
            if (VariableClass != PersistantVariableClass.Bool)
            {
                Debug.LogError("Trying to set a bool value to a variable that is not of type Bool.");
                return;
            }

            _boolValue = value;
        }

        public void SetValue(int value)
        {
            if (VariableClass != PersistantVariableClass.Int)
            {
                Debug.LogError("Trying to set an int value to a variable that is not of type Int.");
                return;
            }

            _intValue = value;
        }

        public void SetValue(float value)
        {
            if (VariableClass != PersistantVariableClass.Float)
            {
                Debug.LogError("Trying to set a float value to a variable that is not of type Float.");
                return;
            }

            _floatValue = value;
        }
    }

    public class PersistantVariablesScript : MonoBehaviour, ISaveable
    {
        private static PersistantVariablesScript _instance;
        public static PersistantVariablesScript Instance => _instance;

        [SerializeField]
        private CommonVariables _commonVariables;
        public IReadOnlyList<PersistantVariable> CommonVariables => _commonVariables.Variables;

        [SerializeField]
        private List<PersistantVariable> _sceneVariables = new();
        public IReadOnlyList<PersistantVariable> SceneVariables => _sceneVariables;

        private Dictionary<string, PersistantVariable> _variablesDictionary = new();
        public IReadOnlyDictionary<string, PersistantVariable> VariablesDictionary => _variablesDictionary;

        private void Awake()
        {
            _instance = this;

            foreach (PersistantVariable variable in _commonVariables.Variables)
            {
                if (_variablesDictionary.ContainsKey(variable.VariableName))
                {
                    Debug.LogError("Duplicate variable name " + variable.VariableName + " found in CommonVariables. " +
                                   "Variable names must be unique.");
                    continue;
                }

                _variablesDictionary.Add(variable.VariableName, variable);
            }

            foreach (PersistantVariable variable in _sceneVariables)
            {
                if (_variablesDictionary.ContainsKey(variable.VariableName))
                {
                    Debug.LogError("Duplicate variable name " + variable.VariableName + " found in SceneVariables. " +
                                   "Variable names must be unique.");
                    continue;
                }

                _variablesDictionary.Add(variable.VariableName, variable);
            }
        }

        public void SetVariable(string variableName, bool value)
        {
            if (_variablesDictionary.ContainsKey(variableName) == false)
            {
                Debug.LogError("Variable " + variableName + " not found in PersistentVariablesScript.");
                return;
            }

            _variablesDictionary[variableName].SetValue(value);
        }

        public void SetVariable(string variableName, int value)
        {
            if (_variablesDictionary.ContainsKey(variableName) == false)
            {
                Debug.LogError("Variable " + variableName + " not found in PersistentVariablesScript.");
                return;
            }

            _variablesDictionary[variableName].SetValue(value);
        }

        public void SetVariable(string variableName, float value)
        {
            if (_variablesDictionary.ContainsKey(variableName) == false)
            {
                Debug.LogError("Variable " + variableName + " not found in PersistentVariablesScript.");
                return;
            }

            _variablesDictionary[variableName].SetValue(value);
        }

        public T GetVariable<T>(string variableName)
        {
            if (_variablesDictionary.ContainsKey(variableName) == false)
            {
                Debug.LogError("Variable " + variableName + " not found in PersistentVariablesScript.");

                if (typeof(T) == typeof(bool))
                {
                    return (T)(object)false;
                }
                if (typeof(T) == typeof(int))
                {
                    return (T)(object)0;
                }
                if (typeof(T) == typeof(float))
                {
                    return (T)(object)0f;
                }

                Debug.LogError($"Trying to get a default value of type {typeof(T)} from a variable type that is not supported.");
                return default;
            }

            PersistantVariable variable = _variablesDictionary[variableName];

            if (typeof(T) == typeof(bool) && variable.VariableClass == PersistantVariableClass.Bool)
            {
                return (T)(object)variable.BoolValue;
            }
            if (typeof(T) == typeof(int) && variable.VariableClass == PersistantVariableClass.Int)
            {
                return (T)(object)variable.IntValue;
            }
            if (typeof(T) == typeof(float) && variable.VariableClass == PersistantVariableClass.Float)
            {
                return (T)(object)variable.FloatValue;
            }

            Debug.LogError($"Trying to get a value of type {typeof(T)} from a variable that is of type {variable.VariableClass}.");
            return default;
        }

        private void OnDestroy()
        {
            _instance = null;
        }

        public void Save()
        {
            foreach (PersistantVariable commonVariable in _commonVariables.Variables)
            {
                switch (commonVariable.VariableClass)
                {
                    case PersistantVariableClass.Bool:
                        SaveSystem.SavePrefs.SetBool("CommonVariable" + commonVariable.VariableName, commonVariable.BoolValue);
                        break;
                    case PersistantVariableClass.Int:
                        SaveSystem.SavePrefs.SetInt("CommonVariable" + commonVariable.VariableName, commonVariable.IntValue);
                        break;
                    case PersistantVariableClass.Float:
                        SaveSystem.SavePrefs.SetFloat("CommonVariable" + commonVariable.VariableName, commonVariable.FloatValue);
                        break;
                }
            }

            foreach (PersistantVariable sceneVariable in _sceneVariables)
            {
                switch (sceneVariable.VariableClass)
                {
                    case PersistantVariableClass.Bool:
                        SaveSystem.SavePrefs.SetBool("SceneVariable" + sceneVariable.VariableName,
                            sceneVariable.BoolValue, sceneSensitive: true);
                        break;
                    case PersistantVariableClass.Int:
                        SaveSystem.SavePrefs.SetInt("SceneVariable" + sceneVariable.VariableName, sceneVariable.IntValue,
                            sceneSensitive: true);
                        break;
                    case PersistantVariableClass.Float:
                        SaveSystem.SavePrefs.SetFloat("SceneVariable" + sceneVariable.VariableName, sceneVariable.FloatValue,
                            sceneSensitive: true);
                        break;
                }
            }
        }

        public void Load()
        {
            foreach (PersistantVariable commonVariable in _commonVariables.Variables)
            {
                switch (commonVariable.VariableClass)
                {
                    case PersistantVariableClass.Bool:
                        commonVariable.SetValue(SaveSystem.SavePrefs.GetBool("CommonVariable" + commonVariable.VariableName));
                        break;
                    case PersistantVariableClass.Int:
                        commonVariable.SetValue(SaveSystem.SavePrefs.GetInt("CommonVariable" + commonVariable.VariableName));
                        break;
                    case PersistantVariableClass.Float:
                        commonVariable.SetValue(SaveSystem.SavePrefs.GetFloat("CommonVariable" + commonVariable.VariableName));
                        break;
                }
            }

            foreach (PersistantVariable sceneVariable in _sceneVariables)
            {
                switch (sceneVariable.VariableClass)
                {
                    case PersistantVariableClass.Bool:
                        sceneVariable.SetValue(SaveSystem.SavePrefs.GetBool("SceneVariable" + sceneVariable.VariableName,
                            sceneSensitive: true));
                        break;
                    case PersistantVariableClass.Int:
                        sceneVariable.SetValue(SaveSystem.SavePrefs.GetInt("SceneVariable" + sceneVariable.VariableName,
                            sceneSensitive: true));
                        break;
                    case PersistantVariableClass.Float:
                        sceneVariable.SetValue(SaveSystem.SavePrefs.GetFloat("SceneVariable" + sceneVariable.VariableName,
                            sceneSensitive: true));
                        break;
                }
            }
        }
    }
}

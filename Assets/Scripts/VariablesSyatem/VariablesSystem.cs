using System;
using Kit.Settings;
using UnityEngine;

[DefaultExecutionOrder(-90)] // After SettingsScript, but still early
public class VariablesSystem : MonoBehaviour
{
    private static VariablesSystem _instance;
    public static VariablesSystem Instance => _instance;

    [SerializeField]
    private Variables _variables;
    public Variables Variables => _variables;

    private Difficulty _currentDifficulty = Difficulty.Standard;
    public Difficulty CurrentDifficulty => _currentDifficulty;

    private void Awake()
    {
        _instance = this;
    }

    private void Start()
    {
        LoadDifficulty();

        SettingsScript.OnSettingsAppliedEvent += OnSettingsApplied;
    }

    private void OnSettingsApplied()
    {
        LoadDifficulty();
    }

    private void LoadDifficulty()
    {
        ChoosableSetting difficultySetting = SettingsScript.Instance.ChoosableSettingWithName("Difficulty");

        if (difficultySetting == null)
        {
            Debug.LogError("Difficulty setting not found! Defaulting to Standard.");
            _currentDifficulty = Difficulty.Standard;
        }
        else
        {
            _currentDifficulty = difficultySetting.GetCurrentEnumValue<Difficulty>();
        }
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }

        SettingsScript.OnSettingsAppliedEvent -= OnSettingsApplied;
    }
}

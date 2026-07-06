using System;
using System.Collections.Generic;
using UnityEngine;
using Kit.Localization;

namespace Kit.Settings
{
    [CreateAssetMenu(menuName = "Kit/Settings/ChoosableSetting")]
    public class ChoosableSetting: ScriptableObject, ISetting
    {
        [SerializeField]
        private string _name;
        public string Name => _name;
        
        [SerializeField]
        private TextData _settingNameTextData;
        public TextData NameTextData => _settingNameTextData;

        [SerializeField]
        private string _defaultValue;

        [SerializeField]
        private List<SettingValue> _values;
        public List<SettingValue> Values => _values;

        private string _currentValue;
        public string CurrentValue => _currentValue;
        
        public T GetCurrentEnumValue<T>()
        {
            return (T)Enum.Parse(typeof(T), _currentValue);
        }
        
        public bool GetCurrentBoolValue()
        {
            return bool.Parse(_currentValue);
        }

        public TextData CurrentValueTextData()
        {
            foreach (SettingValue value in _values)
            {
                if (value.Value == _currentValue)
                {
                    return value.TextData;
                }
            }

            Debug.LogError($"Value {_currentValue} not found for setting {_name}");
            return new TextData("Error");
        }
        
        public virtual void Apply()
        {
            
        }

        private bool ValidateValue(string valueToValidate)
        {
            if (string.IsNullOrEmpty(valueToValidate))
            {
                return false;
            }

            foreach (SettingValue value in _values)
            {
                if (value.Value == valueToValidate)
                {
                    return true;
                }
            }

            Debug.LogError($"Incorrect value loaded: {valueToValidate} for setting: {_name}. Default value will be used");
            return false;
        }

        public void LoadValue()
        {
            string value = SettingsScript.Instance.SettingsCustomPrefs.GetString(_name);

            if (!ValidateValue(value))
            {
                value = _defaultValue;
            }
            
            _currentValue = value ?? _defaultValue;
        }

        private void SaveValue()
        {
            SettingsScript.Instance.SettingsCustomPrefs.SetString(_name, _currentValue);
        }
        
        public void SaveValue<TEnum>(TEnum value)
        {
            _currentValue = value.ToString();
            SaveValue();
        }
        
        public void SaveValue(string value)
        {
            _currentValue = value;
            SaveValue();
        }

        public void ResetValue()
        {
            _currentValue = _defaultValue;
            SaveValue();
        }
    }
}
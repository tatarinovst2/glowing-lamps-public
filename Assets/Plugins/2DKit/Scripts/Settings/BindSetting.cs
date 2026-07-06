using System;
using UnityEngine;
using Kit.Controls;
using Kit.Localization;
using UnityEngine.Serialization;

namespace Kit.Settings
{
	[CreateAssetMenu(menuName = "Kit/Settings/BindSetting")]
	public class BindSetting: ScriptableObject, ISetting
	{
        [FormerlySerializedAs("_settingName")]
        [SerializeField]
        private string _name;
        public string Name => _name;

        [SerializeField]
        private TextData _nameTextData;
        public TextData NameTextData => _nameTextData;
        
        public TextData CurrentValueTextData()
        {
            return new TextData(_currentValue.ToString());
        }
        
        [SerializeField]
        [FormerlySerializedAs("BindName")]
        private string _bindName;
        
        private KeyboardAndMouseBindKey _currentValue;

        public Bind Bind()
        {
            if (ControlsScript.InGameControls.Contains(_bindName))
            {
                return ControlsScript.InGameControls.BindWithName(_bindName);
            }
            
            if (ControlsScript.UIControls.Contains(_bindName))
            {
                return ControlsScript.UIControls.BindWithName(_bindName);
            }

            Debug.LogError("No bind with name: " + _bindName);
            return null;
        }      
        
        public virtual void Apply()
        {
            
        }

        public void LoadValue()
        {
            string enumValue = SettingsScript.Instance.SettingsCustomPrefs.GetString(_bindName);
            
            if (string.IsNullOrEmpty(enumValue))
            {
                _currentValue = DefaultValue();
                return;
            }
            
            if (Enum.TryParse<KeyboardAndMouseBindKey>(enumValue, out var bindKey))
            {
                _currentValue = bindKey;
            }
            else
            {
                _currentValue = DefaultValue();
                
                Debug.LogError("Incorrect load value for: " + _bindName + ". Default value will be used");
                return;
            }

            if (ControlsScript.InGameControls.Contains(_bindName))
            {
                ControlsScript.InGameControls.BindWithName(_bindName).SetKeyboardBind(_currentValue);
            }
            else
            {
                ControlsScript.UIControls.BindWithName(_bindName).SetKeyboardBind(_currentValue);
            }
        }

        private KeyboardAndMouseBindKey DefaultValue()
        {
            if (ControlsScript.InGameControls.Contains(_bindName))
            {
                return ControlsScript.InGameControls.BindWithName(_bindName).KeyboardAndMouseBindKey;
            }
            else
            {
                return ControlsScript.UIControls.BindWithName(_bindName).KeyboardAndMouseBindKey;
            }
        }
        
        private void SaveValue()
        {
            SettingsScript.Instance.SettingsCustomPrefs.SetString(_bindName, _currentValue.ToString());
        }

        public void SaveValue(KeyboardAndMouseBindKey enumValue)
        {
            _currentValue = enumValue;
            SettingsScript.Instance.SettingsCustomPrefs.SetString(_bindName, enumValue.ToString());
        }
        
        public void ResetValue()
        {
            _currentValue = DefaultValue();
            SaveValue();
        }
    }
}

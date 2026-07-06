using UnityEngine;
using Kit.Localization;

namespace Kit.Settings
{
    [CreateAssetMenu(menuName = "Kit/Settings/SlidableSetting")]
    public class SlidableSetting: ScriptableObject, ISetting
    {
        [SerializeField]
        private string _name;
        public string Name => _name;
        
        [SerializeField]
        private TextData _settingNameTextData;
        public TextData NameTextData => _settingNameTextData;
        
        public TextData CurrentValueTextData()
        {
            return new TextData(_currentValue.ToString());
        }

        [SerializeField]
        private int _defaultValue;
        
        [SerializeField]
        private int _minValue;
        public int MinValue => _minValue;
        
        [SerializeField]
        private int _maxValue;
        public int MaxValue => _maxValue;

        private int _currentValue;
        public int CurrentValue => _currentValue;

        public virtual void Apply()
        {
            
        }

        public void LoadValue()
        {
            int value;

            if (SettingsScript.Instance.SettingsCustomPrefs.HasKey(_name) == false)
            {
                value = _defaultValue;
            }
            else
            {
                value = SettingsScript.Instance.SettingsCustomPrefs.GetInt(_name);
            }

            _currentValue = value;
        }

        private void SaveValue()
        {
            SettingsScript.Instance.SettingsCustomPrefs.SetInt(_name, _currentValue);
        }

        public void SaveValue(int value)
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
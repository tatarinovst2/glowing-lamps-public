using UnityEngine;
using Kit.Localization;


namespace Kit.Settings
{
    [System.Serializable]
    public class SettingValue
    {
        [SerializeField] 
        private string _value;
        public string Value => _value;

        [SerializeField]
        private TextData _textData;
        public TextData TextData => _textData;
    }
}
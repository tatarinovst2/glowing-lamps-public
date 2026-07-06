using UnityEngine;
using Kit.Settings;

namespace Kit.Localization
{
    public class LocalizationSystem : MonoBehaviour
    {
        private static LocalizationSystem _instance;
        public static LocalizationSystem Instance => _instance;

        [SerializeField]
        private LanguagesConfig _languagesConfig;
        public LanguagesConfig LanguagesConfig => _languagesConfig;

        private Language _currentLanguage;
        public Language CurrentLanguage => _currentLanguage;

        public delegate void OnLanguageChanged();
        public static event OnLanguageChanged OnLanguageChangedEvent;

        private void Awake()
        {
            _instance = this;

            if (_languagesConfig == null)
            {
                Debug.LogError($"Languages config is not set in {nameof(LocalizationSystem)}");
            }
        }

        private void Start()
        {
            string currentLanguageCode = SettingsScript.Instance.ChoosableSettingWithName("Language").CurrentValue;

            _currentLanguage = _languagesConfig.GetLanguageByCode(currentLanguageCode);

            SettingsScript.OnSettingsAppliedEvent += OnSettingsApplied;
        }

        private void OnSettingsApplied()
        {
            Language previousLanguage = _currentLanguage;
        
            string currentLanguageCode = SettingsScript.Instance.ChoosableSettingWithName("Language").CurrentValue;
        
            _currentLanguage = _languagesConfig.GetLanguageByCode(currentLanguageCode);

            if (_currentLanguage != previousLanguage)
            {
                OnLanguageChangedEvent?.Invoke();
            }
        }

        private void OnDestroy()
        {
            _instance = null;
        
            SettingsScript.OnSettingsAppliedEvent -= OnSettingsApplied;
        }

        public string[] GetLanguageCodes()
        {
            string[] languageCodes = new string[_languagesConfig.Languages.Length];
            
            for (int i = 0; i < _languagesConfig.Languages.Length; i++)
            {
                languageCodes[i] = _languagesConfig.Languages[i].LanguageCode;
            }

            return languageCodes;
        }
    }
}

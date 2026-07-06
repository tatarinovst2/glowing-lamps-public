using System;
using UnityEngine;

namespace Kit.Localization
{
    [Serializable]
    [CreateAssetMenu(fileName = "LanguagesConfig", menuName = "Kit/Localization/LanguagesConfig")]
    public class LanguagesConfig : ScriptableObject
    {
        [SerializeField]
        private Language[] _languages = Array.Empty<Language>();
        public Language[] Languages => _languages;
        
        public Language GetLanguageByCode(string languageCode)
        {
            foreach (Language language in _languages)
            {
                if (language.LanguageCode.Trim() == languageCode.Trim())
                {
                    return language;
                }
            }

            Debug.LogError($"Language with code {languageCode} is not found!");
            return null;
        }
    }
}
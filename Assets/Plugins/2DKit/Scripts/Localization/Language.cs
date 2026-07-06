using UnityEngine;

namespace Kit.Localization
{
    [CreateAssetMenu(fileName = "Language", menuName = "Kit/Localization/Language")]
    public class Language : ScriptableObject
    {
        [SerializeField]
        private string _languageCode;
        public string LanguageCode => _languageCode;
        [SerializeField]
        private string _languageName;
        public string LanguageName => _languageName;
        [SerializeField]
        private string _localLanguageName;
        public string LocalLanguageName => _localLanguageName;
    }
}

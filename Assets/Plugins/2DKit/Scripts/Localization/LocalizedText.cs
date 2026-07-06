using UnityEngine;

namespace Kit.Localization
{
    [System.Serializable]
    public class LocalizedText
    {
        [SerializeField]
        private Language _language;
        public Language Language => _language;
        [SerializeField]
        [TextArea]
        private string _text;
        public string Text => _text;

        public LocalizedText(Language language, string text)
        {
            _language = language;
            _text = text;
        }

        public override string ToString()
        {
            return $"LocalizedText: Language: {_language}, Text: {_text.Substring(0, Mathf.Min(20, _text.Length))}...";
        }
    }
}

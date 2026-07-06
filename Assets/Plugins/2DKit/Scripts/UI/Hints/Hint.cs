using Kit.Controls;
using Kit.Localization;
using UnityEngine;

namespace Kit.UI
{
    [System.Serializable]
    [CreateAssetMenu(menuName="Kit/Hints/Hint")]
    public class Hint : ScriptableObject, ILocalizable
    {
        [SerializeField]
        private string _hintName;
        public string HintName => _hintName;

        [SerializeField]
        private Binder _binder;
        public Binder Binder => _binder;

        [SerializeField]
        private TextData _textData;

        public TextData TextData => _textData;

        public void Localize(Localize localizedLine)
        {
            _textData = localizedLine.TextData;
        }

        public string LocalizableName => _hintName;
    }
}

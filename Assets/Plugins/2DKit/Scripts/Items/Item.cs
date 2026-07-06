using System.Collections;
using System.Collections.Generic;
using Kit.Localization;
using Kit.UI;
using UnityEngine;
using UnityEngine.Serialization;

namespace Kit.Items
{
    [System.Serializable]
    [CreateAssetMenu(menuName = "Kit/Item")]
    public class Item : ScriptableObject, ILocalizable, IAdderPresenterable
    {
        [FormerlySerializedAs("_itemName")]
        [Header("Main variables")]
        [UnityEngine.Serialization.FormerlySerializedAs("resourceName")]
        [SerializeField]
        private string _name;
        public string Name => _name;

        [SerializeField]
        private TextData _textData;
        public TextData TextData => _textData;

        [UnityEngine.Serialization.FormerlySerializedAs("isBasic")]
        [SerializeField]
        private bool _isBasic;
        public bool IsBasic => _isBasic;

        [SerializeField]
        private Sprite _sprite;
        public Sprite Sprite => _sprite;

        public Sprite AdderPresenterSprite => _sprite;

        [SerializeField]
        [UnityEngine.Serialization.FormerlySerializedAs("maxAmount")]
        private int _maxAmount;

        public int MaxAmount => _maxAmount;

        public void Localize(Localize localizedLine)
        {
            _textData = localizedLine.TextData;
        }

        public string LocalizableName => _name;
    }
}

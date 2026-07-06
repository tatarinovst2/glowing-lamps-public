using Kit.Localization;
using Kit.UI;
using UnityEngine;
using UnityEngine.Serialization;

namespace Kit.Weapons
{
    [System.Serializable]
    [CreateAssetMenu(menuName = "Kit/Weapons/Weapon")]
    public class Weapon : ScriptableObject, IAdderPresenterable, ILocalizable
    {
        [SerializeField]
        private string _weaponName;
        public string WeaponName => _weaponName;

        public string LocalizableName => _weaponName;

        [SerializeField]
        private TextData _textData;
        public TextData TextData => _textData;

        [SerializeField]
        private bool _isChoosableFromChooser = true;
        public bool IsChoosableFromChooser => _isChoosableFromChooser;

        [SerializeField]
        private Sprite _icon;
        public Sprite Icon => _icon;

        [SerializeField]
        private Sprite _iconSmall;
        public Sprite IconSmall => _iconSmall;

        public Sprite AdderPresenterSprite => _iconSmall;

        [SerializeField]
        private Sprite _iconSelected;
        public Sprite IconSelected => _iconSelected;

        [SerializeField]
        private GameObject _weaponPrefab;
        public GameObject WeaponPrefab => _weaponPrefab;

        [SerializeField]
        private int _maxAmount = 1;
        public int MaxAmount => _maxAmount;

        [SerializeField]
        private bool _canBeReturnedTo = true;
        public bool CanBeReturnedTo => _canBeReturnedTo;

        [SerializeField]
        private bool _returnToPreviousWeaponWhenFullyUsed = true;
        public bool ReturnToPreviousWeaponWhenFullyUsed => _returnToPreviousWeaponWhenFullyUsed;

        private bool _encountered;
        public bool Encountered => _encountered;

        public void SetEncountered(bool encountered)
        {
            _encountered = encountered;
        }

        public void Localize(Localize localizedLine)
        {
            _textData = localizedLine.TextData;
        }
    }
}

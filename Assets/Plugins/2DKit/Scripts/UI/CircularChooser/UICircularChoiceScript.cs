using System;
using UnityEngine;
using UnityEngine.UI;

namespace Kit.UI
{
    public abstract class UICircularChoiceScript : MonoBehaviour
    {
        private Sprite _icon;
        public Sprite Icon => _icon;

        private Sprite _iconSelected;
        public Sprite IconSelected => _iconSelected;

        [SerializeField]
        private Image _image;

        [SerializeField]
        private Image _backgroundImage;
        [SerializeField]
        private Sprite _backgroundChosenSprite;
        [SerializeField]
        private Sprite _backgroundNotChosenSprite;

        public void Configure(Sprite icon, Sprite iconSelected)
        {
            _icon = icon;
            _iconSelected = iconSelected;
            
            _image.sprite = _icon;
        }

        public void OnSetTemporaryChoice(UICircularChoiceScript currentChoice)
        {
            if (currentChoice == this)
            {
                OnSelected();
            }
            else
            {
                OnDeselected();
            }
        }

        private void OnSelected()
        {
            _image.sprite = _iconSelected;
            _backgroundImage.sprite = _backgroundChosenSprite;
        }

        private void OnDeselected()
        {
            _image.sprite = _icon;
            _backgroundImage.sprite = _backgroundNotChosenSprite;
        }
    }
}
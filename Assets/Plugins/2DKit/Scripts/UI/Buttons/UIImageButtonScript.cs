using System;
using UnityEngine;
using UnityEngine.UI;
using Kit.Controls;

namespace Kit.UI
{
    public class UIImageButtonScript : UIButtonScript
    {
        [SerializeField]
        private Color _notChosenBackgroundColor = Color.white;
        [SerializeField]
        private Color _notChosenBorderColor = Color.white;

        [SerializeField]
        private Color _chosenBackgroundColor = Color.white;
        [SerializeField]
        private Color _chosenBorderColor = Color.white;

        [SerializeField]
        private Color _secondaryBackgroundColor = Color.white;
        [SerializeField]
        private Color _secondaryBorderColor = Color.white;

        [SerializeField]
        private Color _secondaryChosenBackgroundColor = Color.white;
        [SerializeField]
        private Color _secondaryChosenBorderColor = Color.white;

        [SerializeField]
        private Color _tertiaryBackgroundColor = Color.white;
        [SerializeField]
        private Color _tertiaryBorderColor = Color.white;

        [SerializeField]
        private Color _tertiaryChosenBackgroundColor = Color.white;
        private Color _tertiaryChosenBorderColor = Color.white;

        [SerializeField]
        private float _extraMouseOffset;

        private UIImagePresenterScript _uiImagePresenterScript;
        public UIImagePresenterScript UIImagePresenterScript => _uiImagePresenterScript;
        private RectTransform _rectTransform;

        protected virtual void Awake()
        {
            _uiImagePresenterScript = GetComponent<UIImagePresenterScript>();

            if (_uiImagePresenterScript == null)
            {
                Debug.LogError("UIImagePresenterScript is null");
            }

            _rectTransform = GetComponent<RectTransform>();
        }

        protected virtual void UpdatePresenter()
        {
            switch (ButtonPresenterState)
            {
                case ButtonPresenterState.Disabled:
                    _uiImagePresenterScript.Hide();
                    break;

                case ButtonPresenterState.Secondary:
                    _uiImagePresenterScript.Show();

                    if (_uiImagePresenterScript.Border != null)
                    {
                        _uiImagePresenterScript.Border.color = _secondaryBorderColor;
                    }

                    if (_uiImagePresenterScript.Background != null)
                    {
                        _uiImagePresenterScript.Background.color = _secondaryBackgroundColor;
                    }

                    break;

                case ButtonPresenterState.SecondaryChosen:
                    _uiImagePresenterScript.Show();

                    if (_uiImagePresenterScript.Border != null)
                    {
                        _uiImagePresenterScript.Border.color = _secondaryChosenBorderColor;
                    }

                    if (_uiImagePresenterScript.Background != null)
                    {
                        _uiImagePresenterScript.Background.color = _secondaryChosenBackgroundColor;
                    }

                    break;

                case ButtonPresenterState.Primary:
                    _uiImagePresenterScript.Show();

                    if (_uiImagePresenterScript.Border != null)
                    {
                        _uiImagePresenterScript.Border.color = _notChosenBorderColor;
                    }

                    if (_uiImagePresenterScript.Background != null)
                    {
                        _uiImagePresenterScript.Background.color = _notChosenBackgroundColor;
                    }

                    break;

                case ButtonPresenterState.PrimaryChosen:
                    _uiImagePresenterScript.Show();

                    if (_uiImagePresenterScript.Border != null)
                    {
                        _uiImagePresenterScript.Border.color = _chosenBorderColor;
                    }

                    if (_uiImagePresenterScript.Background != null)
                    {
                        _uiImagePresenterScript.Background.color = _chosenBackgroundColor;
                    }

                    break;

                case ButtonPresenterState.Tertiary:
                    _uiImagePresenterScript.Show();

                    if (_uiImagePresenterScript.Border != null)
                    {
                        _uiImagePresenterScript.Border.color = _tertiaryBorderColor;
                    }

                    if (_uiImagePresenterScript.Background != null)
                    {
                        _uiImagePresenterScript.Background.color = _tertiaryBackgroundColor;
                    }

                    break;

                case ButtonPresenterState.TertiaryChosen:
                    _uiImagePresenterScript.Show();

                    if (_uiImagePresenterScript.Border != null)
                    {
                        _uiImagePresenterScript.Border.color = _tertiaryChosenBorderColor;
                    }

                    if (_uiImagePresenterScript.Background != null)
                    {
                        _uiImagePresenterScript.Background.color = _tertiaryChosenBackgroundColor;
                    }

                    break;
            }
        }

        protected virtual void LateUpdate()
        {
            UpdatePresenter();
        }

        public override bool IsMousePositionInside()
        {
            Vector2 mousePosition = ControlsScript.MousePosition();

            Image image = _uiImagePresenterScript.Image;

            if (mousePosition.x >= image.rectTransform.position.x - image.rectTransform.sizeDelta.x / 2 - _extraMouseOffset &&
                mousePosition.x <= image.rectTransform.position.x + image.rectTransform.sizeDelta.x / 2 + _extraMouseOffset &&
                mousePosition.y >= image.rectTransform.position.y - image.rectTransform.sizeDelta.y / 2 - _extraMouseOffset &&
                mousePosition.y <= image.rectTransform.position.y + image.rectTransform.sizeDelta.y / 2 + _extraMouseOffset)
            {
                return true;
            }

            return false;
        }

        public override RectTransform GetBorderRectTransform()
        {
            return _rectTransform;
        }
    }
}

using System;
using UnityEngine;
using UnityEngine.UI;

namespace Kit.UI
{
    public class UIImagePresenterScript : MonoBehaviour, IStackable
    {
        public Transform Transform => transform;
        public GameObject GameObject => gameObject;

        [SerializeField]
        private Image _image;
        public Image Image => _image;

        [SerializeField]
        private float _extraBorder = 10f;

        [SerializeField]
        protected Image _border;
        public Image Border => _border;

        [SerializeField]
        protected Image _background;
        public Image Background => _background;

        [Header("Optional")]
        [SerializeField]
        private bool _scaleWithSprite;
        [SerializeField]
        private int _sizeMultiplier = 6;
        [SerializeField]
        private bool _doNotUpdateSize;

        private Sprite _sprite;

        protected UITransparencyScript _uiTransparencyScript;

        public UITransparencyScript UITransparencyScript
        {
            get
            {
                if (_uiTransparencyScript)
                {
                    return _uiTransparencyScript;
                }

                if (TryGetComponent<UITransparencyScript>(out var uiTransparencyScript))
                {
                    return uiTransparencyScript;
                }

                return null;
            }
        }
        
        public event IStackable.OnStackablesChanged OnStackablesChangedEvent;

        private void Awake()
        {
            _sprite = _image.sprite;

            if (TryGetComponent<UITransparencyScript>(out var uiTransparencyScript))
            {
                _uiTransparencyScript = uiTransparencyScript;
            }
        }

        private void UpdateImageMesh()
        {
            if (_scaleWithSprite && _sprite != null && _doNotUpdateSize == false)
            {
                _image.rectTransform.sizeDelta = _sprite.rect.size * _sizeMultiplier;
            }

            UpdateBackgroundSize();

            OnStackablesChangedEvent?.Invoke();
        }

        public void SetSprite(Sprite sprite)
        {
            _sprite = sprite;
            _image.sprite = sprite;

            UpdateImageMesh();
        }

        public void Show()
        {
            if (_uiTransparencyScript != null)
            {
                _uiTransparencyScript.IsShowed = true;
            }
            else
            {
                _image.enabled = true;

                if (_border != null)
                {
                    _border.enabled = true;
                }

                if (_background != null)
                {
                    _background.enabled = true;
                }
            }
        }

        public void Hide()
        {
            if (_uiTransparencyScript != null)
            {
                _uiTransparencyScript.IsShowed = false;
            }
            else
            {
                _image.enabled = false;

                if (_border != null)
                {
                    _border.enabled = false;
                }

                if (_background != null)
                {
                    _background.enabled = false;
                }
            }
        }

        private void UpdateBackgroundSize()
        {
            if (_doNotUpdateSize)
            {
                return;
            }

            Vector2 imageSize = _image.rectTransform.sizeDelta;

            _background.rectTransform.sizeDelta = imageSize + new Vector2(_extraBorder * 2f, _extraBorder * 2f);
            _border.rectTransform.sizeDelta = imageSize + new Vector2(_extraBorder * 2f, _extraBorder * 2f);
        }

        public float GetWidth()
        {
            return _image.rectTransform.sizeDelta.x + _extraBorder * 2f;
        }

        public float GetHeight()
        {
            return _image.rectTransform.sizeDelta.y + _extraBorder * 2f;
        }
    }
}

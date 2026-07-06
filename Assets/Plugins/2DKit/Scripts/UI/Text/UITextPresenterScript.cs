using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Kit.Localization;

namespace Kit.UI
{
    public class UITextPresenterScript : MonoBehaviour, IStackable
    {
        public Transform Transform => transform;
        public GameObject GameObject => gameObject;

        [Header("Main variables")]
        [SerializeField]
        private bool _isVertical;

        [SerializeField]
        private float _extraLength;
        [SerializeField]
        private float _borderWidth = 18f;

        [SerializeField]
        private TextData _textData;
        public TextData TextData => _textData;

        [Header("Optional")]
        [SerializeField]
        private float _minLength;
        [SerializeField]
        private float _fixedLength;
        [SerializeField]
        private float _maxLength;
        private float _distanceBetweenImageAndText = 12f;
        [SerializeField]
        private Image _image;
        public Image Image => _image;

        [Header("Links")]
        [SerializeField]
        private TextMeshProUGUI _textMeshPro;
        public TextMeshProUGUI TextMeshPro => _textMeshPro;
        [SerializeField]
        private Image _border;
        public Image Border => _border;

        [SerializeField]
        private Image _background;
        public Image Background => _background;

        private bool _doesShrink;

        private UITransparencyScript _uiTransparencyScript;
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

        protected virtual void Awake()
        {
            if (TryGetComponent<UITransparencyScript>(out var uiTransparencyScript))
            {
                _uiTransparencyScript = uiTransparencyScript;
            }
        }

        protected virtual void Start()
        {
            UpdateTextMesh();
            UpdateImage();
        }

        public void SetText(string text)
        {
            SetTextData(new TextData(text));
        }

        public void SetTextData(TextData textData)
        {
            _textData = textData;

            UpdateTextMesh();
        }

        public void SetImage(Sprite sprite)
        {
            _image.sprite = sprite;

            UpdateImage();
        }

        private void UpdateTextMesh()
        {
            _textMeshPro.text = _textData.StringForCurrentLanguage();

            UpdateObjectsPosition();
            UpdateDoesShrink();
            SetTextSize();

            OnStackablesChangedEvent?.Invoke();
        }

        private void UpdateImage()
        {
            if (_image != null && _image.sprite != null)
            {
                _image.enabled = true;

                UpdateObjectsPosition();
                UpdateDoesShrink();
                SetTextSize();

                OnStackablesChangedEvent?.Invoke();
            }
            else if (_image != null)
            {
                _image.enabled = false;
            }
        }

        private bool _isFirstUpdate = true;

        private void OnEnable()
        {
            LocalizationSystem.OnLanguageChangedEvent += OnLanguageChanged;

            if (_isFirstUpdate)
            {
                _isFirstUpdate = false;
                return;
            }

            UpdateTextMesh();
            UpdateImage();
        }

        private void OnDisable()
        {
            LocalizationSystem.OnLanguageChangedEvent -= OnLanguageChanged;
        }

        public void SetNarrowness(float narrowness)
        {
            Border.rectTransform.sizeDelta = new Vector2(narrowness, Border.rectTransform.sizeDelta.y);
            Background.rectTransform.sizeDelta = new Vector2(narrowness, Background.rectTransform.sizeDelta.y);

            _textMeshPro.rectTransform.sizeDelta = new Vector2(narrowness - 50f, _textMeshPro.rectTransform.sizeDelta.y);
            _textMeshPro.margin = new Vector4(0f, _textMeshPro.margin.y, 0f, _textMeshPro.margin.w);
            
            UpdateObjectsPosition();
            UpdateDoesShrink();
            SetTextSize();

            OnStackablesChangedEvent?.Invoke();
        }

        private void OnLanguageChanged()
        {
            UpdateTextMesh();
        }

        private void UpdateObjectsPosition()
        {
            if (_background == null || _border == null)
            {
                return;
            }

            float textWidth = GetPreferredTextWidth();
            float textHeight = GetPreferredTextHeight();

            Vector2 backgroundSizeDelta = _background.rectTransform.sizeDelta;
            Vector2 borderSizeDelta = _border.rectTransform.sizeDelta;

            if (_image != null && _image.sprite != null)
            {
                float imageWidth = _image.rectTransform.sizeDelta.x;
                float imageHeight = _image.rectTransform.sizeDelta.y;

                if (_isVertical == false)
                {
                    borderSizeDelta =
                        new Vector2(
                            imageWidth + textWidth + 2 * (_extraLength + _borderWidth) + _distanceBetweenImageAndText,
                            borderSizeDelta.y);
                    backgroundSizeDelta =
                        new Vector2(
                            imageWidth + textWidth + 2 * (_extraLength + _borderWidth) + _distanceBetweenImageAndText,
                            backgroundSizeDelta.y);

                    _image.rectTransform.localPosition = new Vector2(
                        _border.rectTransform.localPosition.x - backgroundSizeDelta.x * 0.5f + imageWidth * 0.5f +
                        (_extraLength + _borderWidth), 0f);
                    _textMeshPro.rectTransform.localPosition = new Vector2(
                        _border.rectTransform.localPosition.x + backgroundSizeDelta.x * 0.5f - textWidth * 0.5f -
                        (_extraLength + _borderWidth), 0f);
                }
                else
                {
                    borderSizeDelta = new Vector2(_border.rectTransform.sizeDelta.x,
                        imageHeight + textHeight + 2 * (_extraLength + _borderWidth) + _distanceBetweenImageAndText);
                    backgroundSizeDelta = new Vector2(_background.rectTransform.sizeDelta.x,
                        imageHeight + textHeight + 2 * (_extraLength + _borderWidth) + _distanceBetweenImageAndText);

                    _image.rectTransform.localPosition = new Vector2(0f,
                        _border.rectTransform.localPosition.y + backgroundSizeDelta.y * 0.5f - imageHeight * 0.5f -
                        (_extraLength + _borderWidth));
                    _textMeshPro.rectTransform.localPosition = new Vector2(0f,
                        _border.rectTransform.localPosition.y - backgroundSizeDelta.y * 0.5f + textHeight * 0.5f +
                        (_extraLength + _borderWidth));
                }
            }
            else
            {
                if (_isVertical == false)
                {
                    borderSizeDelta = new Vector2(textWidth + 2 * (_extraLength + _borderWidth), borderSizeDelta.y);
                    backgroundSizeDelta =
                        new Vector2(textWidth + 2 * (_extraLength + _borderWidth), backgroundSizeDelta.y);
                }
                else
                {
                    borderSizeDelta = new Vector2(borderSizeDelta.x, textHeight + 2 * (_extraLength + _borderWidth));
                    backgroundSizeDelta = new Vector2(backgroundSizeDelta.x,
                        textHeight + 2 * (_extraLength + _borderWidth));
                }
            }

            _background.rectTransform.sizeDelta = backgroundSizeDelta;
            _border.rectTransform.sizeDelta = borderSizeDelta;
        }

        private void SetTextSize()
        {
            if (_doesShrink)
            {
                if (_fixedLength > 0f)
                {
                    if (_isVertical == false)
                    {
                        _textMeshPro.rectTransform.localScale = new Vector3(_fixedLength / _textMeshPro.preferredWidth,
                            _fixedLength / _textMeshPro.preferredWidth, 1f);
                    }
                    else
                    {
                        _textMeshPro.rectTransform.localScale = new Vector3(_fixedLength / _textMeshPro.preferredHeight,
                            _fixedLength / _textMeshPro.preferredHeight, 1f);
                    }
                }
                else
                {
                    if (_isVertical == false)
                    {
                        _textMeshPro.rectTransform.localScale = new Vector3(_maxLength / _textMeshPro.preferredWidth,
                            _maxLength / _textMeshPro.preferredWidth, 1f);
                    }
                    else
                    {
                        _textMeshPro.rectTransform.localScale = new Vector3(_maxLength / _textMeshPro.preferredHeight,
                            _maxLength / _textMeshPro.preferredHeight, 1f);
                    }
                }
            }
            else
            {
                _textMeshPro.rectTransform.localScale = new Vector3(1f, 1f, 1f);
            }
        }

        public void SetTextColor(Color color)
        {
            _textMeshPro.color = new Color(color.r, color.g, color.b, _textMeshPro.color.a);
        }

        public void Show()
        {
            if (_uiTransparencyScript != null)
            {
                _uiTransparencyScript.IsShowed = true;
            }
            else
            {
                _textMeshPro.enabled = true;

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
                _textMeshPro.enabled = false;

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

        private float GetPreferredTextWidth()
        {
            if (_isVertical == false)
            {
                if (_fixedLength != 0f)
                {
                    return _fixedLength;
                }

                if (_maxLength != 0f && _textMeshPro.preferredWidth > _maxLength)
                {
                    return _maxLength;
                }

                if (_minLength != 0f && _textMeshPro.preferredWidth < _minLength)
                {
                    return _minLength;
                }
            }

            return _textMeshPro.preferredWidth;
        }

        private float GetPreferredTextHeight()
        {
            if (_isVertical)
            {
                if (_fixedLength != 0f)
                {
                    return _fixedLength;
                }

                if (_maxLength != 0f && _textMeshPro.preferredHeight > _maxLength)
                {
                    return _maxLength;
                }

                if (_minLength != 0f && _textMeshPro.preferredHeight < _minLength)
                {
                    return _minLength;
                }
            }

            return _textMeshPro.preferredHeight;
        }

        public float GetWidth()
        {
            if (_isVertical)
            {
                if (_background == null)
                {
                    return _textMeshPro.rectTransform.sizeDelta.x + 2 * _borderWidth;
                }

                if (_image is not null)
                {
                    return _background.rectTransform.sizeDelta.x;
                }

                // return GetPreferredTextWidth() + 2 * _borderWidth;
                return _background.rectTransform.sizeDelta.x;
            }

            if (_image != null && _image.sprite != null)
            {
                return _image.rectTransform.sizeDelta.x + _distanceBetweenImageAndText + GetPreferredTextWidth() +
                       2 * (_extraLength + _borderWidth);
            }

            return GetPreferredTextWidth() + 2 * (_extraLength + _borderWidth);
        }

        public float GetHeight()
        {
            if (_isVertical == false)
            {
                if (_background == null)
                {
                    return _textMeshPro.rectTransform.sizeDelta.y + 2 * _borderWidth;
                }

                if (_image is not null)
                {
                    return _background.rectTransform.sizeDelta.y;
                }

                // return GetPreferredTextHeight() + 2 * _borderWidth;
                return _background.rectTransform.sizeDelta.y;
            }

            if (_image != null && _image.sprite != null)
            {
                return _image.rectTransform.sizeDelta.y + _distanceBetweenImageAndText + GetPreferredTextHeight() +
                       2 * (_extraLength + _borderWidth);
            }

            return GetPreferredTextHeight() + 2 * (_extraLength + _borderWidth);
        }

        private void UpdateDoesShrink()
        {
            if (_isVertical == false)
            {
                if (_fixedLength != 0f)
                {
                    _doesShrink = _textMeshPro.preferredWidth > _fixedLength;
                    return;
                }

                if (_maxLength != 0f)
                {
                    _doesShrink = _textMeshPro.preferredWidth > _maxLength;
                    return;
                }
            }
            else
            {
                if (_fixedLength != 0f)
                {
                    _doesShrink = _textMeshPro.preferredHeight > _fixedLength;
                    return;
                }

                if (_maxLength != 0f)
                {
                    _doesShrink = _textMeshPro.preferredHeight > _maxLength;
                    return;
                }
            }

            _doesShrink = false;
        }
    }
}

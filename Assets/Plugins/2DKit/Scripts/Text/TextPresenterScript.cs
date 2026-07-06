using System;
using Kit.Effects;
using UnityEngine;
using TMPro;
using Kit.Localization;

namespace Kit.Text
{
    public enum TextSource
    {
        TextData,
        String
    }

    public class TextPresenterScript : MonoBehaviour
    {
        [Header("Text Source")]
        [Tooltip("Select whether to use localized TextData or direct string assignments.")]
        [SerializeField]
        private TextSource _textSource = TextSource.TextData;

        [Header("Main Variables")]
        [Space(10f)]
        [SerializeField]
        private TextData _textData;

        [SerializeField]
        private string _directText;

        [Header("Links")]
        [Space(10f)]
        [SerializeField]
        private TextMeshPro _textMesh;
        public TextMeshPro TextMesh => _textMesh;

        [SerializeField]
        private SpriteRenderer _border;
        [SerializeField]
        private SpriteRenderer _background;
        [SerializeField]
        private SpriteRenderer _icon;

        [Header("Layout Settings")]
        [Space(10f)]
        [SerializeField]
        private float _baseExtraWidth = 0.06666f;
        [SerializeField]
        private float _borderWidth = 0.06666f;
        [SerializeField]
        private float _minTextWidth = 0.53333f;
        [SerializeField]
        private float _height = 0.66666f;
        [SerializeField]
        private float _extraIconWidth = 0.1f;

        [SerializeField]
        private float _textXOffset = 0.015f;
        [SerializeField]
        private float _textYOffset = -0.01f;

        [Header("Optional")]
        [Space(10f)]
        [SerializeField]
        private bool _debugMode = false;

        private float _extraWidth;
        private string _currentText;

        private TransparencyScript _transparencyScript;
        public TransparencyScript TransparencyScript => _transparencyScript;

        private void Awake()
        {
            _transparencyScript = GetComponent<TransparencyScript>();
        }

        private void Start()
        {
            UpdateText();
        }

        private void Update()
        {
            _extraWidth = _baseExtraWidth;
        }

        public void SetText(string text)
        {
            if (_textSource == TextSource.String)
            {
                _directText = text;
                UpdateText();
            }
            else
            {
                Debug.LogWarning("Attempted to set string text while TextSource is set to TextData.");
            }
        }

        public void SetTextData(TextData textData)
        {
            if (_textSource == TextSource.TextData)
            {
                _textData = textData;
                UpdateText();
            }
            else
            {
                Debug.LogWarning("Attempted to set TextData while TextSource is set to String.");
            }
        }

        public void SetIcon(Sprite icon)
        {
            if (_icon == null)
            {
                Debug.LogError("Icon is not set in the inspector for " + gameObject.name);
                return;
            }

            _icon.sprite = icon;
            UpdateLayout();
        }

        public void Show()
        {
            if (_transparencyScript != null)
            {
                _transparencyScript.IsShowed = true;
            }
        }

        public void Hide()
        {
            if (_transparencyScript != null)
            {
                _transparencyScript.IsShowed = false;
            }
        }

        private void UpdateText()
        {
            string newText = _textSource == TextSource.TextData
                ? _textData?.StringForCurrentLanguage() ?? string.Empty
                : _directText;

            if (_currentText != newText)
            {
                _currentText = newText;
                _textMesh.text = _currentText;
                UpdateLayout();

                if (_debugMode)
                {
                    Debug.Log($"Text updated to: {_currentText}");
                }
            }
        }

        private void UpdateLayout()
        {
            float textWidth = GetWidth(_textMesh);

            if (_icon != null && _icon.sprite != null)
            {
                _icon.transform.localPosition = new Vector3(
                    -textWidth * 0.5f + _icon.bounds.size.x * 0.5f + _extraWidth + _borderWidth + _extraIconWidth * 0.5f,
                    0f,
                    _icon.transform.localPosition.z
                );

                _textMesh.transform.localPosition = new Vector3(
                    _icon.bounds.size.x * 0.5f + _textXOffset + _extraIconWidth * 0.5f,
                    _textYOffset,
                    _textMesh.transform.localPosition.z
                );
            }
            else
            {
                _textMesh.transform.localPosition = new Vector3(
                    _textXOffset,
                    _textYOffset,
                    _textMesh.transform.localPosition.z
                );
            }

            if (_border != null)
            {
                _border.size = new Vector2(textWidth + 2f * _extraWidth + 2f * _borderWidth, _height);
            }

            if (_background != null)
            {
                _background.size = new Vector2(textWidth + 2f * _extraWidth + 2f * _borderWidth, _height);
            }
        }

        public float GetWidth(TextMeshPro textMesh)
        {
            float baseWidth = textMesh.preferredWidth + 2f * _extraWidth + 2f * _borderWidth;

            if (_icon != null && _icon.sprite != null)
            {
                baseWidth += _icon.bounds.size.x + _extraIconWidth;
            }

            return Mathf.Max(baseWidth, _minTextWidth);
        }

        public void SetTextColor(Color color)
        {
            _textMesh.color = new Color(color.r, color.g, color.b, _textMesh.color.a);
        }

        private void OnEnable()
        {
            if (_textSource == TextSource.TextData)
            {
                LocalizationSystem.OnLanguageChangedEvent += UpdateText;
            }
        }

        private void OnDisable()
        {
            if (_textSource == TextSource.TextData)
            {
                LocalizationSystem.OnLanguageChangedEvent -= UpdateText;
            }
        }
    }
}

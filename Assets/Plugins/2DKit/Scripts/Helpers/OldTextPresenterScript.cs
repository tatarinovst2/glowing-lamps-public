using UnityEngine;
using TMPro;

namespace Kit.UI
{
    public class OldTextPresenterScript : MonoBehaviour // Is only horizontal // For Canvas alternative use UITextPresenterScript
    {
        [Header("Main variables")]
        [Space(10f)]
        [SerializeField]
        protected float _timeToShowOrHideItself = 0.2f;

        [Header("Links")]
        [Space(10f)]
        [SerializeField]
        protected TextMeshPro _textMesh;
        public TextMeshPro TextMesh => _textMesh;

        [SerializeField]
        protected SpriteRenderer _border;
        [SerializeField]
        protected SpriteRenderer _background;
        [SerializeField]
        protected SpriteRenderer _icon; // Optional: An icon to the left of the text

        [Header("Debug")]
        [Space(10f)]
        [SerializeField]
        protected float _baseExtraWidth = 0.06666f;

        protected float _extraWidth;

        [SerializeField]
        protected float _borderWidth = 0.06666f;
        [SerializeField]
        private float _minTextWidth = 0.53333f;
        [SerializeField]
        private float _height = 0.66666f;
        [SerializeField]
        private float _extraIconWidth = 0.1f;

        protected float _textXOffset = 0.015f;
        protected float _textYOffset = -0.01f;
        protected string _text;

        protected float _opacity;

        public void SetText(string text)
        {
            _text = text;
        }

        public void SetIcon(Sprite icon)
        {
            if (_icon == null)
            {
                Debug.LogError("Icon is not set in the inspector for " + gameObject.name);
                return;
            }

            _icon.sprite = icon;
        }

        public void ForceSetOpacity(float opacity)
        {
            _opacity = opacity;
            UpdateRenderersOpacity();
        }

        protected void TryAddOpacity()
        {
            if (_opacity < 1f)
            {
                _opacity += Time.deltaTime / _timeToShowOrHideItself;
            }
            else
            {
                _opacity = 1f;
            }

            UpdateRenderersOpacity();
        }

        protected void TryRemoveOpacity()
        {
            if (_opacity > 0f)
            {
                _opacity -= Time.deltaTime / _timeToShowOrHideItself;
            }
            else
            {
                _opacity = 0f;
            }

            UpdateRenderersOpacity();
        }

        protected virtual void Update()
        {
            _extraWidth = _baseExtraWidth;
        }

        protected virtual void UpdateRenderersOpacity()
        {
            _border.color = new Color(_border.color.r, _border.color.g, _border.color.b, _opacity);
            _background.color = new Color(_background.color.r, _background.color.g, _background.color.b, _opacity);
            _textMesh.color = new Color(_textMesh.color.r, _textMesh.color.g, _textMesh.color.b, _opacity);

            if (_icon != null)
            {
                _icon.color = new Color(_icon.color.r, _icon.color.g, _icon.color.b, _opacity);
            }
        }

        protected void SetLeftAndRightSidesPositions()
        {
            float textWidth = GetWidth(_textMesh);

            if (_icon != null && _icon.sprite != null)
            {
                _icon.transform.localPosition = new Vector3(-textWidth * 0.5f + _icon.bounds.size.x * 0.5f + _extraWidth + _borderWidth + _extraIconWidth * 0.5f, 0f, _icon.transform.localPosition.z);
                _textMesh.transform.localPosition = new Vector3(_icon.bounds.size.x * 0.5f + _textXOffset + _extraIconWidth * 0.5f, _textYOffset, _textMesh.transform.localPosition.z);
            }
            else
            {
                _textMesh.transform.localPosition = new Vector3(_textXOffset, _textYOffset, _textMesh.transform.localPosition.z);
            }

            _border.size = new Vector2(textWidth + 2f * _extraWidth + 2f * _borderWidth, _height);
            _background.size = new Vector2(textWidth + 2f * _extraWidth + 2f * _borderWidth, _height);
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
    }
}

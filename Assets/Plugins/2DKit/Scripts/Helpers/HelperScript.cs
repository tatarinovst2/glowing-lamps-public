using UnityEngine;
using Kit.Controls;
using Kit.Localization;
using UnityEngine.Serialization;

namespace Kit.UI
{
    public enum HelperMode
    {
        Interaction,
        Progress0,
        Progress1,
        Progress2,
        Progress3,
        Hidden
    }

    public class HelperScript : OldTextPresenterScript
    {
        [Header("Main variables")]
        [SerializeField]
        private bool _shouldShowLabel;
        [SerializeField]
        private TextData _labelData;
        [SerializeField]
        private Sprite _labelSprite;

        [SerializeField]
        private SpriteRenderer _key; // Replaces text for some keys (like arrows)

        private bool _shouldShowHoldSign;
        public bool ShouldShowHoldSign => _shouldShowHoldSign;

        [FormerlySerializedAs("_shouldUpdateDirectionRealTime")]
        [SerializeField]
        private bool _keepScale;
        [SerializeField]
        private bool _keepDirection;

        [FormerlySerializedAs("_helperTextScript")]
        [FormerlySerializedAs("_helperLabelScript")]
        [Header("Links")]
        [SerializeField]
        private HelperOldTextScript _helperOldTextScript;
        [SerializeField]
        private SpriteRenderer _holdSignRenderer;

        [Header("Debug")]
        private HelperMode _helperMode = HelperMode.Hidden;
        public HelperMode HelperMode => _helperMode;
        private Bind _bind;
        public Bind Bind => _bind;

        private Vector2 _originalLocalPosition;
        private bool _isJiggling;

        public void SetMode(HelperMode mode)
        {
            if (mode != _helperMode)
            {
                OnSetMode(mode);
            }

            _helperMode = mode;
        }

        public void SetBind(Bind bind)
        {
            _bind = bind;
        }

        public void SetLabelData(TextData labelData)
        {
            _labelData = labelData;
        }

        public void SetLabelSprite(Sprite labelSprite)
        {
            _labelSprite = labelSprite;
        }

        public void SetShouldShowLabel(bool shouldShowLabel)
        {
            _shouldShowLabel = shouldShowLabel;
        }

        public void ConfigureShouldShowHoldSign(bool shouldShowHoldSign)
        {
            _shouldShowHoldSign = shouldShowHoldSign;
        }

        private void OnSetMode(HelperMode mode)
        {
            string controllerString;

            if (ControllerLayoutScript.ControllerLayout == ControllerLayout.KeyboardAndMouse)
            {
                controllerString = "Keyboard";
            }
            else
            {
                controllerString = "Gamepad";
            }

            switch (mode)
            {
                case HelperMode.Hidden:
                    _border.enabled = true;
                    _background.enabled = true;
                    UpdateKeyRenderer();
                    break;
                case HelperMode.Interaction:
                    _border.enabled = true;
                    _background.enabled = true;
                    UpdateKeyRenderer();
                    break;
                case HelperMode.Progress0:
                    _border.enabled = false;
                    _background.enabled = false;
                    _key.sprite = Resources.Load<Sprite>("Sprites/Helper/Progress/" + controllerString + "Progress1");
                    break;
                case HelperMode.Progress1:
                    _border.enabled = false;
                    _background.enabled = false;
                    _key.sprite = Resources.Load<Sprite>("Sprites/Helper/Progress/" + controllerString + "Progress2");
                    break;
                case HelperMode.Progress2:
                    _border.enabled = false;
                    _background.enabled = false;
                    _key.sprite = Resources.Load<Sprite>("Sprites/Helper/Progress/" + controllerString + "Progress3");
                    break;
                case HelperMode.Progress3:
                    _border.enabled = false;
                    _background.enabled = false;
                    _key.sprite = Resources.Load<Sprite>("Sprites/Helper/Progress/" + controllerString + "Progress4");
                    break;
            }
        }

        private void Awake()
        {
            _originalLocalPosition = transform.localPosition;

            UpdateScale();

            if (_keepDirection && gameObject.isStatic)
            {
                Debug.LogError("KeepDirection is enabled but the GameObject is static!");
            }
        }

        protected virtual void Start()
        {
            UpdateLayerAndPosition();
            UpdateRenderersOpacity();

            if (_shouldShowHoldSign)
            {
                _holdSignRenderer.enabled = true;
            }
            else
            {
                _holdSignRenderer.enabled = false;
            }

            OnControllerLayoutChange();
            ControllerLayoutScript.OnControllerLayoutChangeEvent += OnControllerLayoutChange;
        }

        private void OnDestroy()
        {
            ControllerLayoutScript.OnControllerLayoutChangeEvent -= OnControllerLayoutChange;
        }

        private void OnControllerLayoutChange()
        {
            if (ControllerLayoutScript.ControllerLayout == ControllerLayout.KeyboardAndMouse)
            {
                _border.sprite = Resources.Load<Sprite>("Sprites/9 Slice Textures/Sharp Border");
                _background.sprite = Resources.Load<Sprite>("Sprites/9 Slice Textures/Sharp Background");
            }
            else
            {
                _border.sprite = Resources.Load<Sprite>("Sprites/9 Slice Textures/Round Border");
                _background.sprite = Resources.Load<Sprite>("Sprites/9 Slice Textures/Round Background");
            }
        }

        private void UpdateScale()
        {
            if (transform.parent.lossyScale.x < 0)
            {
                transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, 1);
            }
            else
            {
                transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, 1);
            }
        }

        private void UpdateDirection()
        {
            // Make sure we keep original position relative to the parent and counteract its rotation no matter what happened

            Vector3 rotation = transform.parent.rotation.eulerAngles;
            transform.localRotation = Quaternion.Euler(0f, 0f, -rotation.z);

            Vector3 parentPosition = transform.parent.position;
            transform.position = new Vector3(parentPosition.x + _originalLocalPosition.x,
                parentPosition.y + _originalLocalPosition.y, transform.position.z);
        }

        public void UpdateLayerAndPosition()
        {
            Vector3 position = transform.position;
            transform.position = new Vector3(position.x, position.y, position.y * 0.1f);
        }

        private void UpdateText()
        {
            if (ControllerLayoutScript.ControllerLayout == ControllerLayout.KeyboardAndMouse)
            {
                _text = KeyToHelper.KeyToString(_bind.KeyboardAndMouseBindKey);
            }
            else
            {
                _text = KeyToHelper.KeyToString(_bind.GamepadBindKey, ControllerLayoutScript.ControllerLayout);
            }
        }

        private void UpdateKeyRenderer()
        {
            if (ControllerLayoutScript.ControllerLayout == ControllerLayout.KeyboardAndMouse)
            {
                _key.sprite = KeyToHelper.KeyToImage(_bind.KeyboardAndMouseBindKey);
                return;
            }

            _key.sprite = KeyToHelper.KeyToImage(_bind.GamepadBindKey, ControllerLayoutScript.ControllerLayout);
        }

        private void UpdateLabel()
        {
            if (_shouldShowLabel == false)
            {
                _helperOldTextScript.gameObject.SetActive(false);
            }
            else
            {
                _helperOldTextScript.gameObject.SetActive(true);
                _helperOldTextScript.enabled = true;

                _helperOldTextScript.SetText(_labelData.StringForCurrentLanguage());
                _helperOldTextScript.SetIcon(_labelSprite);
                _helperOldTextScript.UpdateConfigure(_helperMode);

                _helperOldTextScript.transform.localPosition =
                    new Vector3(_helperOldTextScript.GetWidth(_helperOldTextScript.TextMesh) * 0.5f + 0.1f + GetWidth(_textMesh) * 0.5f, 0f, 0f);
            }
        }

        protected override void UpdateRenderersOpacity()
        {
            base.UpdateRenderersOpacity();

            Color keyColor = _key.color;
            _key.color = new Color(keyColor.r, keyColor.g, keyColor.b, _opacity);

            if (_shouldShowHoldSign)
            {
                Color holdSignRendererColor = _holdSignRenderer.color;
                _holdSignRenderer.color = new Color(holdSignRendererColor.r, holdSignRendererColor.g,
                    holdSignRendererColor.b, _opacity);
            }
        }

        protected override void Update()
        {

        }

        public void Jiggle()
        {
            _isJiggling = true;
        }

        protected void LateUpdate()
        {
            if (_helperMode == HelperMode.Hidden && _opacity <= 0f)
            {
                return;
            }

            //

            // if (ControllerLayoutScript.ControllerLayout != ControllerLayout.KeyboardAndMouse)
            // {
            //     _extraWidth = 0.1f;
            // }
            // else
            // {
            //     _extraWidth = _baseExtraWidth;
            // }

            //

            if (_helperMode == HelperMode.Hidden)
            {
                TryRemoveOpacity();
            }
            else
            {
                TryAddOpacity();
            }

            if (_helperMode == HelperMode.Interaction)
            {
                UpdateText();
                _textMesh.text = _text;
                SetLeftAndRightSidesPositions();
            }
            else
            {
                _textMesh.text = "";
                SetLeftAndRightSidesPositions();
            }

            UpdateLabel();

            if (_keepScale)
            {
                UpdateScale();
            }

            if (_keepDirection)
            {
                UpdateDirection();
                return;
            }

            if (_isJiggling)
            {
                transform.localPosition = _originalLocalPosition + new Vector2(Mathf.Sin(Time.time * 200f) * 0.01f, Mathf.Cos(Time.time * 120f) * 0.01f);
                _isJiggling = false;
            }
            else
            {
                transform.localPosition = _originalLocalPosition;
            }
        }
    }
}

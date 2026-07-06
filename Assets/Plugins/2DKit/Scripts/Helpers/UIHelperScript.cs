using UnityEngine;
using UnityEngine.UI;
using Kit.Controls;
using UnityEngine.Serialization;
using Kit.Localization;

namespace Kit.UI
{
    public class UIHelperScript : MonoBehaviour
    {
        // Supports functionality for statically shower helper

        [Header("Main variables")]
        [SerializeField]
        private Binder _binder;
        [SerializeField]
        private bool _shouldShowLabel;
        [SerializeField]
        private TextData _labelData;
        [SerializeField]
        private bool _shouldShowHoldSign;
        public bool ShouldShowHoldSign => _shouldShowHoldSign;

        [Header("Custom Bind")]
        [SerializeField]
        private Bind _bind;
        public Bind Bind => _bind;

        [Header("Links")]
        [SerializeField]
        private UITextPresenterScript _textPresenterScript;
        [SerializeField]
        private UITextPresenterScript _helperLabelScript;

        [FormerlySerializedAs("keyImage")]
        [SerializeField]
        private Image _key;

        [SerializeField]
        private Image _holdSign;

        private void Start()
        {
            _holdSign.gameObject.SetActive(_shouldShowHoldSign);

            if (_binder != null)
            {
                SetBind(ControlsScript.UIControls.BindWithName(_binder.BindName));
            }

            _holdSign.gameObject.SetActive(_shouldShowHoldSign);
        }

        public void SetBind(Bind bind)
        {
            _bind = bind;
        }

        public void SetShouldShowHoldSign(bool shouldShowHoldSign)
        {
            _shouldShowHoldSign = shouldShowHoldSign;
            _holdSign.gameObject.SetActive(_shouldShowHoldSign);
        }

        private void UpdateText()
        {
            if (ControllerLayoutScript.ControllerLayout == ControllerLayout.KeyboardAndMouse)
            {
                _textPresenterScript.SetText(KeyToHelper.KeyToString(_bind.KeyboardAndMouseBindKey));
            }
            else
            {
                _textPresenterScript.SetText(KeyToHelper.KeyToString(_bind.GamepadBindKey,
                    ControllerLayoutScript.ControllerLayout));
            }

            _helperLabelScript.SetTextData(_labelData);
        }

        private void UpdateLabel()
        {
            _helperLabelScript.gameObject.SetActive(_shouldShowLabel);
        }

        private void UpdateKeyRenderer()
        {
            if (ControllerLayoutScript.ControllerLayout == ControllerLayout.KeyboardAndMouse)
            {
                _key.sprite = KeyToHelper.KeyToImage(_bind.KeyboardAndMouseBindKey);
                _key.gameObject.SetActive(_key.sprite != null);
                return;
            }

            _key.sprite = KeyToHelper.KeyToImage(_bind.GamepadBindKey, ControllerLayoutScript.ControllerLayout);
            _key.gameObject.SetActive(_key.sprite != null);
        }

        private void Update()
        {
            UpdateText();
            UpdateLabel();
            UpdateKeyRenderer();
        }
    }
}
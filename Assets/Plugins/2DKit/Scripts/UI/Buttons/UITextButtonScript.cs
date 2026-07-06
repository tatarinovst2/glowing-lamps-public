using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Kit.Controls;

namespace Kit.UI
{
    public class UITextButtonScript : UIButtonScript
    {
        [SerializeField]
        private Color _notChosenBackgroundColor;
        [SerializeField]
        private Color _notChosenBorderColor;
        [SerializeField]
        private Color _notChosenTextColor;

        [SerializeField]
        private Color _chosenBackgroundColor;
        [SerializeField]
        private Color _chosenBorderColor;
        [SerializeField]
        private Color _chosenTextColor;

        [SerializeField]
        private Color _secondaryBackgroundColor;
        [SerializeField]
        private Color _secondaryBorderColor;
        [SerializeField]
        private Color _secondaryTextColor;

        [SerializeField]
        private Color _secondaryChosenBackgroundColor;
        [SerializeField]
        private Color _secondaryChosenBorderColor;
        [SerializeField]
        private Color _secondaryChosenTextColor;

        [SerializeField]
        private Color _tertiaryBackgroundColor;
        [SerializeField]
        private Color _tertiaryBorderColor;
        [SerializeField]
        private Color _tertiaryTextColor;

        [SerializeField]
        private Color _tertiaryChosenBackgroundColor;
        [SerializeField]
        private Color _tertiaryChosenBorderColor;
        [SerializeField]
        private Color _tertiaryChosenTextColor;

        [SerializeField]
        private float _extraMouseOffset;

        private UITextPresenterScript _uiTextPresenterScript;

        //* Explanation of why GetComponent is sometimes required for this field
        //
        // This is an example of what it actually does (actually vaguely explained on the page @martinmr linked)
        // Code (csharp):
        //  
        // Obj1.Awake();
        // Obj1.OnEnable();
        // Obj2.Awake();
        // Obj2.OnEnable();
        // Obj1.Start();
        // Obj2.Start();
        //  
        // So OnEnable is called just after Awake per object.
        // One object's Awake is not guaranteed to run before another object's OnEnable.
        //
        // And in this case UITextPresenterScript is called in OnEnable of UISaveAndLoadMenuScript. *//
        public UITextPresenterScript UITextPresenterScript => _uiTextPresenterScript ? _uiTextPresenterScript : _uiTextPresenterScript = GetComponent<UITextPresenterScript>();

        private void Awake()
        {
            _uiTextPresenterScript = GetComponent<UITextPresenterScript>();
            
            if (_uiTextPresenterScript == null)
            {
                Debug.LogError("UITextPresenterScript is null");
            }
        }

        protected void UpdateObjectsReferenceOpacity() // TODO: Decide what to do with this
        {
            switch (ButtonPresenterState)
            {
                case ButtonPresenterState.Disabled:
                    _uiTextPresenterScript.UITransparencyScript.ReferenceColorsWithAlphas = new List<Color>();
                    break;

                case ButtonPresenterState.Secondary:
                    _uiTextPresenterScript.UITransparencyScript.ReferenceColorsWithAlphas = new List<Color>()
                        { _secondaryBorderColor, _secondaryBackgroundColor };
                    break;

                case ButtonPresenterState.SecondaryChosen:
                    _uiTextPresenterScript.UITransparencyScript.ReferenceColorsWithAlphas = new List<Color>()
                        { _secondaryChosenBorderColor, _secondaryChosenBackgroundColor };
                    break;

                case ButtonPresenterState.Primary:
                    _uiTextPresenterScript.UITransparencyScript.ReferenceColorsWithAlphas = new List<Color>()
                        { _notChosenBorderColor, _notChosenBackgroundColor };
                    break;

                case ButtonPresenterState.PrimaryChosen:
                    _uiTextPresenterScript.UITransparencyScript.ReferenceColorsWithAlphas = new List<Color>()
                        { _chosenBorderColor, _chosenBackgroundColor };
                    break;
            }
        }
        
        protected void LateUpdate()
        {
            switch (ButtonPresenterState)
            {
                case ButtonPresenterState.Disabled:
                    _uiTextPresenterScript.Hide();
                    break;

                case ButtonPresenterState.Secondary:
                    _uiTextPresenterScript.Show();
                    _uiTextPresenterScript.Border.SetColor(_secondaryBorderColor);
                    _uiTextPresenterScript.Background.SetColor(_secondaryBackgroundColor);
                    _uiTextPresenterScript.SetTextColor(_secondaryTextColor);
                    break;

                case ButtonPresenterState.SecondaryChosen:
                    _uiTextPresenterScript.Show();
                    _uiTextPresenterScript.Border.SetColor(_secondaryChosenBorderColor);
                    _uiTextPresenterScript.Background.SetColor(_secondaryChosenBackgroundColor);
                    _uiTextPresenterScript.SetTextColor(_secondaryChosenTextColor);
                    break;

                case ButtonPresenterState.Primary:
                    _uiTextPresenterScript.Show();
                    _uiTextPresenterScript.Border.SetColor(_notChosenBorderColor);
                    _uiTextPresenterScript.Background.SetColor(_notChosenBackgroundColor);
                    _uiTextPresenterScript.SetTextColor(_notChosenTextColor);
                    break;

                case ButtonPresenterState.PrimaryChosen:
                    _uiTextPresenterScript.Show();
                    _uiTextPresenterScript.Border.SetColor(_chosenBorderColor);
                    _uiTextPresenterScript.Background.SetColor(_chosenBackgroundColor);
                    _uiTextPresenterScript.SetTextColor(_chosenTextColor);
                    break;
                
                case ButtonPresenterState.Tertiary:
                    _uiTextPresenterScript.Show();
                    _uiTextPresenterScript.Border.SetColor(_tertiaryBorderColor);
                    _uiTextPresenterScript.Background.SetColor(_tertiaryBackgroundColor);
                    _uiTextPresenterScript.SetTextColor(_tertiaryTextColor);
                    break;
                
                case ButtonPresenterState.TertiaryChosen:
                    _uiTextPresenterScript.Show();
                    _uiTextPresenterScript.Border.SetColor(_tertiaryChosenBorderColor);
                    _uiTextPresenterScript.Background.SetColor(_tertiaryChosenBackgroundColor);
                    _uiTextPresenterScript.SetTextColor(_tertiaryChosenTextColor);
                    break;
            }
        }

        public override bool IsMousePositionInside()
        {
            Vector2 mousePosition = ControlsScript.MousePosition();
            
            Image background = _uiTextPresenterScript.Background;

            if ((mousePosition.x < background.transform.position.x + _extraMouseOffset +
                    (background.rectTransform.sizeDelta.x / 2f)) &&
                (mousePosition.x > background.transform.position.x - _extraMouseOffset -
                    (background.rectTransform.sizeDelta.x / 2f)) &&
                (mousePosition.y < background.transform.position.y + _extraMouseOffset +
                    (background.rectTransform.sizeDelta.y / 2f)) &&
                (mousePosition.y > background.transform.position.y - _extraMouseOffset -
                    (background.rectTransform.sizeDelta.y / 2f)))
            {
                return true;
            }

            return false;
        }

        public override RectTransform GetBorderRectTransform()
        {
            return _uiTextPresenterScript.Border.rectTransform;
        }
    }
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.UI;

namespace Kit.UI
{
    public enum UIMessageColorScheme
    {
        Red,
        Default
    }

    public class UIMessagePresenterScript : UITextPresenterScript
    {
        private Color _backgroundColor;
        private Color _borderColor;
        private Color _textColor;

        public void SetColorScheme(UIMessageColorScheme uiMessageColorScheme)
        {
            switch (uiMessageColorScheme)
            {
                case UIMessageColorScheme.Red:
                    _backgroundColor = new Color(0.7f, 0.1f, 0.1f);
                    _borderColor = Color.white;
                    _textColor = Color.white;
                    break;

                case UIMessageColorScheme.Default:
                    _backgroundColor = new Color(0f, 0f, 0f, 0.8f);
                    _borderColor = Color.white;
                    _textColor = Color.white;
                    break;
            }
        
            UpdateColors();
        }

        private void UpdateColors()
        {
            Background.SetColor(_backgroundColor);
            Border.SetColor(_borderColor);

            TextMeshPro.color = new Color(_textColor.r, _textColor.g, _textColor.b, TextMeshPro.color.a);
        }
    }

}

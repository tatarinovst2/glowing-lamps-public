using Kit.Controls;
using UnityEngine;

namespace Kit.UI
{
    public class UIHintPresenterScript : UITextPresenterScript
    {
        private Hint _hint;
        public Hint Hint => _hint;

        public void SetHint(Hint hint)
        {
            _hint = hint;
            string text = hint.TextData.StringForCurrentLanguage();

            Bind bind = ControlsScript.GetBind(hint.Binder);

            if (ControllerLayoutScript.ControllerLayout == ControllerLayout.KeyboardAndMouse)
            {
                SetText(text.Replace("{key}", KeyToHelper.KeyToTextMeshPro(bind.KeyboardAndMouseBindKey)));
                return;
            }

            SetText(text.Replace("{key}", KeyToHelper.KeyToTextMeshPro(bind.GamepadBindKey, ControllerLayoutScript.ControllerLayout)));
        }
    }
}

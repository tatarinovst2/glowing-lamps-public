using UnityEngine;

namespace Kit.UI
{
    public enum ButtonPresenterState
    {
        Disabled,
        Secondary,
        SecondaryChosen,
        Primary,
        PrimaryChosen,
        Tertiary,
        TertiaryChosen
    }

    public abstract class UIButtonScript : MonoBehaviour
    {
        [SerializeField]
        private string _buttonName;
        public string ButtonName => _buttonName;

        private ButtonPresenterState _buttonPresenterState = ButtonPresenterState.Disabled;
        public ButtonPresenterState ButtonPresenterState => _buttonPresenterState;

        public void SetState(ButtonPresenterState settingPresenterState)
        {
            _buttonPresenterState = settingPresenterState;
        }

        public void SetButtonName(string buttonName)
        {
            _buttonName = buttonName;
        }

        public abstract bool IsMousePositionInside();
        public abstract RectTransform GetBorderRectTransform();
    }
}

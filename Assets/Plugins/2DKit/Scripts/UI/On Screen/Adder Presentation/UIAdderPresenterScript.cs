using UnityEngine;

namespace Kit.UI
{
    public class UIAdderPresenterScript : UITextPresenterScript
    {
        private IAdderPresenterable _adderPresenterable;
        public IAdderPresenterable AdderPresenterable => _adderPresenterable;

        private bool _showAmount;
        public bool ShowAmount => _showAmount;

        private int _currentAmount;
        public int CurrentAmount => _currentAmount;

        private int _currentChange;
        public int CurrentChange => _currentChange;

        public void SetVariables(IAdderPresenterable adderPresenterable, bool showAmount = false,
            int currentAmount = 0, int currentChange = 0)
        {
            _adderPresenterable = adderPresenterable;
            _showAmount = showAmount;
            _currentAmount = currentAmount;
            _currentChange = currentChange;

            UpdateInfo();
        }

        private void UpdateInfo()
        {
            string text = "";

            if (_showAmount)
            {
                text = _currentAmount.ToString();

                if (_currentChange > 0)
                {
                    text = text + " <color=#0BC223>+" + _currentChange + "</color>"; // #0BC223 is a much nicer green than the default
                }
                else if (_currentChange < 0)
                {
                    text = text + " <color=red>" + _currentChange + "</color>";
                }
            }
            else
            {
                text = _adderPresenterable.TextData.StringForCurrentLanguage();
            }

            SetText(text);
            Image.sprite = _adderPresenterable.AdderPresenterSprite;
        }
    }
}

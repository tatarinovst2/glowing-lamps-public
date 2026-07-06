using UnityEngine;
using Kit.Items;
using Kit.Weapons;

namespace Kit.UI
{
    public class UIHintPresenterControllerScript : UIPresenterController<UIHintPresenterScript>
    {
        private static UIHintPresenterControllerScript _instance;
        public static UIHintPresenterControllerScript Instance => _instance;

        protected override void Awake()
        {
            _instance = this;

            base.Awake();
        }

        public void ShowHint(Hint hint, float timeToShow = 6f)
        {
            foreach (var uiAdderPresenterScript in Presenters)
            {
                if (uiAdderPresenterScript.Hint != hint)
                {
                    continue;
                }

                UIFromStackRemovalScript fromStackRemovalScript =
                    uiAdderPresenterScript.GetComponent<UIFromStackRemovalScript>();

                if (fromStackRemovalScript)
                {
                    fromStackRemovalScript.SetTimeToShow(timeToShow);
                }

                uiAdderPresenterScript.SetHint(hint);

                return;
            }

            // Create

            GameObject resourcePresenter = UICanvasScript.CreateElement("UI/Presenters/Hint Presenter");

            UIHintPresenterScript newUIAdderPresenterScript =
                resourcePresenter.GetComponent<UIHintPresenterScript>();

            newUIAdderPresenterScript.SetHint(hint);

            UIFromStackRemovalScript uiFromStackRemovalScript =
                resourcePresenter.GetComponent<UIFromStackRemovalScript>();

            if (uiFromStackRemovalScript)
            {
                uiFromStackRemovalScript.SetTimeToShow(timeToShow);
            }

            AddPresenter(newUIAdderPresenterScript);
        }

        private void OnDestroy()
        {
            _instance = null;
        }
    }
}

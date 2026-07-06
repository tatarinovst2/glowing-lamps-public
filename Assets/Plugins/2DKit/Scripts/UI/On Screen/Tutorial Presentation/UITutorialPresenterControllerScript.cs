using UnityEngine;

namespace Kit.UI
{
    public class UITutorialPresenterControllerScript : UIPresenterController<UITutorialPresenterScript>
    {
        private static UITutorialPresenterControllerScript _instance;
        public static UITutorialPresenterControllerScript Instance => _instance;

        protected override void Awake()
        {
            _instance = this;

            base.Awake();
        }

        public void ShowTutorial(Tutorial tutorial)
        {
            GameObject tutorialPresenter = UICanvasScript.CreateElement("UI/Presenters/Tutorial Presenter");

            UITutorialPresenterScript uiTutorialPresenterScript =
                tutorialPresenter.GetComponent<UITutorialPresenterScript>();

            uiTutorialPresenterScript.SetTutorial(tutorial);

            AddPresenter(uiTutorialPresenterScript);
        }

        private void OnDestroy()
        {
            _instance = null;
        }
    }
}
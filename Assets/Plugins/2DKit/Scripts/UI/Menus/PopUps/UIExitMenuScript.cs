using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace Kit.UI
{
    public class UIExitMenuScript : UIButtonPresenterListScript
    {
        [SerializeField]
        private string _mainMenuSceneName = "MainMenu";

        protected override void Action(int buttonNumber)
        {
            base.Action(buttonNumber);
            
            switch (buttonNumber)
            {
                case 0:
                    SceneManager.LoadScene(_mainMenuSceneName);
                    break;

                case 1:
                    Application.Quit();
                    break;
            }
        }
    }
}
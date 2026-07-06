using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace Kit.UI
{
    public class UIBackgammonExitMenuScript : UIButtonPresenterListScript
    {
        public delegate void OnBackgammonExitFromMenu();
        public static event OnBackgammonExitFromMenu BackgammonExitFromMenuEvent;

        protected override void Action(int buttonNumber)
        {
            base.Action(buttonNumber);
            
            switch (buttonNumber)
            {
                case 0:
                    Quit(); // Do nothing
                    break;

                case 1:
                    BackgammonExitFromMenuEvent?.Invoke();
                    Quit();
                    break;
            }
        }
    }
}

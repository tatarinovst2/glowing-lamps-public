using Kit.UI;
using UnityEngine;

public class UISafeBreakingExitMenuScript : UIButtonPresenterListScript
{
    public delegate void OnBackgammonExit(bool didChooseToLeave);
    public static event OnBackgammonExit OnSafeBreakingExitEvent;

    protected override void Action(int buttonNumber)
    {
        base.Action(buttonNumber);

        switch (buttonNumber)
        {
            case 0:
                OnSafeBreakingExitEvent?.Invoke(false);
                Quit(); // Do nothing
                break;

            case 1:
                OnSafeBreakingExitEvent?.Invoke(true);
                Quit();
                break;
        }
    }
}

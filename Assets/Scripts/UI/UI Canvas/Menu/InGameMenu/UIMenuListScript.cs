using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Kit.UI;

public class UIMenuListScript : UIButtonPresenterListScript
{
    public delegate void OnMenuQuit();
    public static OnMenuQuit OnMenuQuitEvent;

    protected override void Action(string buttonName)
    {
        switch (buttonName)
        {
            case "continueButton":
                Quit();
                break;

            case "saveGameButton":
                SetControlsAreFrozen(ControlsFreezeType.All);

                GameObject saveMenuObject = UICanvasScript.CreateElement("UI/Menus/SaveAndLoadMenu", new Vector2(230f, 0f), zPosition: 5f);
                saveMenuObject.GetComponent<UISaveAndLoadMenuScript>().UISaveAndLoadMenuType = UISaveAndLoadMenuType.Save;

                ChildMenuScript = saveMenuObject.GetComponent<UISaveAndLoadMenuScript>();
                saveMenuObject.GetComponent<UISaveAndLoadMenuScript>().ParentMenuScript = this;
                saveMenuObject.GetComponent<UISaveAndLoadMenuScript>().ForceUpdate();
                break;

            case "loadGameButton":
                SetControlsAreFrozen(ControlsFreezeType.All);

                GameObject loadMenuObject = UICanvasScript.CreateElement("UI/Menus/SaveAndLoadMenu", new Vector2(230f, 0f), 5f);
                loadMenuObject.GetComponent<UISaveAndLoadMenuScript>().UISaveAndLoadMenuType = UISaveAndLoadMenuType.Load;

                ChildMenuScript = loadMenuObject.GetComponent<UISaveAndLoadMenuScript>();
                loadMenuObject.GetComponent<UISaveAndLoadMenuScript>().ParentMenuScript = this;
                loadMenuObject.GetComponent<UISaveAndLoadMenuScript>().ForceUpdate();
                break;

            case "settingsButton":
                SetControlsAreFrozen(ControlsFreezeType.All);

                GameObject settingsListObject = UICanvasScript.CreateElement("UI/Menu/Lists/SettingsMenu", new Vector2(-410f, 0f), zPosition: 5f);

                ChildMenuScript = settingsListObject.GetComponent<UISettingSetterScript>();
                settingsListObject.GetComponent<UISettingsMenuScript>().ParentMenuScript = this;
                settingsListObject.GetComponent<UISettingsMenuScript>().ForceUpdate();
                gameObject.SetActive(false);
                break;

            case "reviewButton":
                Application.OpenURL("https://docs.google.com/forms/d/e/1FAIpQLSecYy5qnAypWtaHYdE536bvRD-92zglzk01LP-T6M56MnhfUA/viewform?usp=sf_link");
                break;

            case "exitButton":
                SetControlsAreFrozen(ControlsFreezeType.All);

                GameObject exitMenuObject = UICanvasScript.CreateElement("UI/Menus/ExitMenu", zPosition: 6f);

                ChildMenuScript = exitMenuObject.GetComponent<UIExitMenuScript>();
                exitMenuObject.GetComponent<UIExitMenuScript>().ParentMenuScript = this;
                break;

            default:
                break;
        }
    }

    public override void Quit()
    {
        OnMenuQuitEvent?.Invoke();
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.UI;

public class UISettingsMenuScript : UIButtonPresenterListScript
{
    protected override void Action(string buttonName)
    {
        base.Action(buttonName);
        
        switch (buttonName)
        {
            case "backButton":
                Quit();
                break;

            case "gameplayButton":
                enabled = false;

                GameObject gameplayMenuObject = UICanvasScript.CreateElement("UI/Menu/SettingsMenus/GameplayMenu", new Vector2(230f, 0f), zPosition: 5f);

                ChildMenuScript = gameplayMenuObject.GetComponent<UINonBindingSettingsMenuScript>();
                gameplayMenuObject.GetComponent<UINonBindingSettingsMenuScript>().ParentMenuScript = this;
                gameplayMenuObject.GetComponent<UINonBindingSettingsMenuScript>().ForceUpdate();
                break;

            case "videoButton":
                enabled = false;

                GameObject videoMenuObject = UICanvasScript.CreateElement("UI/Menu/SettingsMenus/VideoMenu", new Vector2(230f, 0f), zPosition: 5f);

                ChildMenuScript = videoMenuObject.GetComponent<UINonBindingSettingsMenuScript>();
                videoMenuObject.GetComponent<UINonBindingSettingsMenuScript>().ParentMenuScript = this;
                videoMenuObject.GetComponent<UINonBindingSettingsMenuScript>().ForceUpdate();
                break;

            case "keyBindingsButton":
                enabled = false;

                GameObject keyBindingsMenuObject = UICanvasScript.CreateElement("UI/Menu/SettingsMenus/GLKeyBindingsMenu", new Vector2(230f, 0f), zPosition: 5f);

                ChildMenuScript = keyBindingsMenuObject.GetComponent<UIKeyBindingsMenuScript>();
                keyBindingsMenuObject.GetComponent<UIKeyBindingsMenuScript>().ParentMenuScript = this;
                keyBindingsMenuObject.GetComponent<UIKeyBindingsMenuScript>().ForceUpdate();
                break;

            default:
                break;
        }
    }

    public override void Quit()
    {
        base.Quit();

        if (ParentMenuScript)
        {
            ParentMenuScript.gameObject.SetActive(true);
            ParentMenuScript.enabled = true;
        }
    }
}

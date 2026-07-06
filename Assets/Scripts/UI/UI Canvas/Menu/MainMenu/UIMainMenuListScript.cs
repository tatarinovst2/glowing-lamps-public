using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Kit.UI;
using Kit.Saving;

public class UIMainMenuListScript : UIButtonPresenterListScript
{
    protected override void Start()
    {
        base.Start();

        if (SaveSystem.SaveExists() == false)
        {
            for (int i = UIButtonScripts.Count - 1; i >= 0; i--)
            {
                if (UIButtonScripts[i].ButtonName == "continueButton")
                {
                    UITransparencyScript uiTransparencyScript = UIButtonScripts[i].GetComponent<UITransparencyScript>();

                    if (uiTransparencyScript)
                    {
                        uiTransparencyScript.ForceHide();
                    }

                    UIButtonScripts.RemoveAt(i);
                }
            }

            ForceUpdate();
        }
    }

    protected override void Action(string buttonName)
    {
        base.Action(buttonName);

        switch (buttonName)
        {
            case "continueButton":
                bool loaded = SaveSystem.LoadDefaultSaveScene();

                if (loaded == false)
                {
                    SceneManager.LoadScene("Demo");
                }
                break;

            case "newGameButton":
                RemoveDefaultSaveFile();
                SceneManager.LoadScene("Scenes/Intro");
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

                GameObject settingsListObject = UICanvasScript.CreateElement("UI/Menu/Lists/SettingsMenu", new Vector2(-410f, 0f), 5f);

                ChildMenuScript = settingsListObject.GetComponent<UISettingSetterScript>();
                settingsListObject.GetComponent<UISettingsMenuScript>().ParentMenuScript = this;
                settingsListObject.GetComponent<UISettingsMenuScript>().ForceUpdate();
                gameObject.SetActive(false);
                enabled = false;
                break;

            case "reviewButton":
                Application.OpenURL("https://docs.google.com/forms/d/e/1FAIpQLSecYy5qnAypWtaHYdE536bvRD-92zglzk01LP-T6M56MnhfUA/viewform?usp=sf_link");
                break;

            case "exitButton":
                Application.Quit();
                break;

            default:
                break;
        }
    }

    private void RemoveDefaultSaveFile()
    {
        string fileName = Application.persistentDataPath + "/DefaultSave.txt";

        if (System.IO.File.Exists(fileName))
        {
            System.IO.File.Delete(fileName);
        }
    }

    public override void Quit()
    {
        base.Quit();

        if (ParentMenuScript)
        {
            ParentMenuScript.GetComponent<UIMainMenuScript>().gameObject.SetActive(true);
        }
    }
}

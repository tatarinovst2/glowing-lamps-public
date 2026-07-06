using UnityEngine;
using UnityEngine.SceneManagement;
using Kit.UI;
using Kit.Saving;

public class UIMainMenuScript : UIButtonPresenterListScript
{
    [SerializeField]
    private UIButtonScript _newGameButtonScript;
    [SerializeField]
    private UIButtonScript _continueButtonScript;

    protected override void Start()
    {
        // base.Start();

        if (SaveSystem.SaveExists())
        {
            _newGameButtonScript.gameObject.SetActive(false);

            for (int i = UIButtonScripts.Count - 1; i >= 0; i--)
            {
                if (UIButtonScripts[i] == _newGameButtonScript)
                {
                    UIButtonScripts.RemoveAt(i);
                }
            }
        }
        else
        {
            _continueButtonScript.gameObject.SetActive(false);
            
            for (int i = UIButtonScripts.Count - 1; i >= 0; i--)
            {
                if (UIButtonScripts[i] == _continueButtonScript)
                {
                    UIButtonScripts.RemoveAt(i);
                }
            }
        }

        _uiBlurScript.SetActive(false);
    }

    protected override void Action(string buttonName)
    {
        base.Action(buttonName);

        switch (buttonName)
        {
            case "newGameButton":
                SceneManager.LoadScene("Demo");
                break;

            case "continueButton":
                bool loaded = SaveSystem.LoadDefaultSaveScene();

                if (loaded == false)
                {
                    SceneManager.LoadScene("Demo");
                }
                break;

            case "menuButton":
                SetControlsAreFrozen(ControlsFreezeType.All);

                GameObject mainMenuListObject = UICanvasScript.CreateElement("UI/Menu/Lists/MainMenuList", new Vector2(-410f, 0f), zPosition: 5f);
                ChildMenuScript = mainMenuListObject.GetComponent<UIMainMenuListScript>();
                mainMenuListObject.GetComponent<UIMainMenuListScript>().ParentMenuScript = this;
                mainMenuListObject.GetComponent<UIMainMenuListScript>().ForceUpdate();

                if (_uiBlurScript != null)
                {
                    _uiBlurScript.SetActive(true);
                }
                else
                {
                    Debug.LogWarning("UI Blur Script is null");
                }

                gameObject.SetActive(false);
                break;
        }
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        _uiBlurScript.SetActive(false);
    }

    public override void Quit()
    {
        return; // can't quit
    }
}
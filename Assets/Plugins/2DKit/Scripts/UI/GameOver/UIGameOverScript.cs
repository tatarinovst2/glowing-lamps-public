using Kit.Messages;
using Kit.Saving;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Kit.UI
{
    public class UIGameOverScript : UIButtonPresenterListScript
    {
        [SerializeField]
        private AudioSource _gameOverSource;
        [SerializeField]
        private UIMessagePresenterScript _messagePresenterScript;

        [SerializeField]
        private Message _gameOverMessage;

        protected override void Start()
        {
            base.Start();

            if (_gameOverSource)
            {
                _gameOverSource.Play();
            }

            if (_messagePresenterScript && _gameOverMessage)
            {
                _messagePresenterScript.gameObject.SetActive(true);
                _messagePresenterScript.UITransparencyScript.IsShowed = true;
                _messagePresenterScript.SetTextData(_gameOverMessage.TextData);
            }
        }

        protected override void Action(string buttonName)
        {
            switch (buttonName)
            {
                case "continueButton":
                    bool defaultSaveExists = SaveSystem.LoadDefaultSaveScene();

                    if (defaultSaveExists == false)  // Load current scene
                    {
                        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                    }
                    break;

                case "loadGameButton":
                    SetControlsAreFrozen(ControlsFreezeType.All);

                    GameObject loadMenuObject = UICanvasScript.CreateElement("UI/Menus/SaveAndLoadMenu", new Vector2(230f, 0f), 5f);
                    loadMenuObject.GetComponent<UISaveAndLoadMenuScript>().UISaveAndLoadMenuType = UISaveAndLoadMenuType.Load;

                    ChildMenuScript = loadMenuObject.GetComponent<UISaveAndLoadMenuScript>();
                    loadMenuObject.GetComponent<UISaveAndLoadMenuScript>().ParentMenuScript = this;
                    loadMenuObject.transform.position = new Vector3(loadMenuObject.transform.position.x, // Make sure it is above the game over message
                        loadMenuObject.transform.position.y, 6f);
                    loadMenuObject.GetComponent<UISaveAndLoadMenuScript>().ForceUpdate();
                    break;
            }
        }

        public override void Quit()
        {
            return; // Can't quit. Have to choose an option
        }
    }
}

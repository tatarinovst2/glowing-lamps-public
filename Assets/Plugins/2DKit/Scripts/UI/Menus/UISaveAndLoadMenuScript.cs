using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Kit.Controls;
using Kit.Localization;
using Kit.Saving;

namespace Kit.UI
{
    public enum UISaveAndLoadMenuType
    {
        Load,
        Save
    }

    public class UISaveAndLoadMenuScript : UIButtonPresenterListScript
    {
        [Header("UISaveAndLoadMenuScript")]
        [SerializeField]
        private UIImagePresenterScript _saveScreenshotImagePresenterScript;
        
        private UISaveAndLoadMenuType _UISaveAndLoadMenuType;

        public UISaveAndLoadMenuType UISaveAndLoadMenuType
        {
            get => _UISaveAndLoadMenuType;
            set => _UISaveAndLoadMenuType = value;
        }

        protected override void Start()
        {
            base.Start();

            Context();
        }

        protected override void Update()
        {
            UpdateBaseChoosing();

            //

            UpdateStates();
            UpdateMouseChoosing();

            if (ControlsFreezeType != ControlsFreezeType.None)
            {
                return;
            }

            UpdateKeyboardChoosing();

            if ((ControlsScript.UIControls.BindWithName("Cancel").Down) ||
                (ControlsScript.UIControls.BindWithName("Pause Menu").Down))
            {
                Quit();
            }
        }

        protected override void UpdateStates()
        {
            base.UpdateStates();

            if (_UISaveAndLoadMenuType == UISaveAndLoadMenuType.Save)
            {
                if (UIButtonScripts.Count > 1)
                {
                    UIButtonScripts[0].SetState(ButtonPresenterState.Secondary);
                }
            }
        }

        protected override void Context()
        {
            for (int i = 1; i < 9; i++)
            {
                string resultString = SaveSystem.GetSaveContext(i);

                if (UIButtonScripts[i - 1] is not UITextButtonScript)
                {
                    Debug.LogError($"UIButtonScripts[i - 1] is not a UITextButtonScript.");
                    continue;
                }
                
                UITextButtonScript uiTextButtonScript = (UITextButtonScript)UIButtonScripts[i - 1];
                
                uiTextButtonScript.UITextPresenterScript.SetTextData(new TextData(resultString));
            }
        }

        protected override void Action(int buttonNumber)
        {
            base.Action(buttonNumber);

            if (_UISaveAndLoadMenuType == UISaveAndLoadMenuType.Load)
            {
                if (File.Exists(Application.persistentDataPath + "/Save" + (buttonNumber + 1) + ".txt"))
                {
                    string[] parameters = File
                        .ReadAllText(Application.persistentDataPath + "/Save" + (buttonNumber + 1) + ".txt")
                        .Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries);

                    foreach (string parameter in parameters)
                    {
                        string[] parameterContent = parameter.Split(new string[] { " : " }, StringSplitOptions.None);

                        if (parameterContent[0] == "SaveData")
                        {
                            SaveSystem.SaveDataStringIntoVariables(parameterContent[1], out var sceneName, out _,
                                out _);

                            SaveSystem.PushSave((buttonNumber + 1));
                            SceneManager.LoadScene(sceneName);
                        }
                    }
                }
            }
            else
            {
                if (buttonNumber == 0)
                {
                    Debug.Log("error - slot is reserved");
                }
                else
                {
                    SaveSystem.CreateSave(buttonNumber + 1);
                    Context();

                    // UIMessagePresenterControllerScript.Instance.ShowMessage(  // TODO: fix
                    //     UIScript.Instance.SystemMessages.SaveCreated.textData.StringForCurrentLanguage(),
                    //     UIMessageColorScheme.Default, 3f);
                }
            }
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            
            Context();
        }

        protected override void OnChosenElementNumberChanged()
        {
            base.OnChosenElementNumberChanged();
            
            if (_UISaveAndLoadMenuType == UISaveAndLoadMenuType.Save)
            {
                _saveScreenshotImagePresenterScript.gameObject.SetActive(false);
                return;
            }
            
            if (_saveScreenshotImagePresenterScript == null)
            {
                Debug.LogWarning($"UISaveAndLoadMenuScript - OnChosenElementNumberChanged() - _saveScreenshotImagePresenterScript is null");
            }
            
            string saveScreenshotPath = Application.persistentDataPath + "/Save" + (ChosenElementNumber + 1) + "Screenshot.png";

            Sprite sprite = null;
            
            if (File.Exists(saveScreenshotPath))
            {
                byte[] bytes = File.ReadAllBytes(saveScreenshotPath);
                Texture2D texture = new Texture2D(1, 1);
                texture.LoadImage(bytes);
                sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero);
            }

            if (sprite == null)
            {
                Debug.LogWarning($"UISaveAndLoadMenuScript - OnChosenElementNumberChanged() - sprite is null");
            }
            
            _saveScreenshotImagePresenterScript.SetSprite(sprite);
            _saveScreenshotImagePresenterScript.gameObject.SetActive(sprite != null);
            
            _saveScreenshotImagePresenterScript.transform.localPosition = new Vector3(
                _saveScreenshotImagePresenterScript.transform.localPosition.x,
                UIButtonScripts[ChosenElementNumber].transform.localPosition.y - 90f,
                _saveScreenshotImagePresenterScript.transform.localPosition.z);
        }

        public override void Quit()
        {
            base.Quit();

            if (UIScript.Instance == null)
            {
                return;
            }
            
            if (UIScript.Instance.CurrentUIModeScript == null)
            {
                return;
            }

            if (UIScript.Instance.CurrentUIModeScript.gameObject.name.ToLower().Contains("save"))
            {
                UIScript.Instance.DeactivateUIMode(UIScript.Instance.CurrentUIModeScript); // TODO: this is a hack, think of a better way
            }
        }
    }
}
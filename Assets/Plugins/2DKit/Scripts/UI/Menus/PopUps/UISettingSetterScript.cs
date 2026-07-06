using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.Settings;

namespace Kit.UI
{
    public class UISettingSetterScript : UIButtonPresenterListScript
    {
        private ChoosableSetting _choosableSetting;

        public void SetSetting(ChoosableSetting choosableSetting)
        {
            _choosableSetting = choosableSetting;
        }

        public void Create()
        {
            // Buttons

            for (int i = 0; i < _choosableSetting.Values.Count; i++)
            {
                Vector2 position = new Vector2(0f,
                    (Mathf.FloorToInt(_choosableSetting.Values.Count / 2) - UIButtonScripts.Count) * 90f);

                GameObject button = UICanvasScript.CreateElement("UI/Buttons/Button@340", gameObject, position);

                UIButtonScripts.Add(button.GetComponent<UIButtonScript>());
            }

            // Background

            if (_choosableSetting.Values.Count % 2 == 0)
            {
                _UIBackgroundScript.yOffset = 45;
            }

            _UIBackgroundScript.length = 15 + _choosableSetting.Values.Count * 90;

            // Set chosen element

            for (int i = 0; i < _choosableSetting.Values.Count; i++)
            {
                if (_choosableSetting.Values[i].Value == _choosableSetting.CurrentValue)
                {
                    SetChosenElementNumber(i);
                    break;
                }
            }
        }

        protected override void Context()
        {
            for (int i = 0; i < UIButtonScripts.Count; i++)
            {
                if (i < _choosableSetting.Values.Count)
                {
                    UITextButtonScript uiTextButtonScript = UIButtonScripts[i].GetComponent<UITextButtonScript>();

                    if (uiTextButtonScript == null)
                    {
                        Debug.LogWarning($"No UITextPresenterScript found on {UIButtonScripts[i].gameObject.name}.");
                        continue;
                    }
                    
                    uiTextButtonScript.UITextPresenterScript.SetTextData(_choosableSetting.Values[i].TextData);
                }
                else
                {
                    Debug.Log("Warning - UILanguageMenuScript - Context() - smth is not set kek");
                }
            }
        }

        protected override void Action(int buttonNumber)
        {
            base.Action(buttonNumber);

            _choosableSetting.SaveValue(_choosableSetting.Values[buttonNumber].Value);
            SettingsScript.Instance.ApplySettings();
            SettingsScript.Instance.FlushSettings();

            Quit();
        }
    }
}
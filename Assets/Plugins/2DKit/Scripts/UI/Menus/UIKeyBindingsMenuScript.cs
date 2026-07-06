using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Kit.Controls;
using Kit.Localization;
using Kit.Messages;
using Kit.Settings;

namespace Kit.UI
{
    public class UIKeyBindingsMenuScript : UIDoubleMenuScript
    {
        [SerializeField]
        private KeyboardAndMouseBindKey[] _reservedKeys;
        
        private BindSetting _settingToOverride;
        private bool _isBinding;

        protected override void Context()
        {
            for (int i = CurrentPage * ValueButtons.Count;
                 i < (CurrentPage * ValueButtons.Count) + ReturnSettingsPerCurrentList();
                 i++)
            {
                if (UIButtonScripts[i - CurrentPage * ValueButtons.Count] is not UITextButtonScript)
                {
                    Debug.LogError($"{UIButtonScripts[i - CurrentPage * ValueButtons.Count].gameObject.name} is not UITextButtonScript.");
                    continue;
                }

                UITextButtonScript uiTextButtonScript =
                    (UITextButtonScript)UIButtonScripts[i - CurrentPage * ValueButtons.Count];
                
                uiTextButtonScript.UITextPresenterScript.SetTextData(_settingsToShow[i].NameTextData);
                
                UITextButtonScript uiValueButtonScript =
                    (UITextButtonScript)ValueButtons[i - CurrentPage * ValueButtons.Count];

                if ((BindSetting)_settingsToShow[i] == _settingToOverride)
                {
                    uiValueButtonScript.UITextPresenterScript.SetTextData(new TextData("??"));
                }
                else
                {
                    uiValueButtonScript.UITextPresenterScript
                        .SetTextData(_settingsToShow[i].CurrentValueTextData());
                }
            }
        }

        protected override void Action(int buttonNumber)
        {
            if (_settingsToShow[buttonNumber] is BindSetting == false)
            {
                Debug.LogError(_settingsToShow[buttonNumber].Name + " is not a BindSetting");
                return;
            }

            base.Action(buttonNumber);

            _isBinding = true;
            _settingToOverride = (BindSetting)_settingsToShow[buttonNumber];
        }

        private void TryKeyBinding()
        {
            if (_isBinding == false)
            {
                return;
            }

            if (ControlsScript.UIControls.BindWithName("Cancel").Down)
            {
                _isBinding = false;
                _settingToOverride = null;
                return;
            }

            foreach (KeyboardAndMouseBindKey keyboardAndMouseBindKey in System.Enum.GetValues(
                         typeof(KeyboardAndMouseBindKey)))
            {
                UnityEngine.InputSystem.Controls.ButtonControl buttonControl =
                    KeyToInputControl.ButtonControlFromKey(keyboardAndMouseBindKey);

                if (buttonControl == null)
                {
                    continue;
                }

                if (buttonControl.wasPressedThisFrame)
                {
                    if (_settingToOverride.Bind() == null)
                    {
                        Debug.LogError($"Something wrong with the bind of the setting {_settingToOverride.Name}");
                        return;
                    }
                    
                    if (_reservedKeys.Contains(keyboardAndMouseBindKey))
                    {
                        UIMessagePresenterControllerScript.Instance.ShowMessage(MessageSystem.Instance.GetMessage("key_reserved"));
                        return;
                    }

                    _settingToOverride.Bind().SetKeyboardBind(keyboardAndMouseBindKey);
                    _settingToOverride.SaveValue(keyboardAndMouseBindKey);
                    SettingsScript.Instance.FlushSettings();

                    _isBinding = false;
                    _settingToOverride = null;
                    return;
                }
            }
        }

        protected override void Update()
        {
            if (_isBinding)
            {
                TryKeyBinding();
                Context();
                return;
            }

            base.Update();
        }
    }
}
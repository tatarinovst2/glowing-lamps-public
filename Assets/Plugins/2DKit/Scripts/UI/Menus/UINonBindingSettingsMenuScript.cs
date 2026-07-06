using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.Settings;

namespace Kit.UI
{
    public class UINonBindingSettingsMenuScript : UIDoubleMenuScript
    {
        protected override void Action(int buttonNumber)
        {
            base.Action(buttonNumber);
            
            SetControlsAreFrozen(ControlsFreezeType.All);

            if (_settingsToShow[buttonNumber] is SlidableSetting)
            {
                GameObject menuObject = UICanvasScript.CreateElement("UI/Menus/SliderMenu", zPosition: 6f);

                ChildMenuScript = menuObject.GetComponent<UISliderMenuScript>();
                menuObject.GetComponent<UISliderMenuScript>().ParentMenuScript = this;

                menuObject.GetComponent<UISliderMenuScript>()
                    .SetSetting((SlidableSetting)_settingsToShow[buttonNumber]);
                menuObject.GetComponent<UISliderMenuScript>().ForceUpdate();
            }
            else if (_settingsToShow[buttonNumber] is ChoosableSetting)
            {
                GameObject thisObject = UICanvasScript.CreateElement("UI/Menus/SettingSetterMenu", zPosition: 6f);

                ChildMenuScript = thisObject.GetComponent<UISettingSetterScript>();
                thisObject.GetComponent<UISettingSetterScript>().ParentMenuScript = this;

                thisObject.GetComponent<UISettingSetterScript>()
                    .SetSetting((ChoosableSetting)_settingsToShow[buttonNumber]);
                thisObject.GetComponent<UISettingSetterScript>().Create();
                thisObject.GetComponent<UISettingSetterScript>().ForceUpdate();
            }
            else
            {
                Debug.LogError("Unsupported settingType");
                SetControlsAreFrozen(ControlsFreezeType.None);
            }
        }
    }
}
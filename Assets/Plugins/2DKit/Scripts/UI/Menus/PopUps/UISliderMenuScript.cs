using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Kit.Controls;
using Kit.Settings;
using TMPro;

namespace Kit.UI
{
    public class UISliderMenuScript : UIWindow
    {
        private SlidableSetting _setting;

        [SerializeField]
        private Slider _slider;

        [SerializeField]
        private TextMeshProUGUI _amountTextMeshPro;

        public void SetSetting(SlidableSetting setting)
        {
            if (setting == null)
            {
                Debug.LogError("Setting " + setting.Name + " is not slidable");
            }

            _setting = setting;

            _slider.maxValue = _setting.MaxValue;
            _slider.value = _setting.CurrentValue;
            _slider.minValue = 0;
        }

        protected void SaveValue()
        {
            _setting.SaveValue((int)_slider.value);
            SettingsScript.Instance.ApplySettings();
            SettingsScript.Instance.FlushSettings();
        }

        protected virtual void UpdateKeyboardChoosing()
        {
            if (ControlsFreezeType != ControlsFreezeType.None)
            {
                return;
            }

            if (MoveDown() || MoveDownHold())
            {
                if ((int)_slider.value < _setting.MaxValue)
                {
                    _slider.value += 1;
                }
            }
            else if (MoveUp() || MoveUpHold())
            {
                if ((int)_slider.value > 0)
                {
                    _slider.value -= 1;
                }
            }

            if (ControlsScript.UIControls.BindWithName("Enter").Down ||
                ControlsScript.UIControls.BindWithName("Enter 2").Down)
            {
                Quit();
            }
        }

        protected virtual void Context()
        {
            _amountTextMeshPro.text = ((int)_slider.value).ToString();
        }

        public virtual void ForceUpdate()
        {
            Context();
        }

        protected override void Update()
        {
            base.Update();

            Context();

            if (ControlsFreezeType != ControlsFreezeType.None)
            {
                return;
            }

            UpdateTimeSinceLastMove();
            UpdateKeyboardChoosing();

            if (ControlsScript.UIControls.BindWithName("Cancel").Down ||
                ControlsScript.UIControls.BindWithName("Pause Menu").Down)
            {
                Quit();
            }
        }

        public override void Quit()
        {
            SaveValue();

            base.Quit();
        }
    }
}
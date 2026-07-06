using UnityEngine;
using Kit.Settings;

namespace Kit.Settings
{
    [CreateAssetMenu(menuName = "Kit/Settings/ResolutionSetting")]
    public class ResolutionSetting : ChoosableSetting
    {
        public override void Apply()
        {
            float ratio = (float)Screen.currentResolution.width / (float)Screen.currentResolution.height;

            if (CurrentValue == "Auto")
            {
                Screen.SetResolution(Screen.currentResolution.width, Screen.currentResolution.height,
                    Screen.fullScreen);
            }
            else if (CurrentValue == "720p")
            {
                if (ratio > 2f)
                {
                    Screen.SetResolution(1680, 720, Screen.fullScreen);
                }
                else if (ratio > 1.65f)
                {
                    Screen.SetResolution(1280, 720, Screen.fullScreen);
                }
                else if (ratio > 1.55f)
                {
                    Screen.SetResolution(1280, 800, Screen.fullScreen);
                }
                else
                {
                    Screen.SetResolution(960, 720, Screen.fullScreen);
                }
            }
            else if (CurrentValue == "1080p")
            {
                if (ratio > 2f)
                {
                    Screen.SetResolution(2560, 1080, Screen.fullScreen);
                }
                else if (ratio is < 1.7f and > 1.5f)
                {
                    Screen.SetResolution(1920, 1200, Screen.fullScreen);
                }
                else
                {
                    Screen.SetResolution(1920, 1080, Screen.fullScreen);
                }
            }
            else if (CurrentValue == "1440p")
            {
                if (ratio > 2f)
                {
                    Screen.SetResolution(3440, 1440, Screen.fullScreen);
                }
                else if (ratio is < 1.7f and > 1.5f)
                {
                    Screen.SetResolution(2560, 1600, Screen.fullScreen);
                }
                else
                {
                    Screen.SetResolution(2560, 1440, Screen.fullScreen);
                }
            }
            else if (CurrentValue == "2160p")
            {
                if (ratio > 2f)
                {
                    Screen.SetResolution(5120, 2160, Screen.fullScreen);
                }
                else if (ratio is < 1.7f and > 1.5f)
                {
                    Screen.SetResolution(3840, 2160, Screen.fullScreen);
                }
                else
                {
                    Screen.SetResolution(3840, 2160, Screen.fullScreen);
                }
            }
        }
    }
}
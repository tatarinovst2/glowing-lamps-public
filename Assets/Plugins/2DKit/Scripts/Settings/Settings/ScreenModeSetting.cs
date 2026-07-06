using UnityEngine;
using Kit.Settings;

namespace Kit.Settings
{
    [CreateAssetMenu(menuName = "Kit/Settings/ScreenModeSetting")]
    public class ScreenModeSetting : ChoosableSetting
    {
        public override void Apply()
        {
            ScreenMode fullScreen = GetCurrentEnumValue<ScreenMode>();

            if (fullScreen == ScreenMode.Fullscreen)
            {
                Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
            }
            else if (fullScreen == ScreenMode.Windowed)
            {
                Screen.fullScreenMode = FullScreenMode.Windowed;
            }
        }
    }
}
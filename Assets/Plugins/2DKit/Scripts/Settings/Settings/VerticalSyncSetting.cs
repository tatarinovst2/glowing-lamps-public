using UnityEngine;
using Kit.Settings;

namespace Kit.Settings
{
    [CreateAssetMenu(menuName = "Kit/Settings/VerticalSyncSetting")]
    public class VerticalSyncSetting : ChoosableSetting
    {
        public override void Apply()
        {
            QualitySettings.vSyncCount = GetCurrentBoolValue() ? 1 : 0;
        }
    }
}
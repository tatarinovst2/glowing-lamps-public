using UnityEngine;

namespace Kit.Settings
{
    [CreateAssetMenu(menuName = "Kit/Settings/VolumeSetting")]
    public class VolumeSetting : SlidableSetting
    {
        public override void Apply()
        {
            AudioListener.volume = CurrentValue / 100;
        }
    }
}

using UnityEngine;
using Kit.Camera;

namespace Kit.Lines
{
    [CreateAssetMenu(menuName = "Kit/Lines/Effects/Shake")]
    public class ScreenShakeTextPresenterEffect : TextPresenterEffect
    {
        public override void ApplyEffect(TextPresenterEffectSpan textPresenterEffectSpan, AppearingTextScript appearingTextScript)
        {
            float magnitude = textPresenterEffectSpan.GetValue<float>();
            
            CameraScript.Main.TriggerScreenShake(0.1f, magnitude);
        }
    }
}

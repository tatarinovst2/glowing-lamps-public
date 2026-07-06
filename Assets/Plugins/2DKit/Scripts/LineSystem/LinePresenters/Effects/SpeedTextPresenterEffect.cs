using UnityEngine;

namespace Kit.Lines
{
    [CreateAssetMenu(menuName = "Kit/Lines/Effects/Speed")]
    public class SpeedTextPresenterEffect : TextPresenterEffect
    {
        public override void ApplyEffect(TextPresenterEffectSpan textPresenterEffectSpan, AppearingTextScript appearingTextScript)
        {
            float speed = textPresenterEffectSpan.GetValue<float>();
            appearingTextScript.SetCharactersShownPerSecond((int)(speed * AppearingTextScript.DefaultCharactersShownPerSecond));
        }

        public override void RemoveEffect(TextPresenterEffectSpan textPresenterEffectSpan, AppearingTextScript appearingTextScript)
        {
            appearingTextScript.SetCharactersShownPerSecond(AppearingTextScript.DefaultCharactersShownPerSecond);
        }
    }
}

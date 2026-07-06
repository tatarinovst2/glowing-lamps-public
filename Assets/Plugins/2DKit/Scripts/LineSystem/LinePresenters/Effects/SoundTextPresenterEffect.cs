using UnityEngine;

namespace Kit.Lines
{
    [CreateAssetMenu(menuName = "Kit/Lines/Effects/Sound")]
    public class SoundTextPresenterEffect : TextPresenterEffect
    {
        public override void ApplyEffect(TextPresenterEffectSpan textPresenterEffectSpan, AppearingTextScript appearingTextScript)
        {
            string soundName = textPresenterEffectSpan.GetValue<string>();
            AudioClip sound = LineSoundEffectSystem.Instance.GetSound(soundName);

            if (sound == null)
            {
                Debug.LogError($"Sound with name {soundName} not found. Cannot play sound effect.");
                return;
            }

            appearingTextScript.PlayEffect(sound);
        }
    }
}
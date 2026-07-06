using System.Collections;
using UnityEngine;

namespace Kit.Lines
{
    [CreateAssetMenu(menuName = "Kit/Lines/Effects/Pause")]
    public class PauseTextPresenterEffect: TextPresenterEffect
    {
        private IEnumerator PauseCoroutine(TextPresenterEffectSpan textPresenterEffectSpan, AppearingTextScript appearingTextScript)
        {
            float duration = textPresenterEffectSpan.GetValue<float>();

            if (appearingTextScript.TextMeshPro != null)
            {
                appearingTextScript.TextMeshPro.maxVisibleCharacters = textPresenterEffectSpan.StartIndex;
                appearingTextScript.TextMeshPro.ForceMeshUpdate();
            }
            else if (appearingTextScript.TextMeshProUI != null)
            {
                appearingTextScript.TextMeshProUI.maxVisibleCharacters = textPresenterEffectSpan.StartIndex;
                appearingTextScript.TextMeshProUI.ForceMeshUpdate();
            }

            appearingTextScript.enabled = false;

            yield return new WaitForSeconds(duration);

            appearingTextScript.enabled = true;
        }

        public override void ApplyEffect(TextPresenterEffectSpan textPresenterEffectSpan, AppearingTextScript appearingTextScript)
        {
            appearingTextScript.StartCoroutine(PauseCoroutine(textPresenterEffectSpan, appearingTextScript));
        }
    }
}

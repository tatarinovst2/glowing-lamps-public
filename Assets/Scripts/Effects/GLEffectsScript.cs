using Kit.Effects;
using UnityEngine;

public class GLEffectsScript : EffectsScript
{
    [Header("GL Effects")]
    [SerializeField]
    private RepeatableAnimationScript _enhancerTransition;
    public RepeatableAnimationScript EnhancerTransition => _enhancerTransition;
    [SerializeField]
    private RepeatableAnimationScript _enhancerExitTransition;
    public RepeatableAnimationScript EnhancerExitTransition => _enhancerExitTransition;
}

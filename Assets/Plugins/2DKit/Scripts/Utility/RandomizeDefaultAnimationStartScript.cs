using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Kit.Utility
{
    [RequireComponent(typeof(Animator))]
    public class RandomizeDefaultAnimationStartScript : MonoBehaviour
    {
        [Tooltip("Normalized start time (0 to 1) for the animation.")]
        [Range(0f, 1f)]
        [SerializeField]
        private float _startNormalizedTime;

        [SerializeField]
        private bool _randomize;

        private void Awake()
        {
            if (_randomize)
            {
                _startNormalizedTime = Random.Range(0f, 1f);
            }
        }

        private void Start()
        {
            Animator animator = GetComponent<Animator>();

            if (animator == null)
            {
                Debug.LogWarning($"StaggeredAnimationStart: No Animator component found on {gameObject.name}");
                return;
            }

            AnimatorStateInfo currentState = animator.GetCurrentAnimatorStateInfo(0);

            if (currentState.length > 0)
            {
                animator.Play(currentState.fullPathHash, -1, Mathf.Clamp01(_startNormalizedTime));
            }
            else
            {
                Debug.LogWarning($"StaggeredAnimationStart: Animator has no current state on {gameObject.name}");
            }
        }
    }
}

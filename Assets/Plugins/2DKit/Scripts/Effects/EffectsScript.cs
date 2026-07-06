using System;
using UnityEngine;

namespace Kit.Effects
{
    public class EffectsScript : MonoBehaviour
    {
        private static EffectsScript _instance;
        public static EffectsScript Instance => _instance;

        [Header("Effects")]
        [SerializeField]
        private RepeatableAnimationScript _timeSkipTransition;
        public RepeatableAnimationScript TimeSkipTransition => _timeSkipTransition;

        [SerializeField]
        private RepeatableAnimationScript _blackScreenTransition;
        public RepeatableAnimationScript BlackScreenTransition => _blackScreenTransition;

        [SerializeField]
        private RepeatableAnimationScript _longerBlackScreenTransition;
        public RepeatableAnimationScript LongerBlackScreenTransition => _longerBlackScreenTransition;

        [SerializeField]
        private RepeatableAnimationScript _fullBlackScreenTransition;
        public RepeatableAnimationScript FullBlackScreenTransition => _fullBlackScreenTransition;

        [SerializeField]
        private RepeatableAnimationScript _intoBlackScreenTransition;
        public RepeatableAnimationScript IntoBlackScreenTransition => _intoBlackScreenTransition;

        [SerializeField]
        private RepeatableAnimationScript _wakingUpBlackScreenTransition;
        public RepeatableAnimationScript WakingUpBlackScreenTransition => _wakingUpBlackScreenTransition;

        [SerializeField]
        private RepeatableAnimationScript _vignetteTransition;
        public RepeatableAnimationScript VignetteTransition => _vignetteTransition;

        [Header("Optional")]
        [SerializeField]
        private RepeatableAnimationScript _transitionToPlayOnStart;

        private void Awake()
        {
            _instance = this;
        }

        private void Start()
        {
            if (_transitionToPlayOnStart != null)
            {
                _transitionToPlayOnStart.Play();
            }
        }

        private void OnDestroy()
        {
            _instance = null;
        }
    }
}

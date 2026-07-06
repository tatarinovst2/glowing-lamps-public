using System;
using System.Collections;
using UnityEngine;
using Kit.Dialogue;
using Kit.Effects;
using Kit.UI;

namespace Kit.Utility
{
    public class TimeScalerScript : MonoBehaviour
    {
        private static TimeScalerScript _instance;
        public static TimeScalerScript Instance => _instance;

        public static bool IsTimeSkipping;

        public delegate void TimeScaleChangedDelegate(float newTimeScale);
        public static event TimeScaleChangedDelegate OnTimeScaleChanged;

        private void Awake()
        {
            _instance = this;
        }

        private void OnDestroy()
        {
            _instance = null;
        }

        public void ForceUpdate()
        {
            LateUpdate();
        }

        public virtual float GetGameTimeScale()
        {
            return 1f;
        }

        public void SkipTime(float duration)
        {
            StartCoroutine(SkipTimeCoroutine(duration));
        }

        private IEnumerator SkipTimeCoroutine(float duration)
        {
            IsTimeSkipping = true;
            SetTimeScale(10f);

            if (EffectsScript.Instance != null && EffectsScript.Instance.TimeSkipTransition != null)
            {
                try
                {
                    EffectsScript.Instance.TimeSkipTransition.PlayWithDuration(duration);
                }
                catch (Exception exception)
                {
                    Debug.LogError(exception.ToString());
                }
            }
            else
            {
                Debug.LogWarning("EffectsScript.Instance or EffectsScript.Instance.TimeSkipTransition is null! Effect will not play!");
            }

            yield return new WaitForSeconds(duration);

            IsTimeSkipping = false;
            SetTimeScale(1f);

            if (Instance)
            {
                Instance.ForceUpdate();
            }
        }

        protected virtual void LateUpdate()
        {
            if (IsTimeSkipping)
            {
                return;
            }

            UIModeScript currentUIModeScript = UIScript.Instance.CurrentUIModeScript;

            if (currentUIModeScript == null)
            {
                SetTimeScale(GetGameTimeScale());
                return;
            }

            SetTimeScale(currentUIModeScript.TimeScale);
        }

        private void SetTimeScale(float newTimeScale)
        {
            if (Time.timeScale != newTimeScale)
            {
                Time.timeScale = newTimeScale;
                OnTimeScaleChanged?.Invoke(newTimeScale);
            }
        }
    }
}

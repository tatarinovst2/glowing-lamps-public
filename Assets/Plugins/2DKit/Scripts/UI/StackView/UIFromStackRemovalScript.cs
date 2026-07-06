using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Kit.UI
{
    [RequireComponent(typeof(IStackable))]
    public class UIFromStackRemovalScript : MonoBehaviour
    {
        private bool _willHide;
        private float _timeToShow = 4f;

        private IEnumerator _hideAfterSecondsCoroutine;

        private UITransparencyScript _uiTransparencyScript;

        public delegate void RemoveFromStack(GameObject gameObject);

        public event RemoveFromStack RemoveFromStackEvent;

        private void Awake()
        {
            _uiTransparencyScript = GetComponent<UITransparencyScript>();
        }

        public void SetTimeToShow(float timeToShow)
        {
            _willHide = true;

            if (_hideAfterSecondsCoroutine != null)
            {
                if (_timeToShow >= timeToShow)
                {
                    return;
                }

                StopCoroutine(_hideAfterSecondsCoroutine);

                _hideAfterSecondsCoroutine = HideAfterSecondsCoroutine(timeToShow);
                StartCoroutine(_hideAfterSecondsCoroutine);
            }

            _timeToShow = timeToShow;
        }

        private IEnumerator HideAfterSecondsCoroutine(float seconds)
        {
            yield return new WaitForSecondsRealtime(seconds);

            if (_uiTransparencyScript is not null)
            {
                _uiTransparencyScript.IsShowed = false;
            }

            RemoveFromStackEvent?.Invoke(gameObject);
        }

        private void Start()
        {
            if (_willHide && _hideAfterSecondsCoroutine is null)
            {
                _hideAfterSecondsCoroutine = HideAfterSecondsCoroutine(_timeToShow);
                StartCoroutine(_hideAfterSecondsCoroutine);
            }
        }
    }
}
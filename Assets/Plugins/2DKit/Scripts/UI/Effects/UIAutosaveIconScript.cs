using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Kit.UI
{
    public class UIAutosaveIconScript : MonoBehaviour
    {
        [SerializeField] private float _timeToBeFullyOpaque = 2f;
        private UITransparencyScript _uiTransparencyScript;

        private void Awake()
        {
            if (TryGetComponent<UITransparencyScript>(out var uiTransparencyScript))
            {
                _uiTransparencyScript = uiTransparencyScript;
            }
        }

        private void Update()
        {
            if (Math.Abs(_uiTransparencyScript.Opacity - 1f) < 0.01f)
            {
                _timeToBeFullyOpaque -= Time.unscaledDeltaTime;

                if (_timeToBeFullyOpaque < 0f)
                {
                    _uiTransparencyScript.IsShowed = false;
                }
            }

            if ((_uiTransparencyScript.Opacity <= 0f) && (_timeToBeFullyOpaque <= 0f))
            {
                Destroy(gameObject);
            }
        }
    }
}
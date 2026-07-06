using System;
using UnityEngine;
using Kit.Controls;
using Kit.UI;
using UnityEngine.InputSystem;

namespace Kit.UI
{
    public class UIConsoleModeScript : UIModeScript
    {
        [SerializeField]
        private UIConsoleScript _uiConsoleScript;
    
        private void Awake()
        {
            UIConsoleScript.OnConsoleQuitEvent += Deactivate;
        }
    
        private void OnDestroy()
        {
            UIConsoleScript.OnConsoleQuitEvent -= Deactivate;
        }
    
        private void Deactivate()
        {
            UIScript.Instance.DeactivateUIMode(this);
        }

        public override void OnActivate()
        {
            _uiConsoleScript.gameObject.SetActive(true);
            ControlsScript.UIControls.enabled = false;
        }

        public override void OnDeactivate()
        {
            ControlsScript.UIControls.enabled = true;
        }

        public override void OnCache()
        {
            _uiConsoleScript.gameObject.SetActive(false);
            ControlsScript.UIControls.enabled = true;
        }

        public override void OnUseCached()
        {
            _uiConsoleScript.gameObject.SetActive(true);
            ControlsScript.UIControls.enabled = false;
        }

        private void Update()
        {
            if (Keyboard.current == null)
            {
                return;
            }

            if (Keyboard.current.equalsKey.wasPressedThisFrame)
            {
                if (UIScript.Instance.CurrentUIModeScript != this)
                {
                    UIScript.Instance.ActivateUIMode(this);
                }
            }
        }
    }
}
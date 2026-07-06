using System;
using System.Collections.Generic;
using Kit.Controls;
using UnityEngine;

namespace Kit.UI
{
    public class UIModeSwitcherScript : MonoBehaviour, IPageable
    {
        private static UIModeSwitcherScript _instance;
        public static UIModeSwitcherScript Instance => _instance;

        [SerializeField]
        private List<UIModeScript> _uiModeScripts = new();

        [SerializeField]
        private UIArrowsScript _uiArrowsScript;
        [SerializeField]
        private GameObject _gamepadArrows;

        private bool _activated;

        private void SetActivated(bool activated)
        {
            _activated = activated;

            if (ControllerLayoutScript.ControllerLayout == ControllerLayout.KeyboardAndMouse)
            {
                _uiArrowsScript.gameObject.SetActive(activated);
            }
            else
            {
                _gamepadArrows.SetActive(activated);
            }
        }

        private int _currentPage;
        public int CurrentPage => _currentPage;
        public int PageCount => _uiModeScripts.Count;

        private bool _selfActivated;

        private void Awake()
        {
            _instance = this;
        }

        private void Start()
        {
            UIScript.OnCurrentModesChangedEvent += OnCurrentModesChanged;
            ControllerLayoutScript.OnControllerLayoutChangeEvent += OnControllerLayoutChanged;
        }

        private void OnDestroy()
        {
            _instance = null;
            UIScript.OnCurrentModesChangedEvent -= OnCurrentModesChanged;
            ControllerLayoutScript.OnControllerLayoutChangeEvent -= OnControllerLayoutChanged;
        }

        private void OnCurrentModesChanged()
        {
            if (_selfActivated)
            {
                return;
            }

            if (_uiModeScripts.Contains(UIScript.Instance.CurrentUIModeScript))
            {
                SetActivated(true);
                _currentPage = _uiModeScripts.IndexOf(UIScript.Instance.CurrentUIModeScript);
            }
            else
            {
                SetActivated(false);
                _currentPage = 0;
            }
        }

        private void OnControllerLayoutChanged()
        {
            if (_activated)
            {
                if (ControllerLayoutScript.ControllerLayout == ControllerLayout.KeyboardAndMouse)
                {
                    _uiArrowsScript.gameObject.SetActive(true);
                    _gamepadArrows.SetActive(false);
                }
                else
                {
                    _uiArrowsScript.gameObject.SetActive(false);
                    _gamepadArrows.SetActive(true);
                }
            }
            else
            {
                _uiArrowsScript.gameObject.SetActive(false);
                _gamepadArrows.SetActive(false);
            }
        }

        public void PageUp()
        {
            if (_activated == false)
            {
                return;
            }

            _selfActivated = true;

            if (_currentPage < _uiModeScripts.Count - 1)
            {
                UIScript.Instance.DeactivateUIMode(_uiModeScripts[_currentPage]);
                _currentPage += 1;
                UIScript.Instance.ActivateUIMode(_uiModeScripts[_currentPage]);
            }

            _selfActivated = false;
        }

        public void PageDown()
        {
            if (_activated == false)
            {
                return;
            }

            _selfActivated = true;

            if (_currentPage > 0)
            {
                UIScript.Instance.DeactivateUIMode(_uiModeScripts[_currentPage]);
                _currentPage -= 1;
                UIScript.Instance.ActivateUIMode(_uiModeScripts[_currentPage]);
            }

            _selfActivated = false;
        }

        private void Update()
        {
            if (_activated == false)
            {
                return;
            }

            if (ControlsScript.UIControls.BindWithName("Switch Right").Down)
            {
                PageUp();
            }
            else if (ControlsScript.UIControls.BindWithName("Switch Left").Up)
            {
                PageDown();
            }
        }
    }
}

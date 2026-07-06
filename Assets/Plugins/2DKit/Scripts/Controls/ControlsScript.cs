using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Kit.Controls
{
    public enum ControlsType
    {
        InGame,
        UI,
        Other
    }

    [DefaultExecutionOrder(-90)]
    public class ControlsScript : MonoBehaviour
    {
        [SerializeField]
        private ControlsType _controlsType = ControlsType.InGame;
        [SerializeField]
        private bool _useUnscaledDeltaTime;
        [SerializeField]
        private List<Bind> _binds = new();
        [SerializeField]
        private List<Stick> _sticks = new();

        public static ControlsScript InGameControls;
        public static ControlsScript UIControls;

        public static Vector2 MousePosition()
        {
            if (Mouse.current == null)
            {
                return new Vector2();
            }

            return Mouse.current.position.ReadValue();
        }

        public static Vector2 MouseMovement()
        {
            if (Mouse.current == null)
            {
                return new Vector2();
            }

            return Mouse.current.delta.ReadValue();
        }

        public static Vector2 MouseScroll()
        {
            if (Mouse.current == null)
            {
                return new Vector2();
            }

            return Mouse.current.scroll.ReadValue();
        }

        public static void SetMousePosition(Vector2 position)
        {
            Mouse.current.WarpCursorPosition(position);
            InputState.Change(Mouse.current.position, position);
        }

        public static Vector2 RightStick()
        {
            if (Gamepad.current == null)
            {
                return new Vector2();
            }

            return Gamepad.current.rightStick.ReadValue();
        }

        public static Vector2 LeftStick()
        {
            if (Gamepad.current == null)
            {
                return new Vector2();
            }

            return Gamepad.current.leftStick.ReadValue();
        }

        public static Bind GetBind(Binder binder)
        {
            if (binder.ControlsType == ControlsType.InGame)
            {
                return InGameControls.BindWithName(binder.BindName);
            }

            if (binder.ControlsType == ControlsType.UI)
            {
                return UIControls.BindWithName(binder.BindName);
            }

            Debug.LogError("No ControlsScript for ControlsType: " + binder.ControlsType + ". Returning empty bind.");
            return new Bind();
        }

        private void Awake()
        {
            if (_controlsType == ControlsType.InGame)
            {
                InGameControls = this;
            }
            else if (_controlsType == ControlsType.UI)
            {
                UIControls = this;
            }
        }

        public bool Contains(string bindName)
        {
            for (int i = 0; i < _binds.Count; i++)
            {
                if (_binds[i].BindName.Trim() == bindName.Trim())
                {
                    return true;
                }
            }

            return false;
        }

        public Bind BindWithName(string bindName)
        {
            for (int i = 0; i < _binds.Count; i++)
            {
                if (_binds[i].BindName.Trim() == bindName.Trim())
                {
                    return _binds[i];
                }
            }

            Debug.LogError("No bind for bindName: " + bindName + ". Returning empty bind.");
            return new Bind();
        }

        public Stick StickWithName(string stickName)
        {
            for (int i = 0; i < _sticks.Count; i++)
            {
                if (_sticks[i].StickName.Trim() == stickName.Trim())
                {
                    return _sticks[i];
                }
            }

            Debug.LogError("No bind for stickName: " + stickName + ". Returning empty stick.");
            return new Stick();
        }

        private void Start()
        {
            Initialize();
        }

        private void OnDestroy()
        {
            if (_controlsType == ControlsType.InGame)
            {
                InGameControls = null;
            }
            else if (_controlsType == ControlsType.UI)
            {
                UIControls = null;
            }
        }

        private void OnDisable()
        {
            foreach (Bind bind in _binds)
            {
                bind.ResetValue();
            }

            foreach (Stick stick in _sticks)
            {
                stick.ResetValue();
            }
        }

        private void Initialize()
        {
            foreach (Bind bind in _binds)
            {
                bind.Start();
            }

            foreach (Stick stick in _sticks)
            {
                stick.Start();
            }
        }

        private void Update()
        {
            foreach (Bind bind in _binds)
            {
                bind.Update(_useUnscaledDeltaTime);
            }

            foreach (Stick stick in _sticks)
            {
                stick.Update(_useUnscaledDeltaTime);
            }
        }
    }
}

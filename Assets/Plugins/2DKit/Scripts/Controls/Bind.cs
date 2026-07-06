using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Kit.Controls
{
    [System.Serializable]
    public class Bind : BaseBind
    {
        [SerializeField]
        private string _bindName;
        public string BindName => _bindName;
        [SerializeField]
        private KeyboardAndMouseBindKey _keyboardAndMouseBindKey;
        public KeyboardAndMouseBindKey KeyboardAndMouseBindKey => _keyboardAndMouseBindKey;
        [SerializeField]
        private GamepadBindKey _gamepadBindKey;
        public GamepadBindKey GamepadBindKey => _gamepadBindKey;

        private UnityEngine.InputSystem.Controls.ButtonControl _gamepadButtonControl;
        private UnityEngine.InputSystem.Controls.ButtonControl _keyboardAndMouseKeyControl;

        private void UpdateKeyboardAndMouseValue()
        {
            if (Keyboard.current == null)
            {
                return;
            }

            if (Mouse.current == null)
            {
                return;
            }

            if (_keyboardAndMouseKeyControl == null)
            {
                return;
            }

            Hold = _keyboardAndMouseKeyControl.isPressed;
            Down = _keyboardAndMouseKeyControl.wasPressedThisFrame;
            Up = _keyboardAndMouseKeyControl.wasReleasedThisFrame;
        }

        private void UpdateGamepadValue()
        {
            if (Gamepad.current == null)
            {
                return;
            }

            if (_gamepadButtonControl == null)
            {
                return;
            }

            Hold = _gamepadButtonControl.isPressed;
            Down = _gamepadButtonControl.wasPressedThisFrame;
            Up = _gamepadButtonControl.wasReleasedThisFrame;
        }

        public void SetGamepadBind(GamepadBindKey gamepadBindKey)
        {
            _gamepadBindKey = gamepadBindKey;
            UpdateControl();
        }

        public void SetKeyboardBind(KeyboardAndMouseBindKey keyboardAndMouseBindKey)
        {
            _keyboardAndMouseBindKey = keyboardAndMouseBindKey;
            UpdateControl();
        }

        private void UpdateControl()
        {
            _gamepadButtonControl = KeyToInputControl.ButtonControlFromKey(_gamepadBindKey);
            _keyboardAndMouseKeyControl = KeyToInputControl.ButtonControlFromKey(_keyboardAndMouseBindKey);
        }

        public void Start()
        {
            UpdateControl();
        }

        public override void Update(bool useUnscaledDeltaTime = false)
        {
            if (ControllerLayoutScript.ControllerLayout == ControllerLayout.KeyboardAndMouse)
            {
                UpdateKeyboardAndMouseValue();
            }
            else
            {
                UpdateGamepadValue();
            }

            base.Update(useUnscaledDeltaTime: useUnscaledDeltaTime);
        }

        public Bind()
        {
            
        }

        public Bind(KeyboardAndMouseBindKey keyboardAndMouseBindKey, GamepadBindKey gamepadBindKey)
        {
            _keyboardAndMouseBindKey = keyboardAndMouseBindKey;
            _gamepadBindKey = gamepadBindKey;
        }

        public Bind(string bindName, KeyboardAndMouseBindKey keyboardAndMouseBindKey, GamepadBindKey gamepadBindKey)
        {
            _bindName = bindName;
            _keyboardAndMouseBindKey = keyboardAndMouseBindKey;
            _gamepadBindKey = gamepadBindKey;
        }

        public override string ToString()
        {
            return $"Bind (Name: {_bindName}, " +
                   $"KeyboardAndMouseKey: {_keyboardAndMouseBindKey}, " +
                   $"GamepadKey: {_gamepadBindKey}, " +
                   $"Hold: {Hold}, Down: {Down}, Up: {Up})";
        }
    }
}

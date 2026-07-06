using UnityEngine;
using UnityEngine.Serialization;

namespace Kit.Controls
{
    public class StickBind : BaseBind
    {
        public void SetValue(UnityEngine.InputSystem.Controls.ButtonControl keyControl)
        {
            Up = keyControl.wasReleasedThisFrame;
            Down = keyControl.wasPressedThisFrame;
            Hold = keyControl.isPressed;
        }

        public void SetValue(bool isActive)
        {
            if (isActive)
            {
                if (Down == false && Hold == false)
                {
                    Down = true;
                }
                else if (Down)
                {
                    Down = false;
                    Hold = true;
                }
                else
                {
                    Hold = true;
                }
            }
            else
            {
                if (Hold)
                {
                    Hold = false;
                    Up = true;
                }
                else
                {
                    Up = false;
                    Hold = false;
                    Down = false;
                }
            }
        }
    }
    
    [System.Serializable]
    public class Stick
    {
        [SerializeField]
        private string _stickName;
        public string StickName => _stickName;
        [SerializeField]
        private KeyboardAndMouseStickKey _keyboardAndMouseStickKey;
        [SerializeField]
        private GamepadStickKey _gamepadStickKey;
        
        [Header("Optional")]
        [FormerlySerializedAs("allowDiagonalMovement")]
        [SerializeField]
        private bool _allowDiagonalMovement = true; // TODO
        [FormerlySerializedAs("deadRadius")] 
        [SerializeField]
        private float _deadRadius = 0.1f;
        [SerializeField]
        private bool _shouldClampVelocity;

        private StickBind _north = new();
        public StickBind North => _north;
        private StickBind _east = new();
        public StickBind East => _east;
        private StickBind _south = new();
        public StickBind South => _south;
        private StickBind _west = new();
        public StickBind West => _west;
        
        private StickBind[] StickBinds => new[] {_north, _east, _south, _west};

        private Vector2 _vector2;
        public Vector2 Vector2 => _vector2;
        private UnityEngine.InputSystem.Controls.Vector2Control _gamepadVectorControl;
        private UnityEngine.InputSystem.Controls.ButtonControl _gamepadButtonControlNorth;
        private UnityEngine.InputSystem.Controls.ButtonControl _gamepadButtonControlEast;
        private UnityEngine.InputSystem.Controls.ButtonControl _gamepadButtonControlSouth;
        private UnityEngine.InputSystem.Controls.ButtonControl _gamepadButtonControlWest;

        private UnityEngine.InputSystem.Controls.Vector2Control _keyboardAndMouseVectorControl;
        private UnityEngine.InputSystem.Controls.ButtonControl _keyboardAndMouseButtonControlNorth;
        private UnityEngine.InputSystem.Controls.ButtonControl _keyboardAndMouseButtonControlEast;
        private UnityEngine.InputSystem.Controls.ButtonControl _keyboardAndMouseButtonControlSouth;
        private UnityEngine.InputSystem.Controls.ButtonControl _keyboardAndMouseButtonControlWest;

        private void UpdateValue(UnityEngine.InputSystem.Controls.Vector2Control vector2Control)
        {
            if (vector2Control == null)
            {
                return;
            }

            _vector2 = new Vector2(vector2Control.x.ReadValue(), vector2Control.y.ReadValue());

            if (_shouldClampVelocity)
            {
                _vector2 = Vector2.ClampMagnitude(_vector2, 1f);
            }

            if (_allowDiagonalMovement)
            {
                _east.SetValue(_vector2.x > _deadRadius);
                _west.SetValue(_vector2.x < -_deadRadius);
                _north.SetValue(_vector2.y > _deadRadius);
                _south.SetValue(_vector2.y < -_deadRadius);
            }
            else
            {
                if ((Mathf.Sqrt(_vector2.x * _vector2.x)) + (Mathf.Sqrt(_vector2.y * _vector2.y)) < (_deadRadius * _deadRadius))
                {
                    _north.SetValue(false);
                    _east.SetValue(false);
                    _south.SetValue(false);
                    _west.SetValue(false);
                }
                else
                {
                    float angle = Angle(_vector2);

                    _north.SetValue(angle is > 315f or < 45f);
                    _east.SetValue(angle is > 45f and < 135f);
                    _south.SetValue(angle is > 135f and < 225f);
                    _west.SetValue(angle is > 225f and < 315f);
                }
            }

            float Angle(Vector2 vector2)
            {
                if (vector2.x < 0)
                {
                    return 360 - (Mathf.Atan2(vector2.x, vector2.y) * Mathf.Rad2Deg * -1);
                }
                
                return Mathf.Atan2(vector2.x, vector2.y) * Mathf.Rad2Deg;
            }
        }

        private void UpdateValue(UnityEngine.InputSystem.Controls.ButtonControl north, UnityEngine.InputSystem.Controls.ButtonControl east,
            UnityEngine.InputSystem.Controls.ButtonControl south, UnityEngine.InputSystem.Controls.ButtonControl west)
        {
            if (north == null || east == null || south == null || west == null)
            {
                return;
            }

            _north.SetValue(north);
            _east.SetValue(east);
            _south.SetValue(south);
            _west.SetValue(west);
            
            float x = _east.Hold || _east.Down ? 1f : _west.Hold || _west.Down ? -1f : 0f;
            float y = _north.Hold || _north.Down ? 1f : _south.Hold || _south.Down ? -1f : 0f;

            _vector2 = new Vector2(x, y);

            if (_shouldClampVelocity)
            {
                _vector2 = Vector2.ClampMagnitude(_vector2, 1f);
            }
        }

        public void SetGamepadBind(GamepadStickKey gamepadStickKey)
        {
            _gamepadStickKey = gamepadStickKey;
            UpdateControl();
        }

        public void SetKeyboardBind(KeyboardAndMouseStickKey keyboardAndMouseStickKey)
        {
            _keyboardAndMouseStickKey = keyboardAndMouseStickKey;
            UpdateControl();
        }

        private void UpdateControl()
        {
            _gamepadVectorControl = KeyToInputControl.VectorControlFromKey(_gamepadStickKey);

            if (_keyboardAndMouseStickKey == KeyboardAndMouseStickKey.MouseMovement)
            {
                _keyboardAndMouseVectorControl = KeyToInputControl.VectorControlFromKey(_keyboardAndMouseStickKey);
            }
            else
            {
                KeyToInputControl.ButtonControlsFromKey(_keyboardAndMouseStickKey, out var buttonControlNorth, out var buttonControlEast, out var buttonControlSouth, out var buttonControlWest);

                _keyboardAndMouseButtonControlNorth = buttonControlNorth;
                _keyboardAndMouseButtonControlEast = buttonControlEast;
                _keyboardAndMouseButtonControlSouth = buttonControlSouth;
                _keyboardAndMouseButtonControlWest = buttonControlWest;
            }
        }

        public void Start()
        {
            UpdateControl();
        }

        private void UpdateGamepadValue()
        {
            UpdateValue(_gamepadVectorControl);
        }

        private void UpdateKeyboardAndMouseValue()
        {
            if (_keyboardAndMouseStickKey == KeyboardAndMouseStickKey.MouseMovement)
            {
                UpdateValue(_keyboardAndMouseVectorControl);
            }
            else
            {
                UpdateValue(_keyboardAndMouseButtonControlNorth, _keyboardAndMouseButtonControlEast, _keyboardAndMouseButtonControlSouth, _keyboardAndMouseButtonControlWest);
            }
        }

        public void Update(bool useUnscaledDeltaTime = false)
        {
            if (ControllerLayoutScript.ControllerLayout == ControllerLayout.KeyboardAndMouse)
            {
                UpdateKeyboardAndMouseValue();
            }
            else
            {
                UpdateGamepadValue();
            }

            foreach (var stickBind in StickBinds)
            {
                stickBind.Update(useUnscaledDeltaTime: useUnscaledDeltaTime);
            }
        }

        public void ResetValue()
        {
            _north.ResetValue();
            _east.ResetValue();
            _south.ResetValue();
            _west.ResetValue();
            _vector2 = new Vector2();
        }
    }
}
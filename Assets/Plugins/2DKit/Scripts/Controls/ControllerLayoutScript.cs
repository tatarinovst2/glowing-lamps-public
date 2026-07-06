using UnityEngine;
using UnityEngine.InputSystem;

namespace Kit.Controls
{
    public enum ControllerLayout
    {
        KeyboardAndMouse,
        XboxLayout,
        PlaystationLayout,
        SwitchLayout
    }

    [DefaultExecutionOrder(-95)]
    public class ControllerLayoutScript : MonoBehaviour
    {
        private static ControllerLayoutScript _instance;

        private static ControllerLayout _controllerLayout;
        public static ControllerLayout ControllerLayout => _controllerLayout;

        private void SetControllerLayout(ControllerLayout controllerLayout)
        {
            if (_controllerLayout == controllerLayout)
            {
                return;
            }

            _controllerLayout = controllerLayout;
            OnControllerLayoutChangeEvent?.Invoke();
        }

        public delegate void OnControllerLayoutChange();
        public static event OnControllerLayoutChange OnControllerLayoutChangeEvent;

        private void Awake()
        {
            if (_instance != null)
            {
                Debug.LogError("ControllerLayoutScript already exists!");
            }

            _instance = this;
        }

        private void OnDestroy()
        {
            _instance = null;
        }

        private void Update()
        {
            if (ControllerLayout != ControllerLayout.KeyboardAndMouse && Gamepad.current == null)
            {
                SetControllerLayout(ControllerLayout.KeyboardAndMouse);
            }

            if (Keyboard.current != null)
            {
                if (Keyboard.current.anyKey.wasPressedThisFrame)
                {
                    SetControllerLayout(ControllerLayout.KeyboardAndMouse);
                    return;
                }
            }

            if (Mouse.current != null)
            {
                if (Mouse.current.leftButton.wasPressedThisFrame || Mouse.current.rightButton.wasPressedThisFrame)
                {
                    SetControllerLayout(ControllerLayout.KeyboardAndMouse);
                    return;
                }
            }

            if (Gamepad.current != null)
            {
                if (Gamepad.current.buttonEast.wasPressedThisFrame || Gamepad.current.buttonWest.wasPressedThisFrame ||
                    Gamepad.current.buttonNorth.wasPressedThisFrame || Gamepad.current.buttonSouth.wasPressedThisFrame ||
                    Gamepad.current.startButton.wasPressedThisFrame || Gamepad.current.selectButton.wasPressedThisFrame ||
                    Gamepad.current.rightStickButton.wasPressedThisFrame || Gamepad.current.leftStickButton.wasPressedThisFrame ||
                    Gamepad.current.rightShoulder.wasPressedThisFrame || Gamepad.current.leftShoulder.wasPressedThisFrame ||
                    Gamepad.current.leftTrigger.wasPressedThisFrame || Gamepad.current.rightTrigger.wasPressedThisFrame ||
                    Gamepad.current.dpad.up.wasPressedThisFrame || Gamepad.current.dpad.down.wasPressedThisFrame ||
                    Gamepad.current.dpad.left.wasPressedThisFrame || Gamepad.current.dpad.right.wasPressedThisFrame)
                {
                    string gamepadName = Gamepad.current.name;

                    if (gamepadName.ToLower().Contains("playstation") || gamepadName.ToLower().Contains("dualshock") || 
                        gamepadName.ToLower().Contains("dualsense") || gamepadName.ToLower().Contains("sony"))
                    {
                        SetControllerLayout(ControllerLayout.PlaystationLayout);
                    }
                    else
                    {
                        SetControllerLayout(ControllerLayout.XboxLayout);
                    }
                }
            }
        }
    }
}

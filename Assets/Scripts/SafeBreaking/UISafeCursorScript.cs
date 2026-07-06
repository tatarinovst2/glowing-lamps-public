using UnityEngine;
using UnityEngine.UI;
using Kit.Controls;
using UnityEngine.Serialization;

public enum UISafeCursorColorScheme
{
    Default,
    NearTarget,
    OnTarget
}

public class UISafeCursorScript : MonoBehaviour
{
    [FormerlySerializedAs("_UISecurityLockBreakerIntroScript")]
    [SerializeField]
    private UISafeBreakingIntroScript _uiSafeBreakingIntroScript;

    [SerializeField]
    private Color _defaultColor;
    [SerializeField]
    private Color _nearTargetColor;
    [SerializeField]
    private Color _onTargetColor;

    private Image _image;

    private void Awake()
    {
        _image = GetComponent<Image>();
    }

    public void UpdateColor(UISafeCursorColorScheme uiSafeCursorColorScheme)
    {
        if (uiSafeCursorColorScheme == UISafeCursorColorScheme.Default)
        {
            _image.color = _defaultColor;
        }
        else if (uiSafeCursorColorScheme == UISafeCursorColorScheme.NearTarget)
        {
            _image.color = _nearTargetColor;
        }
        else if (uiSafeCursorColorScheme == UISafeCursorColorScheme.OnTarget)
        {
            _image.color = _onTargetColor;
        }
    }

    private void UpdatePosition()
    {
        if (ControllerLayoutScript.ControllerLayout == ControllerLayout.KeyboardAndMouse)
        {
            Vector2 mousePosition = ControlsScript.MousePosition();
            SetPosition(mousePosition);
        }
        else
        {
            Vector2 stickMovement = new();
            stickMovement += ControlsScript.RightStick() * Time.unscaledDeltaTime * 1000f;
            stickMovement += ControlsScript.LeftStick() * Time.unscaledDeltaTime * 1000f;

            SetPosition(transform.position + (Vector3)stickMovement);

            // Clamp cursor to screen

            Vector2 position = transform.position;
            position.x = Mathf.Clamp(position.x, 0f, Screen.width);
            position.y = Mathf.Clamp(position.y, 0f, Screen.height);
            SetPosition(position);
        }
    }

    private void Update()
    {
        UpdatePosition();
    }

    public void SetPosition(Vector2 position)
    {
        transform.position = position;
    }
}

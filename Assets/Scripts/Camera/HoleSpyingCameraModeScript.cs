using UnityEngine;
using Kit.Camera;
using Kit.Controls;
using Kit.Effects;

public class HoleSpyingCameraModeScript : CameraModeScript
{
    private Vector2 _targetPosition;

    [SerializeField]
    private Sprite _doorKeyHoleVignette;
    [SerializeField]
    private Sprite _openWindowVignette;
    [SerializeField]
    private Sprite _crackVignette;

    [SerializeField]
    private SpriteRenderer _holeSpyingOverlay;

    [SerializeField]
    private float _maxCameraMoveVerticalDistance = 1f;
    [SerializeField]
    private float _maxCameraMoveHorizontalDistance = 3f;
    [SerializeField]
    private Vector2 _cameraControlMultiplier = new(3f, 1f);

    private Vector2 _cameraOffset = Vector2.zero;

    private void Awake()
    {
        SpyingHoleScript.OnSpyingStartEvent += OnSpyingStart;
        SpyingHoleScript.OnSpyingExitEvent += OnSpyingExit;
    }

    private void OnSpyingStart(Vector2 targetPosition, SpyingHoleScript spyingHoleScript)
    {
        EffectsScript.Instance.BlackScreenTransition.Play();
        _targetPosition = targetPosition;
        _cameraOffset = Vector2.zero;

        CameraScript.ForceSetCameraPosition(_targetPosition);
        CameraScript.SetCameraMode(this);

        if (spyingHoleScript.SpyingHoleType == SpyingHoleType.DoorKeyHole)
        {
            _holeSpyingOverlay.sprite = _doorKeyHoleVignette;
        }
        else if (spyingHoleScript.SpyingHoleType == SpyingHoleType.OpenWindow)
        {
            _holeSpyingOverlay.sprite = _openWindowVignette;
        }
        else if (spyingHoleScript.SpyingHoleType == SpyingHoleType.Crack)
        {
            _holeSpyingOverlay.sprite = _crackVignette;
        }
        else if (spyingHoleScript.SpyingHoleType == SpyingHoleType.FullView)
        {
            _holeSpyingOverlay.sprite = null;
        }

        _holeSpyingOverlay.gameObject.SetActive(true);
    }

    private void OnSpyingExit(SpyingHoleScript spyingHoleScript)
    {
        CameraScript.ForceSetCameraPosition((Vector2)PlayerScript.Instance.transform.position + new Vector2(0f, 1f));
        TryExitCameraMode();

        EffectsScript.Instance.BlackScreenTransition.Play();

        _holeSpyingOverlay.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        SpyingHoleScript.OnSpyingStartEvent -= OnSpyingStart;
        SpyingHoleScript.OnSpyingExitEvent -= OnSpyingExit;
    }

    private void UpdateCameraControl()
    {
        Vector2 cameraInput = ControlsScript.InGameControls.StickWithName("Camera").Vector2;

        if (ControllerLayoutScript.ControllerLayout == ControllerLayout.KeyboardAndMouse)
        {
            _cameraOffset += cameraInput * Time.deltaTime * _cameraControlMultiplier;
            _cameraOffset = new Vector2(Mathf.Clamp(_cameraOffset.x, -_maxCameraMoveHorizontalDistance, _maxCameraMoveHorizontalDistance),
                Mathf.Clamp(_cameraOffset.y, -_maxCameraMoveVerticalDistance, _maxCameraMoveVerticalDistance));
        }
        else
        {
            _cameraOffset = cameraInput * new Vector2(_maxCameraMoveHorizontalDistance, _maxCameraMoveVerticalDistance);
        }
    }

    public override void Run()
    {
        UpdateCameraControl();

        CameraScript.SetDesiredCameraPosition(_targetPosition + _cameraOffset);
    }
}

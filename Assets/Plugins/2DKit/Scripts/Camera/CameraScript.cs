using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

namespace Kit.Camera
{
    [System.Serializable]
    public class ScreenShake
    {
        private float _duration;
        public float Duration => _duration;

        private float _maxDistance;
        public float MaxDistance => _maxDistance;

        private float _currentDuration;
        public float CurrentDuration => _currentDuration;

        public ScreenShake(float duration, float maxDistance)
        {
            _duration = duration;
            _maxDistance = maxDistance;
        }

        public void Update(float deltaTime)
        {
            _currentDuration += deltaTime;
        }

        public float GetDampingCoefficient()
        {
            return _currentDuration / _duration;
        }
    }

    [DefaultExecutionOrder(100)]
    public class CameraScript : MonoBehaviour
    {
        private static CameraScript _main;
        public static CameraScript Main => _main;

        private static readonly List<CameraScript> _all = new(); // TODO: REMOVE? NOT USED ANYWAY
        public static List<CameraScript> All => _all;

        [SerializeField]
        private CameraModeScript _defaultCameraMode;
        [SerializeField]
        private CameraModeScript[] _cameraModes;
        [SerializeField]
        private bool _isMainCamera;

        private CameraModeScript _currentCameraMode;
        public CameraModeScript CurrentCameraMode => _currentCameraMode;

        private UnityEngine.Camera _camera;
        public UnityEngine.Camera Camera => _camera;

        private Vector2 _desiredPosition;

        [SerializeField]
        private float _snappingToDesiredPositionThreshold = 0.05f;
        [SerializeField]
        private bool _shouldSnapToPixelPerfect = true;
        [SerializeField]
        private bool _enableInterpolation = true;
        [SerializeField]
        private float _interpolationCoefficient = 10f;
        [FormerlySerializedAs("_useUnscaledTimeScaleForMovement")]
        [SerializeField]
        private bool _useUnscaledDeltaTime;

        private Vector2 _screenShakeShift;

        private bool _cameraPositionWasForceSet;

        private List<ScreenShake> _screenShakes = new();

        [SerializeField]
        private float _snappingToDesiredSizeThreshold = 0.05f;
        private float _desiredCameraSize;

        private bool _useCustomCameraSize;
        private float _startingCameraSize;

        private void Awake()
        {
            _camera = GetComponent<UnityEngine.Camera>();
            _desiredCameraSize = _camera.orthographicSize;
            _startingCameraSize = _camera.orthographicSize;

            _currentCameraMode = _defaultCameraMode;

            if (_isMainCamera)
            {
                _main = this;
            }

            _all.Add(this);
        }

        private void OnDestroy()
        {
            _camera = null;

            if (_isMainCamera)
            {
                _main = null;
            }

            _all.Remove(this);
        }

        public void SetCameraMode(CameraModeScript cameraMode)
        {
            _currentCameraMode = cameraMode;
        }

        public void SetCameraMode<T>() where T : CameraModeScript
        {
            foreach (CameraModeScript cameraMode in _cameraModes)
            {
                if (cameraMode is T)
                {
                    _currentCameraMode = cameraMode;
                    return;
                }
            }

            Debug.LogError("Camera mode of type " + typeof(T).ToString() + " not found in camera modes array.");
        }

        public void SetDefaultCameraMode()
        {
            _currentCameraMode = _defaultCameraMode;
        }

        public static void TriggerScreenShakeAll(float duration, float maxDistance)
        {
            foreach (CameraScript cameraScript in _all)
            {
                cameraScript.TriggerScreenShake(duration, maxDistance);
            }
        }

        public void TriggerScreenShake(float duration, float maxDistance)
        {
            _screenShakes.Add(new ScreenShake(duration, maxDistance));
        }

        private void UpdateScreenShake()
        {
            Vector2 shake = new Vector2();

            for (int i = _screenShakes.Count - 1; i >= 0; i--)
            {
                ScreenShake screenShake = _screenShakes[i];

                screenShake.Update(DeltaTime());

                if (screenShake.CurrentDuration >= screenShake.Duration)
                {
                    _screenShakes.RemoveAt(i);
                }

                shake += Random.insideUnitCircle * screenShake.GetDampingCoefficient() * screenShake.MaxDistance;
            }

            _screenShakeShift = shake;
        }

        private void LeadCameraToDesiredPosition()
        {
            if (_enableInterpolation)
            {
                Vector2 smoothedPosition;

                if (Vector2.Distance(_camera.transform.position, _desiredPosition) < _snappingToDesiredPositionThreshold)
                {
                    smoothedPosition = _desiredPosition;
                }
                else
                {
                    smoothedPosition = Vector3.Lerp(_camera.transform.position, _desiredPosition,
                        _interpolationCoefficient * DeltaTime());
                }

                SetCameraPosition(smoothedPosition + _screenShakeShift);
            }
            else
            {
                SetCameraPosition(_desiredPosition + _screenShakeShift);
            }

            CameraPositionLimiterScript cameraPositionLimiterScript = CameraPositionLimiterScript.Current;

            if (cameraPositionLimiterScript && cameraPositionLimiterScript.IsPlayerCameraTrackerInside())
            {
                SetCameraPosition(cameraPositionLimiterScript.ReturnSnappedPosition(_camera.transform.position) + _screenShakeShift);
            }
        }

        private void LeadCameraToDesiredSize()
        {
            if (_enableInterpolation)
            {
                float smoothedSize;
                if (Mathf.Abs(_camera.orthographicSize - _desiredCameraSize) < _snappingToDesiredSizeThreshold)
                {
                    smoothedSize = _desiredCameraSize;
                }
                else
                {
                    smoothedSize = Mathf.Lerp(_camera.orthographicSize, _desiredCameraSize,
                        _interpolationCoefficient * DeltaTime());
                }
                _camera.orthographicSize = smoothedSize;
            }
            else
            {
                _camera.orthographicSize = _desiredCameraSize;
            }
        }

        public void SnapCameraToDesiredPosition()
        {
            SetCameraPosition(_desiredPosition + _screenShakeShift);
        }

        private void SnapTheCameraToPixelPerfect()
        {
            if (_shouldSnapToPixelPerfect == false)
            {
                return;
            }

            Vector2 cameraPosition = _camera.transform.position;

            Vector2Int cameraIntPosition = new Vector2Int(Mathf.FloorToInt(cameraPosition.x), Mathf.FloorToInt(cameraPosition.y));
            Vector2 offset = new Vector2(cameraPosition.x - cameraIntPosition.x, cameraPosition.y - cameraIntPosition.y);
            Vector2 newOffset = new Vector2(Mathf.FloorToInt(offset.x * 180f) / 180f, Mathf.FloorToInt(offset.y * 180f) / 180f);
            SetCameraPosition(cameraIntPosition.x + newOffset.x, cameraIntPosition.y + newOffset.y);
        }

        private void LateUpdate()
        {
            if (_cameraPositionWasForceSet)
            {
                _cameraPositionWasForceSet = false;
                UpdateScreenShake();
                SnapTheCameraToPixelPerfect();
                return;
            }

            _currentCameraMode.Run();

            UpdateScreenShake();
            LeadCameraToDesiredPosition();

            if (_useCustomCameraSize == false)
            {
                _desiredCameraSize = UpdateDefaultCameraSize();
            }

            LeadCameraToDesiredSize();
            SnapTheCameraToPixelPerfect();
        }

        protected virtual float UpdateDefaultCameraSize()
        {
            return _startingCameraSize;
        }

        public void SetDesiredCameraPosition(Vector2 vector2)
        {
            SetDesiredCameraPosition(vector2.x, vector2.y);
        }

        public void SetDesiredCameraPosition(float x, float y)
        {
            _desiredPosition = new Vector3(x, y, _camera.transform.position.z);
        }

        public void ForceSetCameraPosition(Vector2 vector2)
        {
            ForceSetCameraPosition(vector2.x, vector2.y);
        }

        public void ForceSetCameraPosition(float x, float y)
        {
            _cameraPositionWasForceSet = true;
            _camera.transform.position = new Vector3(x, y, _camera.transform.position.z);
        }

        public void SetUseCustomCameraSize(bool useCustomSize)
        {
            _useCustomCameraSize = useCustomSize;
        }

        public void SetDesiredCameraSize(float size, bool useCustomSize = true)
        {
            _useCustomCameraSize = useCustomSize;
            _desiredCameraSize = size;
        }

        public void ForceSetCameraSize(float size)
        {
            _desiredCameraSize = size;
            _camera.orthographicSize = size;
        }

        private void SetCameraPosition(Vector2 vector2)
        {
            SetCameraPosition(vector2.x, vector2.y);
        }

        private void SetCameraPosition(float x, float y)
        {
            _camera.transform.position = new Vector3(x, y, _camera.transform.position.z);
        }

        public bool IsScreenPositionInCameraView(Vector2 screenPosition)
        {
            return _camera.pixelRect.Contains(screenPosition);

            // Alternative method
            
            // Vector2 worldPosition = _camera.ScreenToWorldPoint(screenPosition);
            // return IsWorldPositionInCameraView(worldPosition);
        }

        public bool IsWorldPositionInCameraView(Vector2 worldPosition)
        {
            Vector2 cameraPosition = _camera.transform.position;
            Vector2 cameraSize = new Vector2(_camera.orthographicSize * _camera.aspect, _camera.orthographicSize);

            return worldPosition.x > cameraPosition.x - cameraSize.x && worldPosition.x < cameraPosition.x + cameraSize.x &&
                   worldPosition.y > cameraPosition.y - cameraSize.y && worldPosition.y < cameraPosition.y + cameraSize.y;
        }

        private float DeltaTime()
        {
            if (_useUnscaledDeltaTime)
            {
                return Time.unscaledDeltaTime;
            }

            return Time.deltaTime;
        }
    }
}

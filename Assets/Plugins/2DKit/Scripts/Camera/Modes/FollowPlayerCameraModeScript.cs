using System;
using UnityEngine;
using Kit.Controls;

namespace Kit.Camera
{
    public class FollowPlayerCameraModeScript : CameraModeScript
    {
        [Header("References")]
        [SerializeField]
        private Vector2 _persistantOffset;
        protected Vector2 PersistantOffset => _persistantOffset;

        [Header("Auto Peeking")]
        [SerializeField]
        private bool _cameraAutoPeekingEnabled = true;
        [SerializeField]
        private float _maxPeekDistance = 1f;
        [SerializeField]
        private float _peekSpeed = 1f;
        [SerializeField]
        private float _enableToPeekThresholdTime = 2f;
        [SerializeField]
        private Vector2 _peekMultiplier = new(1f, 1f);

        [Header("Camera Control")]
        [SerializeField]
        private bool _cameraControlEnabled = true;
        [SerializeField]
        private float _maxCameraMoveDistance = 1f;
        [SerializeField]
        private float _cameraOffsetResetTime = 30f;
        [SerializeField]
        private Vector2 _cameraControlMultiplier = new(1f, 1f);

        private Vector2 _cameraOffset = Vector2.zero;
        protected Vector2 CameraOffset => _cameraOffset;

        protected void SetCameraOffset(Vector2 offset)
        {
            _cameraOffset = offset;
        }

        private float _timeSinceInput;
        private float _timeSinceMovement;

        private void Start()
        {
            if (PlayerCameraTrackerScript.Instance == null)
            {
                Debug.LogError("PlayerCameraTrackerScript.Instance is null");
            }
        }

        private void UpdateTimings()
        {
            Vector2 movementInput = PlayerCameraTrackerScript.Instance.Rigidbody2D.velocity;

            if (movementInput.magnitude > 0f)
            {
                _timeSinceMovement = 0f;
            }
            else
            {
                _timeSinceMovement += Time.deltaTime;
            }

            if (_cameraControlEnabled == false)
            {
                return;
            }

            Vector2 cameraInput = ControlsScript.InGameControls.StickWithName("Camera").Vector2;

            if (cameraInput.magnitude > 0f)
            {
                _timeSinceInput = 0f;
            }
            else
            {
                _timeSinceInput += Time.deltaTime;
            }
        }

        private void UpdateCameraControl()
        {
            if (_cameraControlEnabled == false)
            {
                return;
            }

            Vector2 cameraInput = ControlsScript.InGameControls.StickWithName("Camera").Vector2;

            if (ControllerLayoutScript.ControllerLayout == ControllerLayout.KeyboardAndMouse)
            {
                _cameraOffset += cameraInput * Time.deltaTime * _cameraControlMultiplier;
                _cameraOffset = Vector2.ClampMagnitude(_cameraOffset, _maxCameraMoveDistance);
            }
            else
            {
                _cameraOffset = cameraInput * _maxCameraMoveDistance;
            }
        }

        private void UpdatePeeking()
        {
            if (_cameraAutoPeekingEnabled == false)
            {
                return;
            }

            if (_timeSinceInput < _enableToPeekThresholdTime && _cameraControlEnabled)
            {
                return;
            }

            Vector2 playerVelocity = PlayerCameraTrackerScript.Instance.Rigidbody2D.velocity;

            if (Mathf.Abs(playerVelocity.x) > 0f)
            {
                _cameraOffset += playerVelocity.x * _peekMultiplier.x * _peekSpeed * Time.deltaTime * Vector2.right;
            }

            if (Mathf.Abs(playerVelocity.y) > 0f)
            {
                _cameraOffset += playerVelocity.y * _peekMultiplier.y * _peekSpeed * Time.deltaTime * Vector2.up;
            }

            _cameraOffset = Vector2.ClampMagnitude(_cameraOffset, _maxPeekDistance);
        }

        private void UpdateReset()
        {
            if (_cameraControlEnabled == false && _cameraAutoPeekingEnabled == false)
            {
                return;
            }

            if (_timeSinceInput >= _cameraOffsetResetTime && _timeSinceMovement >= _cameraOffsetResetTime)
            {
                _cameraOffset = Vector2.MoveTowards(_cameraOffset, Vector2.zero, _peekSpeed * Time.deltaTime);
            }
            else if (_timeSinceInput >= _cameraOffsetResetTime && _cameraAutoPeekingEnabled == false && _cameraControlEnabled)
            {
                _cameraOffset = Vector2.MoveTowards(_cameraOffset, Vector2.zero, _peekSpeed * Time.deltaTime);
            }
            else if (_timeSinceMovement >= _cameraOffsetResetTime && _cameraControlEnabled == false && _cameraAutoPeekingEnabled)
            {
                _cameraOffset = Vector2.MoveTowards(_cameraOffset, Vector2.zero, _peekSpeed * Time.deltaTime);
            }
        }

        public override void Run()
        {
            UpdateTimings();
            UpdateCameraControl();
            UpdatePeeking();
            UpdateReset();

            CameraScript.SetDesiredCameraPosition((Vector2)PlayerCameraTrackerScript.Instance.Transform.position + _persistantOffset + _cameraOffset);
        }
    }
}
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Kit.Camera
{
    public enum CameraPositionLimiterMode
    {
        AreaForTransform,
        PointForTransform,
        AreaForBorders
    }

    [RequireComponent(typeof(Collider2D))]
    public class CameraPositionLimiterScript : MonoBehaviour
    {
        public static CameraPositionLimiterScript Current = null;

        [FormerlySerializedAs("cameraPositionLimiterMode")]
        [SerializeField]
        private CameraPositionLimiterMode _cameraPositionLimiterMode = CameraPositionLimiterMode.AreaForTransform;

        [SerializeField]
        private Rect _cameraBordersRect;

        [FormerlySerializedAs("cameraPosition")]
        [Header("Or")]
        [SerializeField]
        private Vector2 _cameraPosition;

        private BoxCollider2D _boxCollider2D;

        private void Awake()
        {
            _boxCollider2D = GetComponent<BoxCollider2D>();
        }

        public bool IsPlayerCameraTrackerInside()
        {
            if (PlayerCameraTrackerScript.Instance == null)
            {
                return false;
            }

            return _boxCollider2D.OverlapPoint(PlayerCameraTrackerScript.Instance.Transform.position);
        }

        public Vector2 ReturnSnappedPosition(Vector2 vector3)
        {
            Vector2 snappedVector = vector3;

            switch (_cameraPositionLimiterMode)
            {
                case CameraPositionLimiterMode.AreaForTransform:
                    if (vector3.x > _cameraBordersRect.xMax)
                    {
                        snappedVector = new Vector2(_cameraBordersRect.xMax, vector3.y);
                    }

                    if (vector3.x < _cameraBordersRect.xMin)
                    {
                        snappedVector = new Vector2(_cameraBordersRect.xMin, vector3.y);
                    }

                    if (vector3.y > _cameraBordersRect.yMax)
                    {
                        snappedVector = new Vector2(vector3.x, _cameraBordersRect.yMax);
                    }

                    if (vector3.y < _cameraBordersRect.yMin)
                    {
                        snappedVector = new Vector2(vector3.x, _cameraBordersRect.yMin);
                    }

                    break;

                case CameraPositionLimiterMode.PointForTransform:
                    snappedVector = _cameraPosition;
                    break;
                
                case CameraPositionLimiterMode.AreaForBorders:

                    UnityEngine.Camera mainCamera = CameraScript.Main.Camera;

                    float halfHeight = mainCamera.orthographicSize;
                    float halfWidth = halfHeight * mainCamera.aspect;

                    // X axis
                    if (vector3.x + halfWidth > _cameraBordersRect.xMax)
                    {
                        snappedVector.x = _cameraBordersRect.xMax - halfWidth;
                    }

                    if (vector3.x - halfWidth < _cameraBordersRect.xMin)
                    {
                        snappedVector.x = _cameraBordersRect.xMin + halfWidth;
                    }

                    // Y axis
                    if (vector3.y + halfHeight > _cameraBordersRect.yMax)
                    {
                        snappedVector.y = _cameraBordersRect.yMax - halfHeight;
                    }

                    if (vector3.y - halfHeight < _cameraBordersRect.yMin)
                    {
                        snappedVector.y = _cameraBordersRect.yMin + halfHeight;
                    }

                    break;

            }

            return snappedVector;
        }

        private void Update() // Very low N expected (up to 3), so performance is not an issue, while hole spying is
        {
            if (PlayerCameraTrackerScript.Instance == null)
            {
                return;
            }

            if (IsPlayerCameraTrackerInside())
            {
                Current = this;
            }
            else if (Current == this)
            {
                Current = null;
            }
        }
    }
}

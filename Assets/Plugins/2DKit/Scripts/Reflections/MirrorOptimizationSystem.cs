using System;
using System.Collections.Generic;
using Kit.Camera;
using UnityEngine;

namespace Kit.Reflections
{
    public class MirrorOptimizationSystem : MonoBehaviour
    {
        private static MirrorOptimizationSystem _instance;
        public  static MirrorOptimizationSystem Instance => _instance;

        private readonly List<MirrorScript> _mirrors = new(); // Sorted by mirror.transform.position.x ascending
        private readonly List<MirrorScript> _visibleMirrors = new(); // Mirrors that were visible last frame

        private float _maxMirrorWidth;

        private void Awake()
        {
            _instance = this;
        }

        private void Start()
        {
            foreach (MirrorScript mirrorScript in _mirrors)
            {
                mirrorScript.SetIsVisible(false);
            }
        }

        private void OnDestroy()
        {
            _instance = null;
            _mirrors.Clear();
            _visibleMirrors.Clear();
        }

        public void RegisterMirror(MirrorScript mirrorScript)
        {
            if (mirrorScript == null)
            {
                Debug.LogError("Cannot register a null MirrorScript.", this);
                return;
            }

            if (mirrorScript.Collider2D == null)
            {
                Debug.LogError("MirrorScript does not have a Collider2D component.", mirrorScript);
                return;
            }

            float x = mirrorScript.transform.position.x;

            int insertIndex = _mirrors.FindIndex(m => m.transform.position.x > x);

            if (insertIndex < 0)
            {
                _mirrors.Add(mirrorScript);
            }
            else
            {
                _mirrors.Insert(insertIndex, mirrorScript);
            }

            if (mirrorScript.Collider2D.bounds.size.x > _maxMirrorWidth)
            {
                _maxMirrorWidth = mirrorScript.Collider2D.bounds.size.x;
            }
        }

        private void LateUpdate()
        {
            var camScript = CameraScript.Main;
            if (camScript == null) return;

            UnityEngine.Camera cam = camScript.Camera;
            Vector3 camPos = camScript.transform.position;

            // Compute orthographic half‐sizes
            float halfH = cam.orthographicSize;
            float halfW = halfH * cam.aspect;
            float minX  = camPos.x - halfW;
            float maxX  = camPos.x + halfW;

            // 1) Find start index with a quick binary search
            int start = FindFirstIndexGreaterEqual(minX - _maxMirrorWidth * 2);

            var newVisible = new List<MirrorScript>();

            // 2) Walk forward until we pass maxX + margin
            for (int i = start; i < _mirrors.Count; i++)
            {
                var mirror = _mirrors[i];
                float mx = mirror.transform.position.x;
                if (mx > maxX + _maxMirrorWidth * 2)
                {
                    break;
                }

                // Now do precise AABB vs camera frustum check
                Bounds bounds = mirror.Collider2D.bounds;
                bool inX = bounds.max.x >= minX && bounds.min.x <= maxX;
                bool inY = bounds.max.y >= camPos.y - halfH && bounds.min.y <= camPos.y + halfH;

                if (inX && inY)
                {
                    if (!mirror.Visible)
                    {
                        mirror.SetIsVisible(true);
                    }
                    newVisible.Add(mirror);
                }
                else if (mirror.Visible)
                {
                    mirror.SetIsVisible(false);
                }
            }

            // 3) Any mirror that was visible last frame but not added this frame get hidden
            for (int i = 0; i < _visibleMirrors.Count; i++)
            {
                MirrorScript oldM = _visibleMirrors[i];
                if (!newVisible.Contains(oldM))
                {
                    oldM.SetIsVisible(false);
                }
            }

            // 4) Swap in our new list
            _visibleMirrors.Clear();
            _visibleMirrors.AddRange(newVisible);
        }

        // Binary‐search helper: first index where mirror.X >= key
        private int FindFirstIndexGreaterEqual(float key)
        {
            int lo = 0, hi = _mirrors.Count;
            while (lo < hi)
            {
                int mid = (lo + hi) >> 1;
                if (_mirrors[mid].transform.position.x < key)
                    lo = mid + 1;
                else
                    hi = mid;
            }
            return lo;
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Kit.UI
{
    public class UIMoverScript : MonoBehaviour
    {
        [Header("Main variables")] [SerializeField]
        private float _speed = 300f;

        [SerializeField] private float _smoothStartTime = 0.1f;
        [SerializeField] private Vector2 _direction = Vector2.up;

        private RectTransform _rectTransform;

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
        }

        public void Activate()
        {
            StartCoroutine(MoveCoroutine());
        }

        private IEnumerator MoveCoroutine()
        {
            float timeSinceStart = 0f;

            while (true)
            {
                float speed = _speed;

                if (_smoothStartTime > 0f)
                {
                    speed *= Mathf.Clamp01(timeSinceStart / _smoothStartTime);
                }

                Vector2 movement = _direction.normalized * speed * Time.unscaledDeltaTime;
                _rectTransform.anchoredPosition += movement;

                timeSinceStart += Time.deltaTime;

                yield return null;
            }
        }
    }
}
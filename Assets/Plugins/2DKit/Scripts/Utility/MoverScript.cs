using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Kit.Utility
{
    public class MoverScript : MonoBehaviour
    {
        [Header("Main variables")]
        [SerializeField]
        [FormerlySerializedAs("speed")]
        private Vector2 _speed = new(0f, 1f);

        [FormerlySerializedAs("sinusoidalMovementMultiplier")]
        [SerializeField]
        private float _sinusoidalMovementMultiplier;
        [SerializeField]
        private bool _randomizeSinusoidalMovement;

        [FormerlySerializedAs("destroyAfterSeconds")]
        [SerializeField]
        private float _destroyAfterSeconds;

        [FormerlySerializedAs("changesOpacity")]
        [SerializeField]
        private bool _changesOpacity = true;
        [FormerlySerializedAs("timeToShowItself")]
        [SerializeField]
        private float _timeToShowItself = 0.2f;
        [FormerlySerializedAs("timeToHideItself")]
        [SerializeField]
        private float _timeToHideItself = 0.2f;

        [SerializeField]
        private bool _snapToGrid;
        [SerializeField]
        private float _gridStep = 1f / 30f;
        [SerializeField]
        private float _updateTime = 0.1f;
        [SerializeField]
        private bool _doNotShowUntilUpdated = true;

        private Transform _transform;
        private SpriteRenderer _spriteRenderer;

        private float _timeSinceStart;
        private bool _willDestroy;

        private float _extraSinusoidalTime;

        private Vector2 _logicPosition;

        private int _lastStep = -1;

        private float _opacity;

        private void Awake()
        {
            _transform = GetComponent<Transform>();
            _spriteRenderer = GetComponent<SpriteRenderer>();

            _logicPosition = _transform.position;

            if (_changesOpacity && (_timeToShowItself != 0f))
            {
                _spriteRenderer.color = new Color(_spriteRenderer.color.r, _spriteRenderer.color.g,
                    _spriteRenderer.color.b, 0f);
                _opacity = 0f;
            }

            if (_randomizeSinusoidalMovement)
            {
                _extraSinusoidalTime = Random.Range(0f, Mathf.PI * 2f);
            }

            _lastStep = (int)(Time.time / _updateTime);
        }

        private void Start()
        {
            if (_changesOpacity && (_timeToShowItself != 0f))
            {
                StartCoroutine(ShowItselfCoroutine());
            }
        }

        private IEnumerator ShowItselfCoroutine()
        {
            while (true)
            {
                _opacity += (1f / _timeToShowItself) * Time.deltaTime;

                if (_opacity >= 1f)
                {
                    break;
                }

                yield return null;
            }
        }

        private IEnumerator HideItselfCoroutine()
        {
            _willDestroy = true;

            while (true)
            {
                _opacity -= (1f / _timeToHideItself) * Time.deltaTime;

                if (_spriteRenderer.color.a <= 0f)
                {
                    Destroy(gameObject);
                    break;
                }

                yield return null;
            }
        }

        private void Update()
        {
            Vector2 movementDelta;

            if (_sinusoidalMovementMultiplier == 0f)
            {
                movementDelta = _speed * Time.deltaTime;
            }
            else
            {
                float sinusOffset = Mathf.Sin(Time.time + _extraSinusoidalTime) * _sinusoidalMovementMultiplier;
                movementDelta = (_speed + new Vector2(sinusOffset, 0f)) * Time.deltaTime;
            }

            _logicPosition += new Vector2(movementDelta.x, movementDelta.y);

            Vector3 realPosition = _snapToGrid ? SnapToGrid(_logicPosition) : _logicPosition;
            realPosition.z = _transform.position.z; // Keep the original Z position

            if (_snapToGrid)
            {
                int currentStep = (int)(Time.time / _updateTime);

                if (currentStep != _lastStep)
                {
                    _lastStep = currentStep;
                    _transform.position = realPosition;

                    if (_changesOpacity)
                    {
                        _spriteRenderer.color = new Color(_spriteRenderer.color.r, _spriteRenderer.color.g,
                            _spriteRenderer.color.b, _opacity);
                    }
                }
            }
            else
            {
                _transform.position = realPosition;

                if (_changesOpacity)
                {
                    _spriteRenderer.color = new Color(_spriteRenderer.color.r, _spriteRenderer.color.g,
                        _spriteRenderer.color.b, _opacity);
                }
            }

            if (_willDestroy)
            {
                return;
            }

            _timeSinceStart += Time.deltaTime;

            if (_destroyAfterSeconds != 0f)
            {
                if (_timeSinceStart >= _destroyAfterSeconds)
                {
                    if (_changesOpacity && (_timeToHideItself != 0f))
                    {
                        StartCoroutine(HideItselfCoroutine());
                    }
                    else
                    {
                        Destroy(gameObject);
                    }
                }
            }
        }

        private Vector3 SnapToGrid(Vector3 position)
        {
            position.x = Mathf.Round(position.x / _gridStep) * _gridStep;
            position.y = Mathf.Round(position.y / _gridStep) * _gridStep;
            position.z = Mathf.Round(position.z / _gridStep) * _gridStep;
            return position;
        }
    }
}

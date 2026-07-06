using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI; // Required for UI components

public class UIUpMoverScript : MonoBehaviour
{
    [Header("Main variables")]
    [SerializeField]
    private Vector2 _speed = new(0f, 10f);
    [SerializeField]
    private float _sinusoidalMovementMultiplier;
    [SerializeField]
    private float _destroyAfterSeconds;
    [SerializeField]
    private bool _changesOpacity = true;
    [SerializeField]
    private float _timeToShowItself = 0.2f;
    [SerializeField]
    private float _timeToHideItself = 0.2f;

    private RectTransform _thisRectTransform;
    private Image _imageComponent;
    private CanvasGroup _canvasGroup; // Optional, use if present

    private float _timeSinceStart;
    private bool _willDestroy;

    private void Awake()
    {
        _thisRectTransform = GetComponent<RectTransform>();
        _imageComponent = GetComponent<Image>();
        _canvasGroup = GetComponent<CanvasGroup>();

        if (_changesOpacity && (_timeToShowItself != 0f))
        {
            SetOpacity(0f); // Initialize opacity to 0
        }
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
            SetOpacity(GetCurrentOpacity() + (1f / _timeToShowItself) * Time.deltaTime);

            if (GetCurrentOpacity() >= 1f)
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
            SetOpacity(GetCurrentOpacity() - (1f / _timeToHideItself) * Time.deltaTime);

            if (GetCurrentOpacity() <= 0f)
            {
                Destroy(gameObject);
            }

            yield return null;
        }
    }

    private void Update()
    {
        Vector2 translation = (_sinusoidalMovementMultiplier == 0f) ? _speed : (_speed + new Vector2(Mathf.Sin(Time.time) * _sinusoidalMovementMultiplier, 0.0f));
        _thisRectTransform.anchoredPosition += translation * Time.deltaTime;

        if (_willDestroy)
        {
            return;
        }

        _timeSinceStart += Time.deltaTime;

        if (_destroyAfterSeconds != 0f && _timeSinceStart >= _destroyAfterSeconds)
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

    private void SetOpacity(float opacity)
    {
        if (_canvasGroup != null)
        {
            _canvasGroup.alpha = opacity;
        }
        else if (_imageComponent != null)
        {
            Color color = _imageComponent.color;
            color.a = opacity;
            _imageComponent.color = color;
        }
    }

    private float GetCurrentOpacity()
    {
        if (_canvasGroup != null)
        {
            return _canvasGroup.alpha;
        }
        if (_imageComponent != null)
        {
            return _imageComponent.color.a;
        }
        return 1f; // Default to fully opaque if neither component is found
    }
}

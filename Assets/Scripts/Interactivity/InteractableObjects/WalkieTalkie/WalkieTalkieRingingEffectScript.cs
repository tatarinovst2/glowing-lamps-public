using UnityEngine;

public class WalkieTalkieRingingEffectScript : MonoBehaviour
{
    [SerializeField]
    private float _ringingAmplitude = 0.03333f;
    [SerializeField]
    private float _shakeInterval = 0.05f;

    private Vector2 _initialPosition;
    private Vector2 _currentShakeOffset = Vector2.zero;
    private float _timer;

    private void Awake()
    {
        _initialPosition = transform.localPosition;
        _timer = _shakeInterval;
    }

    private void Update()
    {
        _timer += Time.deltaTime;

        if (_timer >= _shakeInterval)
        {
            _currentShakeOffset = Random.insideUnitCircle * _ringingAmplitude;
            _timer = 0f;
        }

        float lerpFactor = 1f - (_timer / _shakeInterval);

        Vector2 appliedOffset = _currentShakeOffset * lerpFactor;

        transform.localPosition = _initialPosition + appliedOffset;
    }

    private void OnDisable()
    {
        transform.localPosition = _initialPosition;
    }
}
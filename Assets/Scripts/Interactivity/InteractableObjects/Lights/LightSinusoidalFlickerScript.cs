using UnityEngine;
using FunkyCode;

[RequireComponent(typeof(Light2D))]
public class LightSinusoidalFlickerScript : MonoBehaviour
{
    [SerializeField]
    private float _flickersPerSecond = 15f;
    [SerializeField]
    private float _flickerRangeMin = -0.2f;
    [SerializeField]
    private float _flickerRangeMax;

    private Light2D _lightSource;
    private float _baseAlpha;

    private void Start()
    {
        _lightSource = GetComponent<Light2D>();
        _baseAlpha = _lightSource.color.a;
    }

    private void Update()
    {
        float sineValue = Mathf.Sin(Time.time * Mathf.PI * 2f * _flickersPerSecond);
        float newAlpha = _baseAlpha + sineValue * ((_flickerRangeMax - _flickerRangeMin) / 2f);

        newAlpha = Mathf.Clamp(newAlpha, 0f, 1f);

        Color updatedColor = _lightSource.color;
        updatedColor.a = newAlpha;
        _lightSource.color = updatedColor;
    }
}
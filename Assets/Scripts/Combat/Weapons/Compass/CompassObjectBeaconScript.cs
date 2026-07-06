using System;
using Kit.Weapons;
using UnityEngine;

internal enum PulseMode
{
    Sinus,
    ExponentialPingPong
}

[RequireComponent(typeof(SpriteRenderer))]
public class CompassObjectBeaconScript : MonoBehaviour
{
    [Header("Pulse Settings")]
    [Tooltip("Which pulse curve to use.")]
    [SerializeField]
    private PulseMode _mode = PulseMode.Sinus;

    [Tooltip("Minimum alpha (0 = fully transparent, 1 = fully opaque).")]
    [Range(0f, 1f)]
    [SerializeField]
    private float _minAlpha = 0.1f;

    [Tooltip("Maximum alpha (0 = fully opaque).")]
    [Range(0f, 1f)]
    [SerializeField]
    private float _maxAlpha = 0.6f;

    [Tooltip("How many pulses per second.")]
    [SerializeField]
    private float _pulseFrequency = 1.5f;

    [Tooltip("Phase offset in seconds (useful if many beacons should be out of sync).")]
    [SerializeField]
    private float _timeOffset = 0f;

    [Header("Exponential Mode Settings")]
    [Tooltip("Steepness for ExponentialPingPong mode. Higher = snappier transitions.")]
    [SerializeField]
    private float _expSteepness = 10f;

    private SpriteRenderer _spriteRenderer;
    private Color _baseColor;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _baseColor = _spriteRenderer.color;

        if (_minAlpha > _maxAlpha)
        {
            (_minAlpha, _maxAlpha) = (_maxAlpha, _minAlpha);
        }
    }

    private void OnDisable()
    {
        Color color = _baseColor;
        color.a = 0f;
        _spriteRenderer.color = color;
    }

    private void Update()
    {
        if (WeaponsSystem.Instance.CurrentWeapon.WeaponName != CompassWeaponScript.WeaponName)
        {
            Color color = _baseColor;
            color.a = 0f;
            _spriteRenderer.color = color;

            _spriteRenderer.enabled = false;

            return;
        }

        _spriteRenderer.enabled = true;

        float t = 0f;

        switch (_mode)
        {
            case PulseMode.Sinus:
                // Smooth 0..1..0 pulse using sine
                // sin -> [-1,1] then map to [0,1]
                t = (Mathf.Sin((Time.time + _timeOffset) * Mathf.PI * 2f * _pulseFrequency) * 0.5f) + 0.5f;
                break;

            case PulseMode.ExponentialPingPong:
                // Sharper, more noticeable pulse:
                // Use a triangle phase (0..1..0), then apply an exponential-style shaping
                // to spend more time low and snap near the highs.
                {
                    float phase = ((Time.time + _timeOffset) * _pulseFrequency) % 1f; // 0..1
                    // Triangle wave 0..1..0 over one cycle
                    float tri = phase < 0.5f ? (phase * 2f) : (2f - phase * 2f); // 0..1..0

                    // Exponential shaping: 1 - exp(-k*x) normalized to 0..1
                    // This concentrates time near low values and rises sharply near the peak.
                    float k = Mathf.Max(0.0001f, _expSteepness);
                    // Normalization factor so at x=1 we reach exactly 1
                    float norm = 1f - Mathf.Exp(-k);
                    float shaped = norm > 1e-5f ? (1f - Mathf.Exp(-k * tri)) / norm : tri;

                    t = shaped;
                }
                break;
        }

        float currentAlpha = Mathf.Lerp(_minAlpha, _maxAlpha, t);

        Color c = _baseColor;
        c.a = currentAlpha;
        _spriteRenderer.color = c;
    }
}

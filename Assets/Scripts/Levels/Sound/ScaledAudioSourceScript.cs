using System;
using Kit.Utility;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class ScaledAudioSourceScript : MonoBehaviour
{
    private AudioSource _audioSource;
    [SerializeField]
    private bool _clampPitch = true;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();

        TimeScalerScript.OnTimeScaleChanged += OnTimeScaleChanged;
    }

    private void OnEnable()
    {
        OnTimeScaleChanged(Time.timeScale);
    }

    private void OnDestroy()
    {
        TimeScalerScript.OnTimeScaleChanged -= OnTimeScaleChanged;
    }

    private void OnTimeScaleChanged(float newTimeScale)
    {
        if (_clampPitch)
        {
            newTimeScale = Mathf.Clamp(newTimeScale, 0f, 1f);
        }

        _audioSource.pitch = newTimeScale;
    }
}

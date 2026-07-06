using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

internal enum VolumeMode
{
    Linear,
    Logarithmic,
    CustomLogarithmic,
    Constant
}

[Serializable]
internal class CustomVolumeZone
{
    [SerializeField]
    private Vector2 _leftBottom;
    public Vector2 LeftBottom => _leftBottom;
    [SerializeField]
    private Vector2 _rightTop;
    public Vector2 RightTop => _rightTop;

    [SerializeField]
    private float _volume;
    public float Volume => _volume;

    [SerializeField]
    private VolumeMode _horizontalVolumeMode = VolumeMode.Constant;
    public VolumeMode HorizontalVolumeMode => _horizontalVolumeMode;
    [SerializeField]
    private VolumeMode _verticalVolumeMode = VolumeMode.Constant;
    public VolumeMode VerticalVolumeMode => _verticalVolumeMode;
}

[RequireComponent(typeof(AudioSource))]
public class DistanceBasedVolumeControlScript : MonoBehaviour
{
    [SerializeField]
    private float _maxHorizontalDistance = 200f;
    [SerializeField]
    private float _maxVerticalDistance = 100f;

    [SerializeField]
    private VolumeMode _horizontalVolumeMode = VolumeMode.Linear;
    [SerializeField]
    private VolumeMode _verticalVolumeMode = VolumeMode.Linear;

    [SerializeField]
    private List<CustomVolumeZone> _customVolumeZones = new();

    [SerializeField]
    private float _customLogarithmicBase = 1.5f;

    private AudioSource _audioSource;
    private Transform _audioListenerTransform;
    private float _baseVolume;

    private void Start()
    {
        _audioSource = GetComponent<AudioSource>();
        _audioListenerTransform = FindObjectOfType<AudioListener>().transform;

        if (_audioSource.spatialBlend != 0)
        {
            Debug.LogError("AudioSource should not be set to 3D. Please set spatialBlend to 0 for 2D sound.");
        }

        _baseVolume = _audioSource.volume;
    }

    private void LateUpdate()
    {
        AdjustVolumeBasedOnDistance();
    }

    private void AdjustVolumeBasedOnDistance()
    {
        if (_audioListenerTransform == null)
        {
            return;
        }

        float baseVolume = _baseVolume;
        VolumeMode horizontalVolumeMode = _horizontalVolumeMode;
        VolumeMode verticalVolumeMode = _verticalVolumeMode;

        foreach (CustomVolumeZone zone in _customVolumeZones)
        {
            if (_audioListenerTransform.position.x >= zone.LeftBottom.x && _audioListenerTransform.position.x <= zone.RightTop.x &&
                _audioListenerTransform.position.y >= zone.LeftBottom.y && _audioListenerTransform.position.y <= zone.RightTop.y)
            {
                baseVolume = zone.Volume;
                horizontalVolumeMode = zone.HorizontalVolumeMode;
                verticalVolumeMode = zone.VerticalVolumeMode;
                break;
            }
        }

        float horizontalDistance = Mathf.Abs(transform.position.x - _audioListenerTransform.position.x);
        float verticalDistance = Mathf.Abs(transform.position.y - _audioListenerTransform.position.y);

        float horizontalVolumeFactor = CalculateVolumeFactor(horizontalDistance, _maxHorizontalDistance, horizontalVolumeMode);
        float verticalVolumeFactor = CalculateVolumeFactor(verticalDistance, _maxVerticalDistance, verticalVolumeMode);

        _audioSource.volume = baseVolume * horizontalVolumeFactor * verticalVolumeFactor;
    }

    private float CalculateVolumeFactor(float distance, float maxDistance, VolumeMode mode)
    {
        switch (mode)
        {
            case VolumeMode.Linear:
                return Mathf.Clamp01(1 - distance / maxDistance);
            case VolumeMode.Logarithmic:
                return Mathf.Clamp01(1 - Mathf.Log10(distance + 1) / Mathf.Log10(maxDistance + 1));
            case VolumeMode.CustomLogarithmic:
                return Mathf.Clamp01(1 - Mathf.Log(distance + 1, _customLogarithmicBase) / Mathf.Log(maxDistance + 1, _customLogarithmicBase));
            default:
                return 1f;
        }
    }
}

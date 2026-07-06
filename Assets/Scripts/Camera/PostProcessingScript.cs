using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class PostProcessingScript : MonoBehaviour
{
    private static PostProcessingScript _instance;
    public static PostProcessingScript Instance => _instance;

    [Header("Main variables")]

    public float maxSaturation = -40f;
    public float saturationMaxWhenHealth = 1.5f;
    public float saturationMinWhenHealth = 0f;

    private float _maxVignetteIntensity = 0.8f;
    private float _minVignetteIntensity = 0f;

    private PostProcessVolume _postProcessVolume;
    private PostProcessProfile _defaultPostProcessProfile;
    private ColorGrading _colorGrading;
    private Vignette _vignette;
    private PostProcessProfile _temporaryPostProcessProfile;
    public PostProcessProfile TemporaryPostProcessProfile => _temporaryPostProcessProfile;
    private float _durationToKeepTemporaryPostProcessProfile;

    private bool _enhancerActivated;

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        _postProcessVolume = GetComponent<PostProcessVolume>();
        _defaultPostProcessProfile = _postProcessVolume.profile;
        _colorGrading = _postProcessVolume.profile.GetSetting<ColorGrading>();
        _vignette = _postProcessVolume.profile.GetSetting<Vignette>();

        EnhancerSystem.OnEnhancerActivatedEvent += OnEnhancerActivated;
        EnhancerSystem.OnEnhancerDeactivatedEvent += OnEnhancerDeactivated;
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }

        EnhancerSystem.OnEnhancerActivatedEvent -= OnEnhancerActivated;
        EnhancerSystem.OnEnhancerDeactivatedEvent -= OnEnhancerDeactivated;
    }

    private void OnEnhancerActivated(Enhancer enhancer)
    {
        if (enhancer.PostProcessProfile == null)
        {
            return;
        }

        _enhancerActivated = true;
        _postProcessVolume.profile = enhancer.PostProcessProfile;
    }

    private void OnEnhancerDeactivated(Enhancer enhancer)
    {
        if (enhancer.PostProcessProfile == null)
        {
            return;
        }

        _enhancerActivated = false;
        _postProcessVolume.profile = _defaultPostProcessProfile;
    }

    public void ApplyTemporaryPostProcessProfile(PostProcessProfile postProcessProfile, float duration)
    {
        _temporaryPostProcessProfile = postProcessProfile;
        _durationToKeepTemporaryPostProcessProfile = duration;
        _postProcessVolume.profile = postProcessProfile;
    }

    public void RemoveTemporaryPostProcessProfile(PostProcessProfile postProcessProfile)
    {
        if (_temporaryPostProcessProfile == postProcessProfile)
        {
            _postProcessVolume.profile = _defaultPostProcessProfile;
            _durationToKeepTemporaryPostProcessProfile = 0f;
            _temporaryPostProcessProfile = null;
        }
    }

    private void Update()
    {
        float minSaturation = -100f;

        float saturationDifference = maxSaturation - minSaturation;

        float playerHealth = PlayerScript.Instance.Health;

        // Saturation

        if (playerHealth < saturationMinWhenHealth)
        {
            _colorGrading.saturation.value = minSaturation;
        }
        else if (playerHealth > saturationMaxWhenHealth)
        {
            _colorGrading.saturation.value = maxSaturation;
        }
        else
        {
            _colorGrading.saturation.value = minSaturation + (saturationDifference * ((playerHealth - saturationMinWhenHealth) / (saturationMaxWhenHealth - saturationMinWhenHealth)));
        }

        // Vignette

        float vignetteIntensity = _minVignetteIntensity + (_maxVignetteIntensity - _minVignetteIntensity) * (1f - (playerHealth / PlayerScript.Instance.MaxHealth));

        _vignette.intensity.value = vignetteIntensity;

        // SlowedDown effect between 0.5 and 0.8

        float sinValue = Mathf.Sin(Time.time * 0.1f) * 0.15f + 0.65f;

        if (PlayerScript.Instance.IsSlowedDown)
        {
            _colorGrading.colorFilter.value = new Color(sinValue, sinValue, sinValue);
        }
        else
        {
            float increaseInSecond = 0.5f;

            _colorGrading.colorFilter.value = new Color(
                Mathf.Min(_colorGrading.colorFilter.value.r + increaseInSecond * Time.deltaTime, 1f),
                Mathf.Min(_colorGrading.colorFilter.value.g + increaseInSecond * Time.deltaTime, 1f),
                Mathf.Min(_colorGrading.colorFilter.value.b + increaseInSecond * Time.deltaTime, 1f));
        }

        //

        if (_temporaryPostProcessProfile != null)
        {
            _durationToKeepTemporaryPostProcessProfile -= Time.deltaTime;

            if (_durationToKeepTemporaryPostProcessProfile <= 0f && _enhancerActivated == false)
            {
                _postProcessVolume.profile = _defaultPostProcessProfile;
                _temporaryPostProcessProfile = null;
            }
        }
    }
}

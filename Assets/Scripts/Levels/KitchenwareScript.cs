using System;
using UnityEngine;

public class KitchenwareScript : MonoBehaviour
{
    private bool _isOnFire;

    [SerializeField]
    private GameObject _steamObject;
    [SerializeField]
    private AudioSource _audioSource;

    private float _audioVolume;
    private float _maxAudioVolume;

    [SerializeField]
    private float _volumeChangeSpeed = 0.5f;

    [SerializeField]
    private float _timeToReachActivityOnFire = 5f;
    private float _timeOnFire;

    private void Start()
    {
        _maxAudioVolume = _audioSource.volume;
    }

    public void SetOnFire(bool isOnFire)
    {
        _isOnFire = isOnFire;

        if (_isOnFire)
        {
            _audioSource.Play();
        }
        else
        {
            _steamObject.SetActive(false);
            _timeOnFire = 0f;
        }
    }

    private void OnEnable()
    {
        if (_isOnFire)
        {
            _audioSource.Play();
        }
    }

    private void Update()
    {
        if (_isOnFire)
        {
            _timeOnFire += Time.deltaTime;

            if (_timeOnFire >= _timeToReachActivityOnFire)
            {
                _steamObject.SetActive(true);
            }

            if (_audioSource.volume < _maxAudioVolume)
            {
                _audioSource.volume += _volumeChangeSpeed * Time.deltaTime;

                if (_audioSource.volume > _maxAudioVolume)
                {
                    _audioSource.volume = _maxAudioVolume;
                }
            }
        }
        else
        {
            if (_audioSource.volume > 0f)
            {
                _audioSource.volume -= _volumeChangeSpeed * Time.deltaTime;

                if (_audioSource.volume < 0f)
                {
                    _audioSource.volume = 0f;
                    _audioSource.Stop();
                }
            }
        }
    }
}

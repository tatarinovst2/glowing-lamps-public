using System;
using UnityEngine;

public class TeleporterProtectionScript : MonoBehaviour
{
    [SerializeField]
    private TeleporterScript _teleporterScript;
    [SerializeField]
    private AudioSource _audioSource;

    private Animator _animator;

    private TeleporterState _previousTeleporterState;
    private TeleporterState _previousConnectedTeleporterState;

    private bool _isActivated;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    private void Start()
    {
        _previousTeleporterState = _teleporterScript.TeleporterState;

        _teleporterScript.OnTeleporterSmashedEvent += OnTeleporterSmashed;
    }

    private void OnDestroy()
    {
        if (_teleporterScript != null)
        {
            _teleporterScript.OnTeleporterSmashedEvent -= OnTeleporterSmashed;
        }
    }

    private void OnTeleporterSmashed()
    {
        _isActivated = false;
        _animator.Play("Idle");
    }

    public void SetIsActivated(bool isActivated)
    {
        if (_isActivated == isActivated)
        {
            return;
        }

        if (_teleporterScript.TeleporterState == TeleporterState.Smashed)
        {
            return;
        }

        _isActivated = isActivated;

        if (_isActivated)
        {
            _previousTeleporterState = _teleporterScript.TeleporterState;
            _teleporterScript.SetTeleporterState(TeleporterState.ProhibitedToInteractWith);

            if (_teleporterScript.ConnectedTeleporterScript != null)
            {
                _previousConnectedTeleporterState = _teleporterScript.ConnectedTeleporterScript.TeleporterState;
                _teleporterScript.ConnectedTeleporterScript.SetTeleporterState(TeleporterState.Blocked);
            }
        }
        else
        {
            _teleporterScript.SetTeleporterState(_previousTeleporterState);

            if (_teleporterScript.ConnectedTeleporterScript != null)
            {
                _teleporterScript.ConnectedTeleporterScript.SetTeleporterState(_previousConnectedTeleporterState);
            }
        }

        if (_audioSource != null)
        {
            _audioSource.Play();
        }

        if (_animator != null)
        {
            if (_isActivated)
            {
                _animator.Play("Activate");
            }
            else
            {
                _animator.Play("Deactivate");
            }
        }
    }
}

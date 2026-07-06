using System;
using System.Collections;
using UnityEngine;

public class WalkingSoundScript : MonoBehaviour
{
    [SerializeField]
    private AudioClip _walkingClip;
    protected AudioClip WalkingClip => _walkingClip;
    [SerializeField]
    private AudioClip _runningClip;
    protected AudioClip RunningClip => _runningClip;

    [SerializeField]
    private HumanoidScript _humanoidScript;
    protected HumanoidScript HumanoidScript => _humanoidScript;

    [SerializeField]
    private float _defaultVolume = 0.75f;

    private AudioSource _audioSource;
    protected AudioSource AudioSource => _audioSource;

    [SerializeField]
    private AudioSource _extraAudioSource;
    protected AudioSource ExtraAudioSource => _extraAudioSource;

    private MovementType _movementType;
    protected MovementType MovementType => _movementType;

    private bool _useCustomVolume;
    protected bool UseCustomVolume => _useCustomVolume;
    private float _customVolume;
    protected float CustomVolume => _customVolume;

    protected virtual void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    protected virtual void Start()
    {
        _humanoidScript.OnMovementTypeChangedEvent += OnMovementTypeChanged;
        _humanoidScript.OnSnappedToVerticalLadderEvent += OnSnappedToVerticalLadder;
        _humanoidScript.OnUnlinkedFromVerticalLadderEvent += OnUnlinkedFromVerticalLadder;
    }

    protected virtual void OnDestroy()
    {
        _humanoidScript.OnMovementTypeChangedEvent -= OnMovementTypeChanged;
        _humanoidScript.OnSnappedToVerticalLadderEvent -= OnSnappedToVerticalLadder;
        _humanoidScript.OnUnlinkedFromVerticalLadderEvent -= OnUnlinkedFromVerticalLadder;
    }

    private void OnMovementTypeChanged(MovementType movementType, MovementType previousMovementType)
    {
        _movementType = movementType;

        UpdateCurrentClip();
    }

    private void OnSnappedToVerticalLadder()
    {
        UpdateCurrentClip();
    }

    private void OnUnlinkedFromVerticalLadder()
    {
        UpdateCurrentClip();
    }

    protected virtual void UpdateCurrentClip()
    {
        if (_movementType == MovementType.Running)
        {
            _audioSource.clip = _runningClip;
        }
        else if (HumanoidScript.AlreadyToVerticalLadder)
        {
            if (HumanoidScript.PossibleVerticalLadderScript == null)
            {
                AudioSource.clip = null;
                return;
            }

            if (HumanoidScript.Movement.Up && HumanoidScript.PossibleVerticalLadderScript.ClimbingAudioClip != null)
            {
                AudioSource.clip = HumanoidScript.PossibleVerticalLadderScript.ClimbingAudioClip;
            }
            else if (HumanoidScript.Movement.Down && HumanoidScript.PossibleVerticalLadderScript.DescendingAudioClip != null)
            {
                AudioSource.clip = HumanoidScript.PossibleVerticalLadderScript.DescendingAudioClip;
            }
            else
            {
                AudioSource.clip = null;
            }
        }
        else
        {
            _audioSource.clip = _walkingClip;
        }
    }

    private bool _isPlayingOneShot;

    protected void PlayOneShot(AudioClip audioClip, float volumeScale)
    {
        StartCoroutine(PlayOneShotCoroutine(audioClip, volumeScale));
    }

    protected void PlayOneShot(AudioClip audioClip)
    {
        PlayOneShot(audioClip, GetVolume());
    }

    private IEnumerator PlayOneShotCoroutine(AudioClip audioClip, float volumeScale)
    {
        _isPlayingOneShot = true;

        if (Mathf.Approximately(volumeScale, _defaultVolume) == false)
        {
            _audioSource.volume = volumeScale;
        }

        _audioSource.PlayOneShot(audioClip);
        
        yield return new WaitForSeconds(audioClip.length);
        
        _isPlayingOneShot = false;
        
        if (Mathf.Approximately(volumeScale, _defaultVolume) == false)
        {
            _audioSource.volume = GetVolume();
        }
    }

    protected virtual float GetVolume()
    {
        if (HumanoidScript.AlreadyToVerticalLadder && HumanoidScript.Movement.Down &&
            HumanoidScript.PossibleVerticalLadderScript.DescendingAudioClip != null)
        {
            return 0.075f;
        }

        return _defaultVolume;
    }

    private void OnDisable()
    {
        _audioSource.Stop();
    }

    protected virtual bool CanPlaySound()
    {
        return _humanoidScript.IsGrounded &&
               Mathf.Abs(_humanoidScript.RigidBody.velocity.x) > 0.5f ||
               _humanoidScript.AlreadyToVerticalLadder &&
               Mathf.Abs(_humanoidScript.RigidBody.velocity.y) > 0.5f;
    }

    private void LateUpdate()
    {
        if (_isPlayingOneShot)
        {
            return;
        }

        if (CanPlaySound() == false)
        {
            _audioSource.Stop();
            return;
        }

        UpdateCurrentClip();

        if (_audioSource.isPlaying == false)
        {
            _audioSource.Play();
            _audioSource.volume = GetVolume();
        }
    }
}

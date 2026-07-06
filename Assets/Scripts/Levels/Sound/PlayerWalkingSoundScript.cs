using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class PlayerWalkingSoundScript : WalkingSoundScript
{
    [SerializeField]
    private AudioClip _airVentClimbClip;
    [SerializeField]
    private AudioClip _slidingClip;

    private PlayerPositionState _playerPositionState;
    
    private PlayerScript _playerScript;

    [SerializeField]
    private AudioSource _landingAudioSource;

    protected override void Awake()
    {
        base.Awake();
        
        _playerScript = HumanoidScript as PlayerScript;
    }

    protected override void Start()
    {
        base.Start();
        
        _playerPositionState = _playerScript.PlayerPositionState;
        _playerScript.OnPlayerPositionStateChangedEvent += OnPlayerPositionStateChanged;
        _playerScript.OnIsGroundedSetEvent += OnIsGroundedSet;

        _previousPosition = _playerScript.transform.position;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        
        _playerScript.OnPlayerPositionStateChangedEvent -= OnPlayerPositionStateChanged;
        _playerScript.OnIsGroundedSetEvent -= OnIsGroundedSet;
    }

    private void OnPlayerPositionStateChanged(PlayerPositionState playerPositionState,
        PlayerPositionState previousPlayerPositionState)
    {
        _playerPositionState = playerPositionState;

        UpdateCurrentClip();
    }

    private void OnIsGroundedSet(bool isGrounded)
    {
        if (isGrounded)
        {
            _landingAudioSource.Play();
        }
    }

    private Vector2 _previousPosition = Vector2.zero;
    private bool _isPlayerMoving;

    private void FixedUpdate()
    {
        _isPlayerMoving = Vector2.Distance(_previousPosition, _playerScript.transform.position) > 0.001f;

        _previousPosition = _playerScript.transform.position;
    }

    protected override bool CanPlaySound()
    {
        if (_playerPositionState == PlayerPositionState.InVentilation && _isPlayerMoving ||
            _playerPositionState == PlayerPositionState.OnWire)
        {
            return true;
        }

        return base.CanPlaySound();
    }

    protected override float GetVolume()
    {
        if (_playerPositionState == PlayerPositionState.OnWire)
        {
            return 0.1f;
        }

        return base.GetVolume();
    }

    private float _timeOfLastRandomClip = 0f;

    protected override void UpdateCurrentClip()
    {
        if (_playerPositionState == PlayerPositionState.OnWire)
        {
            AudioSource.clip = _slidingClip;
        }
        else if (MovementType == MovementType.Running)
        {
            AudioSource.clip = RunningClip;
        }
        else if (_playerPositionState == PlayerPositionState.InVentilation)
        {
            AudioSource.clip = _airVentClimbClip;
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

                if (HumanoidScript.PossibleVerticalLadderScript is PipeScript pipeScript)
                {
                    if (Time.time - _timeOfLastRandomClip > 0.5f)
                    {
                        AudioSource.PlayOneShot(pipeScript.RandomClimbingAudioClips[Random.Range(0, pipeScript.RandomClimbingAudioClips.Length)],
                            Random.Range(0.5f, 1f));
                        _timeOfLastRandomClip = Time.time;
                    }
                }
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
            AudioSource.clip = WalkingClip;
        }
    }
}

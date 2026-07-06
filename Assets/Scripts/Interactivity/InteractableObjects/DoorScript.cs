using System;
using System.Collections;
using System.Collections.Generic;
using Kit.Camera;
using UnityEngine;
using Kit.Saving;
using Kit.Messages;
using Kit.UI;
using Kit.Interaction;
using UnityEngine.Serialization;
using FunkyCode;
using Random = UnityEngine.Random;

public enum DoorState
{
    Closed = 0,
    Locked = 1,
    OpenedLeft = 2,
    OpenedRight = 3
}

public enum LockType
{
    NoLock = 0,
    LockedBothWays = 1,
    CanBeUnlockedFromRight = 2,
    CanBeUnlockedFromLeft = 3
}

public class DoorScript : GLKeyInteractableObjectScript, ISaveable, ICodeable
{
    [Header("Main variables")]
    [Space(10f)]

    [SerializeField]
    [FormerlySerializedAs("doorTag")]
    private int _doorTag;
    public int DoorTag => _doorTag;

    [FormerlySerializedAs("doorState")]
    [SerializeField]
    private DoorState _doorState = DoorState.Closed;
    public DoorState DoorState => _doorState;
    [FormerlySerializedAs("lockType")]
    [SerializeField]
    private LockType _lockType = LockType.NoLock;
    public LockType LockType => _lockType;

    private bool _didAttemptToUnlock;
    public bool DidAttemptToUnlock => _didAttemptToUnlock;

    public delegate void OnDoorStateChanged(DoorScript doorScript, DoorState doorState, DoorState previousDoorState);
    public static OnDoorStateChanged OnDoorStateChangedStaticEvent;
    public event OnDoorStateChanged OnDoorStateChangedEvent;

    public delegate void OnDoorCouldNotBeOpened(DoorScript doorScript);
    public static OnDoorCouldNotBeOpened OnDoorCouldNotBeOpenedEvent;

    public void SetDoorState(DoorState doorState, bool isLoading = false, bool playSound = true)
    {
        if (_doorState != doorState || isLoading)
        {
            if (playSound && isLoading == false)
            {
                _audioSource.volume = 0.5f;

                if (doorState == DoorState.Closed && _doorState != DoorState.Locked)
                {
                    if (_doorCloseSounds.Length > 0)
                    {
                        _audioSource.PlayOneShot(_doorCloseSounds[Random.Range(0, _doorCloseSounds.Length)]);
                    }
                    else
                    {
                        Debug.LogError("No door closing sounds assigned to " + gameObject.name);
                    }
                }
                else if (doorState is DoorState.OpenedLeft or DoorState.OpenedRight &&
                         _doorState is not DoorState.OpenedLeft and not DoorState.OpenedRight)
                {
                    if (_doorOpenSounds.Length > 0)
                    {
                        _audioSource.PlayOneShot(_doorOpenSounds[Random.Range(0, _doorOpenSounds.Length)]);
                    }
                    else
                    {
                        Debug.LogError("No door opening sounds assigned to " + gameObject.name);
                    }
                }
                else if (doorState == DoorState.Locked || (doorState == DoorState.Closed && _doorState == DoorState.Locked))
                {
                    if (_doorLockingSounds.Length > 0)
                    {
                        _audioSource.PlayOneShot(_doorLockingSounds[Random.Range(0, _doorLockingSounds.Length)]);
                    }
                    else
                    {
                        Debug.LogError("No door locking sounds assigned to " + gameObject.name);
                    }
                }
            }

            if (doorState is DoorState.OpenedLeft or DoorState.OpenedRight)
            {
                _boxCollider.enabled = false;

                if (_lightingEdgeCollider != null)
                {
                    _lightingEdgeCollider.enabled = false;
                }

                if (_lightCollider != null)
                {
                    _lightCollider.enabled = false;
                }
            }
            else
            {
                _boxCollider.enabled = true;

                if (_lightingEdgeCollider != null)
                {
                    _lightingEdgeCollider.enabled = true;
                }

                if (_lightCollider != null)
                {
                    _lightCollider.enabled = true;
                }
            }

            if (isLoading == false)
            {
                OnDoorStateChangedStaticEvent?.Invoke(this, doorState, _doorState);
                OnDoorStateChangedEvent?.Invoke(this, doorState, _doorState);
            }
        }

        _doorState = doorState;

        UpdateInteractivities();
        UpdateLabel();
    }

    [SerializeField]
    private DoorKey _doorKeyToOpen;
    public DoorKey DoorKeyToOpen => _doorKeyToOpen;

    [SerializeField]
    private int _codeToOpen;
    public int CodeToOpen => _codeToOpen;

    [FormerlySerializedAs("pointScript0")]
    [SerializeField]
    private PointScript _pointScript0;
    public PointScript PointScript0 => _pointScript0;
    [FormerlySerializedAs("pointScript1")]
    [SerializeField]
    private PointScript _pointScript1;
    public PointScript PointScript1 => _pointScript1;

    [Header("Links")]
    [SerializeField]
    private GameObject _leftKeyOpeningObject;
    [SerializeField]
    private GameObject _rightKeyOpeningObject;
    [SerializeField]
    [FormerlySerializedAs("allSprites")]
    private List<Sprite> _allSprites = new();

    private int _currentSpriteNumber = 0;

    private BoxCollider2D _boxCollider;
    public BoxCollider2D BoxCollider => _boxCollider;

    [FormerlySerializedAs("lightingBoundary")]
    [SerializeField]
    private GameObject _lightingBoundary;
    private EdgeCollider2D _lightingEdgeCollider;
    private LightCollider2D _lightCollider;
    private SpriteRenderer _spriteRenderer;

    [SerializeField]
    private AudioSource _audioSource;
    [SerializeField]
    private AudioClip _doorKickSound;
    [SerializeField]
    private AudioClip[] _doorOpenSounds;
    [SerializeField]
    private AudioClip[] _doorCloseSounds;
    [SerializeField]
    private AudioClip[] _doorLockingSounds;
    [SerializeField]
    private AudioClip _doorLocked;

    [SerializeField]
    private List<GameObject> _interactivitiesToDisableWhenOpened = new();
    [SerializeField]
    private bool _canBeSmashed;

    [Header("Debug")]
    [Space(10f)]
    [System.NonSerialized]
    private float _distanceToFullyOpen = 1f;
    public float DistanceToFullyOpen => _distanceToFullyOpen;
    [FormerlySerializedAs("_openedDistance")]
    [FormerlySerializedAs("openedDistance")]
    [SerializeField]
    private float _openedPercentage;
    public float OpenedPercentage => _openedPercentage;
    private float _timeSinceLastOpennessSet;

    private Vector3 _startScale;

    private bool _willClose;
    public bool WillClose => _willClose;

    private Animator _leftKeyOpeningAnimator;
    private Animator _rightKeyOpeningAnimator;

    // Being blocked by objects

    private bool _isBlockedByObjectLeft;
    private bool _isBlockedByObjectRight;

    public bool IsBlockedByObject => _isBlockedByObjectLeft || _isBlockedByObjectRight;

    private static List<DoorScript> _blockedByObjectDoorScripts = new();
    public static List<DoorScript> BlockedByObjectDoorScripts => _blockedByObjectDoorScripts;

    private ITeleporterAndDoorBlocking _teleporterAndDoorBlockingLeft;
    public ITeleporterAndDoorBlocking TeleporterAndDoorBlockingLeft => _teleporterAndDoorBlockingLeft;

    private ITeleporterAndDoorBlocking _teleporterAndDoorBlockingRight;
    public ITeleporterAndDoorBlocking TeleporterAndDoorBlockingRight => _teleporterAndDoorBlockingRight;

    public void SetIsBlockedByObjectLeft(bool isBlocked, ITeleporterAndDoorBlocking teleporterAndDoorBlockingLeft = null)
    {
        if (isBlocked)
        {
            if (_isBlockedByObjectLeft)
            {
                return;
            }

            _blockedByObjectDoorScripts.Add(this);
        }
        else
        {
            if (_isBlockedByObjectLeft == false)
            {
                return;
            }

            if (_isBlockedByObjectRight == false)
            {
                _blockedByObjectDoorScripts.Remove(this);
            }
        }

        _isBlockedByObjectLeft = isBlocked;

        if (teleporterAndDoorBlockingLeft != null)
        {
            _teleporterAndDoorBlockingLeft = teleporterAndDoorBlockingLeft;
        }

        if (_isBlockedByObjectLeft == false)
        {
            _teleporterAndDoorBlockingLeft = null;
        }
    }

    public void SetIsBlockedByObjectRight(bool isBlocked, ITeleporterAndDoorBlocking teleporterAndDoorBlockingRight = null)
    {
        if (isBlocked)
        {
            if (_isBlockedByObjectRight)
            {
                return;
            }

            _blockedByObjectDoorScripts.Add(this);
        }
        else
        {
            if (_isBlockedByObjectRight == false)
            {
                return;
            }

            if (_isBlockedByObjectLeft == false)
            {
                _blockedByObjectDoorScripts.Remove(this);
            }
        }

        _isBlockedByObjectRight = isBlocked;

        if (teleporterAndDoorBlockingRight != null)
        {
            _teleporterAndDoorBlockingRight = teleporterAndDoorBlockingRight;
        }

        if (_isBlockedByObjectRight == false)
        {
            _teleporterAndDoorBlockingRight = null;
        }
    }

    public void RemoveBlocking(ITeleporterAndDoorBlocking teleporterAndDoorBlocking)
    {
        if (_teleporterAndDoorBlockingLeft == teleporterAndDoorBlocking)
        {
            SetIsBlockedByObjectLeft(false);
        }

        if (_teleporterAndDoorBlockingRight == teleporterAndDoorBlocking)
        {
            SetIsBlockedByObjectRight(false);
        }
    }

    //

    protected override void Awake()
    {
        base.Awake();

        _boxCollider = GetComponent<BoxCollider2D>();

        if (_lightingBoundary != null)
        {
            _lightingEdgeCollider = _lightingBoundary.GetComponent<EdgeCollider2D>();
            _lightCollider = _lightingBoundary.GetComponent<LightCollider2D>();
        }

        _spriteRenderer = GetComponent<SpriteRenderer>();
        _startScale = transform.localScale;

        if (_leftKeyOpeningObject)
        {
            _leftKeyOpeningAnimator = _leftKeyOpeningObject.GetComponent<Animator>();
        }

        if (_rightKeyOpeningObject)
        {
            _rightKeyOpeningAnimator = _rightKeyOpeningObject.GetComponent<Animator>();
        }
    }

    protected override void Start()
    {
        base.Start();

        UpdateInteractivities();
        UpdateSprite(force: true);
    }

    public override bool IsInteractivityBlocked()
    {
        if (PlayerScript.Instance.PlayerPositionState is PlayerPositionState.InHideout or PlayerPositionState.InVentilation)
        {
            return true;
        }

        return base.IsInteractivityBlocked();
    }

    public override void Interact(InteractorScript interactorScript)
    {
        if (IsBlockedByObject)
        {
            SetHelperMode(HelperMode.Interaction);

            if (IsTriggered())
            {
                UIMessagePresenterControllerScript.Instance.ShowMessage(
                    MessageSystem.Instance.GetMessage("door_blocked"),
                    UIMessageColorScheme.Default, 3f);
                _audioSource.PlayOneShot(_doorLocked);
                return;
            }
        }

        if (_doorState == DoorState.Locked)
        {
            SetHelperMode(HelperMode.Interaction);

            bool canBeUnlockedFromThisSide = false;

            if (_lockType is LockType.LockedBothWays or LockType.NoLock)
            {
                canBeUnlockedFromThisSide = true;
            }
            else if (_lockType == LockType.CanBeUnlockedFromRight && PlayerScript.Instance.Position().x > transform.position.x)
            {
                canBeUnlockedFromThisSide = true;
            }
            else if (_lockType == LockType.CanBeUnlockedFromLeft && PlayerScript.Instance.Position().x < transform.position.x)
            {
                canBeUnlockedFromThisSide = true;
            }

            if (IsTriggered())
            {
                UpdateLabel(true);

                if (_doorKeyToOpen != null) // if the door requires a key
                {
                    bool hasKey = DoorKeySystem.IsDoorKeyTaken(_doorKeyToOpen, out DoorKeyScript doorKeyScript);

                    if (doorKeyScript)
                    {
                        if (hasKey && canBeUnlockedFromThisSide)
                        {
                            UnlockWithKey(PlayerScript.Instance);
                            UIMessagePresenterControllerScript.Instance.ShowMessage(MessageSystem.Instance.GetMessage("door_opened"));
                        }
                        else
                        {
                            if (EnhancerSystem.Instance.ActiveEnhancer != null &&
                                EnhancerSystem.Instance.ActiveEnhancer is Jupiter)
                            {
                                Vector2 doorPosition = transform.position;
                                Vector2 playerPosition = PlayerScript.Instance.Position();

                                if (playerPosition.x < doorPosition.x)
                                {
                                    SetDoorState(DoorState.OpenedRight);
                                    DoorKickAction(true);
                                }
                                else
                                {
                                    SetDoorState(DoorState.OpenedLeft);
                                    DoorKickAction(false);
                                }

                                TrySetOpenedPercentage(1f);
                                return;
                            }

                            if (canBeUnlockedFromThisSide == false)
                            {
                                UIMessagePresenterControllerScript.Instance.ShowMessage(
                                    MessageSystem.Instance.GetMessage("door_can_not_be_opened_from_this_side"),
                                    UIMessageColorScheme.Default, 3f);
                                _audioSource.PlayOneShot(_doorLocked);
                            }

                            if (doorKeyScript.IsTaken == false)
                            {
                                string keyName = doorKeyScript.DoorKey.TextData.StringForCurrentLanguage();
                                UIMessagePresenterControllerScript.Instance.ShowMessage(
                                    MessageSystem.Instance.GetMessage("key_required").TextData.StringForCurrentLanguage() + " " + keyName,
                                    UIMessageColorScheme.Default, 3f);
                                _audioSource.PlayOneShot(_doorLocked);
                            }

                            OnDoorCouldNotBeOpenedEvent?.Invoke(this);
                        }
                    }
                }
                else if (_codeToOpen > 0) // if the door requires a code
                {
                    UICodeLockModeScript uiCodeLockModeScript = UIScript.Instance.GetModeScript<UICodeLockModeScript>();

                    if (uiCodeLockModeScript == null)
                    {
                        Debug.LogError("UICodeLockModeScript is not found");
                        return;
                    }

                    if (canBeUnlockedFromThisSide)
                    {
                        if (uiCodeLockModeScript)
                        {
                            uiCodeLockModeScript.Activate(_codeToOpen, this);
                        }
                    }
                    else
                    {
                        UIMessagePresenterControllerScript.Instance.ShowMessage(
                            MessageSystem.Instance.GetMessage("door_can_not_be_opened_from_this_side"),
                            UIMessageColorScheme.Default, 3f);
                        _audioSource.PlayOneShot(_doorLocked);
                    }
                }
                else
                {
                    if (EnhancerSystem.Instance.ActiveEnhancer != null &&
                        EnhancerSystem.Instance.ActiveEnhancer is Jupiter)
                    {
                        Vector2 doorPosition = transform.position;
                        Vector2 playerPosition = PlayerScript.Instance.Position();

                        if (playerPosition.x < doorPosition.x)
                        {
                            SetDoorState(DoorState.OpenedRight);
                            DoorKickAction(true);
                        }
                        else
                        {
                            SetDoorState(DoorState.OpenedLeft);
                            DoorKickAction(false);
                        }

                        TrySetOpenedPercentage(1f);
                        return;
                    }

                    if (canBeUnlockedFromThisSide)
                    {
                        SetDoorState(DoorState.Closed);
                        UIMessagePresenterControllerScript.Instance.ShowMessage(MessageSystem.Instance.GetMessage("door_opened"));
                    }
                    else
                    {
                        UIMessagePresenterControllerScript.Instance.ShowMessage(
                            MessageSystem.Instance.GetMessage("door_can_not_be_opened_from_this_side"),
                            UIMessageColorScheme.Default, 3f);
                        _audioSource.PlayOneShot(_doorLocked);
                    }
                }
            }
        }
        else
        {
            float xDistance = Mathf.Abs(transform.position.x - PlayerScript.Instance.Position().x);

            if ((_openedPercentage == _distanceToFullyOpen) &&
            (xDistance > 0.25f * _distanceToFullyOpen) && (xDistance < _distanceToFullyOpen * 1.25f) &&
            (_willClose == false)) // here the door can be closed
            {
                SetHelperMode(HelperMode.Interaction);

                if (IsTriggered())
                {
                    GetClosed();
                }
            }
        }
    }

    public void Unlock()
    {
        SetDoorState(DoorState.Closed, playSound: true);
        UIMessagePresenterControllerScript.Instance.ShowMessage(MessageSystem.Instance.GetMessage("door_opened"));
    }

    public void UnlockWithKey(HumanoidScript initiatorScript)
    {
        bool isInitiatorToTheRight = initiatorScript.Position().x > transform.position.x;

        SetDoorState(DoorState.Closed, playSound: true);

        if (isInitiatorToTheRight)
        {
            _rightKeyOpeningAnimator.Play("Opening");
        }
        else
        {
            _leftKeyOpeningAnimator.Play("Opening");
        }
    }

    public void UpdateLabel(bool didAttemptToUnlock)
    {
        if (didAttemptToUnlock)
        {
            _didAttemptToUnlock = true;
        }

        if (_didAttemptToUnlock && (_doorState == DoorState.Locked || IsBlockedByObject))
        {
            HelperScript.SetShouldShowLabel(true);
        }
        else
        {
            HelperScript.SetShouldShowLabel(false);
        }
    }

    public void UpdateLabel()
    {
        if (_didAttemptToUnlock && (_doorState == DoorState.Locked || IsBlockedByObject))
        {
            HelperScript.SetShouldShowLabel(true);
        }
        else
        {
            HelperScript.SetShouldShowLabel(false);
        }
    }

    public void Lock()
    {
        SetDoorState(DoorState.Locked, playSound: true);
        TrySetClosedPercentage(0f);
    }

    public void LockWithKey(HumanoidScript initiatorScript)
    {
        bool isInitiatorToTheRight = initiatorScript.Position().x > transform.position.x;

        SetDoorState(DoorState.Locked, playSound: true);
        TrySetClosedPercentage(0f);

        if (isInitiatorToTheRight)
        {
            if (_rightKeyOpeningAnimator != null)
            {
                _rightKeyOpeningAnimator.Play("Opening");
            }
        }
        else
        {
            if (_leftKeyOpeningAnimator != null)
            {
                _leftKeyOpeningAnimator.Play("Opening");
            }
        }
    }

    private void UpdateInteractivities()
    {
        foreach (GameObject interactivity in _interactivitiesToDisableWhenOpened)
        {
            KeyInteractableObjectScript keyInteractableObjectScript = interactivity.GetComponent<KeyInteractableObjectScript>();

            if (keyInteractableObjectScript == null)
            {
                continue;
            }

            if (_doorState is DoorState.OpenedLeft or DoorState.OpenedRight)
            {
                if (interactivity.transform.position.x < transform.position.x && _doorState == DoorState.OpenedLeft)
                {
                    keyInteractableObjectScript.enabled = false;
                }
                else if (interactivity.transform.position.x > transform.position.x &&
                         _doorState == DoorState.OpenedRight)
                {
                    keyInteractableObjectScript.enabled = false;
                }
                else
                {
                    keyInteractableObjectScript.enabled = true;
                }
            }
            else
            {
                keyInteractableObjectScript.enabled = true;
            }
        }
    }

    public void GetClosed()
    {
        _willClose = true;
    }

    public void Smash(DoorState doorState)
    {
        if (_canBeSmashed == false)
        {
            return;
        }

        if (_doorState is DoorState.Locked or DoorState.Closed)
        {
            if (_teleporterAndDoorBlockingLeft != null)
            {
                _teleporterAndDoorBlockingLeft.RestoreDefaults();
            }

            if (_teleporterAndDoorBlockingRight != null)
            {
                _teleporterAndDoorBlockingRight.RestoreDefaults();
            }

            if (doorState == DoorState.OpenedRight)
            {
                SetDoorState(DoorState.OpenedRight);
                DoorKickAction(true);
            }
            else
            {
                SetDoorState(DoorState.OpenedLeft);
                DoorKickAction(false);
            }

            TrySetOpenedPercentage(1f);
        }
    }

    public void TrySetOpenedPercentage(float openedDistance)
    {
        if (_openedPercentage < openedDistance)
        {
            _openedPercentage = openedDistance;
            _timeSinceLastOpennessSet = 0f;
        }
    }

    public void TrySetClosedPercentage(float openedDistance)
    {
        if (_openedPercentage > openedDistance)
        {
            _openedPercentage = openedDistance;
            _timeSinceLastOpennessSet = 0f;
        }
    }

    private float _xDistanceForOpenness = 0.5f;
    public float XDistanceForOpenness => _xDistanceForOpenness;

    public void PlayerMoveThrough()
    {
        if (enabled == false)
        {
            return;
        }

        if (IsBlockedByObject)
        {
            return;
        }

        Vector2 doorPosition = transform.position;
        Vector2 playerPosition = PlayerScript.Instance.Position();
        Rigidbody2D playerRigidBody = PlayerScript.Instance.RigidBody;
        float xDistance = Mathf.Abs(doorPosition.x - playerPosition.x);

        float playerSpeed = PlayerScript.Instance.Speed;

        if (EnhancerSystem.Instance.ActiveEnhancer != null &&
            EnhancerSystem.Instance.ActiveEnhancer is Krickers)
        {
            playerSpeed = PlayerScript.Instance.Speed *
                          ((Krickers)EnhancerSystem.Instance.ActiveEnhancer).GameTimeScale;
        }

        if (OpenedPercentage == 0f && xDistance < _xDistanceForOpenness && DoorState == DoorState.Closed)
        {
            if (playerSpeed > 4f && playerRigidBody.velocity.x is > 4f or < 4f)
            {
                if (playerPosition.x < doorPosition.x)
                {
                    SetDoorState(DoorState.OpenedRight);
                    DoorKickAction(true);
                }
                else
                {
                    SetDoorState(DoorState.OpenedLeft);
                    DoorKickAction(false);
                }

                TrySetOpenedPercentage(1f);
            }

            if (playerPosition.x < gameObject.transform.position.x)
            {
                SetDoorState(DoorState.OpenedRight);
                TrySetOpenedPercentage(playerPosition.x - gameObject.transform.position.x + _xDistanceForOpenness);

                if (playerRigidBody.velocity.x > 0.5f)
                {
                    MainScript.Instance.MakeSound(transform.position, new Vector2(5f, 3f), DoorSoundIntensity() * Time.deltaTime,
                        perpetratorScript: PlayerScript.Instance, disturbanceReason: DisturbanceReason.Noise);
                }
            }
            else
            {
                SetDoorState(DoorState.OpenedLeft);
                TrySetOpenedPercentage(gameObject.transform.position.x - playerPosition.x + _xDistanceForOpenness);

                if (playerRigidBody.velocity.x > 0.5f)
                {
                    MainScript.Instance.MakeSound(transform.position, new Vector2(5f, 3f), DoorSoundIntensity() * Time.deltaTime,
                        perpetratorScript: PlayerScript.Instance, disturbanceReason: DisturbanceReason.Noise);
                }
            } 
        }
        else if (OpenedPercentage < DistanceToFullyOpen && WillClose == false)
        {
            if (DoorState == DoorState.OpenedRight)
            {
                TrySetOpenedPercentage(playerPosition.x - gameObject.transform.position.x + _xDistanceForOpenness);

                if (playerRigidBody.velocity.x > 0.5f)
                {
                    MainScript.Instance.MakeSound(transform.position, new Vector2(5f, 3f), DoorSoundIntensity() * Time.deltaTime,
                        perpetratorScript: PlayerScript.Instance, disturbanceReason: DisturbanceReason.Noise);
                }
            }
            else if (DoorState == DoorState.OpenedLeft)
            {
                TrySetOpenedPercentage(gameObject.transform.position.x - playerPosition.x + _xDistanceForOpenness);

                if (playerRigidBody.velocity.x > 0.5f)
                {
                    MainScript.Instance.MakeSound(transform.position, new Vector2(5f, 3f), DoorSoundIntensity() * Time.deltaTime,
                        perpetratorScript: PlayerScript.Instance, disturbanceReason: DisturbanceReason.Noise);
                }
            }
        }
    }

    public void OnBotMovingThrough(BotScript botScript)
    {
        if (enabled == false)
        {
            return;
        }

        if (botScript.Movement.IsNone())
        {
            return;
        }

        Vector2 doorPosition = transform.position;
        Vector2 botPosition = botScript.transform.position;

        float xDistance = Mathf.Abs(doorPosition.x - botPosition.x);

        if (OpenedPercentage == 0f && xDistance < _xDistanceForOpenness && DoorState == DoorState.Closed)
        {
            if (botPosition.x < gameObject.transform.position.x)
            {
                SetDoorState(DoorState.OpenedRight);
                TrySetOpenedPercentage(botPosition.x - gameObject.transform.position.x + _xDistanceForOpenness);
            }
            else
            {
                SetDoorState(DoorState.OpenedLeft);
                TrySetOpenedPercentage(gameObject.transform.position.x - botPosition.x + _xDistanceForOpenness);
            }
        }
        else if (OpenedPercentage < 1f)
        {
            if (DoorState == DoorState.OpenedRight)
            {
                TrySetOpenedPercentage(botPosition.x - gameObject.transform.position.x + _xDistanceForOpenness);
            }
            else if (DoorState == DoorState.OpenedLeft)
            {
                TrySetOpenedPercentage(gameObject.transform.position.x - botPosition.x + _xDistanceForOpenness);
            }
        }
    }

    private float DoorSoundIntensity()
    {
        float speed = PlayerScript.Instance.Speed;
        MovementType movementType = PlayerScript.Instance.MovementType;
        
        switch (movementType)
        {
            case MovementType.Crouching:
                return VariablesSystem.Instance.Variables.doorSoundIntensityCrouchingOrWalkingSlowly.ReturnValue() * speed;

            case MovementType.Medium:
                return VariablesSystem.Instance.Variables.doorSoundIntensityMedium.ReturnValue() * speed;

            default:
                return 0f;
        }
    }

    // This can be called only for the player
    public void DoorKickAction(bool doorIsToTheRight)
    {
        Vector2 playerPosition = PlayerScript.Instance.Position();

        foreach (BotScript botScript in BotScript.ActiveBotScripts)
        {
            if (botScript is not CombatBotScript || botScript.Attackable == false)
            {
                continue;
            }

            Vector2 botPosition = botScript.Position();

            float horDistance = botPosition.x - playerPosition.x;
            float verDistance = botPosition.y - playerPosition.y;
            bool futureIsToTheRight = true;

            if (horDistance < 0)
            {
                futureIsToTheRight = false;
                horDistance = -horDistance;
            }

            if (verDistance < 0)
            {
                verDistance = -verDistance;
            }

            if (horDistance < 2f && verDistance < 2f)
            {
                if (doorIsToTheRight && futureIsToTheRight)
                {
                    botScript.GetHit(999f, PlayerScript.Instance);
                }
                else if (doorIsToTheRight == false && futureIsToTheRight == false)
                {
                    botScript.GetHit(999f, PlayerScript.Instance);
                }
            }

            if (Vector2.Distance(botPosition, playerPosition) < 8f)
            {
                botScript.timesHeardBlowedDoor += 1;
            }
        }

        // TODO: Maybe MakeSound should be in PlayerScript?
        MainScript.Instance.MakeSound(playerPosition, new Vector2(6f, 4f), VariablesSystem.Instance.Variables.doorBlowIntensity.ReturnValue(),
            perpetratorScript: PlayerScript.Instance, disturbanceReason: DisturbanceReason.Noise);
        CameraScript.Main.TriggerScreenShake(0.5f, 0.3f);
        _audioSource.volume = 1f;
        _audioSource.PlayOneShot(_doorKickSound);
    }

    private void UpdateClosing()
    {
        if (_willClose)
        {
            if (_openedPercentage > 0f)
            {
                float newOpenedDistance = _openedPercentage - Time.deltaTime * 1f;

                if (newOpenedDistance > 0f)
                {
                    TrySetClosedPercentage(newOpenedDistance);
                }
                else
                {
                    TrySetClosedPercentage(0f);
                    SetDoorState(DoorState.Closed);
                    _willClose = false;
                }
            }
        }
    }

    private void SetSprite(int spriteNumber, bool force = false)
    {
        if (spriteNumber != _currentSpriteNumber && force == false)
        {
            _currentSpriteNumber = spriteNumber;
            _spriteRenderer.sprite = _allSprites[spriteNumber];
        }
    }

    private void UpdateSprite(bool force = false)
    {
        Vector3 localScale = transform.localScale;

        if (_doorState is DoorState.OpenedLeft or DoorState.OpenedRight && (_openedPercentage != 0f))
        {
            if (_doorState == DoorState.OpenedRight)
            {
                transform.localScale = new Vector3(_startScale.x, localScale.y, localScale.z);
            }
            else
            {
                transform.localScale = new Vector3(-_startScale.x, localScale.y, localScale.z);
            }

            if (_openedPercentage >= 1f)
            {
                SetSprite(_allSprites.Count - 1, force);
            }
            else
            {
                int numberOfSpritesInBetween = _allSprites.Count - 2;
                int number = Mathf.FloorToInt(_openedPercentage * numberOfSpritesInBetween) + 1;

                SetSprite(number, force);
            }
        }
        else
        {
            transform.localScale = new Vector3(_startScale.x, localScale.y, localScale.z);
            _boxCollider.enabled = true;
            SetSprite(0, force);
        }
    }

    private void Update()
    {
        if (_openedPercentage < 1f)
        {
            _timeSinceLastOpennessSet += Time.deltaTime;
        }

        if ((_timeSinceLastOpennessSet > 2f) && (_openedPercentage > 0f))
        {
            _openedPercentage -= Time.deltaTime / 2f;
        }

        if (_openedPercentage < 0f)
        {
            _openedPercentage = 0f;

            if (_doorState is DoorState.OpenedLeft or DoorState.OpenedRight)
            {
                SetDoorState(DoorState.Closed);
            }
        }
        else if (_openedPercentage > 1f)
        {
            _openedPercentage = 1f;
        }

        UpdateSprite();
        UpdateClosing();
    }

    public void NoLoad()
    {
        SetDoorState(_doorState, isLoading: true, playSound: false);

        if (_doorState is DoorState.OpenedLeft or DoorState.OpenedRight)
        {
            _openedPercentage = _distanceToFullyOpen;
        }
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetInt("Door" + _doorTag + "State", (int)_doorState, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool("Door" + _doorTag + "DidAttemptToUnlock", _didAttemptToUnlock, sceneSensitive: true);
    }

    public void Load()
    {
        SetDoorState((DoorState)SaveSystem.SavePrefs.GetInt("Door" + _doorTag + "State", sceneSensitive: true), true);

        if (_doorState is DoorState.OpenedLeft or DoorState.OpenedRight)
        {
            _openedPercentage = _distanceToFullyOpen;
        }

        UpdateSprite(force: true);

        _didAttemptToUnlock = SaveSystem.SavePrefs.GetBool("Door" + _doorTag + "DidAttemptToUnlock", sceneSensitive: true);
    }
}

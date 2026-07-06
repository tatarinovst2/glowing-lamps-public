using System.Collections.Generic;
using Kit.Camera;
using Kit.Configuration;
using Kit.Controls;
using UnityEngine;
using Kit.Saving;
using Kit.Effects;
using Kit.Messages;
using Kit.UI;
using Kit.Interaction;
using UnityEngine.Serialization;

public enum TeleporterState
{
    Unlocked,
    Locked,
    Blocked,
    Smashed,
    ProhibitedToInteractWith
}

public enum FlippedDirection
{
    False,
    True,
    NoChange
}

public class TeleporterScript : GLKeyInteractableObjectScript, ISaveable, ICodeable
{
    private static List<TeleporterScript> _activeTeleporterScripts = new();
    public static List<TeleporterScript> ActiveTeleporterScripts => _activeTeleporterScripts;

    [Header("Teleporter")]
    [SerializeField]
    private int _teleporterTag = 100;
    public int TeleporterTag
    {
        get => _teleporterTag;
        // set => _teleporterTag = value;
    }

    [SerializeField]
    private TeleporterState _teleporterState = TeleporterState.Unlocked;
    public TeleporterState TeleporterState => _teleporterState;

    public void SetTeleporterState(TeleporterState state, bool playSound = true)
    {
        TeleporterState previousTeleporterState = _teleporterState;
        _teleporterState = state;
        OnTeleporterStateChangedStaticEvent?.Invoke(this, state, previousTeleporterState);
        OnTeleporterStateChangedEvent?.Invoke(this, state, previousTeleporterState);
        OnTeleporterStateSet(state, previousTeleporterState, playSound);
    }

    [SerializeField]
    private DoorKey _doorKeyToOpen;
    public DoorKey DoorKeyToOpen => _doorKeyToOpen;

    [SerializeField]
    private int _codeToOpen;
    public int CodeToOpen => _codeToOpen;

    [SerializeField]
    private FlippedDirection _flippedAfterSegue = FlippedDirection.NoChange;

    [Header("Set either this")]
    [Tooltip("This will work correctly if PathSystem is set up and positions on paths are found correctly")]
    [SerializeField]
    private TeleporterScript _connectedTeleporterScript;
    public TeleporterScript ConnectedTeleporterScript => _connectedTeleporterScript;

    [Header("Or this")]
    [Tooltip("This will be used if connectedTeleporterScript is not linked")]
    [SerializeField]
    private Vector2 _connectedPosition;

    [Header("If is locked")]
    [SerializeField]
    private PointScript _pointScript0 = null;
    public PointScript PointScript0 => _pointScript0;

    [SerializeField]
    private PointScript _pointScript1 = null;
    public PointScript PointScript1 => _pointScript1;

    [Header("Links")]
    [SerializeField]
    private GameObject _keyAnimationObject;

    [SerializeField]
    private AudioSource _audioSource; // Not yet used for most stuff - only smashing - check InteractionSoundScript.Instance.PlayActionSound instead
    [SerializeField]
    private AudioClip _doorOpenedWithKey;
    [SerializeField]
    private AudioClip _doorClose;
    [SerializeField]
    private AudioClip _doorLocked;
    [SerializeField]
    private AudioClip _doorSmashed;

    private Animator _animator;
    private Animator _keyObjectAnimator;

    private bool _isBlockedByObject;
    public bool IsBlockedByObject => _isBlockedByObject;

    private static List<TeleporterScript> _blockedByObjectTeleporterScripts = new();
    public static List<TeleporterScript> BlockedByObjectTeleporterScripts => _blockedByObjectTeleporterScripts;

    private bool _didAttemptToUnlock;
    public bool DidAttemptToUnlock => _didAttemptToUnlock;

    private ITeleporterAndDoorBlocking _teleporterAndDoorBlocking;
    public ITeleporterAndDoorBlocking TeleporterAndDoorBlocking => _teleporterAndDoorBlocking;

    public void SetIsBlockedByObject(bool isBlocked, ITeleporterAndDoorBlocking teleporterAndDoorBlocking = null)
    {
        if (isBlocked)
        {
            if (_isBlockedByObject)
            {
                return;
            }

            _blockedByObjectTeleporterScripts.Add(this);
        }
        else
        {
            if (_isBlockedByObject == false)
            {
                return;
            }

            _blockedByObjectTeleporterScripts.Remove(this);
        }

        _isBlockedByObject = isBlocked;

        if (teleporterAndDoorBlocking != null)
        {
            _teleporterAndDoorBlocking = teleporterAndDoorBlocking;
        }

        if (_isBlockedByObject == false)
        {
            _teleporterAndDoorBlocking = null;
        }
    }

    public delegate void OnTeleporterSmashed();
    public event OnTeleporterSmashed OnTeleporterSmashedEvent;

    public delegate void OnTeleporterStateChanged(TeleporterScript teleporterScript, TeleporterState state,
        TeleporterState previousState);
    public static event OnTeleporterStateChanged OnTeleporterStateChangedStaticEvent;
    public event OnTeleporterStateChanged OnTeleporterStateChangedEvent;

    public delegate void OnCouldNotOpenTeleporter(TeleporterScript teleporterScript);
    public static event OnCouldNotOpenTeleporter OnCouldNotOpenTeleporterEvent;

    public override void Configure()
    {
        base.Configure();

        if (TryGetComponent<Animator>(out var animator))
        {
            _animator = animator;
        }

        if (_keyAnimationObject != null)
        {
            if (_keyAnimationObject.TryGetComponent<Animator>(out var keyObjectAnimator))
            {
                _keyObjectAnimator = keyObjectAnimator;
            }
        }
    }

    public void StartOpenAndCloseCycle()
    {
        if (_animator == null)
        {
            return;
        }

        if (_teleporterState == TeleporterState.Smashed)
        {
            return;
        }

        _animator.Play("Closes");
        _audioSource.PlayOneShot(_doorClose);
    }

    public void Smash(bool recursive = false)
    {
        if (_animator == null)
        {
            return;
        }

        _teleporterState = TeleporterState.Smashed;
        _animator.Play("GettingSmashed");
        _audioSource.PlayOneShot(_doorSmashed);

        if (_isBlockedByObject && _teleporterAndDoorBlocking != null)
        {
            _teleporterAndDoorBlocking.RestoreDefaults();
        }

        OnTeleporterSmashedEvent?.Invoke();
        OnTeleporterStateChangedStaticEvent?.Invoke(this, _teleporterState, TeleporterState.Unlocked);
        OnTeleporterStateChangedEvent?.Invoke(this, _teleporterState, TeleporterState.Unlocked);

        if (_connectedTeleporterScript != null && recursive == false)
        {
            _connectedTeleporterScript.Smash(recursive: true);
        }
    }

    public void UnlockWithKey()
    {
        SetTeleporterState(TeleporterState.Unlocked, playSound: true);

        if (_keyObjectAnimator != null)
        {
            _keyObjectAnimator.Play("Opening");
        }
    }

    public void LockWithKey()
    {
        SetTeleporterState(TeleporterState.Locked, playSound: true);

        if (_keyObjectAnimator != null)
        {
            _keyObjectAnimator.Play("Opening");
        }
    }

    public Vector2 ReturnTeleportPosition(HumanoidScript humanoidScript = null)
    {
        humanoidScript ??= PlayerScript.Instance; // TODO: Could this lead to issues?

        if (_connectedTeleporterScript == null)
        {
            return _connectedPosition;
        }

        return humanoidScript.GetOnGroundRaycastPosition(_connectedTeleporterScript.transform.position, includeStairs: true);
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        _activeTeleporterScripts.Add(this);
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        _activeTeleporterScripts.Remove(this);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        if (_blockedByObjectTeleporterScripts.Contains(this))
        {
            _blockedByObjectTeleporterScripts.Remove(this);
        }
    }

    private void OnTeleporterStateSet(TeleporterState state, TeleporterState previousState, bool showInTheWorld)
    {
        if (state == TeleporterState.Unlocked && showInTheWorld)
        {
            _audioSource.PlayOneShot(_doorOpenedWithKey);
            
        }
        else if (state == TeleporterState.Locked && showInTheWorld)
        {
            _audioSource.PlayOneShot(_doorOpenedWithKey);
        }

        UpdateLabel();
    }

    public override bool IsInteractivityBlocked()
    {
        if (PlayerScript.Instance.PlayerPositionState == PlayerPositionState.InVentilation)
        {
            return true;
        }

        if (_teleporterState == TeleporterState.ProhibitedToInteractWith)
        {
            return true;
        }

        return base.IsInteractivityBlocked();
    }

    public override void Interact(InteractorScript interactorScript)
    {
        SetHelperMode(HelperMode.Interaction);

        if (MainScript.Instance.GodMode)
        {
            _teleporterState = TeleporterState.Unlocked;
        }

        if (IsTriggered())
        {
            Action(interactorScript);
        }
    }

    public void Teleport()
    {
        PlayerScript.Instance.Teleport(
            ReturnTeleportPosition(PlayerScript.Instance),
            shouldOpenAndCloseOriginTeleporter: _teleporterState == TeleporterState.Unlocked,
            shouldOpenAndCloseTargetTeleporter: _teleporterState == TeleporterState.Unlocked);
        EffectsScript.Instance.BlackScreenTransition.Play();

        if (_flippedAfterSegue == FlippedDirection.False)
        {
            PlayerScript.Instance.SetIsFlipped(false);
        }
        else if (_flippedAfterSegue == FlippedDirection.True)
        {
            PlayerScript.Instance.SetIsFlipped(true);
        }

        MainScript.Instance.TeleporterHasBeenUsed(this);

        TeleporterScript otherTeleporterScript = GetConnectedTeleporterScript();

        // If is the other side is locked (i.e. only the current side is unlocked), then unlock the other side
        if (otherTeleporterScript != null && otherTeleporterScript.TeleporterState is TeleporterState.Locked)
        {
            otherTeleporterScript.SetTeleporterState(TeleporterState.Unlocked);
        }
    }

    protected override void Action(InteractorScript interactorScript)
    {
        if ((_connectedTeleporterScript == null && _connectedPosition == Vector2.zero) || _teleporterState == TeleporterState.Blocked || _isBlockedByObject)
        {
            UIMessagePresenterControllerScript.Instance.ShowMessage(MessageSystem.Instance.GetMessage("door_blocked"), UIMessageColorScheme.Default, 3f);
            _audioSource.PlayOneShot(_doorLocked);
            return;
        }

        TeleporterScript otherTeleporterScript = GetConnectedTeleporterScript();

        if (otherTeleporterScript != null && otherTeleporterScript.IsBlockedByObject)
        {
            UIMessagePresenterControllerScript.Instance.ShowMessage(MessageSystem.Instance.GetMessage("door_blocked"), UIMessageColorScheme.Default, 3f);
            _audioSource.PlayOneShot(_doorLocked);
            return;
        }

        if (_teleporterState is TeleporterState.Unlocked or TeleporterState.Smashed)
        {
            Teleport();
        }
        else if (_teleporterState == TeleporterState.Locked)
        {
            if (_doorKeyToOpen != null) // If requires a key
            {
                bool hasKey = DoorKeySystem.IsDoorKeyTaken(_doorKeyToOpen, out DoorKeyScript doorKeyScript);

                if (doorKeyScript)
                {
                    if (hasKey) // If has the key
                    {
                        UnlockWithKey();

                        if (otherTeleporterScript != null)
                        {
                            otherTeleporterScript.SetTeleporterState(TeleporterState.Unlocked);
                        }

                        UIMessagePresenterControllerScript.Instance.ShowMessage(MessageSystem.Instance.GetMessage("door_opened"));
                    }
                    else // If doesn't have the key
                    {
                        if (EnhancerSystem.Instance.ActiveEnhancer is Jupiter) // If on Jupiter, then smash the door
                        {
                            Smash();
                            CameraScript.Main.TriggerScreenShake(0.2f, 0.25f);
                            return;
                        }

                        string keyName = doorKeyScript.DoorKey.TextData.StringForCurrentLanguage();
                        UIMessagePresenterControllerScript.Instance.ShowMessage(MessageSystem.Instance.GetMessage("key_required").TextData.StringForCurrentLanguage() + " " + keyName, UIMessageColorScheme.Default, 3f);
                        InteractionSoundScript.Instance.PlayActionSound(_doorLocked);
                        OnCouldNotOpenTeleporterEvent?.Invoke(this);
                    }
                }
                else
                {
                    Debug.Log("TeleporterInteraction() - no key found for the teleporter with tag " + _teleporterTag);
                }

                UpdateLabel(true);

                if (otherTeleporterScript != null)
                {
                    otherTeleporterScript.UpdateLabel(true);
                }
            }
            else if (_codeToOpen > 0) // If requires a code
            {
                UICodeLockModeScript uiCodeLockModeScript = UIScript.Instance.GetModeScript<UICodeLockModeScript>();

                if (uiCodeLockModeScript == null)
                {
                    Debug.LogError("UICodeLockModeScript is not found");
                    return;
                }

                if (uiCodeLockModeScript)
                {
                    uiCodeLockModeScript.Activate(_codeToOpen, this);
                }
            }
            else
            {
                SetTeleporterState(TeleporterState.Unlocked);

                if (otherTeleporterScript != null)
                {
                    otherTeleporterScript.SetTeleporterState(TeleporterState.Unlocked);
                }

                UIMessagePresenterControllerScript.Instance.ShowMessage(MessageSystem.Instance.GetMessage("door_opened"));
            }
        }
    }

    private TeleporterScript GetConnectedTeleporterScript()
    {
        TeleporterScript otherTeleporterScript = null;

        if (_connectedTeleporterScript != null)
        {
            otherTeleporterScript = _connectedTeleporterScript;
        }
        else
        {
            foreach (TeleporterScript thisTeleporterScript in MainScript.Instance.TeleporterScripts)
            {
                if (Vector2.Distance(thisTeleporterScript.transform.position, ReturnTeleportPosition()) < 2f)
                {
                    otherTeleporterScript = thisTeleporterScript;
                    break;
                }
            }
        }

        return otherTeleporterScript;
    }

    public void Unlock()
    {
        SetTeleporterState(TeleporterState.Unlocked);

        TeleporterScript otherTeleporterScript = GetConnectedTeleporterScript();

        if (otherTeleporterScript != null)
        {
            otherTeleporterScript.SetTeleporterState(TeleporterState.Unlocked);
        }

        UIMessagePresenterControllerScript.Instance.ShowMessage(MessageSystem.Instance.GetMessage("door_opened"));
    }

    public void UpdateLabel(bool didAttemptToUnlock)
    {
        if (didAttemptToUnlock)
        {
            _didAttemptToUnlock = true;
        }

        if (_didAttemptToUnlock && _teleporterState == TeleporterState.Locked)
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
        if (_didAttemptToUnlock && _teleporterState == TeleporterState.Locked)
        {
            HelperScript.SetShouldShowLabel(true);
        }
        else
        {
            HelperScript.SetShouldShowLabel(false);
        }
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetInt("Teleporter" + _teleporterTag + "State", (int)_teleporterState, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool("Teleporter" + _teleporterTag + "DidAttemptToUnlock", _didAttemptToUnlock, sceneSensitive: true);
    }

    public void Load()
    {
        _teleporterState = (TeleporterState)SaveSystem.SavePrefs.GetInt("Teleporter" + _teleporterTag + "State", sceneSensitive: true);

        if (_teleporterState == TeleporterState.Smashed && _animator != null)
        {
            _animator.Play("Smashed");
        }

        _didAttemptToUnlock = SaveSystem.SavePrefs.GetBool("Teleporter" + _teleporterTag + "DidAttemptToUnlock", sceneSensitive: true);
    }
}

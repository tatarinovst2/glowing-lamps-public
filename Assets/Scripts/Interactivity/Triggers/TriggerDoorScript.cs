using System.Collections.Generic;
using Kit.Interaction;
using Kit.Saving;
using UnityEngine;

public class TriggerDoorScript : GLKeyInteractableObjectScript, ISaveable, ITriggering
{
    [SerializeField]
    private string _triggerDoorName;
    public string TriggerDoorName => _triggerDoorName;

    private DoorScript _doorScript;
    private bool _isDoorBehaviourDisabled;

    [SerializeField]
    private bool _repeatable;
    public bool Repeatable => _repeatable;

    [SerializeField]
    private bool _isAbleToFire = true;
    public bool IsAbleToFire => _isAbleToFire;

    private bool _hasFired;
    public bool HasFired => _hasFired;

    public event ITriggering.OnTriggerFire OnTriggerFireEvent;

    public delegate void OnDoorTriggerFire(TriggerDoorScript triggerDoorScript);
    public static event OnDoorTriggerFire OnTriggerDoorFireEvent;

    protected override void Awake()
    {
        _doorScript = GetComponent<DoorScript>();

        if (_doorScript == null)
        {
            Debug.LogError("TriggerDoorScript: No DoorScript found on GameObject.");
        }

        _doorScript.OnDoorStateChangedEvent += OnDoorStateChanged;
    }

    public override bool IsInteractivityBlocked()
    {
        if (PlayerScript.Instance.PlayerPositionState is PlayerPositionState.InHideout or PlayerPositionState.InVentilation)
        {
            return true;
        }

        if (_doorScript.DoorState is DoorState.Locked)
        {
            return true;
        }

        return base.IsInteractivityBlocked();
    }

    private void OnDoorStateChanged(DoorScript doorScript, DoorState newDoorState, DoorState oldDoorState)
    {
        if (newDoorState is DoorState.Closed && oldDoorState is DoorState.Locked)
        {
            _isDoorBehaviourDisabled = true;
            _doorScript.enabled = false;
        }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        if (_doorScript != null)
        {
            _doorScript.OnDoorStateChangedEvent -= OnDoorStateChanged;
        }
    }

    protected override void Action(InteractorScript interactorScript)
    {
        base.Action(interactorScript);

        if (_isAbleToFire == false)
        {
            return;
        }

        if (_hasFired && _repeatable == false)
        {
            return;
        }

        OnTriggerFireEvent?.Invoke(this, PlayerScript.Instance.gameObject);
        OnTriggerDoorFireEvent?.Invoke(this);
        _hasFired = true;
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool($"TriggerDoor{_triggerDoorName}HasFired", _hasFired);
        SaveSystem.SavePrefs.SetBool($"TriggerDoor{_triggerDoorName}IsAbleToFire", _isAbleToFire);
        SaveSystem.SavePrefs.SetBool($"TriggerDoor{_triggerDoorName}IsDoorBehaviourDisabled", _isDoorBehaviourDisabled);
    }

    public void NoLoad()
    {
        _hasFired = false;
        _isAbleToFire = true;

        if (_doorScript.DoorState is not DoorState.Locked)
        {
            _isDoorBehaviourDisabled = true;
            _doorScript.enabled = false;
        }
    }

    public void Load()
    {
        _hasFired = SaveSystem.SavePrefs.GetBool($"TriggerDoor{_triggerDoorName}HasFired", false);
        _isAbleToFire = SaveSystem.SavePrefs.GetBool($"TriggerDoor{_triggerDoorName}IsAbleToFire", true);
        _isDoorBehaviourDisabled = SaveSystem.SavePrefs.GetBool($"TriggerDoor{_triggerDoorName}IsDoorBehaviourDisabled", false);

        if (_isDoorBehaviourDisabled && _doorScript != null)
        {
            _doorScript.enabled = false;
        }
    }
}

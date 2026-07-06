using System;
using Kit.Interaction;
using Kit.Items;
using Kit.Messages;
using Kit.UI;
using UnityEngine;

public class KeyLockingScript : GLKeyInteractableObjectScript
{
    private TeleporterScript _teleporterScript;
    public TeleporterScript TeleporterScript => _teleporterScript;
    private DoorScript _doorScript;
    public DoorScript DoorScript => _doorScript;

    protected override void Awake()
    {
        base.Awake();

        _teleporterScript = GetComponent<TeleporterScript>();
        _doorScript = GetComponent<DoorScript>();

        if (_teleporterScript)
        {
            _teleporterScript.OnTeleporterStateChangedEvent += OnTeleporterStateChanged;
        }

        if (_doorScript)
        {
            _doorScript.OnDoorStateChangedEvent += OnDoorStateChanged;
        }
    }

    protected override void Start()
    {
        base.Start();

        if (_teleporterScript)
        {
            OnTeleporterStateChanged(_teleporterScript, _teleporterScript.TeleporterState, _teleporterScript.TeleporterState);
        }

        if (_doorScript)
        {
            OnDoorStateChanged(_doorScript, _doorScript.DoorState, _doorScript.DoorState);
        }
    }

    public override bool IsInteractivityBlocked()
    {
        if (PlayerScript.Instance.PlayerPositionState == PlayerPositionState.InVentilation)
        {
            return true;
        }

        bool didAttemptToUnlock = false;

        if (_teleporterScript != null)
        {
            didAttemptToUnlock = _teleporterScript.DidAttemptToUnlock;
        }
        else if (_doorScript != null)
        {
            didAttemptToUnlock = _doorScript.DidAttemptToUnlock;
        }

        if (CanBeLocked() == false && (CanBeLockpicked() == false || didAttemptToUnlock == false))
        {
            return true;
        }

        return base.IsInteractivityBlocked();
    }

    private void OnTeleporterStateChanged(TeleporterScript teleporterScript, TeleporterState teleporterState, TeleporterState previousTeleporterState)
    {
        if (teleporterState == TeleporterState.Locked)
        {
            HelperScript.SetLabelData(MessageSystem.Instance.GetMessage("pick_lock").TextData);
        }
        else
        {
            HelperScript.SetLabelData(MessageSystem.Instance.GetMessage("lock").TextData);
        }
    }

    private void OnDoorStateChanged(DoorScript doorScript, DoorState doorState, DoorState previousDoorState)
    {
        if (doorState == DoorState.Locked)
        {
            HelperScript.SetLabelData(MessageSystem.Instance.GetMessage("pick_lock").TextData);
        }
        else
        {
            HelperScript.SetLabelData(MessageSystem.Instance.GetMessage("lock").TextData);
        }
    }

    protected override void Action(InteractorScript interactorScript)
    {
        if (CanBeLocked())
        {
            if (_teleporterScript != null)
            {
                _teleporterScript.LockWithKey();
            }
            else if (_doorScript != null)
            {
                if (_doorScript.LockType == LockType.CanBeUnlockedFromLeft &&
                    interactorScript.transform.position.x > _doorScript.transform.position.x)
                {
                    UIMessagePresenterControllerScript.Instance.ShowMessage(
                        MessageSystem.Instance.GetMessage("door_can_not_be_locked_from_this_side"));
                    return;
                }

                if (_doorScript.LockType == LockType.CanBeUnlockedFromRight &&
                    interactorScript.transform.position.x < _doorScript.transform.position.x)
                {
                    UIMessagePresenterControllerScript.Instance.ShowMessage(
                        MessageSystem.Instance.GetMessage("door_can_not_be_locked_from_this_side"));
                    return;
                }

                if (_doorScript.DoorKeyToOpen != null)
                {
                    _doorScript.LockWithKey(PlayerScript.Instance);
                }
                else
                {
                    _doorScript.Lock();
                }
            }
        }
        else if (CanBeLockpicked())
        {
            LockPickingSystem.Instance.NewGame(this);
        }

        base.Action(interactorScript);
    }

    private bool CanBeLockpicked()
    {
        if (ItemSystem.Instance.ContainsActiveItemCell(ItemType.Lockpicks, out ItemCell itemCell) == false)
        {
            return false;
        }

        if (itemCell.CurrentAmount <= 0)
        {
            return false;
        }

        if (_teleporterScript != null)
        {
            if (_teleporterScript.TeleporterState == TeleporterState.Locked && _teleporterScript.DoorKeyToOpen != null)
            {
                return true;
            }
        }

        if (_doorScript != null)
        {
            if (_doorScript.DoorState == DoorState.Locked)
            {
                if (_doorScript.DoorKeyToOpen != null)
                {
                    return true;
                }

                InteractorScript interactorScript = InteractorScript.Instance;

                if (_doorScript.LockType is LockType.CanBeUnlockedFromLeft &&
                    interactorScript.transform.position.x > _doorScript.transform.position.x)
                {
                    return true;
                }

                if (_doorScript.LockType is LockType.CanBeUnlockedFromRight &&
                    interactorScript.transform.position.x < _doorScript.transform.position.x)
                {
                    return true;
                }
            }
        }

        return false;
    }

    private bool CanBeLocked()
    {
        if (_teleporterScript != null)
        {
            if (_teleporterScript.TeleporterState == TeleporterState.Unlocked && _teleporterScript.DoorKeyToOpen != null)
            {
                if (DoorKeySystem.IsDoorKeyTaken(_teleporterScript.DoorKeyToOpen, out _))
                {
                    return true;
                }
            }
        }
        else if (_doorScript != null)
        {
            if (_doorScript.DoorState != DoorState.Locked && _doorScript.DoorKeyToOpen != null)
            {
                if (DoorKeySystem.IsDoorKeyTaken(_doorScript.DoorKeyToOpen, out _))
                {
                    return true;
                }
            }
            else if (_doorScript.DoorState != DoorState.Locked && _doorScript.LockType == LockType.CanBeUnlockedFromLeft)
            {
                InteractorScript interactorScript = InteractorScript.Instance;

                if (interactorScript.transform.position.x < _doorScript.transform.position.x)
                {
                    return true;
                }

                return false;
            }
            else if (_doorScript.DoorState != DoorState.Locked && _doorScript.LockType == LockType.CanBeUnlockedFromRight)
            {
                InteractorScript interactorScript = InteractorScript.Instance;

                if (interactorScript.transform.position.x > _doorScript.transform.position.x)
                {
                    return true;
                }

                return false;
            }
            else if (_doorScript.DoorState != DoorState.Locked && _doorScript.LockType != LockType.NoLock)
            {
                return true;
            }
        }

        return false;
    }

    public void Unlock()
    {
        if (_teleporterScript != null)
        {
            _teleporterScript.Unlock();
        }
        else if (_doorScript != null)
        {
            _doorScript.Unlock();
        }
    }
}

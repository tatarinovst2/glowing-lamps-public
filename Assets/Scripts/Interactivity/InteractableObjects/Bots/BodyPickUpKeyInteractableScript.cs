using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.UI;
using Kit.Interaction;

public class BodyPickUpKeyInteractableScript : GLKeyInteractableObjectScript
{
    private BotScript _botScript;

    public delegate void BodyPickUpDelegate(BotScript botScript);
    public event BodyPickUpDelegate OnBodyPickUpEvent;

    public delegate void BodyDropDelegate(BotScript botScript);
    public event BodyDropDelegate OnBodyDropEvent;

    protected override void Awake()
    {
        base.Awake();

        _botScript = GetComponent<BotScript>();
        
        if (_botScript is null)
        {
            Debug.LogError("BodyPickUpInteractableScript: BotScript not found!");
            enabled = false;
            return;
        }
    }

    public override bool IsInteractivityBlocked()
    {
        if (_botScript.State is not State.Dead and not State.Unconscious)
        {
            return true;
        }

        if (PlayerScript.Instance.PlayerActionState == PlayerActionState.ActiveCombat ||
            PlayerScript.Instance.PlayerPositionState is PlayerPositionState.InHideout or PlayerPositionState.InVentilation)
        {
            return true;
        }

        if (_botScript == null)
        {
            return true;
        }

        if (_botScript.InHideout)
        {
            return true;
        }

        if (_botScript.State != State.Dead && _botScript.State != State.Unconscious)
        {
            return true;
        }

        return base.IsInteractivityBlocked();
    }

    private bool _previousIsTrigger;

    protected override void Action(InteractorScript interactorScript)
    {
        base.Action(interactorScript);

        if (_botScript.IsBeingTransported == false)
        {
            PlayerScript.Instance.TransportHumanoid(_botScript);

            OnBodyPickUpEvent?.Invoke(_botScript);
        }
        else if (PlayerScript.Instance.IsTransportingHumanoid) // Leave on the floor
        {
            if (_botScript.HumanoidTag == PlayerScript.Instance.HumanoidScriptBeingTransported.HumanoidTag)
            {
                PlayerScript.Instance.DropHumanoid();

                OnBodyDropEvent?.Invoke(_botScript);
            }
        }
    }

    public override void Interact(InteractorScript interactorScript)
    {
        if (_botScript.IsBeingTransported == false)
        {
            SetHelperMode(HelperMode.Interaction);

            if (IsTriggered() && _previousIsTrigger == false)
            {
                Action(interactorScript);
            }
        }
        else if (PlayerScript.Instance.IsTransportingHumanoid) // Leave on the floor
        {
            if (_botScript.HumanoidTag == PlayerScript.Instance.HumanoidScriptBeingTransported.HumanoidTag)
            {
                SetHelperMode(HelperMode.Interaction);

                if (IsTriggered() && _previousIsTrigger == false)
                {
                    Action(interactorScript);
                }
            }
        }

        _previousIsTrigger = IsTriggered();
    }
}

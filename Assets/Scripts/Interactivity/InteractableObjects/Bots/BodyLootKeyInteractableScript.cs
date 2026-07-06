using System;
using Kit.Interaction;
using Kit.UI;
using UnityEngine;

public class BodyLootKeyInteractableScript : GLKeyInteractableObjectScript
{
    private BotScript _botScript;
    private BotInventoryScript _botInventoryScript;
    private BodyPickUpKeyInteractableScript _bodyPickUpKeyInteractableScript;

    protected override void Awake()
    {
        base.Awake();

        _botInventoryScript = GetComponent<BotInventoryScript>();

        if (_botInventoryScript is null)
        {
            Debug.LogError("BodyLootKeyInteractableScript: BotInventoryScript not found!");
            enabled = false;
            return;
        }

        _botScript = GetComponent<BotScript>();

        if (_botScript is null)
        {
            Debug.LogError("BodyLootKeyInteractableScript: BotScript not found!");
            enabled = false;
            return;
        }

        _bodyPickUpKeyInteractableScript = GetComponent<BodyPickUpKeyInteractableScript>();

        if (_bodyPickUpKeyInteractableScript != null)
        {
            _bodyPickUpKeyInteractableScript.OnBodyPickUpEvent += OnBodyPickUp;
        }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        if (_bodyPickUpKeyInteractableScript != null)
        {
            _bodyPickUpKeyInteractableScript.OnBodyPickUpEvent -= OnBodyPickUp;
        }
    }

    public override bool IsInteractivityBlocked()
    {
        if (_botScript == null || _botInventoryScript == null)
        {
            Debug.LogError("BodyLootKeyInteractableScript: BotScript or BotInventoryScript is null for " + gameObject.name);
            return true;
        }

        if (_botScript.State is not State.Dead and not State.Unconscious)
        {
            return true;
        }

        if (PlayerScript.Instance.PlayerPositionState is PlayerPositionState.InHideout or PlayerPositionState.InVentilation)
        {
            return true;
        }

        if (_botScript.InHideout)
        {
            return true;
        }

        if (_botInventoryScript.IsEmpty())
        {
            return true;
        }

        return base.IsInteractivityBlocked();
    }

    protected override void Action(InteractorScript interactorScript)
    {
        base.Action(interactorScript);

        _botInventoryScript.Loot();
    }

    private void OnBodyPickUp(BotScript botScript)
    {
        _botInventoryScript.Loot();
    }
}

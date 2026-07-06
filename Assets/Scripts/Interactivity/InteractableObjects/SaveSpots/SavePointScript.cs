using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.UI;
using Kit.Interaction;
using Kit.Saving;
using UnityEngine.Serialization;

public class SavePointScript : GLKeyInteractableObjectScript, IStashable, ITagConfigureable
{
    [FormerlySerializedAs("savePointTag")]
    [SerializeField]
    private int _savePointTag;
    public int SavePointTag => _savePointTag;

    public delegate void OnSavePointOpen();
    public static event OnSavePointOpen OnSavePointOpenEvent;

    public bool IsTaken => false;
    public GameObject GameObject => gameObject;

    public void Configure(int savePointTag)
    {
        _savePointTag = savePointTag;
    }

    public void Activate()
    {
        enabled = true;
    }

    public void Deactivate()
    {
        enabled = false;
    }

    public override bool IsInteractivityBlocked()
    {
        if (PlayerScript.Instance.PlayerActionState == PlayerActionState.ActiveCombat ||
            PlayerScript.Instance.PlayerPositionState == PlayerPositionState.InVentilation)
        {
            return true;
        }

        return base.IsInteractivityBlocked();
    }

    protected override void Action(InteractorScript interactorScript)
    {
        base.Action(interactorScript);

        OnSavePointOpenEvent?.Invoke();
    }
}

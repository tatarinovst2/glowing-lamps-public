using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.UI;
using Kit.Interaction;

public class GarbageDisposalEntranceScript : GLKeyInteractableObjectScript
{
    [Header("Main variables")]
    [SerializeField]
    private GarbageDisposalScript _parentGarbageDisposalScript;

    protected override void Action(InteractorScript interactorScript)
    {
        base.Action(interactorScript);

        if (PlayerScript.Instance.PlayerPositionState != PlayerPositionState.InGarbageDisposal)
        {
            _parentGarbageDisposalScript.Enter(this);
        }
        else
        {
            _parentGarbageDisposalScript.Leave(this);
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.UI;
using Kit.Interaction;

public class WallWindowScript : GLKeyInteractableObjectScript
{
    [Header("Main variables")]
    [Space(10f)]

    public bool isEnabled = false;
    [Tooltip("If is located on the right wall, set to true")]
    public bool isFlipped = false;

    [Header("Debug")]
    [Space(10f)]

    [System.NonSerialized]
    public Vector2 position;

    protected override void Start()
    {
        base.Start();

        position = new Vector2(transform.position.x, transform.position.y - 0.1f);
    }

    public override bool IsInteractivityBlocked()
    {
        if ((PlayerScript.Instance.PlayerActionState == PlayerActionState.ActiveCombat)
            || PlayerScript.Instance.PlayerPositionState is PlayerPositionState.InHideout or PlayerPositionState.InVentilation ||
            PlayerScript.Instance.IsTransportingHumanoid)
        {
            return true;
        }

        if ((isEnabled == false) || (gameObject.activeInHierarchy == false))
        {
            return true;
        }

        return base.IsInteractivityBlocked();
    }

    protected override void Action(InteractorScript interactorScript)
    {
        base.Action(interactorScript);

        PlayerScript.Instance.SetPosition(position);
    }
}

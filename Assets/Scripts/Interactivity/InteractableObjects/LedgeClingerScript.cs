using Kit.Interaction;
using UnityEngine;

public class LedgeClingerScript : GLKeyInteractableObjectScript
{
    [SerializeField]
    private bool _forceCrouching = true;
    [SerializeField]
    private Transform _finalPosition;

    public override bool IsInteractivityBlocked()
    {
        if (PlayerScript.Instance.IsGrounded)
        {
            return true;
        }

        return base.IsInteractivityBlocked();
    }

    protected override void Action(InteractorScript interactorScript)
    {
        base.Action(interactorScript);

        interactorScript.MainObject.transform.position = _finalPosition.position;

        if (_forceCrouching && interactorScript.GetComponent<PlayerScript>() != null)
        {
            PlayerScript.Instance.SetMovementType(MovementType.Crouching);
        }
    }
}

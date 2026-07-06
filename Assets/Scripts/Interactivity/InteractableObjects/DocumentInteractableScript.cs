using Kit.UI;
using Kit.Interaction;
using Kit.Documents;

public class DocumentInteractableScript : GLKeyInteractableObjectScript, IStashable
{
    private DocumentScript _documentScript;
    public DocumentScript DocumentScript => _documentScript;

    public bool IsTaken => false;

    public void Activate()
    {
        enabled = true;
    }

    public void Deactivate()
    {
        enabled = false;
    }

    protected override void Start()
    {
        base.Start();

        _documentScript = GetComponent<DocumentScript>();
    }

    public override bool IsInteractivityBlocked()
    {
        if (PlayerScript.Instance.PlayerActionState != PlayerActionState.Normal ||
            PlayerScript.Instance.PlayerPositionState is PlayerPositionState.InHideout
                or PlayerPositionState.InVentilation || PlayerScript.Instance.IsTransportingHumanoid)
        {
            return true;
        }

        if (PlayerScript.Instance.MovementType == MovementType.Running)
        {
            return true;
        }

        if (_documentScript == null || _documentScript.IsDisabled)
        {
            return true;
        }

        return base.IsInteractivityBlocked();
    }

    protected override void Action(InteractorScript interactorScript)
    {
        base.Action(interactorScript);

        _documentScript.Read();
    }
}

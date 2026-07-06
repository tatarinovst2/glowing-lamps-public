using Kit.Interaction;
using Kit.UI;
using UnityEngine;

public class PipeUpperHookScript : GLKeyInteractableObjectScript
{
    [SerializeField]
    private PipeScript _pipeScript;
    [SerializeField]
    private Transform _stepOffPoint;
    public Transform StepOffPoint => _stepOffPoint;
    [SerializeField]
    private FlippedDirection _flippedOnStepOff;

    public override bool IsInteractivityBlocked()
    {
        if (PlayerScript.Instance.PlayerPositionState is PlayerPositionState.InHideout or PlayerPositionState.InVentilation or PlayerPositionState.OnWire ||
            PlayerScript.Instance.IsTransportingHumanoid)
        {
            return true;
        }

        return base.IsInteractivityBlocked();
    }

    public void StepOff()
    {
        PlayerScript.Instance.StepOffPipe(_stepOffPoint.position);

        bool isFlipped = PlayerScript.Instance.IsFlipped;

        if (_flippedOnStepOff is FlippedDirection.False)
        {
            isFlipped = false;
        }
        else if (_flippedOnStepOff is FlippedDirection.True)
        {
            isFlipped = true;
        }

        PlayerScript.Instance.SetIsFlipped(isFlipped);
    }

    public void StepOn()
    {
        PlayerScript.Instance.StepOnPipe(_pipeScript);
    }

    protected override void Action(InteractorScript interactorScript)
    {
        if (_stepOffPoint == null)
        {
            Debug.LogError("Step off point is not assigned in PipeUpperHookScript.");
            return;
        }

        if (PlayerScript.Instance.AlreadyToVerticalLadder)
        {
            StepOff();
        }
        else
        {
            StepOn();
        }
    }
}

using Kit.Interaction;
using UnityEngine;

public class GLKeyEasilyInteractableScript : KeyEasilyInteractableScript
{
    [Header("Block Interactivity")]
    [SerializeField]
    private bool _whenPlayerIsInHideout = true;
    [SerializeField]
    private bool _whenPlayerIsInVentilation = true;
    [SerializeField]
    private bool _whenPlayerIsTransportingHumanoid;
    [SerializeField]
    private bool _whenPlayerIsRunning;
    [SerializeField]
    private bool _whenInActiveCombat;
    [SerializeField]
    private bool _whenInAnyCombat;

    public override bool IsInteractivityBlocked()
    {
        if (_whenPlayerIsRunning && PlayerScript.Instance.MovementType == MovementType.Running)
        {
            return true;
        }
        
        if (_whenPlayerIsInHideout && PlayerScript.Instance.PlayerPositionState is PlayerPositionState.InHideout)
        {
            return true;
        }
        
        if (_whenPlayerIsInVentilation && PlayerScript.Instance.PlayerPositionState is PlayerPositionState.InVentilation)
        {
            return true;
        }
        
        if (_whenPlayerIsTransportingHumanoid && PlayerScript.Instance.IsTransportingHumanoid)
        {
            return true;
        }
        
        if (_whenInActiveCombat && PlayerScript.Instance.PlayerActionState is PlayerActionState.ActiveCombat)
        {
            return true;
        }
        
        if (_whenInAnyCombat && PlayerScript.Instance.PlayerActionState is PlayerActionState.Combat or PlayerActionState.ActiveCombat)
        {
            return true;
        }
        
        return base.IsInteractivityBlocked();
    }
}
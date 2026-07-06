using UnityEngine;
using Kit.UI;
using Kit.Interaction;
using Kit.Messages;
using UnityEngine.Serialization;

public class WireStationScript : GLKeyInteractableObjectScript
{
    public const float PlayerHalfHeight = 23f / 30f;

    [Header("Main variables")]
    [SerializeField]
    private bool _isElectrified;

    [FormerlySerializedAs("_point")]
    [Header("Links")]
    [SerializeField]
    private Transform _startPoint;
    [SerializeField]
    private Transform _endPoint;
    public Transform EndPoint => _endPoint;

    public override bool IsInteractivityBlocked()
    {
        if (PlayerScript.Instance.PlayerPositionState is PlayerPositionState.InHideout or PlayerPositionState.InVentilation or PlayerPositionState.OnWire ||
            PlayerScript.Instance.IsTransportingHumanoid || PlayerScript.Instance.AlreadyToVerticalLadder)
        {
            return true;
        }

        return base.IsInteractivityBlocked();
    }

    protected override void Action(InteractorScript interactorScript)
    {
        if (AbilitySystem.Instance.AbilityTaken(AbilityType.RopeSlide) == false)
        {
            Message message = MessageSystem.Instance.GetMessage("ability_required");
            Ability ability = AbilitySystem.Instance.allAbilities.Find(x => x.AbilityType == AbilityType.RopeSlide);

            MessageSystem.Instance.ShowMessage(message, endTextData: ability.AbilityDescription);
            return;
        }

        base.Action(interactorScript);

        PlayerScript.Instance.SetPlayerPositionState(PlayerPositionState.OnWire);
        PlayerScript.Instance.SetPosition(_startPoint.transform.position - new Vector3(0, PlayerHalfHeight, 0));
        PlayerScript.Instance.CurrentWireStationScript = this;
    }
}

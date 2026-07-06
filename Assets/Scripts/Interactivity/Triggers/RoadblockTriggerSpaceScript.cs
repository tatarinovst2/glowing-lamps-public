using Kit.Dialogue;
using Kit.Effects;
using Kit.Interaction;
using UnityEngine;

public class RoadblockTriggerSpaceScript : TriggerSpaceScript
{
    [SerializeField]
    private DialogueStarter _dialogueStarter;
    [SerializeField]
    private BotScript _botScriptToTrigger;
    [SerializeField]
    private string _okResponseName;
    [SerializeField]
    private Transform _positionToTeleportThePlayerTo;
    [SerializeField]
    private Direction _directionForThePlayerToFace;
    [SerializeField]
    private string _refuseResponseName;
    [SerializeField]
    private BotScript[] _botScriptsToMakeHostile;

    private void Awake()
    {
        DialogueSystem.OnPlayerResponseHasBeenChosenEvent += OnPlayerResponseHasBeenChosen;
    }

    private void OnDestroy()
    {
        DialogueSystem.OnPlayerResponseHasBeenChosenEvent -= OnPlayerResponseHasBeenChosen;
    }

    protected override void Fire(GameObject initiatorObject)
    {
        base.Fire(initiatorObject);

        TryExecuteDialogue();
    }

    private bool _doNotExecute;

    private void TryExecuteDialogue()
    {
        if (_doNotExecute)
        {
            return;
        }

        if (_botScriptToTrigger.BotTalkKeyInteractableScript.IsInteractivityBlocked() ||
            _botScriptToTrigger.BotTalkKeyInteractableScript.IsNonInteractable())
        {
            return;
        }

        if (_botScriptToTrigger.DialogueableNpcScript.InDialogue)
        {
            return;
        }

        if (_botScriptToTrigger.PlayerRelationship.IsSeen() == false)
        {
            return;
        }

        _dialogueStarter.Execute(_botScriptToTrigger.DialogueableNpcScript);
        _doNotExecute = true;
    }

    private void OnPlayerResponseHasBeenChosen(PlayerResponse playerResponse)
    {
        if (playerResponse.PlayerResponseName == _okResponseName)
        {
            PlayerScript.Instance.Teleport(_positionToTeleportThePlayerTo.position);
            EffectsScript.Instance.BlackScreenTransition.Play();

            if (_directionForThePlayerToFace != Direction.DontCare)
            {
                PlayerScript.Instance.SetIsFlipped(_directionForThePlayerToFace == Direction.Left);
            }

            _doNotExecute = false;
        }
        else if (playerResponse.PlayerResponseName == _refuseResponseName)
        {
            foreach (BotScript botScript in _botScriptsToMakeHostile)
            {
                botScript.PlayerRelationship.SetViewTowards(ViewTowards.AttackOnSight);
            }
        }
    }
}

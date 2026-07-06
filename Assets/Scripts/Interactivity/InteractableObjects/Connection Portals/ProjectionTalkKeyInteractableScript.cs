using UnityEngine;

public class ProjectionTalkKeyInteractableScript : BotTalkKeyInteractableScript
{
    protected override void Awake()
    {
        // Do not call base.Awake() to prevent the base class from setting the _botScript and _dialogueableNpcScript fields
    }

    public void Configure(BotScript botScript)
    {
        _botScript = botScript;
        _dialogueableNpcScript = botScript.GetComponent<GLDialogueableNpcScript>();

        if (_botScript is null)
        {
            Debug.LogError("BotTalkInteractableScript: BotScript not found!");
            enabled = false;
        }

        if (_dialogueableNpcScript is null)
        {
            Debug.LogError("BotTalkInteractableScript: DialogueableNpcScript not found!");
            enabled = false;
        }

        if (_botScript != null)
        {
            _blockWhenNonBaseAction = _botScript.BotTalkKeyInteractableScript.BlockWhenNonBaseAction;
        }
    }
}

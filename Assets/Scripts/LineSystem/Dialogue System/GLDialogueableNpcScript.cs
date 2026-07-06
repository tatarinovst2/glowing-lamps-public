using Kit.Dialogue;
using UnityEngine;

public class GLDialogueableNpcScript : DialogueableNpcScript
{
    [SerializeField]
    private bool _canInterrogate;
    public bool CanInterrogate => _canInterrogate;
    [SerializeField]
    private DialogueStarter _interrogationDialogueStarter;
    public DialogueStarter InterrogationDialogueStarter => _interrogationDialogueStarter;
    [SerializeField]
    private bool _customInterrogation;
    public bool CustomInterrogation => _customInterrogation;

    private bool _didInterrogate;
    public bool DidInterrogate => _didInterrogate;
    private bool _isInterrogationOutdated;
    public bool IsInterrogationOutdated => _isInterrogationOutdated;

    private BotScript _botScript;

    public void SetDidInterrogate(bool didInterrogate)
    {
        _didInterrogate = didInterrogate;
    }

    public void SetIsInterrogationOutdated(bool interrogationOutdated)
    {
        _isInterrogationOutdated = interrogationOutdated;
    }

    private ProjectionTalkKeyInteractableScript _projectionTalkKeyInteractableScript;

    public void SetProjectionTalkKeyInteractableScript(ProjectionTalkKeyInteractableScript projectionTalkKeyInteractableScript)
    {
        _projectionTalkKeyInteractableScript = projectionTalkKeyInteractableScript;
    }

    public bool InterrogationAvailable()
    {
        return _canInterrogate && _didInterrogate == false && _isInterrogationOutdated == false;
    }

    protected override void Awake()
    {
        base.Awake();

        _botScript = GetComponent<BotScript>();
    }

    protected override void TrySparkDialogue()
    {
        if (_botScript != null && _botScript.State is State.Dead or State.Unconscious)
        {
            return;
        }

        base.TrySparkDialogue();
    }

    public override Vector2 Position()
    {
        if (_projectionTalkKeyInteractableScript != null)
        {
            if (Vector2.Distance(PlayerDialogueableScript.Instance.transform.position, transform.position) <
                Vector2.Distance(PlayerDialogueableScript.Instance.transform.position, _projectionTalkKeyInteractableScript.transform.position))
            {
                return transform.position;
            }

            return _projectionTalkKeyInteractableScript.transform.position;
        }

        return base.Position();
    }
}

using Kit.Interaction;
using Kit.Saving;
using Kit.UI;
using UnityEngine;

public class ArtifactAdderScript : GLKeyInteractableObjectScript, ISaveable, IStashable, ILootable, ICompassable
{
    [SerializeField]
    private Artifact _artifact;
    public Artifact Artifact => _artifact;

    [SerializeField]
    private int _artifactAdderTag;
    public int ArtifactAdderTag => _artifactAdderTag;

    [SerializeField]
    private BotScript _ownerBotScript;
    public BotScript OwnerBotScript => _ownerBotScript;

    [SerializeField]
    private bool _isTaken;
    public bool IsTaken => _isTaken;

    public static event ILootable.OnLootableTaken OnLootableTakenEvent;

    public delegate void OnArtifactTakenDelegate(ArtifactAdderScript artifactAdderScript);
    public static event OnArtifactTakenDelegate OnArtifactTakenEvent;

    private SpriteRenderer _spriteRenderer;
    public SpriteRenderer SpriteRenderer => _spriteRenderer;

    protected override void Awake()
    {
        base.Awake();

        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void ReverseBeingTaken()
    {
        ArtifactSystem.Instance.RemoveArtifact(_artifact);
        _isTaken = false;
        gameObject.SetActive(true);
    }

    public void Activate()
    {
        enabled = true;
    }

    public void Deactivate()
    {
        enabled = false;
    }

    public virtual void TryTake()
    {
        if (_artifact == null)
        {
            Debug.LogError("Artifact is not assigned in ArtifactAdderScript.");
        }

        if (_isTaken)
        {
            Debug.LogError($"Artifact {_artifact.ArtifactName} is already taken.");
        }

        ArtifactSystem.Instance.UnlockArtifact(_artifact);
        _isTaken = true;
        gameObject.SetActive(false);

        Hint hint = HintSystem.Instance.GetHintWithName("artifacts_menu");
        UIHintPresenterControllerScript.Instance.ShowHint(hint);

        OnArtifactTakenEvent?.Invoke(this);
        OnLootableTakenEvent?.Invoke(this);
    }

    public override bool IsInteractivityBlocked()
    {
        if (PlayerScript.Instance.PlayerPositionState is PlayerPositionState.InHideout or PlayerPositionState.InVentilation ||
            PlayerScript.Instance.IsTransportingHumanoid)
        {
            return true;
        }

        if (_isTaken)
        {
            return true;
        }

        return base.IsInteractivityBlocked();
    }

    protected override void Action(InteractorScript interactorScript)
    {
        base.Action(interactorScript);

        TryTake();
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool("ArtifactAdder" + _artifactAdderTag + "IsTaken", _isTaken, sceneSensitive: true);
    }

    public void Load()
    {
        _isTaken = SaveSystem.SavePrefs.GetBool("ArtifactAdder" + _artifactAdderTag + "IsTaken", false, sceneSensitive: true);

        if (_isTaken)
        {
            gameObject.SetActive(false);
        }
    }
}

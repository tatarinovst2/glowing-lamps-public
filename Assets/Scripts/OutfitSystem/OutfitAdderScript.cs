using Kit.Interaction;
using Kit.Saving;
using Kit.UI;
using UnityEngine;

public class OutfitAdderScript : GLKeyInteractableObjectScript, ISaveable
{
    [SerializeField]
    private int _outfitAdderTag;
    [SerializeField]
    private Outfit _outfit;
    public Outfit Outfit => _outfit;
    [SerializeField]
    protected bool _isTaken;
    public bool IsTaken => _isTaken;

    public override bool IsInteractivityBlocked()
    {
        if (PlayerScript.Instance.PlayerPositionState is PlayerPositionState.InHideout or PlayerPositionState.InVentilation)
        {
            return true;
        }

        if (PlayerScript.Instance.MovementType == MovementType.Running)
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

        OutfitSystem.Instance.UnlockOutfit(_outfit);
        _isTaken = true;
        gameObject.SetActive(false);

        Hint hint = HintSystem.Instance.GetHintWithName("outfits_menu");
        UIHintPresenterControllerScript.Instance.ShowHint(hint);
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool("OutfitAdder" + _outfitAdderTag + "IsTaken", _isTaken, sceneSensitive: true);
    }

    public void Load()
    {
        _isTaken = SaveSystem.SavePrefs.GetBool("OutfitAdder" + _outfitAdderTag + "IsTaken", sceneSensitive: true);

        if (_isTaken)
        {
            gameObject.SetActive(false);
        }
    }
}

using UnityEngine;
using Kit.Saving;
using Kit.Items;
using UnityEngine.Serialization;
using Kit.UI;
using Kit.Interaction;

public class ItemAdderScript : GLKeyInteractableObjectScript, ISaveable, IStashable, ILootable
{
    [FormerlySerializedAs("_itemToAdd")]
    [Header("Main variables")]
    [FormerlySerializedAs("resourceToAdd")]
    [FormerlySerializedAs("_resourceToAdd")]
    [SerializeField]
    private Item _item;
    public Item Item => _item;
    [FormerlySerializedAs("_resourceAmount")]
    [FormerlySerializedAs("resourceAmount")]
    [SerializeField]
    private int _amount;
    public int Amount => _amount;
    [FormerlySerializedAs("_resourceAdderTag")]
    [FormerlySerializedAs("resourceAdderTag")]
    [SerializeField]
    private int _itemAdderTag;
    public int ItemAdderTag => _itemAdderTag;
    [SerializeField]
    private bool _hangingOnCharacter;

    [Header("Optional")]
    [SerializeField]
    private BotScript _ownerBotScript;
    public BotScript OwnerBotScript => _ownerBotScript;

    [FormerlySerializedAs("isTaken")]
    [SerializeField]
    protected bool _isTaken;
    public bool IsTaken => _isTaken;

    public static event ILootable.OnLootableTaken OnLootableTakenEvent;

    public void ReverseBeingTaken()
    {
        ItemSystem.Instance.TryUseItem(_item, _amount);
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
        if (_isTaken)
        {
            Debug.LogError("Interactable object is already taken!");
            return;
        }

        if (_item == null)
        {
            Debug.LogError("Item to add is not assigned in ItemAdderScript.");
            return;
        }

        if (ItemSystem.Instance.TryAddItem(_item.Name, _amount))
        {
            gameObject.SetActive(false);
            _isTaken = true;
            OnTaken();
            OnLootableTakenEvent?.Invoke(this);
        }
    }

    protected virtual void OnTaken()
    {
        
    }

    public override bool IsInteractivityBlocked()
    {
        if (PlayerScript.Instance.PlayerPositionState is PlayerPositionState.InHideout or PlayerPositionState.InVentilation ||
            PlayerScript.Instance.IsTransportingHumanoid)
        {
            return true;
        }

        if (_hangingOnCharacter && PlayerScript.Instance.MovementType is not MovementType.Crouching)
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
        SaveSystem.SavePrefs.SetBool("ResourceAdder" + _itemAdderTag + "IsTaken", IsTaken, sceneSensitive: true);
    }

    public void Load()
    {
        _isTaken = SaveSystem.SavePrefs.GetBool("ResourceAdder" + _itemAdderTag + "IsTaken", sceneSensitive: true);

        if (_isTaken)
        {
            gameObject.SetActive(false);
        }
    }
}

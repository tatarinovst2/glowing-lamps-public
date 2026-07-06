using UnityEngine;
using Kit.Localization;
using Kit.Saving;
using Kit.UI;
using UnityEngine.Serialization;
using Kit.Interaction;

public class DoorKeyScript : GLKeyInteractableObjectScript, ISaveable, IStashable, ILootable
{
    [FormerlySerializedAs("doorKeyTag")]
    [SerializeField]
    [Tooltip("Unique tag for the door key, used for saving")]
    private int _doorKeyTag;
    public int DoorKeyTag => _doorKeyTag;
    [SerializeField]
    [Tooltip("Used for opening doors, might not be unique")]
    private DoorKey _doorKey;
    public DoorKey DoorKey => _doorKey;

    [SerializeField]
    private BotScript _ownerBotScript;
    public BotScript OwnerBotScript => _ownerBotScript;

    [FormerlySerializedAs("isTaken")]
    [SerializeField]
    protected bool _isTaken;
    public bool IsTaken => _isTaken;

    [SerializeField]
    private bool _holdsOnBot;
    public bool HoldsOnBot => _holdsOnBot;
    [SerializeField]
    private bool _isHidden;
    public bool IsHidden => _isHidden;

    private BotScript _previousOwnerBotScript;
    private bool _previousHoldsOnBot;

    public static event ILootable.OnLootableTaken OnLootableTakenEvent;
    public delegate void OnDoorKeyTaken(DoorKeyScript doorKeyScript);
    public static event OnDoorKeyTaken OnDoorKeyTakenEvent;

    public void Activate()
    {
        enabled = true;
    }

    public void Deactivate()
    {
        enabled = false;
    }

    public bool TryTake()
    {
        if (_isTaken)
        {
            Debug.LogError("Interactable object is already taken!");
            return false;
        }

        _previousOwnerBotScript = _ownerBotScript;
        _previousHoldsOnBot = _holdsOnBot;

        OnDoorKeyTakenEvent?.Invoke(this);
        gameObject.SetActive(false);

        GLUIAdderPresenterControllerScript.Instance.ShowDoorKey(_doorKey);
        _isTaken = true;

        OnLootableTakenEvent?.Invoke(this);

        if (_ownerBotScript != null && _holdsOnBot)
        {
            BotInventoryScript botInventoryScript = _ownerBotScript.BotInventoryScript;

            if (botInventoryScript == null)
            {
                Debug.LogWarning("BotInventoryScript is null in BotScript " + _ownerBotScript.name + " when trying to take door key from bot.");
                return true;
            }

            botInventoryScript.TryRemoveDoorKey(this);
            _ownerBotScript = null;
            _holdsOnBot = false;
        }

        return true;
    }

    public void ReverseBeingTaken() // TODO: What to do with LevelArea callbacks?
    {
        _isTaken = false;
        gameObject.SetActive(true);

        _ownerBotScript = _previousOwnerBotScript;
        _holdsOnBot = _previousHoldsOnBot;
    }

    public void HangOnBot(BotScript botScript)
    {
        _ownerBotScript = botScript;
        _holdsOnBot = true;

        gameObject.SetActive(true);
        _isTaken = false;

        transform.parent = botScript.gameObject.transform;
        transform.localPosition = botScript.LocalPositionForNewKeyToHang();

        BotInventoryScript botInventoryScript = botScript.BotInventoryScript;

        if (botInventoryScript == null)
        {
            Debug.LogWarning("BotInventoryScript is null in BotScript " + botScript.name + " when trying to hang door key on bot.");
            return;
        }

        botInventoryScript.TryAddDoorKey(this);
    }

    public override bool IsInteractivityBlocked()
    {
        if ((PlayerScript.Instance.PlayerActionState == PlayerActionState.ActiveCombat) ||
            PlayerScript.Instance.PlayerPositionState is PlayerPositionState.InHideout or PlayerPositionState.InVentilation || PlayerScript.Instance.IsTransportingHumanoid)
        {
            return true;
        }

        if (PlayerScript.Instance.MovementType == MovementType.Running)
        {
            return true;
        }

        if (PlayerScript.Instance.MovementType != MovementType.Crouching && _holdsOnBot)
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
        SaveSystem.SavePrefs.SetBool("DoorKey" + _doorKeyTag + "IsTaken", IsTaken, sceneSensitive: true);

        if (_ownerBotScript != null)
        {
            SaveSystem.SavePrefs.SetInt("DoorKey" + _doorKeyTag + "OwnerBotTag", _ownerBotScript.BotTag, sceneSensitive: true);
        }

        SaveSystem.SavePrefs.SetBool("DoorKey" + _doorKeyTag + "HoldsOnBot", _holdsOnBot, sceneSensitive: true);
    }

    public void Load()
    {
        _isTaken = SaveSystem.SavePrefs.GetBool("DoorKey" + _doorKeyTag + "IsTaken", sceneSensitive: true);

        if (_isTaken)
        {
            gameObject.SetActive(false);
        }

        int currentOwnerBotTag = _ownerBotScript != null ? _ownerBotScript.BotTag : -1;
        int ownerBotTag = SaveSystem.SavePrefs.GetInt("DoorKey" + _doorKeyTag + "OwnerBotTag", -1, sceneSensitive: true);

        if (ownerBotTag != currentOwnerBotTag)
        {
            if (ownerBotTag != -1)
            {
                BotScript ownerBotScript = UsefulFunctions.BotScriptWithTag(ownerBotTag);

                if (ownerBotScript != null)
                {
                    DoorKeySystem.Instance.MoveKeyToBot(this, ownerBotScript);
                }
                else
                {
                    Debug.LogWarning("There is no BotScript with tag " + ownerBotTag + " when loading DoorKeyScript.");
                }
            }
            else
            {
                _ownerBotScript = null;
            }
        }
    }
}

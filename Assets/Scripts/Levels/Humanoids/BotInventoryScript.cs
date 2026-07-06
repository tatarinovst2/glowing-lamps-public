using System;
using System.Collections.Generic;
using Kit.Items;
using Kit.Saving;
using Kit.Weapons;
using UnityEngine;
using UnityEngine.Serialization;

[System.Serializable]
public class WeaponCell
{
    [SerializeField]
    private Weapon _weapon;
    public Weapon Weapon => _weapon;

    [SerializeField]
    private int _currentAmount;
    public int CurrentAmount => _currentAmount;

    public delegate void ItemAdded(WeaponCell itemCell, int amount);
    public event ItemAdded OnWeaponAddedEvent;

    public delegate void ItemUsed(WeaponCell itemCell, int amount);
    public event ItemUsed OnWeaponUsedEvent;

    public bool TryAdd(int amountToAdd)
    {
        if (_weapon.MaxAmount == _currentAmount)
        {
            return false;
        }

        int possibleAmount = _currentAmount + amountToAdd;

        if (_weapon.MaxAmount > possibleAmount)
        {
            int difference = possibleAmount - _currentAmount;
            _currentAmount = possibleAmount;

            OnWeaponAddedEvent?.Invoke(this, difference);
        }
        else
        {
            int difference = _weapon.MaxAmount - _currentAmount;
            _currentAmount = _weapon.MaxAmount;

            OnWeaponAddedEvent?.Invoke(this, difference);
        }

        return true;
    }

    public bool TryUse(int amountToUse)
    {
        int possibleAmount = _currentAmount - amountToUse;

        if (possibleAmount > 0)
        {
            int difference = _currentAmount - possibleAmount;
            _currentAmount = possibleAmount;

            OnWeaponUsedEvent?.Invoke(this, difference);
        }
        else
        {
            int difference = _currentAmount;
            _currentAmount = 0;

            OnWeaponUsedEvent?.Invoke(this, difference);
        }

        return true;
    }

    public void Load(int currentAmount)
    {
        _currentAmount = currentAmount;
    }

    public WeaponCell(Weapon weapon, int currentAmount)
    {
        _weapon = weapon;
        _currentAmount = currentAmount;
    }
}

public class BotInventoryScript : MonoBehaviour, ISaveable
{
    [SerializeField]
    private List<ItemCell> _itemCells = new();
    public List<ItemCell> ItemCells => _itemCells;

    [SerializeField]
    private List<WeaponCell> _weaponCells = new();
    public List<WeaponCell> WeaponCells => _weaponCells;

    [FormerlySerializedAs("_doorKeys")]
    [SerializeField]
    private List<DoorKeyScript> _doorKeyScripts = new();
    public List<DoorKeyScript> DoorKeyScripts => _doorKeyScripts;

    [SerializeField]
    private List<ItemAdderScript> _itemAdders = new();
    public List<ItemAdderScript> ItemAdders => _itemAdders;

    [SerializeField]
    private Outfit _outfitToLoot;
    public Outfit OutfitToLoot => _outfitToLoot;
    [SerializeField]
    private AnimatorOverrideController _controllerAfterBeingLooted;
    public AnimatorOverrideController ControllerAfterBeingLooted => _controllerAfterBeingLooted;

    private bool _outfitLooted = false;
    public bool OutfitLooted => _outfitLooted;

    private BotScript _botScript;

    private void Awake()
    {
        if (TryGetComponent(out BotScript botScript) == false)
        {
            Debug.LogError("BotInventoryScript is missing BotScript component for " + gameObject.name);
            return;
        }

        _botScript = botScript;
    }

    private void Start()
    {
        _botScript.OnStateSetEvent += OnStateSet;
    }

    private void OnDestroy()
    {
        if (_botScript != null)
        {
            _botScript.OnStateSetEvent -= OnStateSet;
        }
    }

    private void OnStateSet(State state, State oldState)
    {
        if (state is State.Dead or State.Unconscious)
        {
            foreach (ItemAdderScript itemAdderScript in _itemAdders)
            {
                itemAdderScript.gameObject.SetActive(false);
            }

            foreach (DoorKeyScript doorKeyScript in _doorKeyScripts)
            {
                doorKeyScript.gameObject.SetActive(false);
            }
        }
        else
        {
            foreach (ItemAdderScript itemAdderScript in _itemAdders)
            {
                itemAdderScript.gameObject.SetActive(itemAdderScript.IsTaken == false);
            }

            foreach (DoorKeyScript doorKeyScript in _doorKeyScripts)
            {
                doorKeyScript.gameObject.SetActive(doorKeyScript.IsTaken == false && doorKeyScript.IsHidden == false);
            }
        }
    }

    // ITEMS

    public bool ContainsItemCell(Item item, out ItemCell itemCell)
    {
        itemCell = null;

        foreach (ItemCell cell in _itemCells)
        {
            if (cell.Item == item)
            {
                itemCell = cell;
                return true;
            }
        }

        return false;
    }

    public bool ContainsItemCell(string resourceName, out ItemCell itemCell)
    {
        itemCell = null;

        foreach (ItemCell cell in _itemCells)
        {
            if (string.Equals(cell.Item.Name, resourceName, StringComparison.CurrentCultureIgnoreCase))
            {
                itemCell = cell;
                return true;
            }
        }

        return false;
    }

    public bool TryAddItem(Item item, int amount, bool partialAllowed = true)
    {
        foreach (ItemCell cell in _itemCells)
        {
            if (cell.Item == item)
            {
                return cell.TryAdd(amount, partialAllowed: partialAllowed);
            }
        }

        ItemCell itemCell = new ItemCell(item, 0);
        _itemCells.Add(itemCell);

        return itemCell.TryAdd(amount, partialAllowed: partialAllowed);
    }

    public bool TryAddItem(string itemName, int amount, bool partialAllowed = true)
    {
        foreach (ItemCell cell in _itemCells)
        {
            if (string.Equals(cell.Item.Name, itemName, StringComparison.CurrentCultureIgnoreCase))
            {
                return cell.TryAdd(amount, partialAllowed: partialAllowed);
            }
        }

        Item item = ItemSystem.Instance.ReturnItemOfType(itemName);
        ItemCell itemCell = new ItemCell(item, 0);
        _itemCells.Add(itemCell);

        return itemCell.TryAdd(amount, partialAllowed: partialAllowed);
    }

    public bool TryUseItem(Item item, int amount, bool partialAllowed = true)
    {
        foreach (ItemCell cell in _itemCells)
        {
            if (cell.Item == item)
            {
                return cell.TryUse(amount, partialAllowed: partialAllowed);
            }
        }

        return false;
    }

    public bool TryUseItem(string itemName, int amount, bool partialAllowed = true)
    {
        foreach (ItemCell cell in _itemCells)
        {
            if (string.Equals(cell.Item.Name, itemName, StringComparison.CurrentCultureIgnoreCase))
            {
                return cell.TryUse(amount, partialAllowed: partialAllowed);
            }
        }

        return false;
    }

    public int ReturnItemAmount(string itemName)
    {
        foreach (ItemCell cell in _itemCells)
        {
            if (string.Equals(cell.Item.Name, itemName, StringComparison.CurrentCultureIgnoreCase))
            {
                return cell.CurrentAmount;
            }
        }

        return 0;
    }

    public int ReturnItemAmount(Item item)
    {
        foreach (ItemCell cell in _itemCells)
        {
            if (cell.Item == item)
            {
                return cell.CurrentAmount;
            }
        }

        return 0;
    }

    // WEAPONS

    public bool ContainsWeaponCell(Weapon weapon, out WeaponCell weaponCell)
    {
        weaponCell = null;

        foreach (WeaponCell cell in _weaponCells)
        {
            if (cell.Weapon == weapon)
            {
                weaponCell = cell;
                return true;
            }
        }

        return false;
    }

    public bool ContainsWeaponCell(string resourceName, out WeaponCell weaponCell)
    {
        weaponCell = null;

        foreach (WeaponCell cell in _weaponCells)
        {
            if (string.Equals(cell.Weapon.WeaponName, resourceName, StringComparison.CurrentCultureIgnoreCase))
            {
                weaponCell = cell;
                return true;
            }
        }

        return false;
    }

    public bool TryAddWeapon(Weapon weapon, int amount)
    {
        foreach (WeaponCell cell in _weaponCells)
        {
            if (cell.Weapon == weapon)
            {
                return cell.TryAdd(amount);
            }
        }

        WeaponCell weaponCell = new WeaponCell(weapon, 0);
        _weaponCells.Add(weaponCell);

        return weaponCell.TryAdd(amount);
    }

    public bool TryAddWeapon(string weaponName, int amount)
    {
        foreach (WeaponCell cell in _weaponCells)
        {
            if (string.Equals(cell.Weapon.WeaponName, weaponName, StringComparison.CurrentCultureIgnoreCase))
            {
                return cell.TryAdd(amount);
            }
        }

        Weapon weapon = WeaponsSystem.Instance.GetWeaponWithName(weaponName);
        WeaponCell weaponCell = new WeaponCell(weapon, 0);
        _weaponCells.Add(weaponCell);

        return weaponCell.TryAdd(amount);
    }

    public bool TryUseWeapon(Weapon weapon, int amount)
    {
        foreach (WeaponCell cell in _weaponCells)
        {
            if (cell.Weapon == weapon)
            {
                return cell.TryUse(amount);
            }
        }

        return false;
    }

    public bool TryUseWeapon(string weaponName, int amount)
    {
        foreach (WeaponCell cell in _weaponCells)
        {
            if (string.Equals(cell.Weapon.WeaponName, weaponName, StringComparison.CurrentCultureIgnoreCase))
            {
                return cell.TryUse(amount);
            }
        }

        return false;
    }

    public int ReturnWeaponAmount(string weaponName)
    {
        foreach (WeaponCell cell in _weaponCells)
        {
            if (string.Equals(cell.Weapon.WeaponName, weaponName, StringComparison.CurrentCultureIgnoreCase))
            {
                return cell.CurrentAmount;
            }
        }

        return 0;
    }

    public int ReturnWeaponAmount(Weapon weapon)
    {
        foreach (WeaponCell cell in _weaponCells)
        {
            if (cell.Weapon == weapon)
            {
                return cell.CurrentAmount;
            }
        }

        return 0;
    }

    // DOOR KEYS

    public bool HasDoorKeyTag(int doorKeyTag)
    {
        foreach (DoorKeyScript doorKeyScript in _doorKeyScripts)
        {
            if (doorKeyScript.IsTaken)
            {
                continue;
            }

            if (doorKeyScript.DoorKeyTag == doorKeyTag)
            {
                return true;
            }
        }

        return false;
    }

    public bool HasDoorKey(DoorKey doorKey)
    {
        foreach (DoorKeyScript doorKeyScript in _doorKeyScripts)
        {
            if (doorKeyScript.IsTaken)
            {
                continue;
            }

            if (doorKeyScript.DoorKey == doorKey)
            {
                return true;
            }
        }

        return false;
    }

    public bool TryAddDoorKey(DoorKeyScript doorKeyScript)
    {
        foreach (DoorKeyScript existingDoorKeyScript in _doorKeyScripts)
        {
            if (existingDoorKeyScript.DoorKeyTag == doorKeyScript.DoorKeyTag)
            {
                return false;
            }
        }

        _doorKeyScripts.Add(doorKeyScript);
        return true;
    }

    public bool TryRemoveDoorKey(DoorKeyScript doorKeyScript)
    {
        for (int i = _doorKeyScripts.Count - 1; i >= 0; i--)
        {
            if (_doorKeyScripts[i] == doorKeyScript)
            {
                _doorKeyScripts.RemoveAt(i);
                return true;
            }
        }

        return false;
    }

    // ACTIONS

    public bool IsEmpty()
    {
        bool isEmpty = true;

        foreach (ItemCell itemCell in _itemCells)
        {
            if (itemCell.CurrentAmount > 0)
            {
                isEmpty = false;
                break;
            }
        }

        foreach (WeaponCell weaponCell in _weaponCells)
        {
            if (weaponCell.CurrentAmount > 0)
            {
                isEmpty = false;
                break;
            }
        }

        foreach (DoorKeyScript doorKeyScript in _doorKeyScripts)
        {
            if (doorKeyScript.IsTaken == false)
            {
                isEmpty = false;
                break;
            }
        }

        foreach (ItemAdderScript itemAdderScript in _itemAdders)
        {
            if (itemAdderScript.IsTaken == false)
            {
                isEmpty = false;
                break;
            }
        }

        if (_outfitToLoot != null && _outfitLooted == false)
        {
            isEmpty = false;
        }

        return isEmpty;
    }

    public void Loot()
    {
        for (int i = _itemCells.Count - 1; i >= 0; i--)
        {
            ItemCell itemCell = _itemCells[i];
            int maxAmountThatCanBeAddedToPlayer = itemCell.Item.MaxAmount - ItemSystem.Instance.ReturnItemCellWithName(itemCell.Item.Name).CurrentAmount;
            int amountToTransfer = Mathf.Min(itemCell.CurrentAmount, maxAmountThatCanBeAddedToPlayer);
            itemCell.TryUse(amountToTransfer);

            ItemSystem.Instance.TryAddItem(itemCell.Item, amountToTransfer);
        }

        for (int i = _weaponCells.Count - 1; i >= 0; i--)
        {
            WeaponCell weaponCell = _weaponCells[i];
            int maxAmountThatCanBeAddedToPlayer;

            if (WeaponsSystem.Instance.HasWeaponScript(weaponCell.Weapon))
            {
                maxAmountThatCanBeAddedToPlayer = weaponCell.Weapon.MaxAmount - WeaponsSystem.Instance
                    .GetWeaponScriptWithName(weaponCell.Weapon.WeaponName).InstanceAmount;
            }
            else
            {
                maxAmountThatCanBeAddedToPlayer = weaponCell.Weapon.MaxAmount;
            }

            int amountToTransfer = Mathf.Min(weaponCell.CurrentAmount, maxAmountThatCanBeAddedToPlayer);
            weaponCell.TryUse(amountToTransfer);

            WeaponsSystem.Instance.TryAddWeapon(weaponCell.Weapon, amountToTransfer);
        }

        for (int i = _doorKeyScripts.Count - 1; i >= 0; i--)
        {
            DoorKeyScript doorKeyScript = _doorKeyScripts[i];

            if (doorKeyScript.IsTaken)
            {
                continue;
            }

            doorKeyScript.TryTake();
        }

        foreach (ItemAdderScript itemAdderScript in _itemAdders)
        {
            if (itemAdderScript.IsTaken)
            {
                continue;
            }

            itemAdderScript.TryTake();
        }

        if (_outfitToLoot != null && _outfitLooted == false)
        {
            OutfitSystem.Instance.UnlockOutfit(_outfitToLoot);
            _outfitLooted = true;

            if (_botScript.Animator != null && _controllerAfterBeingLooted != null)
            {
                _botScript.Animator.runtimeAnimatorController = _controllerAfterBeingLooted;
            }
        }
    }

    public void Save()
    {
        int botTag = _botScript.BotTag;

        foreach (ItemCell cell in _itemCells)
        {
            SaveSystem.SavePrefs.SetInt("BotInventory" + botTag + cell.Item.Name, cell.CurrentAmount,
                sceneSensitive: true);
        }

        foreach (WeaponCell cell in _weaponCells)
        {
            SaveSystem.SavePrefs.SetInt("BotInventory" + botTag + cell.Weapon.WeaponName, cell.CurrentAmount,
                sceneSensitive: true);
        }

        SaveSystem.SavePrefs.SetInt("BotInventory" + botTag + "DoorKeysCount", _doorKeyScripts.Count, sceneSensitive: true);

        for (int i = 0; i < _doorKeyScripts.Count; i++)
        {
            SaveSystem.SavePrefs.SetInt("BotInventory" + botTag + "DoorKey" + i, _doorKeyScripts[i].DoorKeyTag);
        }

        SaveSystem.SavePrefs.SetBool("BotInventory" + botTag + "OutfitLooted", _outfitLooted, sceneSensitive: true);
    }

    public void Load()
    {
        int botTag = _botScript.BotTag;

        _itemCells.Clear();

        foreach (Item item in ItemSystem.Instance.GetItems())
        {
            if (SaveSystem.SavePrefs.HasKey("BotInventory" + botTag + item.Name, sceneSensitive: true))
            {
                int currentAmount = SaveSystem.SavePrefs.GetInt("BotInventory" + botTag + item.Name,
                    sceneSensitive: true);
                ItemCell itemCell = new ItemCell(item, currentAmount);
                _itemCells.Add(itemCell);
            }
        }

        _weaponCells.Clear();

        foreach (Weapon weapon in WeaponsSystem.Instance.AllWeapons)
        {
            if (SaveSystem.SavePrefs.HasKey("BotInventory" + botTag + weapon.WeaponName, sceneSensitive: true))
            {
                int currentAmount = SaveSystem.SavePrefs.GetInt("BotInventory" + botTag + weapon.WeaponName,
                    sceneSensitive: true);
                WeaponCell weaponCell = new WeaponCell(weapon, currentAmount);
                _weaponCells.Add(weaponCell);
            }
        }

        if (SaveSystem.SavePrefs.HasKey("BotInventory" + botTag + "DoorKeysCount"))
        {
            _doorKeyScripts.Clear();

            int doorKeysCount = SaveSystem.SavePrefs.GetInt("BotInventory" + botTag + "DoorKeysCount", 0,
                sceneSensitive: true);

            for (int i = 0; i < doorKeysCount; i++)
            {
                int doorKeyTag = SaveSystem.SavePrefs.GetInt("BotInventory" + botTag + "DoorKey" + i, -1,
                    sceneSensitive: true);

                DoorKeyScript doorKeyScript = DoorKeySystem.Instance.DoorKeyScriptWithTag(doorKeyTag);

                if (doorKeyScript != null)
                {
                    _doorKeyScripts.Add(doorKeyScript);
                }
            }
        }

        _outfitLooted = SaveSystem.SavePrefs.GetBool("BotInventory" + botTag + "OutfitLooted", false,
            sceneSensitive: true);

        if (_outfitLooted && _botScript.Animator != null && _controllerAfterBeingLooted != null)
        {
            _botScript.Animator.runtimeAnimatorController = _controllerAfterBeingLooted;
        }

        // Door keys and item adders are loaded in their respective scripts
    }
}

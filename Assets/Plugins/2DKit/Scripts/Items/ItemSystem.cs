using System;
using System.Collections.Generic;
using UnityEngine;
using Kit.Saving;
using UnityEngine.Serialization;
using Kit.UI;

namespace Kit.Items
{
    public class ItemSystem : MonoBehaviour, ISaveable
    {
        private static ItemSystem _instance;
        public static ItemSystem Instance => _instance;

        [FormerlySerializedAs("_allResourceCells")] 
        [SerializeField]
        private List<ItemCell> _allItemCells = new();
        public List<ItemCell> AllItemCells => _allItemCells;

        [SerializeField]
        private bool _showItemsOnStart;

        private List<ItemCell> _activeItemCells = new();
        public List<ItemCell> ActiveItemCells => _activeItemCells;

        private void Awake()
        {
            _instance = this;

            foreach (ItemCell itemCell in _allItemCells)
            {
                if (itemCell.Item.IsBasic)
                {
                    _activeItemCells.Add(itemCell);
                }

                itemCell.OnItemAddedEvent += OnItemAdded;
                itemCell.OnItemUsedEvent += OnItemUsed;
            }
        }

        private void Start()
        {
            // Shows main resources when starting a level

            if (_showItemsOnStart == false)
            {
                return;
            }

            foreach (ItemCell itemCell in _activeItemCells)
            {
                if (itemCell.Item.IsBasic || (itemCell.CurrentAmount > 0))
                {
                    UIAdderPresenterControllerScript.Instance.ShowItem(itemCell, timeToShow: 5f);
                }
            }
        }

        public List<Item> GetItems()
        {
            List<Item> items = new List<Item>();

            foreach (ItemCell itemCell in _allItemCells)
            {
                items.Add(itemCell.Item);
            }

            return items;
        }

        public bool TryAddItem(Item item, int amount, bool partialAllowed = true)
        {
            return TryAddItem(item.Name, amount, partialAllowed: partialAllowed);
        }

        public bool TryAddItem(string itemName, int amount, bool partialAllowed = true)
        {
            foreach (ItemCell itemCell in _activeItemCells)
            {
                if (string.Equals(itemCell.Item.Name, itemName, StringComparison.CurrentCultureIgnoreCase))
                {
                    return itemCell.TryAdd(amount, partialAllowed: partialAllowed);
                }
            }

            foreach (ItemCell itemCell in _allItemCells)
            {
                if (string.Equals(itemCell.Item.Name, itemName, StringComparison.CurrentCultureIgnoreCase))
                {
                    ItemCell itemCellToAddTo = itemCell;
                    bool added = itemCellToAddTo.TryAdd(amount, partialAllowed: partialAllowed);

                    if (added)
                    {
                        _activeItemCells.Add(itemCellToAddTo);
                        return true;
                    }
                }
            }

            Debug.LogError("No itemCell found for itemName: " + itemName);
            return false;
        }

        public bool TryUseItem(Item item, int amount, bool partialAllowed = true)
        {
            return TryUseItem(item.Name, amount, partialAllowed: partialAllowed);
        }

        public bool TryUseItem(string itemName, int amount, bool partialAllowed = true)
        {
            for (int i = 0; i < _activeItemCells.Count; i++)
            {
                if (string.Equals(_activeItemCells[i].Item.Name, itemName, StringComparison.CurrentCultureIgnoreCase))
                {
                    return _activeItemCells[i].TryUse(amount, partialAllowed: partialAllowed);
                }
            }

            Debug.LogError("No itemCell found for using itemName: " + itemName);
            return false;
        }

        public void ForceUseItem(string itemName, int amount)
        {
            for (int i = 0; i < _activeItemCells.Count; i++)
            {
                if (string.Equals(_activeItemCells[i].Item.Name, itemName, StringComparison.CurrentCultureIgnoreCase))
                {
                    _activeItemCells[i].ForceUse(amount);
                    return;
                }
            }

            Debug.LogError("No itemCell found for forcing use of itemName: " + itemName);
        }

        public bool ContainsActiveItemCell(string itemName, out ItemCell itemCell)
        {
            itemCell = null;

            for (int i = 0; i < _activeItemCells.Count; i++)
            {
                if (string.Equals(_activeItemCells[i].Item.Name, itemName, StringComparison.CurrentCultureIgnoreCase))
                {
                    itemCell = _activeItemCells[i];
                    return true;
                }
            }

            return false;
        }

        public ItemCell ReturnItemCellWithName(string itemName)
        {
            for (int i = 0; i < _allItemCells.Count; i++)
            {
                if (string.Equals(_allItemCells[i].Item.Name, itemName, StringComparison.CurrentCultureIgnoreCase))
                {
                    return _allItemCells[i];
                }
            }

            return null;
        }

        public Item ReturnItemOfType(string itemName)
        {
            for (int i = 0; i < _allItemCells.Count; i++)
            {
                if (string.Equals(_allItemCells[i].Item.Name, itemName, StringComparison.CurrentCultureIgnoreCase))
                {
                    return _allItemCells[i].Item;
                }
            }

            return null;
        }

        private void OnItemAdded(ItemCell itemCell, int difference)
        {
            if (UIAdderPresenterControllerScript.Instance != null)
            {
                UIAdderPresenterControllerScript.Instance.ShowItem(itemCell, difference);
            }
            else
            {
                Debug.Log("UIAdderPresenterControllerScript.Instance is null. You might want to add it to the scene.");
            }
        }

        private void OnItemUsed(ItemCell itemCell, int difference)
        {
            if (UIAdderPresenterControllerScript.Instance != null)
            {
                UIAdderPresenterControllerScript.Instance.ShowItem(itemCell, -difference);
            }
            else
            {
                Debug.Log("UIAdderPresenterControllerScript.Instance is null. You might want to add it to the scene.");
            }
        }

        private void OnDestroy()
        {
            _instance = null;

            foreach (ItemCell itemCell in _allItemCells)
            {
                itemCell.OnItemAddedEvent -= OnItemAdded;
                itemCell.OnItemUsedEvent -= OnItemUsed;
            }
        }

        public void Save()
        {
            SaveSystem.SavePrefs.SetInt("ItemCellsCount", _activeItemCells.Count);

            for (int i = 0; i < _activeItemCells.Count; i++)
            {
                SaveSystem.SavePrefs.SetString("ItemCell" + i + "Name", _activeItemCells[i].Item.Name);
                SaveSystem.SavePrefs.SetInt("ItemCell" + i + "Amount", _activeItemCells[i].CurrentAmount);
            }
        }

        public void Load()
        {
            int resourceCellsCount = SaveSystem.SavePrefs.GetInt("ItemCellsCount");

            for (int i = 0; i < resourceCellsCount; i++)
            {
                string resourceName = SaveSystem.SavePrefs.GetString("ItemCell" + i + "Name");
                int resourceAmount = SaveSystem.SavePrefs.GetInt("ItemCell" + i + "Amount");

                if (ContainsActiveItemCell(resourceName, out var resourceCell))
                {
                    resourceCell.Load(resourceAmount);
                }
                else
                {
                    _activeItemCells.Add(new ItemCell(ReturnItemOfType(resourceName), resourceAmount));
                }
            }
        }
    }
}
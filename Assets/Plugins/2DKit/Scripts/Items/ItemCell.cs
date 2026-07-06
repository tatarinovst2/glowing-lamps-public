using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.UI;
using UnityEngine.Serialization;

namespace Kit.Items
{
    [System.Serializable]
    public class ItemCell
    {
        [FormerlySerializedAs("_resource")]
        [SerializeField]
        private Item _item;
        public Item Item => _item;

        [SerializeField]
        private int _currentAmount;
        public int CurrentAmount => _currentAmount;

        public delegate void ItemAdded(ItemCell itemCell, int amount);
        public event ItemAdded OnItemAddedEvent;

        public delegate void ItemUsed(ItemCell itemCell, int amount);
        public event ItemUsed OnItemUsedEvent;

        public bool TryAdd(int amountToAdd, bool partialAllowed = true)
        {
            if (_item.MaxAmount == _currentAmount)
            {
                return false;
            }

            int possibleAmount = _currentAmount + amountToAdd;

            if (_item.MaxAmount > possibleAmount)
            {
                int difference = possibleAmount - _currentAmount;

                if (difference == 0 || partialAllowed == false)
                {
                    return false;
                }

                _currentAmount = possibleAmount;
                
                OnItemAddedEvent?.Invoke(this, difference);
            }
            else
            {
                int difference = _item.MaxAmount - _currentAmount;
                _currentAmount = _item.MaxAmount;

                OnItemAddedEvent?.Invoke(this, difference);
            }

            return true;
        }

        public bool TryUse(int amountToUse, bool partialAllowed = true)
        {
            int possibleAmount = _currentAmount - amountToUse;

            if (possibleAmount > 0)
            {
                int difference = _currentAmount - possibleAmount;
                _currentAmount = possibleAmount;

                OnItemUsedEvent?.Invoke(this, difference);
            }
            else
            {
                if (partialAllowed == false || _currentAmount == 0)
                {
                    return false;
                }

                int difference = _currentAmount;
                _currentAmount = 0;

                OnItemUsedEvent?.Invoke(this, difference);
            }

            return true;
        }

        public void ForceUse(int amountToUse)
        {
            _currentAmount -= amountToUse;
        }

        public void Load(int currentAmount)
        {
            _currentAmount = currentAmount;
        }

        public ItemCell(Item item, int currentAmount)
        {
            _item = item;
            _currentAmount = currentAmount;
        }
    }
}
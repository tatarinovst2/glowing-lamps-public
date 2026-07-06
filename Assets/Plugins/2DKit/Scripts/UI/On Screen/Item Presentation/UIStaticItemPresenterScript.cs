using System;
using Kit.Items;
using UnityEngine;

namespace Kit.UI
{
    public class UIStaticItemPresenterScript : UIAdderPresenterScript
    {
        [Header("Main variables")]
        [SerializeField]
        private Item _itemToShow;

        private ItemCell _itemCell;

        protected override void Awake()
        {
            base.Awake();

            if (_itemToShow != null)
            {
                _itemCell = ItemSystem.Instance.ReturnItemCellWithName(_itemToShow.Name);
            }
        }

        protected override void Start()
        {
            base.Awake();

            if (_itemToShow != null)
            {
                UpdateData();
            }

            _itemCell.OnItemAddedEvent += OnItemAdded;
            _itemCell.OnItemUsedEvent += OnItemUsed;
        }

        private void OnDestroy()
        {
            _itemCell.OnItemAddedEvent -= OnItemAdded;
            _itemCell.OnItemUsedEvent -= OnItemUsed;
        }

        public void SetItemToShow(Item item)
        {
            _itemToShow = item;
            _itemCell = ItemSystem.Instance.ReturnItemCellWithName(_itemToShow.Name);

            UpdateData();
        }

        private void OnItemAdded(ItemCell itemCell, int amount)
        {
            if (itemCell.Item != _itemToShow)
            {
                return;
            }

            UpdateData();
        }

        private void OnItemUsed(ItemCell itemCell, int amount)
        {
            if (itemCell.Item != _itemToShow)
            {
                return;
            }

            UpdateData();
        }

        private void UpdateData()
        {
            if (_itemCell == null)
            {
                return;
            }

            SetVariables(_itemToShow, showAmount: true, currentAmount: _itemCell.CurrentAmount);
        }
    }
}

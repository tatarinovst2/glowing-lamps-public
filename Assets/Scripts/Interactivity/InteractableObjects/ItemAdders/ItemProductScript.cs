using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.Messages;
using Kit.Items;
using Kit.Localization;
using Kit.UI;

public class ItemProductScript : ItemAdderScript, IProductable
{
    [Header("Main variables")]
    [SerializeField]
    private int _price;
    public int Price => _price;
    [SerializeField]
    private bool _isLegal;
    public bool IsLegal => _isLegal;

    private StoreScript _storeScript = null;
    private IProductable _productableImplementation;

    protected override void Start()
    {
        base.Start();

        HelperScript.SetLabelData(new TextData(_price.ToString()));
        HelperScript.SetShouldShowLabel(true);

        Item money = ItemSystem.Instance.ReturnItemOfType(ItemType.Money);

        HelperScript.SetLabelSprite(money.Sprite);
    }

    public void Configure(StoreScript storeScript)
    {
        _storeScript = storeScript;
    }

    public override void TryTake()
    {
        if (_storeScript.IsStoreBeingLooted)
        {
            base.TryTake();
            return;
        }

        if (ItemSystem.Instance.ReturnItemCellWithName(ItemType.Money).CurrentAmount - _price - _storeScript.PaymentPriceOverall < 0 &&
            _storeScript.TakingOverLimitAllowed == false)
        {
            UIMessagePresenterControllerScript.Instance.ShowMessage(
                MessageSystem.Instance.GetMessage("not_enough_money_press_again"));
            _storeScript.SetTakingOverLimitAllowed(true);
            return;
        }

        base.TryTake();
    }

    public bool TryReturn()
    {
        if (ItemSystem.Instance.ReturnItemCellWithName(Item.Name).CurrentAmount < Amount)
        {
            return false;
        }

        ReverseBeingTaken();
        return true;
    }

    protected override void OnTaken()
    {
        base.OnTaken();

        _storeScript.RegisterProductableAsTaken(this);
    }
}

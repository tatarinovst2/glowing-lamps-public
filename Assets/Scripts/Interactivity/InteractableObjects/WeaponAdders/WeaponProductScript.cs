using Kit.Items;
using Kit.Localization;
using Kit.Messages;
using Kit.UI;
using UnityEngine;

public class WeaponProductScript : WeaponAdderScript, IProductable
{
    [Header("Main variables")]
    [SerializeField]
    private int _price;
    public int Price => _price;
    [SerializeField]
    private bool _isLegal;
    public bool IsLegal => _isLegal;

    private StoreScript _storeScript = null;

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

        if (ItemSystem.Instance.ReturnItemCellWithName(ItemType.Money).CurrentAmount - _price - _storeScript.PaymentPriceOverall < 0)
        {
            UIMessagePresenterControllerScript.Instance.ShowMessage(MessageSystem.Instance.GetMessage("not_enough_money"), UIMessageColorScheme.Default, 2f);
            return;
        }

        base.TryTake();

        _storeScript.RegisterProductableAsTaken(this);
    }

    public bool TryReturn()
    {
        if (ItemSystem.Instance.ReturnItemCellWithName(Weapon.WeaponName).CurrentAmount < 1)
        {
            return false;
        }

        Kit.Weapons.WeaponsSystem.Instance.TryRemoveWeapon(Weapon);
        gameObject.SetActive(true);
        _isTaken = true;
        return true;
    }
}

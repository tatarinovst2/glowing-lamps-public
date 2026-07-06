using Kit.Controls;
using Kit.Items;
using Kit.Messages;
using UnityEngine;

public class CrossbowWeaponScript : RangedWeaponScript
{
    protected override void Attack(Vector2 fireDirection)
    {
        base.Attack(fireDirection);

        if (ControlsScript.InGameControls.BindWithName("Weapon/Device").Down)
        {
            Message message = MessageSystem.Instance.GetMessage("not_enough_item");

            ItemCell gooCell = ItemSystem.Instance.ReturnItemCellWithName("Goo");
            Item goo = ItemSystem.Instance.ReturnItemOfType("Goo");

            if (gooCell == null || gooCell.CurrentAmount < 1)
            {
                MessageSystem.Instance.ShowMessage(message, goo.TextData);
                return;
            }

            ItemCell dartCell = ItemSystem.Instance.ReturnItemCellWithName("Dart");
            Item dart = ItemSystem.Instance.ReturnItemOfType("Dart");

            if (dartCell == null || dartCell.CurrentAmount < 1)
            {
                MessageSystem.Instance.ShowMessage(message, dart.TextData);
                return;
            }

            SpawnProjectile(fireDirection);

            ItemSystem.Instance.TryUseItem(gooCell.Item, 1);
            ItemSystem.Instance.TryUseItem(dartCell.Item, 1);
        }
    }
}

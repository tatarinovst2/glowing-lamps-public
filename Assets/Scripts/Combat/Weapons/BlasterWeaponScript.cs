using Kit.Camera;
using Kit.Controls;
using Kit.Items;
using UnityEngine;

public class BlasterWeaponScript : RangedWeaponScript
{
    [SerializeField]
    private Item _itemToUse;

    protected override void Attack(Vector2 fireDirection)
    {
        base.Attack(fireDirection);
        
        if (ControlsScript.InGameControls.BindWithName("Weapon/Device").Down)
        {
            if (_itemToUse != null)
            {
                if (ItemSystem.Instance.ContainsActiveItemCell(_itemToUse.Name, out var resourceCell))
                {
                    if (resourceCell.CurrentAmount <= 0)
                    {
                        //TODO: Some sound
                        return;
                    }

                    ItemSystem.Instance.TryUseItem(_itemToUse, 1);
                }
                else
                {
                    return;
                }
            }

            SpawnProjectile(fireDirection);
            CameraScript.Main.TriggerScreenShake(0.15f, 0.15f);
        }
    }
}
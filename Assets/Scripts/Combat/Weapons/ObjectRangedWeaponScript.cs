using Kit.Controls;
using Kit.Weapons;
using UnityEngine;

public class ObjectRangedWeaponScript : RangedWeaponScript
{
    public override void OnSetCurrent(bool isCurrentWeapon)
    {
        base.OnSetCurrent(isCurrentWeapon);

        if (ObjectAdderScript.Current != null)
        {
            ObjectAdderScript.Current.DropObject(); // Should be dropped before _currentObject Script is overwritten

            if (isCurrentWeapon == false)
            {
                WeaponsSystem.Instance.TryRemoveWeapon(Weapon);
            }
        }
    }

    protected override void Attack(Vector2 fireDirection)
    {
        base.Attack(fireDirection);

        if (ControlsScript.InGameControls.BindWithName("Weapon/Device").Down)
        {
            SpawnProjectile(fireDirection);

            if (ObjectAdderScript.Current)
            {
                ObjectAdderScript.Current.RetireObject();
            }

            WeaponsSystem.Instance.TryRemoveWeapon(Weapon);
        }
    }
}

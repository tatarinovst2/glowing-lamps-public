using Kit.Controls;
using Kit.Weapons;
using UnityEngine;

public class RunmanWeaponScript : RangedWeaponScript
{
    protected override void Attack(Vector2 fireDirection)
    {
        base.Attack(fireDirection);
        
        if (ControlsScript.InGameControls.BindWithName("Weapon/Device").Down)
        {
            SpawnProjectile(fireDirection);
            
            WeaponsSystem.Instance.TryRemoveWeapon(Weapon);
        }
    }
}

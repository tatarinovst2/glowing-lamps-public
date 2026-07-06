using System;
using Kit.Controls;
using Kit.UI;
using Kit.Weapons;
using UnityEngine;

public class SmokeWeaponScript : RangedWeaponScript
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

    private void ShouldToss()
    {
        if (UIScript.Instance.CurrentUIModeScript != null ||
            PlayerScript.Instance.PlayerPositionState == PlayerPositionState.InVentilation)
        {
            return;
        }

        if (ControlsScript.InGameControls.BindWithName("Toss").Down)
        {
            if (InstanceAmount == 0)
            {
                return;
            }
            
            GameObject smoke = Instantiate(ProjectilePrefab);
            smoke.transform.position = PlayerScript.Instance.Position();
            smoke.GetComponent<Rigidbody2D>().velocity = new Vector2(0f, -1f);
            smoke.GetComponent<Rigidbody2D>().AddTorque(1f);

            smoke.layer = 16;
            
            WeaponsSystem.Instance.TryRemoveWeapon(Weapon);
        }
    }

    private void Update()
    {
        ShouldToss();
    }
}

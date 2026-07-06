using Kit.Interaction;
using Kit.UI;
using Kit.Weapons;
using UnityEngine;

public class ExplosiveObjectScript : GLKeyInteractableObjectScript
{
    [SerializeField]
    private Weapon _weapon;

    public override bool IsInteractivityBlocked()
    {
        if (PlayerScript.Instance.PlayerPositionState is PlayerPositionState.InHideout or PlayerPositionState.InVentilation ||
            PlayerScript.Instance.IsTransportingHumanoid)
        {
            return true;
        }

        return base.IsInteractivityBlocked();
    }

    protected override void Action(InteractorScript interactorScript)
    {
        base.Action(interactorScript);

        ReturnExplosive();
    }

    private void ReturnExplosive()
    {
        foreach (WeaponScript weaponScript in WeaponsSystem.Instance.WeaponScripts)
        {
            if (weaponScript.Weapon == _weapon)
            {
                ExplosiveWeaponScript explosiveWeaponScript = weaponScript as ExplosiveWeaponScript;

                if (explosiveWeaponScript == null)
                {
                    Debug.LogError("Weapon script is not an explosive weapon script!");
                    return;
                }

                if (explosiveWeaponScript.PlacedObject != gameObject)
                {
                    Debug.LogError("This is not the placed object!");
                    return;
                }

                explosiveWeaponScript.ReturnExplosive();
            }
        }
    }
}

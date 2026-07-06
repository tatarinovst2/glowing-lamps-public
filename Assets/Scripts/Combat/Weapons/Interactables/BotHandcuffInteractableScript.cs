using Kit.Interaction;
using Kit.UI;
using Kit.Weapons;
using UnityEngine;

public class BotHandcuffInteractableScript : GLKeyInteractableObjectScript
{
    private BotScript _botScript;

    protected override void Awake()
    {
        base.Awake();

        _botScript = GetComponent<BotScript>();
    }

    public override bool IsInteractivityBlocked()
    {
        // Check current weapon. We can't handcuff bots if we don't have handcuffs equipped.
        if (WeaponsSystem.Instance.CurrentWeapon == null ||
            WeaponsSystem.Instance.CurrentWeapon.WeaponName != HandcuffsWeaponScript.WeaponName)
        {
            return true;
        }

        if (_botScript == null)
        {
            Debug.LogError("BotHandcuffInteractableScript: BotScript is null for " + gameObject.name);
            return true;
        }

        if (_botScript.IsHandcuffed)
        {
            return true;
        }

        if (_botScript.State is not State.Dead and not State.Unconscious)
        {
            return true;
        }

        if (PlayerScript.Instance.PlayerPositionState is PlayerPositionState.InHideout or PlayerPositionState.InVentilation)
        {
            return true;
        }

        if (_botScript.InHideout)
        {
            return true;
        }

        return base.IsInteractivityBlocked();
    }

    protected override void Action(InteractorScript interactorScript)
    {
        if (_botScript == null)
        {
            Debug.LogError("BotHandcuffInteractableScript: BotScript is null for " + gameObject.name);
            return;
        }

        if (WeaponsSystem.Instance.CurrentWeapon == null)
        {
            Debug.LogError("BotHandcuffInteractableScript: Current weapon is null, cannot handcuff bot.");
            return;
        }

        if (WeaponsSystem.Instance.CurrentWeapon.WeaponName != HandcuffsWeaponScript.WeaponName)
        {
            Debug.LogError("BotHandcuffInteractableScript: Current weapon is not handcuffs, cannot handcuff bot.");
            return;
        }

        WeaponsSystem.Instance.TryRemoveWeapon(WeaponsSystem.Instance.CurrentWeapon);
        _botScript.SetIsHandcuffed(true);
    }
}

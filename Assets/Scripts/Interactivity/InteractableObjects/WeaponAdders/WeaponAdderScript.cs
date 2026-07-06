using UnityEngine;
using Kit.Saving;
using Kit.UI;
using UnityEngine.Serialization;
using Kit.Interaction;

public class WeaponAdderScript : GLKeyInteractableObjectScript, ISaveable, ITagConfigureable
{
    [Header("Main variables")]
    [SerializeField]
    private Kit.Weapons.Weapon _weapon;
    public Kit.Weapons.Weapon Weapon => _weapon;
    [SerializeField]
    private int _weaponAdderTag;
    public int WeaponAdderTag => _weaponAdderTag;

    [Header("Optional")]
    [FormerlySerializedAs("isTaken")]
    [SerializeField]
    protected bool _isTaken;
    public bool IsTaken => _isTaken;

    public void Configure(int weaponAdderTag) // Used for objects instantiated during runtime
    {
        _weaponAdderTag = weaponAdderTag;
    }

    public virtual void TryTake()
    {
        if (_isTaken)
        {
            Debug.LogError("Interactable object is already taken!");
            return;
        }

        bool taken = Kit.Weapons.WeaponsSystem.Instance.TryAddWeapon(_weapon);

        if (taken)
        {
            gameObject.SetActive(false);
            _isTaken = true;
        }
    }

    public override bool IsInteractivityBlocked()
    {
        if (PlayerScript.Instance.PlayerPositionState is PlayerPositionState.InHideout or PlayerPositionState.InVentilation)
        {
            return true;
        }

        if (PlayerScript.Instance.MovementType == MovementType.Running)
        {
            return true;
        }

        if (_isTaken)
        {
            return true;
        }

        return base.IsInteractivityBlocked();
    }

    protected override void Action(InteractorScript interactorScript)
    {
        base.Action(interactorScript);

        TryTake();
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool("Weapon" + _weaponAdderTag + "IsTaken", IsTaken, sceneSensitive: true);
    }

    public void Load()
    {
        _isTaken = SaveSystem.SavePrefs.GetBool("Weapon" + _weaponAdderTag + "IsTaken", sceneSensitive: true);

        if (_isTaken)
        {
            gameObject.SetActive(false);
        }
    }
}

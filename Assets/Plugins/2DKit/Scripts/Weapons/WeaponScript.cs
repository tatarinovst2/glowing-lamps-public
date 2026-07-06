using Kit.Saving;
using UnityEngine;

namespace Kit.Weapons
{
    public class WeaponScript : MonoBehaviour, ISaveable
    {
        [SerializeField]
        private Weapon _weapon;
        public Weapon Weapon => _weapon;

        private int _instanceAmount;
        public int InstanceAmount => _instanceAmount;

        public void TryIncreaseAmount(int amount)
        {
            if (_instanceAmount < _weapon.MaxAmount)
            {
                _instanceAmount += amount;
            }
        }

        public void TryDecreaseAmount()
        {
            if (_instanceAmount > 0)
            {
                _instanceAmount--;
            }
        }

        public virtual void OnSetCurrent(bool isCurrentWeapon)
        {

        }

        public virtual void OnRemoved()
        {
            _instanceAmount = 0;
        }

        public virtual void CurrentWeaponUpdate()
        {

        }

        public virtual void NoLoad()
        {
            Load();
        }

        public virtual void Save()
        {
            SaveSystem.SavePrefs.SetInt(_weapon.WeaponName + "InstanceAmount", _instanceAmount);
        }

        public virtual void Load()
        {
            _instanceAmount = SaveSystem.SavePrefs.GetInt(_weapon.WeaponName + "InstanceAmount");
        }
    }
}
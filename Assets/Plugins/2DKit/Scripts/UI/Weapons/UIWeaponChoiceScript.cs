using Kit.Weapons;
using UnityEngine;

namespace Kit.UI
{
    public class UIWeaponChoiceScript : UICircularChoiceScript
    {
        private Weapon _weapon;
        public Weapon Weapon => _weapon;

        public void Configure(Sprite icon, Sprite iconSelected, Weapon weapon)
        {
            Configure(icon, iconSelected);
            _weapon = weapon;
        }
    }
}
using System;
using System.Collections.Generic;
using UnityEngine;
using Kit.Weapons;
using UnityEngine.Serialization;

namespace Kit.UI
{
    public class UIWeaponChooserScript : UICircularChooserScript
    {
        [FormerlySerializedAs("_uiItemPresenterScripts")]
        [SerializeField]
        private List<UIAdderPresenterScript> _uiAdderPresenterScripts = new();

        public List<UIAdderPresenterScript> UIAdderPresenterScripts => _uiAdderPresenterScripts;

        public void OnEnable()
        {
            List<Weapon> weaponsChoosableFromChooser = new List<Weapon>();

            for (int i = 0; i < WeaponsSystem.Instance.Weapons.Count; i++)
            {
                Weapon weapon = WeaponsSystem.Instance.Weapons[i];

                if (weapon.IsChoosableFromChooser)
                {
                    weaponsChoosableFromChooser.Add(weapon);
                }
            }

            for (int i = 0; i < weaponsChoosableFromChooser.Count; i++)
            {
                Weapon weapon = weaponsChoosableFromChooser[i];

                if (i < Choices.Count)
                {
                    UIWeaponChoiceScript weaponChoiceScript = Choices[i] as UIWeaponChoiceScript;

                    if (weaponChoiceScript == null)
                    {
                        Debug.LogError("Choices[" + i + "] is not UIWeaponChoiceScript!");
                        continue;
                    }

                    weaponChoiceScript.Configure(weapon.Icon, weapon.IconSelected, weapon);
                }
                else
                {
                    GameObject weaponChoice = Instantiate(ChoicePrefab, transform);
                    UIWeaponChoiceScript weaponChoiceScript = weaponChoice.GetComponent<UIWeaponChoiceScript>();
                    weaponChoiceScript.Configure(weapon.Icon, weapon.IconSelected, weapon);

                    Choices.Add(weaponChoiceScript);
                }
            }

            if (Choices.Count > weaponsChoosableFromChooser.Count)
            {
                for (int i = weaponsChoosableFromChooser.Count; i < Choices.Count; i++)
                {
                    Destroy(Choices[i].gameObject);
                    Choices.Remove(Choices[i]);
                }
            }

            for (int i = 0; i < _uiAdderPresenterScripts.Count; i++)
            {
                _uiAdderPresenterScripts[i].UITransparencyScript.IsShowed = true;
            }

            // Find current weapon and set it as temporary choice

            Weapon currentWeapon = WeaponsSystem.Instance.CurrentWeapon;

            for (int i = 0; i < Choices.Count; i++)
            {
                UIWeaponChoiceScript weaponChoiceScript = Choices[i] as UIWeaponChoiceScript;

                if (weaponChoiceScript == null)
                {
                    Debug.LogError("Choices[" + i + "] is not UIWeaponChoiceScript!");
                    continue;
                }

                if (weaponChoiceScript.Weapon == currentWeapon)
                {
                    SetTemporaryChoice(weaponChoiceScript);
                    break;
                }
            }
        }

        protected override void OnDisable()
        {
            base.OnDisable();

            for (int i = 0; i < _uiAdderPresenterScripts.Count; i++)
            {
                _uiAdderPresenterScripts[i].UITransparencyScript.IsShowed = false;
            }
        }

        protected override void FinalizeChoice()
        {
            base.FinalizeChoice();

            if (Choice is UIWeaponChoiceScript weaponChoiceScript)
            {
                if (weaponChoiceScript.Weapon == WeaponsSystem.Instance.CurrentWeapon)
                {
                    return;
                }

                WeaponsSystem.Instance.SetWeapon(weaponChoiceScript.Weapon);
            }
        }
    }
}

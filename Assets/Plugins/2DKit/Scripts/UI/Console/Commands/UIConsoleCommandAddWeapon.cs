using System;
using System.Linq;
using System.Text;
using Kit.Weapons;
using UnityEngine;

namespace Kit.UI.Commands
{
    [System.Serializable]
    [CreateAssetMenu(menuName = "Kit/Console Commands/AddWeapon")]
    public class UIConsoleCommandAddWeapon : UIConsoleCommand
    {
        public override string GetName()
        {
            return "addweapon";
        }

        public override string GetQuickInfo()
        {
            return "addWeapon [weapon name] [amount]";
        }

        public override string GetHelp()
        {
            StringBuilder stringBuilder = new StringBuilder();

            stringBuilder.AppendLine("A command to add weapons to your weaponary. Possible ways to use are: ");
            stringBuilder.AppendLine("addWeapon [weapon name]");
            stringBuilder.AppendLine("addWeapon [weapon name] [amount]");

            stringBuilder.AppendLine("Available weapons: ");

            if (WeaponsSystem.Instance == null)
            {
                stringBuilder.AppendLine("Error! WeaponsSystem is null. Add it to the scene!");
                return stringBuilder.ToString();
            }

            foreach (Weapon weapon in WeaponsSystem.Instance.AllWeapons)
            {
                stringBuilder.Append($"{weapon.WeaponName}\t");
            }

            return stringBuilder.ToString();
        }

        public override string Action(string[] parameters)
        {
            if (WeaponsSystem.Instance == null)
            {
                return "Error! WeaponsSystem is null. Add it to the scene!";
            }

            if (parameters.Length < 1)
            {
                return "Add weapon - failed - not enough parameters";
            }

            string weaponName = parameters[0];

            Weapon weapon = null;

            foreach (Weapon weapon1 in WeaponsSystem.Instance.AllWeapons)
            {
                if (weapon1.WeaponName.ToLower().Trim() == weaponName.ToLower().Trim())
                {
                    weapon = weapon1;
                    break;
                }
            }
 
            if (weapon == null)
            {
                Weapon[] weapons = WeaponsSystem.Instance.AllWeapons.ToArray();

                string errorString = "Add weapon - weapon not found! Check the list of weapons:";

                foreach (Weapon weapon1 in weapons)
                {
                    errorString += "\n" + weapon1.WeaponName;
                }

                return errorString;
            }

            int amount = 1;

            if (parameters.Length > 1)
            {
                try
                {
                    amount = int.Parse(parameters[1]);
                }
                catch (Exception e)
                {
                    return "Add weapon - amount must be a number!";
                }
            }

            WeaponsSystem.Instance.TryAddWeapon(weapon, amount);
            return $"Add weapon - successful - added {amount} {weapon.WeaponName}";
        }
    }
}

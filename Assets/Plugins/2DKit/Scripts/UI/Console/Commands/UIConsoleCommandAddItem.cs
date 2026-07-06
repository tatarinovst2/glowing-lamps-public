using System;
using System.Text;
using Kit.Items;
using UnityEngine;

namespace Kit.UI.Commands
{
    [System.Serializable]
    [CreateAssetMenu(menuName = "Kit/Console Commands/AddItem")]
    public class UIConsoleCommandAddItem : UIConsoleCommand
    {
        public override string GetName()
        {
            return "additem";
        }

        public override string GetQuickInfo()
        {
            return "addItem [item name] [amount]";
        }

        public override string GetHelp()
        {
            StringBuilder stringBuilder = new StringBuilder();

            stringBuilder.AppendLine("A command to add items to your inventory. Possible ways to use are: ");
            stringBuilder.AppendLine("addItem [item name]");
            stringBuilder.AppendLine("addItem [item name] [amount]");

            stringBuilder.AppendLine("Available items: ");

            if (ItemSystem.Instance == null)
            {
                stringBuilder.AppendLine("Error! ItemSystem is null. Add it to the scene!");
                return stringBuilder.ToString();
            }

            foreach (ItemCell itemCell in ItemSystem.Instance.AllItemCells)
            {
                stringBuilder.Append($"{itemCell.Item.Name}\t");
            }

            return stringBuilder.ToString();
        }

        public override string Action(string[] parameters)
        {
            int amountOfItem = 1;
                
            if (parameters.Length > 1)
            {
                try
                {
                    amountOfItem = int.Parse(parameters[1]);
                }
                catch (Exception e)
                {
                    return "Add resource - amount must be a number!";
                }
            }

            ItemSystem.Instance.TryAddItem(parameters[0], amountOfItem);
            return $"Add item - successful - added {amountOfItem} {parameters[0]}";
        }
    }
}

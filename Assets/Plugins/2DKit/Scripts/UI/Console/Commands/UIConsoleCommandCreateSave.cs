using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Kit.Saving;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Kit.UI.Commands
{
    [System.Serializable]
    [CreateAssetMenu(menuName = "Kit/Console Commands/CreateSave")]
    public class UIConsoleCommandCreateSave : UIConsoleCommand
    {
        public override string GetName()
        {
            return "createsave";
        }

        public override string GetQuickInfo()
        {
            return "createSave [save slot]";
        }

        public override string GetHelp()
        {
            StringBuilder stringBuilder = new StringBuilder();

            stringBuilder.AppendLine("A command to create a save in a particular save slot. Possible ways to use are: ");
            stringBuilder.AppendLine("createSave [save slot]");

            stringBuilder.AppendLine("Available save slots: ");

            for (int i = 1; i < 9; i++)
            {
                stringBuilder.AppendLine(SaveSystem.GetSaveContext(i));
            }

            return stringBuilder.ToString();
        }

        public override string Action(string[] parameters)
        {
            if (parameters.Length != 1)
            {
                return "Load save - failed - not enough or too many parameters";
            }

            int slot;

            try
            {
                slot = int.Parse(parameters[0]);
            }
            catch (Exception e)
            {
                return "Slot must be a number!";
            }

            SaveSystem.CreateSave(slot);

            return "CreateSave - success - Save was created!";
        }
    }
}

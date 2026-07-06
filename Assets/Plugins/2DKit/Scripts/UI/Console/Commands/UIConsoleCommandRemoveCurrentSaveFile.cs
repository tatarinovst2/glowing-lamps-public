using System.Text;
using Kit.Saving;
using UnityEngine;

namespace Kit.UI.Commands
{
    [System.Serializable]
    [CreateAssetMenu(menuName = "Kit/Console Commands/RemoveCurrentSaveFile")]
    public class UIConsoleCommandRemoveCurrentSaveFile : UIConsoleCommand
    {
        public override string GetName()
        {
            return "removecurrentsavefile";
        }

        public override string GetQuickInfo()
        {
            return "removeCurrentSaveFile";
        }

        public override string GetHelp()
        {
            StringBuilder stringBuilder = new StringBuilder();

            stringBuilder.AppendLine("A command to remove the current save file. When the game will restart, it will load the default scene.");

            return stringBuilder.ToString();
        }

        public override string Action(string[] parameters)
        {
            SaveSystem.SavePrefs.DeleteFile();
            return "Remove current saves file - successful - may require restart";
        }
    }
}

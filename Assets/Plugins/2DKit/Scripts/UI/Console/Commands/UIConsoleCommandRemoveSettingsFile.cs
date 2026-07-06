using System.Text;
using Kit.Settings;
using UnityEngine;

namespace Kit.UI.Commands
{
    [System.Serializable]
    [CreateAssetMenu(menuName = "Kit/Console Commands/RemoveCurrentSettingsFile")]
    public class UIConsoleCommandRemoveCurrentSettingsFile : UIConsoleCommand
    {
        public override string GetName()
        {
            return "removesettingsfile";
        }

        public override string GetQuickInfo()
        {
            return "removeSettingsFile";
        }

        public override string GetHelp()
        {
            StringBuilder stringBuilder = new StringBuilder();

            stringBuilder.AppendLine("A command to remove the current settings file. This will set the settings to defaults.");

            return stringBuilder.ToString();
        }

        public override string Action(string[] parameters)
        {
            SettingsScript.Instance.SettingsCustomPrefs.DeleteFile();
            return "Remove settings file - successful - may require restart";
        }
    }
}

using System.Text;
using Kit.Settings;
using UnityEngine;

namespace Kit.UI.Commands
{
    [System.Serializable]
    [CreateAssetMenu(menuName = "Kit/Console Commands/ResetSettings")]
    public class UIConsoleCommandResetSettings : UIConsoleCommand
    {
        public override string GetName()
        {
            return "resetsettings";
        }

        public override string GetQuickInfo()
        {
            return "resetSettings";
        }

        public override string GetHelp()
        {
            StringBuilder stringBuilder = new StringBuilder();

            stringBuilder.AppendLine("A command to reset the settings to defaults.");

            return stringBuilder.ToString();
        }

        public override string Action(string[] parameters)
        {
            SettingsScript.Instance.ResetAndFlush();
            return "Reset settings - successful!";
        }
    }
}

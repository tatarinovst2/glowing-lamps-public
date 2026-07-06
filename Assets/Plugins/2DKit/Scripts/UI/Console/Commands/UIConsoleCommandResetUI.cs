using System.Text;
using UnityEngine;

namespace Kit.UI.Commands
{
    [System.Serializable]
    [CreateAssetMenu(menuName = "Kit/Console Commands/ResetUI")]
    public class UIConsoleCommandResetUI : UIConsoleCommand
    {
        public override string GetName()
        {
            return "resetui";
        }

        public override string GetQuickInfo()
        {
            return "resetUI";
        }

        public override string GetHelp()
        {
            StringBuilder stringBuilder = new StringBuilder();

            stringBuilder.AppendLine("A command to set UI to defaults. It will turn off any overlay.");

            return stringBuilder.ToString();
        }

        public override string Action(string[] parameters)
        {
            UIScript.Instance.ResetUIModes();
            return "ResetUI - successful!";
        }
    }
}

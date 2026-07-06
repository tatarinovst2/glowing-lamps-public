using UnityEngine;

namespace Kit.UI.Commands
{
    [System.Serializable]
    [CreateAssetMenu(menuName = "Kit/Console Commands/Help")]
    public class UIConsoleCommandHelp: UIConsoleCommand
    {
        public override string GetName()
        {
            return "help";
        }

        public override string GetQuickInfo()
        {
            return "help or help [command name]";
        }

        public override string GetHelp()
        {
            return "A command to show available commands and information about them.";
        }

        public override string Action(string[] parameters)
        {
            if (parameters.Length == 0)
            {
                return UIConsoleScript.Instance.GetHelpString();
            }

            string commandName = parameters[0];

            foreach (UIConsoleCommand command in UIConsoleScript.Instance.UIConsoleCommands)
            {
                if (string.Equals(command.GetName(), commandName, System.StringComparison.CurrentCultureIgnoreCase))
                {
                    return command.GetHelp();
                }
            }

            return "Command not found! Type 'help' to see available commands.";
        }
    }
}

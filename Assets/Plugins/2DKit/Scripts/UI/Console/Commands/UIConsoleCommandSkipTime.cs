using System.Text;
using Kit.Utility;
using UnityEngine;

namespace Kit.UI.Commands
{
    [System.Serializable]
    [CreateAssetMenu(menuName = "Kit/Console Commands/SkipTime")]
    public class UIConsoleCommandSkipTime : UIConsoleCommand
    {
        public override string GetName()
        {
            return "skiptime";
        }

        public override string GetQuickInfo()
        {
            return "skipTime [seconds] | [minutes]m";
        }

        public override string GetHelp()
        {
            StringBuilder stringBuilder = new StringBuilder();

            stringBuilder.AppendLine("A command to skip time in the game. Possible ways to use are: ");
            stringBuilder.AppendLine("skipTime [seconds]");
            stringBuilder.AppendLine("skipTime [minutes]m");

            return stringBuilder.ToString();
        }

        public override string Action(string[] parameters)
        {
            if (parameters.Length != 1)
            {
                return "Skip time - error - Not enough or too many parameters!";
            }

            float timeToSkip;

            try
            {
                if (parameters[0].Contains("m"))
                {
                    timeToSkip = float.Parse(parameters[0].Replace("m", "")) * 60;
                }
                else
                {
                    timeToSkip = float.Parse(parameters[0]);
                }
            }
            catch (System.Exception e)
            {
                return "Skip time - error - Time must be a number!";
            }

            TimeScalerScript.Instance.SkipTime(timeToSkip);

            return "Skip time - successful";
        }
    }
}

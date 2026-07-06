using System.Text;
using Kit.Saving.PersistantVariables;
using UnityEngine;

namespace Kit.UI.Commands
{
    [System.Serializable]
    [CreateAssetMenu(menuName="Kit/Console Commands/SetPersistentVariable")]
    public class UIConsoleCommandSetVariable : UIConsoleCommand
    {
        public override string GetName()
        {
            return "setvariable";
        }

        public override string GetQuickInfo()
        {
            return "setVariable";
        }

        public override string GetHelp()
        {
            StringBuilder stringBuilder = new StringBuilder();

            stringBuilder.AppendLine("Common variables:");

            foreach (PersistantVariable variable in PersistantVariablesScript.Instance.CommonVariables)
            {
                if (variable.VariableClass == PersistantVariableClass.Bool)
                {
                    stringBuilder.AppendLine($"{variable.VariableName} - {variable.BoolValue}");
                }
                else if (variable.VariableClass == PersistantVariableClass.Int)
                {
                    stringBuilder.AppendLine($"{variable.VariableName} - {variable.IntValue}");
                }
                else if (variable.VariableClass == PersistantVariableClass.Float)
                {
                    stringBuilder.AppendLine($"{variable.VariableName} - {variable.FloatValue}");
                }
            }

            stringBuilder.AppendLine("Scene variables:");

            foreach (PersistantVariable variable in PersistantVariablesScript.Instance.SceneVariables)
            {
                if (variable.VariableClass == PersistantVariableClass.Bool)
                {
                    stringBuilder.AppendLine($"{variable.VariableName} - {variable.BoolValue}");
                }
                else if (variable.VariableClass == PersistantVariableClass.Int)
                {
                    stringBuilder.AppendLine($"{variable.VariableName} - {variable.IntValue}");
                }
                else if (variable.VariableClass == PersistantVariableClass.Float)
                {
                    stringBuilder.AppendLine($"{variable.VariableName} - {variable.FloatValue}");
                }
            }

            stringBuilder.AppendLine(
                "A command to set variables persistent between scenes. Variables can be either bool, int or float");

            return stringBuilder.ToString();
        }

        public override string Action(string[] parameters)
        {
            if (parameters.Length < 2)
            {
                return "Set saved variable - failed - not enough parameters";
            }

            string valueString = parameters[1].ToLower();

            if (valueString == "true" || valueString == "false")
            {
                bool value = valueString == "true";
                PersistantVariablesScript.Instance.SetVariable(parameters[0], value);
            }
            else if (int.TryParse(valueString, out int intValue))
            {
                PersistantVariablesScript.Instance.SetVariable(parameters[0], intValue);
            }
            else if (float.TryParse(valueString, out float floatValue))
            {
                PersistantVariablesScript.Instance.SetVariable(parameters[0], floatValue);
            }
            else
            {
                return "Set saved variable - failed - value is not a valid bool, int or float";
            }

            return "SetPersistentVariable - success!";
        }
    }
}

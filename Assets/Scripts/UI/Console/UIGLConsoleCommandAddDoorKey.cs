using System;
using System.Text;
using Kit.UI.Commands;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(menuName = "GL/Console Commands/AddDoorKey")]
public class UIGLConsoleCommandAddDoorKey : UIConsoleCommand
{
    public override string GetName()
    {
        return "adddoorkey";
    }

    public override string GetQuickInfo()
    {
        return "addDoorKey [door key tag]";
    }

    public override string GetHelp()
    {
        StringBuilder stringBuilder = new StringBuilder();

        stringBuilder.AppendLine("A command to add a door key to your inventory. Available door key tags: ");

        for (int i = 0; i < MainScript.Instance.DoorKeyScripts.Count; i++)
        {
            stringBuilder.Append($"Tag: {MainScript.Instance.DoorKeyScripts[i].DoorKeyTag}\t" +
                                 $"Name: {MainScript.Instance.DoorKeyScripts[i].DoorKey?.DoorKeyName ?? "Missing"}\t" +
                                 $"Description: {MainScript.Instance.DoorKeyScripts[i].DoorKey?.TextData.StringForCurrentLanguage() ?? "Missing"}\t" +
                                 $"Is taken: {MainScript.Instance.DoorKeyScripts[i].IsTaken}\n");
        }

        return stringBuilder.ToString();
    }

    public override string Action(string[] parameters)
    {
        if (parameters.Length != 1)
        {
            return "Add door key - you must specify a door key tag!";
        }

        string doorKeyTag = parameters[0];

        for (int i = 0; i < MainScript.Instance.DoorKeyScripts.Count; i++)
        {
            DoorKeyScript doorKeyScript = MainScript.Instance.DoorKeyScripts[i];

            if (string.Equals(doorKeyScript.DoorKeyTag.ToString(), doorKeyTag, StringComparison.CurrentCultureIgnoreCase))
            {
                if (MainScript.Instance.DoorKeyScripts[i].TryTake())
                {
                    return "Add door key - successful!";
                }

                return "Add door key - door key already taken!";
            }
        }

        return "Add door key - door key tag not found!";
    }
}

using System;
using System.Text;
using Kit.UI.Commands;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(menuName = "GL/Console Commands/Despawn")]
public class UIGLConsoleCommandDespawn : UIConsoleCommand
{
    public override string GetName()
    {
        return "despawn";
    }

    public override string GetQuickInfo()
    {
        return "despawn [bot index]";
    }

    public override string GetHelp()
    {
        StringBuilder stringBuilder = new StringBuilder();

        stringBuilder.AppendLine("Despawns a bot with the specified index.");
        stringBuilder.AppendLine("Usage:");
        stringBuilder.AppendLine("  despawn [bot index]    - Despawns the bot at the given index.");

        return stringBuilder.ToString();
    }

    public override string Action(string[] parameters)
    {
        if (parameters.Length != 1)
        {
            return "Despawn command requires exactly one parameter: despawn [bot index].";
        }

        if (!int.TryParse(parameters[0], out int index))
        {
            return "Invalid parameter. Please provide a valid integer for the bot index.";
        }

        BotScript botScript = UsefulFunctions.BotScriptWithTag(index);

        if (botScript == null)
        {
            return $"Bot with index {index} not found.";
        }

        Vector2 despawnPosition = new Vector2(30f, 50.85f); // Consider making this configurable
        botScript.Despawn(despawnPosition);

        return $"Bot with index {index} has been despawned.";
    }
}

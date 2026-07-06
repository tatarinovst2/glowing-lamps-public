using System;
using System.Text;
using Backgammon;
using Kit.UI;
using Kit.UI.Commands;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(menuName = "GL/Console Commands/Backgammon")]
public class UIGLConsoleCommandBackgammon : UIConsoleCommand
{
    public override string GetName()
    {
        return "backgammon";
    }

    public override string GetQuickInfo()
    {
        return "backgammon [win/lose]";
    }

    public override string GetHelp()
    {
        StringBuilder stringBuilder = new StringBuilder();

        stringBuilder.AppendLine("Controls the Backgammon game mode.");
        stringBuilder.AppendLine("Usage:");
        stringBuilder.AppendLine("  backgammon            - Activates a new Backgammon game.");
        stringBuilder.AppendLine("  backgammon win        - Forces the player to win the current game.");
        stringBuilder.AppendLine("  backgammon lose       - Forces the computer to win the current game.");

        return stringBuilder.ToString();
    }

    public override string Action(string[] parameters)
    {
        if (parameters.Length == 0)
        {
            UIConsoleScript.Instance.Quit();
            BackgammonSystem.Instance.NewGame(null);
            return "Backgammon activated";
        }
        else if (parameters.Length == 1)
        {
            // Handle subcommands: win or lose
            UIBackgammonModeScript backgammonMode = null;

            foreach (UIModeScript uiModeScript in UIScript.Instance.CurrentUIModeScripts)
            {
                if (uiModeScript is UIBackgammonModeScript uiBackgammonModeScript)
                {
                    backgammonMode = uiBackgammonModeScript;
                    break;
                }
            }

            if (backgammonMode == null)
            {
                return "Backgammon not activated";
            }

            string subCommand = parameters[0].ToLower();

            switch (subCommand)
            {
                case "win":
                    backgammonMode.UIBackgammonScript.ForceGameEnd(BackgammonPlayer.Player);
                    return "Backgammon game forced to win for the player.";

                case "lose":
                    backgammonMode.UIBackgammonScript.ForceGameEnd(BackgammonPlayer.Computer);
                    return "Backgammon game forced to lose for the player.";

                default:
                    return "Invalid parameter. Use 'win' or 'lose'.";
            }
        }
        else
        {
            return "Invalid number of parameters. Use 'backgammon' or 'backgammon [win/lose]'.";
        }
    }
}

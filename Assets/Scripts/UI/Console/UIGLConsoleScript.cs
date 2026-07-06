using Backgammon;
using Kit.UI;
using UnityEngine;

public class UIGLConsoleScript : UIConsoleScript
{
    protected override void Action(string[] parameters)
    {
        if (parameters.Length > 0 && parameters[0] == "stoptrain")
        {
            TrainController.Instance.enabled = false;
            OutputToConsole("Train stopped");
            return;
        }

        base.Action(parameters);
    }
}

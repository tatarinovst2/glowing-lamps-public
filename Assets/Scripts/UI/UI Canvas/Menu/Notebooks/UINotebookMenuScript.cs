using Kit.UI;
using UnityEngine;

public class UINotebookMenuScript : UIButtonPresenterListScript
{
    public delegate void OnNotebookTabChosen(string tabName);
    public OnNotebookTabChosen OnNotebookTabChosenEvent;

    protected override void Action(string buttonName)
    {
        base.Action(buttonName);

        OnNotebookTabChosenEvent?.Invoke(buttonName);
    }

    protected override void OnEnable()
    {
        // No _chosenElementNumber setting
    }

    public override void Quit()
    {
        return; // can't quit
    }
}

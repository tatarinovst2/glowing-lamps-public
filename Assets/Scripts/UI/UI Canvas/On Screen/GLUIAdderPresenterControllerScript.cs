using Kit.UI;
using UnityEngine;

public class GLUIAdderPresenterControllerScript : UIAdderPresenterControllerScript
{
    private static GLUIAdderPresenterControllerScript _instance;
    public new static GLUIAdderPresenterControllerScript Instance => _instance;

    protected override void Awake()
    {
        _instance = this;

        base.Awake();
    }

    public void ShowDoorKey(DoorKey doorKey, float timeToShow = 4f)
    {
        foreach (var uiAdderPresenterScript in Presenters)
        {
            if (uiAdderPresenterScript.AdderPresenterable != doorKey as IAdderPresenterable)
            {
                continue;
            }

            UIFromStackRemovalScript fromStackRemovalScript =
                uiAdderPresenterScript.GetComponent<UIFromStackRemovalScript>();

            if (fromStackRemovalScript)
            {
                fromStackRemovalScript.SetTimeToShow(timeToShow);
            }

            return;
        }

        // Create

        GameObject resourcePresenter = UICanvasScript.CreateElement("UI/Presenters/DoorKey Presenter");

        UIAdderPresenterScript newUIAdderPresenterScript =
            resourcePresenter.GetComponent<UIAdderPresenterScript>();

        newUIAdderPresenterScript.SetVariables(doorKey,
            showAmount: false, currentAmount: 1,
            currentChange: 0);

        UIFromStackRemovalScript uiFromStackRemovalScript =
            resourcePresenter.GetComponent<UIFromStackRemovalScript>();

        if (uiFromStackRemovalScript)
        {
            uiFromStackRemovalScript.SetTimeToShow(timeToShow);
        }

        AddPresenter(newUIAdderPresenterScript);
    }

    public void ShowArtifact(Artifact artifact, float timeToShow = 4f)
    {
        foreach (var uiAdderPresenterScript in Presenters)
        {
            if (uiAdderPresenterScript.AdderPresenterable != artifact as IAdderPresenterable)
            {
                continue;
            }

            UIFromStackRemovalScript fromStackRemovalScript =
                uiAdderPresenterScript.GetComponent<UIFromStackRemovalScript>();

            if (fromStackRemovalScript)
            {
                fromStackRemovalScript.SetTimeToShow(timeToShow);
            }

            return;
        }

        // Create

        GameObject resourcePresenter = UICanvasScript.CreateElement("UI/Presenters/Artifact Presenter");

        UIAdderPresenterScript newUIAdderPresenterScript =
            resourcePresenter.GetComponent<UIAdderPresenterScript>();

        newUIAdderPresenterScript.SetVariables(artifact,
            showAmount: false, currentAmount: 1,
            currentChange: 0);

        UIFromStackRemovalScript uiFromStackRemovalScript =
            resourcePresenter.GetComponent<UIFromStackRemovalScript>();

        if (uiFromStackRemovalScript)
        {
            uiFromStackRemovalScript.SetTimeToShow(timeToShow);
        }

        AddPresenter(newUIAdderPresenterScript);
    }

    protected override void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }

        base.OnDestroy();
    }
}

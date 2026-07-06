using System;
using UnityEngine;
using Kit.Controls;
using Kit.UI;

public class UINotebookModeScript : UIModeScript
{
    [SerializeField]
    private UINotebookScript _uiNotebookScript;

    private void Awake()
    {
        UINotebookScript.OnNotebookQuitEvent += Deactivate;
    }

    private void OnDestroy()
    {
        UINotebookScript.OnNotebookQuitEvent -= Deactivate;
    }

    private void Deactivate()
    {
        UIScript.Instance.DeactivateUIMode(this);
    }

    public override void OnActivate()
    {
        _uiNotebookScript.SetActive(true);
    }

    public override void OnDeactivate()
    {
        _uiNotebookScript.SetActive(false);
    }

    public override void OnCache()
    {
        _uiNotebookScript.enabled = false;
    }

    public override void OnUseCached()
    {
        _uiNotebookScript.enabled = true;
    }

    private void Update()
    {
        if (UIScript.Instance.CurrentUIModeScript != null &&
            UIScript.Instance.CurrentUIModeScript != this) //  && UIScript.Instance.CurrentUIModeScript is UIReaderModeScript
        {
            return;
        }

        if (ControlsScript.UIControls.BindWithName("Journal").Down)
        {
            if (UIScript.Instance.CurrentUIModeScript != this)
            {
                UIScript.Instance.ActivateUIMode(this);
            }
            else if (ControllerLayoutScript.ControllerLayout == ControllerLayout.KeyboardAndMouse)
            {
                UIScript.Instance.DeactivateUIMode(this);
            }
        }
    }
}

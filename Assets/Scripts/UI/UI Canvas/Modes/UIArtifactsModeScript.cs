using Kit.Controls;
using Kit.UI;
using UnityEngine;
using UnityEngine.Serialization;

public class UIArtifactsModeScript : UIModeScript
{
    [SerializeField]
    private UIArtifactsScript _uiArtifactsScript;

    private Bind _artifactsBind;

    private void Awake()
    {
        UIArtifactsScript.OnArtifactsQuitEvent += Deactivate;
    }

    private void Start()
    {
        _artifactsBind = ControlsScript.UIControls.BindWithName("Artifacts");

        if (_artifactsBind == null)
        {
            Debug.LogError("UIArtifactsModeScript - Start() - Artifacts bind not found");
        }
    }

    private void OnDestroy()
    {
        UIArtifactsScript.OnArtifactsQuitEvent -= Deactivate;
    }

    private void Deactivate()
    {
        UIScript.Instance.DeactivateUIMode(this);
    }

    public override void OnActivate()
    {
        _uiArtifactsScript.gameObject.SetActive(true);
    }

    public override void OnDeactivate()
    {
        _uiArtifactsScript.gameObject.SetActive(false);
    }

    public override void OnCache()
    {
        _uiArtifactsScript.enabled = false;
    }

    public override void OnUseCached()
    {
        _uiArtifactsScript.enabled = true;
    }

    private void Update()
    {
        if (UIScript.Instance.CurrentUIModeScript != null &&
            UIScript.Instance.CurrentUIModeScript != this)
        {
            return;
        }

        if (_artifactsBind.Down)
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

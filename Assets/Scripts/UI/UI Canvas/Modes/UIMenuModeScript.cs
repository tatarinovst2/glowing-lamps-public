using System;
using System.Linq;
using Kit.Controls;
using UnityEngine;
using Kit.UI;

public class UIMenuModeScript : UIModeScript
{
    [SerializeField]
    private UIMenuListScript _uiMenuListScript;

    [SerializeField]
    private UIMenuModeScript[] _notCachableForTheseModes = Array.Empty<UIMenuModeScript>();

    private Bind _pauseMenuBind;

    private void Awake()
    {
        UIMenuListScript.OnMenuQuitEvent += Deactivate;
    }

    private void Start()
    {
        _pauseMenuBind = ControlsScript.UIControls.BindWithName("Pause Menu");

        if (_pauseMenuBind == null)
        {
            Debug.LogError("UIMenuModeScript - Start() - Pause Menu bind not found");
        }
    }

    private void OnDestroy()
    {
        UIMenuListScript.OnMenuQuitEvent -= Deactivate;
    }

    private void Deactivate()
    {
        UIScript.Instance.DeactivateUIMode(this);
    }

    public override void OnActivate()
    {
        _uiMenuListScript.gameObject.SetActive(true);
    }

    public override void OnDeactivate()
    {
        _uiMenuListScript.gameObject.SetActive(false);
    }

    public override void OnCache()
    {
        _uiMenuListScript.gameObject.SetActive(false);
    }

    public override void OnUseCached()
    {
        _uiMenuListScript.gameObject.SetActive(true);
    }

    private void Update()
    {
        if (_pauseMenuBind.Down)
        {
            if (UIScript.Instance.CurrentUIModeScript == null &&
                _notCachableForTheseModes.Contains(UIScript.Instance.CurrentUIModeScript) == false)
            {
                UIScript.Instance.ActivateUIMode(this);
            }
        }
    }
}

using System;
using Kit.Controls;
using Kit.UI;
using UnityEngine;

public class UITelephoneModeScript : UIModeScript
{
    [SerializeField]
    private UITelephoneScript _uiTelephoneScript;
    [SerializeField]
    private bool _available = true;

    private Bind _telephoneBind;

    private void Awake()
    {
        UITelephoneScript.OnTelephoneQuitEvent += Deactivate;
    }

    private void Start()
    {
        _telephoneBind = ControlsScript.UIControls.BindWithName("Telephone");

        if (_telephoneBind == null)
        {
            Debug.LogError("UITelephoneModeScript - Start() - Telephone bind not found");
        }
    }

    private void OnDestroy()
    {
        UITelephoneScript.OnTelephoneQuitEvent -= Deactivate;
    }

    private void Deactivate()
    {
        UIScript.Instance.DeactivateUIMode(this);
    }

    public override void OnActivate()
    {
        _uiTelephoneScript.gameObject.SetActive(true);
    }

    public override void OnDeactivate()
    {
        _uiTelephoneScript.gameObject.SetActive(false);
    }

    public override void OnCache()
    {
        _uiTelephoneScript.enabled = false;
    }

    public override void OnUseCached()
    {
        _uiTelephoneScript.enabled = true;
    }

    private void Update()
    {
        if (UIScript.Instance.CurrentUIModeScript != null &&
            UIScript.Instance.CurrentUIModeScript != this)
        {
            return;
        }

        if (_telephoneBind.Down)
        {
            if (UIScript.Instance.CurrentUIModeScript != this)
            {
                if (_available == false)
                {
                    return;
                }

                UIScript.Instance.ActivateUIMode(this);
            }
            else if (ControllerLayoutScript.ControllerLayout == ControllerLayout.KeyboardAndMouse)
            {
                UIScript.Instance.DeactivateUIMode(this);
            }
        }
    }
}

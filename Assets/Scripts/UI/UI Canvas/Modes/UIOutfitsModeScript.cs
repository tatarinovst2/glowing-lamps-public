using System;
using Kit.Controls;
using Kit.UI;
using UnityEngine;

public class UIOutfitsModeScript : UIModeScript
{
    [SerializeField]
    private UIOutfitsScript _uiOutfitsScript;

    private Bind _outfitsBind;

    private void Awake()
    {
        UIOutfitsScript.OnOutfitsQuitEvent += Deactivate;
    }

    private void Start()
    {
        _outfitsBind = ControlsScript.UIControls.BindWithName("Outfits");

        if (_outfitsBind == null)
        {
            Debug.LogError("UIOutfitsModeScript - Start() - Outfits bind not found");
        }
    }

    private void OnDestroy()
    {
        UIOutfitsScript.OnOutfitsQuitEvent -= Deactivate;
    }

    private void Deactivate()
    {
        UIScript.Instance.DeactivateUIMode(this);
    }

    public override void OnActivate()
    {
        _uiOutfitsScript.gameObject.SetActive(true);
    }

    public override void OnDeactivate()
    {
        _uiOutfitsScript.gameObject.SetActive(false);
    }

    public override void OnCache()
    {
        _uiOutfitsScript.enabled = false;
    }

    public override void OnUseCached()
    {
        _uiOutfitsScript.enabled = true;
    }

    private void Update()
    {
        if (UIScript.Instance.CurrentUIModeScript != null &&
            UIScript.Instance.CurrentUIModeScript != this)
        {
            return;
        }

        if (_outfitsBind.Down)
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

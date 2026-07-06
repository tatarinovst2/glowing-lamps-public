using System;
using UnityEngine;
using Kit.UI;

public class UISaveMenuModeScript : UIModeScript
{
    private void Awake()
    {
        SavePointScript.OnSavePointOpenEvent += Activate;
    }
    
    private void OnDestroy()
    {
        SavePointScript.OnSavePointOpenEvent -= Activate;
    }

    private void Activate()
    {
        UIScript.Instance.ActivateUIMode(this);
        GameObject loadMenuObject = UICanvasScript.CreateElement("UI/Menus/SaveAndLoadMenu", zPosition: 5f);
        loadMenuObject.GetComponent<UISaveAndLoadMenuScript>().UISaveAndLoadMenuType = UISaveAndLoadMenuType.Save;
    }

    public override void OnActivate()
    {
        
    }

    public override void OnDeactivate()
    {
        
    }

    public override void OnCache()
    {
        
    }

    public override void OnUseCached()
    {
        
    }
}
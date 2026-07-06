using System;
using Kit.Controls;
using Kit.UI;
using UnityEngine;
using UnityEngine.Serialization;

public class UISafeBreakingModeScript : UIModeScript
{
    [SerializeField]
    private GameObject _safeBreaking;
    [SerializeField]
    private UISafeBreakingScript _uiSafeBreakingScript;
    public UISafeBreakingScript UISafeBreakingScript => _uiSafeBreakingScript;

    public override void OnActivate()
    {
        _safeBreaking.SetActive(true);
    }

    public override void OnDeactivate()
    {
        _safeBreaking.SetActive(false);
    }

    public override void OnCache()
    {
        
    }

    public override void OnUseCached()
    {
        
    }
}

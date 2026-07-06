using Backgammon;
using Kit.UI;
using UnityEngine;

public class UIBackgammonModeScript : UIModeScript
{
    [SerializeField]
    private GameObject _backgammon;
    [SerializeField]
    private UIBackgammonScript _uiBackgammonScript;
    public UIBackgammonScript UIBackgammonScript => _uiBackgammonScript;

    public override void OnActivate()
    {
        _backgammon.SetActive(true);
    }

    public override void OnDeactivate()
    {
        _backgammon.SetActive(false);
    }

    public override void OnCache()
    {
        
    }

    public override void OnUseCached()
    {
        
    }
}

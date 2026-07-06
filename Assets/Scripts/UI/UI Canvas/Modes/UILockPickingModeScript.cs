using Kit.UI;
using UnityEngine;

public class UILockPickingModeScript : UIModeScript
{
    [SerializeField]
    private UILockPickingScript _uiLockPickingScript;

    public override void OnActivate()
    {
        _uiLockPickingScript.gameObject.SetActive(true);
    }

    public override void OnDeactivate()
    {
        _uiLockPickingScript.gameObject.SetActive(false);
    }

    public override void OnCache()
    {

    }

    public override void OnUseCached()
    {

    }
}

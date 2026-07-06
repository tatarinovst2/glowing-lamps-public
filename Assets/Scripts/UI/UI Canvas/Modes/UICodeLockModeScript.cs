using Kit.UI;
using UnityEngine;

public class UICodeLockModeScript : UIModeScript
{
    [SerializeField]
    private UICodeLockScript _uiCodeLockScript;

    private void Awake()
    {
        UICodeLockScript.OnTelephoneQuitEvent += Deactivate;
    }

    private void OnDestroy()
    {
        UICodeLockScript.OnTelephoneQuitEvent -= Deactivate;
    }

    private void Deactivate()
    {
        UIScript.Instance.DeactivateUIMode(this);
    }

    public void Activate(int code, ICodeable codeable)
    {
        _uiCodeLockScript.Configure(code, codeable);
        UIScript.Instance.ActivateUIMode(this);
    }

    public override void OnActivate()
    {
        _uiCodeLockScript.gameObject.SetActive(true);
    }

    public override void OnDeactivate()
    {
        _uiCodeLockScript.gameObject.SetActive(false);
    }

    public override void OnCache()
    {
        _uiCodeLockScript.enabled = false;
    }

    public override void OnUseCached()
    {
        _uiCodeLockScript.enabled = true;
    }
}

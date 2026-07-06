using System.Collections;
using Kit.UI;
using TMPro;
using UnityEngine;

public class UICodeLockScript : UIButtonPresenterListScript
{
    [SerializeField]
    private int _maxCodeLength = 3;
    [SerializeField]
    private TextMeshProUGUI _codeTextMesh;
    [SerializeField]
    private AudioSource _successAudioSource;
    [SerializeField]
    private AudioSource _beepErrorAudioSource;

    private int _correctCode;
    private ICodeable _codeable;
    private bool _unlocked;

    public delegate void OnTelephoneQuit();
    public static OnTelephoneQuit OnTelephoneQuitEvent;

    public void Configure(int correctCode, ICodeable codeable)
    {
        _correctCode = correctCode;
        _codeable = codeable;
        _unlocked = false;
    }

    protected override void Action(string buttonName)
    {
        if (_unlocked)
        {
            return;
        }

        base.Action(buttonName);

        if (buttonName == "Del")
        {
            if (_codeTextMesh.text.Length > 0)
            {
                _codeTextMesh.text = _codeTextMesh.text.Substring(
                    0, _codeTextMesh.text.Length - 1);
            }
        }
        else if (buttonName == "Enter")
        {
            CheckCode();
        }
        else
        {
            _codeTextMesh.text += buttonName;

            if (_codeTextMesh.text.Length == _maxCodeLength)
            {
                CheckCode();
            }
        }
    }

    private void CheckCode()
    {
        if (_codeTextMesh.text.Length == _maxCodeLength)
        {
            int code = int.Parse(_codeTextMesh.text);

            if (code == _correctCode)
            {
                StartCoroutine(UnlockCoroutine());
            }
            else
            {
                _beepErrorAudioSource.Play();
                Clear();
            }
        }
        else
        {
            _beepErrorAudioSource.Play();
        }
    }

    private IEnumerator UnlockCoroutine()
    {
        _unlocked = true;
        _successAudioSource.Play();
        yield return new WaitForSecondsRealtime(_successAudioSource.clip.length);
        _codeable.Unlock();
        Clear();
        OnTelephoneQuitEvent?.Invoke();
    }

    public void Clear()
    {
        _unlocked = false;
        _codeTextMesh.text = "";
    }

    public override void Quit()
    {
        if (_unlocked)
        {
            return;
        }

        OnTelephoneQuitEvent?.Invoke();
    }
}

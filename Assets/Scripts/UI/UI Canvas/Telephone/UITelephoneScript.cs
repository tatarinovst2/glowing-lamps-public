using System.Collections;
using System.Collections.Generic;
using Kit.Controls;
using Kit.Dialogue;
using Kit.Lines;
using Kit.Messages;
using Kit.UI;
using TMPro;
using UnityEngine;

public class UITelephoneScript : UIButtonPresenterListScript
{
    [SerializeField]
    private Message _modeNameMessage;
    [SerializeField]
    private UITextPresenterScript _modeNameTextPresenterScript;

    [SerializeField]
    private int _maxNumberLength = 6;

    [SerializeField]
    private TextMeshProUGUI _telephoneNumberText;
    [SerializeField]
    private UITextPresenterScript _phoneBookTextPresenter;
    [SerializeField]
    private AudioSource _phoneBeepAudioSource;
    [SerializeField]
    private AudioSource _beepErrorAudioSource;

    [SerializeField]
    private Line _phoneBookLine;
    [SerializeField]
    private List<TelephoneContact> _telephoneContacts;

    public delegate void OnTelephoneQuit();
    public static OnTelephoneQuit OnTelephoneQuitEvent;

    private bool _isCalling;

    protected override void Start()
    {
        base.Start();

        if (_phoneBookTextPresenter == null)
        {
            Debug.LogError("Phone book text presenter is null");
            return;
        }

        if (_phoneBookLine == null)
        {
            Debug.LogError("Phone book line is null");
            return;
        }

        if (_modeNameTextPresenterScript != null && _modeNameMessage != null)
        {
            _modeNameTextPresenterScript.SetTextData(_modeNameMessage.TextData);
        }

        _phoneBookTextPresenter.SetTextData(_phoneBookLine.TextData);
    }

    protected override void Action(string buttonName)
    {
        base.Action(buttonName);

        if (buttonName == "Del")
        {
            if (_telephoneNumberText.text.Length > 0)
            {
                _telephoneNumberText.text = _telephoneNumberText.text.Substring(
                    0, _telephoneNumberText.text.Length - 1);
            }
        }
        else if (buttonName == "Enter")
        {
            Call();
        }
        else
        {
            if (_telephoneNumberText.text.Length >= _maxNumberLength)
            {
                _beepErrorAudioSource.Play();
                return;
            }

            _telephoneNumberText.text += buttonName;
        }
    }

    private void Call()
    {
        if (_telephoneNumberText.text.Length == 0)
        {
            _beepErrorAudioSource.Play();
            return;
        }

        foreach (TelephoneContact telephoneContact in _telephoneContacts)
        {
            if (telephoneContact.Number == _telephoneNumberText.text)
            {
                if (telephoneContact.DialogueStarter != null)
                {
                    StartCoroutine(CallingCoroutine(telephoneContact.DialogueStarter));
                }
                else if (telephoneContact.TelephoneScript != null)
                {
                    Quit();
                    telephoneContact.TelephoneScript.Ring();
                }

                return;
            }
        }

        _beepErrorAudioSource.Play();
        Debug.LogError("No contact with number " + _telephoneNumberText.text);
    }

    private IEnumerator CallingCoroutine(DialogueStarter dialogueStarter)
    {
        _isCalling = true;
        _phoneBeepAudioSource.Play();

        yield return new WaitForSecondsRealtime(1f);

        _isCalling = false;

        if (dialogueStarter.IsOutdated)
        {
            _beepErrorAudioSource.Play();
            Quit();
            yield break;
        }

        CallSystem.ExecuteRadioCallStarter(dialogueStarter);
        Quit();
    }

    protected override void Update()
    {
        if (_isCalling)
        {
            return;
        }

        base.Update();
    }

    public override void Quit()
    {
        OnTelephoneQuitEvent?.Invoke();
    }
}

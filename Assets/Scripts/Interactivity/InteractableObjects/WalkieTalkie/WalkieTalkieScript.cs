using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.Dialogue;
using Kit.UI;
using Kit.Interaction;

public class WalkieTalkieScript : GLKeyInteractableObjectScript
{
    [SerializeField]
    private GameObject _ringingEffect;
    [SerializeField]
    private AudioSource _ringingAudioSource;
    [SerializeField]
    private float _ringingPauseDuration = 1f;
    [SerializeField]
    private bool _deactivateOnAnswer = true;

    private DialogueStarter _dialogueStarter;
    private Coroutine _ringingCoroutine;

    public void Activate(string dialogueStarterName)
    {
        Activate(CallSystem.Instance.DialogueStarterWithName(dialogueStarterName));
    }

    public void Activate(DialogueStarter dialogueStarter)
    {
        gameObject.SetActive(true);

        if (_ringingAudioSource == null)
        {
            Debug.LogError("No ringing audio source assigned to the walkie talkie");
        }

        _dialogueStarter = dialogueStarter;

        if (_ringingAudioSource != null && _ringingAudioSource.clip != null)
        {
            _ringingCoroutine = StartCoroutine(RingingLoop());
        }
    }

    protected override void Action(InteractorScript interactorScript)
    {
        Answer();
    }

    private IEnumerator RingingLoop()
    {
        while (true)
        {
            _ringingAudioSource.gameObject.SetActive(true);
            _ringingAudioSource.Play();

            if (_ringingEffect != null)
            {
                _ringingEffect.SetActive(true);
            }

            yield return new WaitForSeconds(_ringingAudioSource.clip.length);

            _ringingAudioSource.Stop();
            _ringingAudioSource.gameObject.SetActive(false);

            if (_ringingEffect != null)
            {
                _ringingEffect.SetActive(false);
            }

            yield return new WaitForSeconds(_ringingPauseDuration);
        }
    }

    public void ForceAnswer()
    {
        Answer();
    }

    private void Answer()
    {
        if (_dialogueStarter == null)
        {
            Debug.Log("Tries to answer the call but no dialogueStarter found");
            return;
        }

        if (_ringingCoroutine != null)
        {
            StopCoroutine(_ringingCoroutine);
            _ringingCoroutine = null;
        }

        if (_ringingAudioSource == null)
        {
            Debug.LogError("No ringing audio source assigned to the walkie talkie");
        }
        else
        {
            _ringingAudioSource.Stop();
            _ringingAudioSource.gameObject.SetActive(false);
        }

        if (_ringingEffect != null)
        {
            _ringingEffect.SetActive(false);
        }

        CallSystem.ExecuteRadioCallStarter(_dialogueStarter);

        if (_deactivateOnAnswer)
        {
            gameObject.SetActive(false);
        }
    }
}

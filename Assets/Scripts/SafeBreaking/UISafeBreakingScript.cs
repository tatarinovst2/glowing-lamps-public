using System;
using Kit.Controls;
using Kit.UI;
using UnityEngine;

public enum SafeBreakingStage
{
    Disabled,
    Intro,
    Main
}

public class UISafeBreakingScript : MonoBehaviour
{
    [SerializeField]
    private UISafeBreakingIntroScript _uiSafeBreakingIntroScript;
    [SerializeField]
    private UISafeBreakingMainScript _uiSafeBreakingMainScript;
    [SerializeField]
    private AudioSource _musicAudioSource;

    private SafeBreakingStage _safeBreakingStage;
    public SafeBreakingStage SafeBreakingStage => _safeBreakingStage;

    private SafeBreakingDifficulty _difficultyFactor;

    public delegate void OnSafeBreakingOver(bool successful);
    public static OnSafeBreakingOver OnSafeBreakingOverEvent;

    private void Start()
    {
        _uiSafeBreakingIntroScript.OnIntroFinishedEvent += OnIntroFinished;
        _uiSafeBreakingMainScript.OnMainFinishedEvent += OnMainFinished;
        _uiSafeBreakingMainScript.OnGameOverEvent += OnGameOver;

        MusicLevelController.Instance.enabled = false;
    }

    private void OnDestroy()
    {
        if (_uiSafeBreakingIntroScript != null)
        {
            _uiSafeBreakingIntroScript.OnIntroFinishedEvent -= OnIntroFinished;
        }

        if (_uiSafeBreakingMainScript != null)
        {
            _uiSafeBreakingMainScript.OnMainFinishedEvent -= OnMainFinished;
            _uiSafeBreakingMainScript.OnGameOverEvent -= OnGameOver;
        }
    }

    public void NewGame(SafeBreakingDifficulty difficultyFactor)
    {
        _difficultyFactor = difficultyFactor;
        _safeBreakingStage = SafeBreakingStage.Intro;
        _uiSafeBreakingIntroScript.gameObject.SetActive(true);
        _uiSafeBreakingIntroScript.NewGame(_difficultyFactor);
        _uiSafeBreakingMainScript.gameObject.SetActive(false);
    }

    private void OnIntroFinished(bool targetReached)
    {
        if (targetReached)
        {
            _safeBreakingStage = SafeBreakingStage.Main;
            _uiSafeBreakingIntroScript.gameObject.SetActive(false);
            _uiSafeBreakingMainScript.gameObject.SetActive(true);
            _uiSafeBreakingMainScript.NewGame(_difficultyFactor);
            _musicAudioSource.Play();
        }
    }

    private void OnGameOver() // GameOver is before Finished - there is an animation and a sound
    {
        _musicAudioSource.Stop();
    }

    private void OnMainFinished(bool successful)
    {
        OnSafeBreakingOverEvent?.Invoke(successful);

        MusicLevelController.Instance.enabled = true;
    }
}

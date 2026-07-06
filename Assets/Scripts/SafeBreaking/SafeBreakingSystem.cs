using Kit.UI;
using UnityEngine;

public class SafeBreakingSystem : MonoBehaviour
{
    private static SafeBreakingSystem _instance;
    public static SafeBreakingSystem Instance => _instance;

    private SafeScript _currentSafeScript;

    private void Awake()
    {
        _instance = this;

        UISafeBreakingScript.OnSafeBreakingOverEvent += OnSafeBreakingFinished;
    }

    private void OnDestroy()
    {
        UISafeBreakingScript.OnSafeBreakingOverEvent -= OnSafeBreakingFinished;
    }

    public void ExecuteIntro(SafeBreakingDifficulty difficultyFactor, SafeScript safeScript)
    {
        _currentSafeScript = safeScript;

        UIScript.Instance.ActivateUIMode("Safe Breaking");

        UISafeBreakingModeScript safeBreakingModeScript = UIScript.Instance.CurrentUIModeScript as UISafeBreakingModeScript;

        safeBreakingModeScript.UISafeBreakingScript.NewGame(difficultyFactor);
    }

    public void OnSafeBreakingFinished(bool successful)
    {
        UIScript.Instance.DeactivateUIMode("Safe Breaking");

        if (_currentSafeScript == null)
        {
            Debug.LogError("No current safe script");
            return;
        }

        if (successful)
        {
            _currentSafeScript.SetSafeState(SafeState.Opened);
        }
        else
        {
            _currentSafeScript.SetSafeState(SafeState.Blocked);
        }

        _currentSafeScript = null;
    }
}

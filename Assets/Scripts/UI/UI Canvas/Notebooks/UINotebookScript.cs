using System;
using System.Collections;
using System.Collections.Generic;
using Kit.Localization;
using UnityEngine;
using Kit.Messages;
using Kit.UI;
using LocalizationSystem = Kit.Localization.LocalizationSystem;

public enum NotebookTab
{
    Mission,
    Goals,
    Facts,
    Map,
    Dictionary
}

public class UINotebookScript : UIReaderScript
{
    [SerializeField]
    private UINotebookMenuScript _uiNotebookMenuScript;
    private UIStack _uiNotebookMenuStack;
    [SerializeField]
    private Message _modeNameMessage;
    [SerializeField]
    private UITextPresenterScript _modeNameTextPresenterScript;
    private NotebookTab _currentNotebookTab;
    [SerializeField]
    private UIButtonScript _uiMapButtonScript;
    [SerializeField]
    private UIButtonScript _uiDictionaryButtonScript;

    public delegate void OnNotebookQuit();
    public static OnNotebookQuit OnNotebookQuitEvent;

    private void Awake()
    {
        _uiNotebookMenuScript.OnNotebookTabChosenEvent += OnNotebookTabChosen;

        _uiNotebookMenuStack = _uiNotebookMenuScript.GetComponent<UIStack>();

        if (_uiNotebookMenuStack == null)
        {
            Debug.LogError("UINotebookScript: No UIStack found on the notebook menu.");
        }
    }

    protected override void Start()
    {
        base.Start();

        if (_modeNameTextPresenterScript != null && _modeNameMessage != null)
        {
            _modeNameTextPresenterScript.SetTextData(_modeNameMessage.TextData);
        }
    }

    private void OnEnable()
    {
        UpdateTabButtonsActivity();
    }

    private void OnDestroy()
    {
        _uiNotebookMenuScript.OnNotebookTabChosenEvent -= OnNotebookTabChosen;
    }

    private void OnNotebookTabChosen(string tabName)
    {
        NotebookTab notebookTab = NotebookTab.Mission;

        switch (tabName)
        {
            case "missionButton":
                notebookTab = NotebookTab.Mission;
                break;
            case "goalsButton":
                notebookTab = NotebookTab.Goals;
                break;
            case "factsButton":
                notebookTab = NotebookTab.Facts;
                break;
            case "mapButton":
                notebookTab = NotebookTab.Map;
                break;
            case "dictionaryButton":
                notebookTab = NotebookTab.Dictionary;
                break;
        }

        if (_currentNotebookTab == notebookTab)
        {
            return;
        }

        _currentNotebookTab = notebookTab;
        SetCurrentPage(0);
        UpdateContext();
    }

    private void UpdateContext()
    {
        if (_currentNotebookTab == NotebookTab.Mission)
        {
            SetDocument(NotebookSystem.Instance.MissionDocument);
        }
        else if (_currentNotebookTab == NotebookTab.Map)
        {
            SetDocument(NotebookSystem.Instance.MapDocument);
        }
        else if (_currentNotebookTab == NotebookTab.Goals)
        {
            SetTextDatas(MessageSystem.Instance.GetMessage("goals_title").TextData,
                NotebookSystem.Instance.ReturnTextFor(NotebookSystem.Instance.GoalNotes), true);
        }
        else if (_currentNotebookTab == NotebookTab.Facts)
        {
            SetTextDatas(MessageSystem.Instance.GetMessage("facts_title").TextData,
                NotebookSystem.Instance.ReturnTextFor(NotebookSystem.Instance.FactNotes), true);
        }
        else if (_currentNotebookTab == NotebookTab.Dictionary)
        {
            SetTextDatas(MessageSystem.Instance.GetMessage("dictionary_title").TextData,
                NotebookSystem.Instance.ReturnTextFor(NotebookSystem.Instance.DictionaryNotes), true);
        }
    }

    private void UpdateTabButtonsActivity()
    {
        if (NotebookSystem.Instance.MapAvailable)
        {
            _uiMapButtonScript.gameObject.SetActive(true);
        }
        else
        {
            _uiMapButtonScript.gameObject.SetActive(false);
            _uiMapButtonScript.SetState(ButtonPresenterState.Disabled);
        }

        if (LocalizationSystem.Instance.CurrentLanguage == null ||
            LocalizationSystem.Instance.CurrentLanguage.LanguageCode == "RUS")
        {
            _uiDictionaryButtonScript.gameObject.SetActive(false);
            _uiDictionaryButtonScript.SetState(ButtonPresenterState.Disabled);
        }
        else
        {
            _uiDictionaryButtonScript.gameObject.SetActive(true);
        }
    }

    public override void SetActive(bool isActive)
    {
        if (NotebookSystem.Instance == null)
        {
            return;
        }

        if (isActive)
        {
            UpdateContext();
        }

        base.SetActive(isActive);
    }

    public override void Quit()
    {
        SetCurrentPage(0);
        OnNotebookQuitEvent?.Invoke();
    }
}

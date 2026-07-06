using System.Text;
using System.Collections.Generic;
using Kit.Documents;
using UnityEngine;
using Kit.Localization;
using Kit.Saving;

public class NotebookSystem : MonoBehaviour, ISaveable
{
    private static NotebookSystem _instance;
    public static NotebookSystem Instance => _instance;

    [SerializeField]
    private Document _missionDocument;
    public Document MissionDocument => _missionDocument;
    [SerializeField]
    private List<Note> _goalNotes = new();
    public IReadOnlyList<Note> GoalNotes => _goalNotes;
    [SerializeField]
    private List<Note> _factNotes = new();
    public IReadOnlyList<Note> FactNotes => _factNotes;
    [SerializeField]
    private Document _mapDocument;
    public Document MapDocument => _mapDocument;
    [SerializeField]
    private List<Note> _dictionaryNotes = new();
    public IReadOnlyList<Note> DictionaryNotes => _dictionaryNotes;

    private bool _mapAvailable;
    public bool MapAvailable => _mapAvailable;

    public void MakeMapAvailable()
    {
        _mapAvailable = true;
    }

    private void Awake()
    {
        _instance = this;
    }

    public Note NoteWithName(string noteName, bool ignoreCase = false)
    {
        foreach (Note note in _goalNotes)
        {
            if (note.NoteName == noteName || (ignoreCase && note.NoteName.ToLower() == noteName.ToLower()))
            {
                return note;
            }
        }

        foreach (Note note in _factNotes)
        {
            if (note.NoteName == noteName || (ignoreCase && note.NoteName.ToLower() == noteName.ToLower()))
            {
                return note;
            }
        }

        foreach (Note note in _dictionaryNotes)
        {
            if (note.NoteName == noteName || (ignoreCase && note.NoteName.ToLower() == noteName.ToLower()))
            {
                return note;
            }
        }

        Debug.LogError("Found no note with noteName: " + noteName + " in NotebookSystem");

        return null;
    }

    public TextData ReturnTextFor(IReadOnlyList<Note> notes)
    {
        if (notes.Count == 0)
        {
            return new TextData("");
        }

        List<Note> usedNotes = new List<Note>();

        foreach (Note note in notes)
        {
            if (note.IsUsed)
            {
                usedNotes.Add(note);
            }
        }

        if (usedNotes.Count == 0)
        {
            return new TextData("");
        }

        // Sort by (IsCrossedOut, BecameUsedTime)

        usedNotes.Sort((note1, note2) =>
        {
            if (note1.IsCrossedOut && note2.IsCrossedOut == false)
            {
                return 1;
            }

            if (note1.IsCrossedOut == false && note2.IsCrossedOut)
            {
                return -1;
            }

            return -note1.BecameUsedTime.CompareTo(note2.BecameUsedTime);
        });

        return ReturnPagedText(AssembleText(usedNotes));
    }

    private TextData ReturnPagedText(TextData textData)
    {
        List<string> texts = new List<string>();
        int charactersPerLine = 60;

        int linesPerPage = 20;

        string[] languageCodes = LocalizationSystem.Instance.GetLanguageCodes();

        foreach (string languageCode in languageCodes)
        {
            StringBuilder stringBuilder = new StringBuilder();

            int linesCount = 0;
            int charactersSinceNewLine = 0;

            bool shouldSplit = false;

            foreach (char character in textData.StringFor(languageCode))
            {
                if (character == '\n' && shouldSplit)
                {
                    stringBuilder.Append("<page>");
                    linesCount = 0;
                    charactersSinceNewLine = 0;
                    shouldSplit = false;
                }

                if (character == '\n' && linesCount == 0 && charactersSinceNewLine == 0)
                {
                    continue;
                }

                if (character == '\n')
                {
                    linesCount += 1;
                }
                else
                {
                    charactersSinceNewLine += 1;

                    if (charactersSinceNewLine == charactersPerLine)
                    {
                        linesCount += 1;
                        charactersSinceNewLine = 0;
                    }
                }

                stringBuilder.Append(character);

                if (linesCount == linesPerPage)
                {
                    shouldSplit = true;
                }
            }

            texts.Add(stringBuilder.ToString());
        }

        List<LocalizedText> localizedTexts = new();

        for (int i = 0; i < languageCodes.Length; i++)
        {
            localizedTexts.Add(new LocalizedText(
                LocalizationSystem.Instance.LanguagesConfig.GetLanguageByCode(languageCodes[i]), texts[i]));
        }

        return new TextData(localizedTexts.ToArray());
    }

    private TextData AssembleText(List<Note> notes)
    {
        string[] languageCodes = LocalizationSystem.Instance.GetLanguageCodes();

        List<string> texts = new List<string>();

        foreach (string languageCode in languageCodes)
        {
            StringBuilder stringBuilder = new StringBuilder();

            foreach (Note note in notes)
            {
                if (note.IsUsed)
                {
                    if (note.IsCrossedOut)
                    {
                        stringBuilder.Append("<s>");
                    }

                    stringBuilder.AppendLine(note.TextData.StringFor(languageCode));

                    if (note.IsCrossedOut)
                    {
                        stringBuilder.Append("</s>");
                    }

                    stringBuilder.AppendLine();
                }
            }

            texts.Add(stringBuilder.ToString().Trim());
        }

        List<LocalizedText> localizedTexts = new();

        for (int i = 0; i < languageCodes.Length; i++)
        {
            localizedTexts.Add(new LocalizedText(
                LocalizationSystem.Instance.LanguagesConfig.GetLanguageByCode(languageCodes[i]), texts[i]));
        }

        return new TextData(localizedTexts.ToArray());
    }

    private void OnDestroy()
    {
        _instance = null;
    }

    public void Save()
    {
        foreach (Note note in _goalNotes)
        {
            note.Save();
        }

        foreach (Note note in _factNotes)
        {
            note.Save();
        }

        foreach (Note note in _dictionaryNotes)
        {
            note.Save();
        }

        SaveSystem.SavePrefs.SetBool("NotebookSystemMapAvailable", _mapAvailable, sceneSensitive: true);
    }

    public void Load()
    {
        foreach (Note note in _goalNotes)
        {
            note.Load();
        }

        foreach (Note note in _factNotes)
        {
            note.Load();
        }

        foreach (Note note in _dictionaryNotes)
        {
            note.Load();
        }

        _mapAvailable = SaveSystem.SavePrefs.GetBool("NotebookSystemMapAvailable", sceneSensitive: true);
    }
}

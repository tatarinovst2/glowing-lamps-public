using System.Collections.Generic;
using System.Text;
using Kit.Localization;
using Kit.UI.Commands;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(menuName = "GL/Console Commands/SetNote")]
public class UIGLConsoleCommandSetNote : UIConsoleCommand
{
    public override string GetName()
    {
        return "setnote";
    }

    public override string GetQuickInfo()
    {
        return "setNote [note names ...] --isUsed [true/false] | --isCrossedOut [true/false]";
    }

    public override string GetHelp()
    {
        StringBuilder stringBuilder = new StringBuilder();

        stringBuilder.AppendLine("A command to set a note as taken or crossed out. " +
                                 "You can specify multiple note names at once, " +
                                 "but you must supply either the --isUsed or the --isCrossedOut modifier with a value of true or false.\n" +
                                 "Available note names: ");

        foreach (Note note in NotebookSystem.Instance.GoalNotes)
        {
            stringBuilder.AppendLine($"Name: {note.NoteName}\n" +
                                     $"Is used: {note.IsUsed}\t" +
                                     $"Is crossed out: {note.IsCrossedOut}");
        }

        foreach (Note note in NotebookSystem.Instance.FactNotes)
        {
            stringBuilder.AppendLine($"Name: {note.NoteName}\n" +
                                     $"Is used: {note.IsUsed}\t" +
                                     $"Is crossed out: {note.IsCrossedOut}");
        }

        if (LocalizationSystem.Instance.CurrentLanguage != null &&
            LocalizationSystem.Instance.CurrentLanguage.LanguageCode != "RUS")
        {
            foreach (Note note in NotebookSystem.Instance.DictionaryNotes)
            {
                stringBuilder.AppendLine($"Name: {note.NoteName}\n" +
                                         $"Is used: {note.IsUsed}\t" +
                                         $"Is crossed out: {note.IsCrossedOut}");
            }
        }

        return stringBuilder.ToString();
    }

    public override string Action(string[] parameters)
    {
        if (parameters.Length < 3)
        {
            return "Set note - you must specify at least one note name and a modifier with a value!";
        }

        bool? isUsed = null;
        bool? isCrossedOut = null;
        List<string> noteNames = new();

        for (int i = parameters.Length - 2; i >= 0; i--)
        {
            if (parameters[i].ToLower() == "--isUsed".ToLower())
            {
                string value = parameters[i + 1];

                if (bool.TryParse(value, out bool parsedValue))
                {
                    isUsed = parsedValue;
                }
                else
                {
                    return "Set note - invalid value for --isUsed modifier! Use true or false.";
                }
            }
            else if (parameters[i].ToLower() == "--isCrossedOut".ToLower())
            {
                string value = parameters[i + 1];

                if (bool.TryParse(value, out bool parsedValue))
                {
                    isCrossedOut = parsedValue;
                }
                else
                {
                    return "Set note - invalid value for --isCrossedOut modifier! Use true or false.";
                }
            }
            else if (parameters[i].StartsWith("--"))
            {
                return $"Set note - unknown modifier {parameters[i]}!";
            }
            else
            {
                noteNames.Add(parameters[i]);
            }
        }

        if (isUsed == null && isCrossedOut == null)
        {
            return "Set note - you must specify either the --isUsed or the --isCrossedOut modifier with a value of true or false!";
        }

        foreach (string noteName in noteNames)
        {
            Note note = NotebookSystem.Instance.NoteWithName(noteName, ignoreCase: true);

            if (note == null)
            {
                return $"Set note - note with name {noteName} not found!";
            }

            if (isUsed != null)
            {
                note.SetIsUsed(isUsed.Value);
            }

            if (isCrossedOut != null)
            {
                note.SetIsCrossedOut(isCrossedOut.Value);
            }
        }

        return "Set note - successful!";
    }
}

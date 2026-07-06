using System.Collections.Generic;
using Kit.Localization;
using UnityEngine;

public class Localize
{
    private string _lineName;
    public string LineName => _lineName;
    private TextData _textData;
    public TextData TextData => _textData;

    public Localize(List<string> data, List<string> columns, LanguagesConfig languagesConfig)
    {
        List<LocalizedText> localizedTexts = new();
        
        _lineName = data[0];
        
        for (int i = 1; i < columns.Count; i++)
        {
            if (i >= data.Count)
            {
                Debug.LogError("Localize - error - data count is less than columns count for line: " + _lineName);
                break;
            }

            if (columns[i] != "")
            {
                localizedTexts.Add(new LocalizedText(languagesConfig.GetLanguageByCode(columns[i]), data[i]));
            }
        }
        
        _textData = new TextData(localizedTexts.ToArray());
    }
}

public interface ILocalizable
{
    public void Localize(Localize localizedLine);
    public string LocalizableName { get; }
}
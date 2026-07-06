using Kit.Localization;
using UnityEngine;
using UnityEngine.Serialization;

[System.Serializable]
[CreateAssetMenu(menuName = "GL/Translation")]
public class Translation : ScriptableObject, ILocalizable
{
    [SerializeField]
    private TextData _textData;
    public TextData TextData => _textData;

    [FormerlySerializedAs("_translationItemName")] [SerializeField]
    private string _translationName;
    public string TranslationName => _translationName;

    public string LocalizableName => _translationName;

    public void Localize(TextData textData)
    {
        _textData = textData;
    }

    public void Localize(Localize localizedLine)
    {
        _textData = localizedLine.TextData;
    }
}

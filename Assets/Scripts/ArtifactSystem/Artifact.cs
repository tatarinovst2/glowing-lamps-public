using System.Collections.Generic;
using Kit.Localization;
using Kit.Saving;
using Kit.UI;
using UnityEngine;
using UnityEngine.Serialization;

[System.Serializable]
[CreateAssetMenu(menuName = "GL/Artifact")]
public class Artifact : ScriptableObject, ILocalizable, IAdderPresenterable
{
    public string LocalizableName => _artifactName;

    [SerializeField]
    private string _artifactName;
    public string ArtifactName => _artifactName;

    [SerializeField]
    private Sprite _artifactSprite;
    public Sprite ArtifactSprite => _artifactSprite;

    [SerializeField]
    private Sprite _artifactIcon;
    public Sprite ArtifactIcon => _artifactIcon;

    public Sprite AdderPresenterSprite => _artifactIcon;

    [SerializeField]
    private TextData _artifactNameTextData;
    public TextData ArtifactNameTextData => _artifactNameTextData;

    public TextData TextData => _artifactNameTextData;

    [SerializeField]
    private TextData _descriptionTextData;
    public TextData DescriptionTextData => _descriptionTextData;

    [System.NonSerialized]
    private bool _isUnlocked;
    public bool IsUnlocked => _isUnlocked;

    [System.NonSerialized]
    private bool _isEquipped;
    public bool IsEquipped => _isEquipped;

    public void Unlock()
    {
        _isUnlocked = true;
    }

    public void RemoveUnlock()
    {
        _isUnlocked = false;
        _isEquipped = false;
    }

    public void Equip()
    {
        if (_isUnlocked)
        {
            _isEquipped = true;
        }
    }

    public void Unequip()
    {
        _isEquipped = false;
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool("Artifact" + _artifactName + "IsUnlocked", _isUnlocked);
        SaveSystem.SavePrefs.SetBool("Artifact" + _artifactName + "IsEquipped", _isEquipped);
    }

    public void Load()
    {
        _isUnlocked = SaveSystem.SavePrefs.GetBool("Artifact" + _artifactName + "IsUnlocked", false);
        _isEquipped = SaveSystem.SavePrefs.GetBool("Artifact" + _artifactName + "IsEquipped", false);
    }

    public void Localize(Localize localizedLine)
    {
        Dictionary<string, List<LocalizedText>> localizedTextsByTag = new();

        foreach (LocalizedText localizedText in localizedLine.TextData.LocalizedTexts)
        {
            string text = localizedText.Text;
            string[] parts = text.Split('|');

            for (int i = 1; i < parts.Length; i += 2)  // We start at index 1 to skip possible empty text.
            {
                string tag = parts[i].Trim();
                string piece = (i + 1 < parts.Length) ? parts[i + 1].Trim() : "";

                if (!localizedTextsByTag.ContainsKey(tag))
                {
                    localizedTextsByTag[tag] = new List<LocalizedText>();
                }

                localizedTextsByTag[tag].Add(new LocalizedText(localizedText.Language, piece));
            }
        }

        if (localizedTextsByTag.ContainsKey("Name"))
        {
            _artifactNameTextData = new TextData(localizedTextsByTag["Name"].ToArray());
        }

        if (localizedTextsByTag.ContainsKey("Description"))
        {
            _descriptionTextData = new TextData(localizedTextsByTag["Description"].ToArray());
        }
    }
}

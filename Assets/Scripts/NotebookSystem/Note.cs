using UnityEngine;
using Kit.Localization;
using Kit.Saving;
using UnityEngine.Serialization;

[System.Serializable]
[CreateAssetMenu(menuName = "GL/Notes/Note")]
public class Note : ScriptableObject, ILocalizable
{
    [FormerlySerializedAs("textData")]
    [SerializeField]
    private TextData _textData;
    public TextData TextData => _textData;

    [FormerlySerializedAs("_noteItemName")]
    [FormerlySerializedAs("noteName")]
    [SerializeField]
    private string _noteName;
    public string NoteName => _noteName;

    [System.NonSerialized]
    private bool _isUsed;
    public bool IsUsed => _isUsed;

    [System.NonSerialized]
    private bool _isCrossedOut;
    public bool IsCrossedOut => _isCrossedOut;

    [System.NonSerialized]
    private float _becameUsedTime;
    public float BecameUsedTime => _becameUsedTime;

    public string LocalizableName => _noteName;

    public void Localize(Localize localizedLine)
    {
        _textData = localizedLine.TextData;
    }

    public void Use()
    {
        _isUsed = true;
        _becameUsedTime = Time.time;
    }

    public void SetIsUsed(bool isUsed)
    {
        if (isUsed && _isUsed == false)
        {
            _becameUsedTime = Time.time;
        }

        _isUsed = isUsed;
    }

    public void CrossOut()
    {
        _isCrossedOut = true;
    }

    public void SetIsCrossedOut(bool isCrossedOut)
    {
        _isCrossedOut = isCrossedOut;
    }

    public void Load()
    {
        _isUsed = SaveSystem.SavePrefs.GetBool("Note" + _noteName + "IsUsed", sceneSensitive: true);
        _isCrossedOut = SaveSystem.SavePrefs.GetBool("Note" + _noteName + "IsCrossedOut", sceneSensitive: true);
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool("Note" + _noteName + "IsUsed", _isUsed, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool("Note" + _noteName + "IsCrossedOut", _isCrossedOut, sceneSensitive: true);
    }
}

using UnityEngine;
using System;
using Kit.Localization;
using Kit.UI;

[Serializable]
[CreateAssetMenu(menuName = "GL/Door Key")]
public class DoorKey : ScriptableObject, ILocalizable, IAdderPresenterable
{
    [SerializeField]
    private string _doorKeyName;
    public string DoorKeyName => _doorKeyName;

    // Load sprite from Resources folder using path "Door Keys/Key Icon.png"
    public Sprite AdderPresenterSprite => Resources.Load<Sprite>("Door Keys/Key Icon");

    [SerializeField]
    private TextData _textData;
    public TextData TextData => _textData;

    public void Localize(Localize localizedLine)
    {
        _textData = localizedLine.TextData;
    }

    public string LocalizableName => _doorKeyName;
}

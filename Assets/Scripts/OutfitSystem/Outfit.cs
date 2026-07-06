using Kit.Localization;
using UnityEngine;
using UnityEngine.Serialization;

[System.Serializable]
[CreateAssetMenu(menuName = "GL/Outfit")]
public class Outfit : ScriptableObject, ILocalizable
{
    [FormerlySerializedAs("_outfitItemName")] [SerializeField]
    private string _outfitName;
    public string OutfitName => _outfitName;
    public string LocalizableName => _outfitName;

    [SerializeField]
    private TextData _outfitDescription;
    public TextData OutfitDescription => _outfitDescription;

    [SerializeField]
    private Sprite _sprite;
    public Sprite Sprite => _sprite;
    [SerializeField]
    private RuntimeAnimatorController _animatorController;
    public RuntimeAnimatorController AnimatorController => _animatorController;

    public void Localize(Localize localizedLine)
    {
        _outfitDescription = localizedLine.TextData;
    }
}

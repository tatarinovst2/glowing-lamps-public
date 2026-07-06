using System.Collections;
using System.Collections.Generic;
using Kit.Localization;
using UnityEngine;

public enum AbilityType
{
    RopeSlide
}

[System.Serializable]
[CreateAssetMenu(menuName = "GL/Abilities/Ability")]
public class Ability : ScriptableObject
{
    [SerializeField]
    private AbilityType _abilityType;
    public AbilityType AbilityType => _abilityType;
    [SerializeField]
    private string _abilityName;
    public string AbilityName => _abilityName;
    [SerializeField]
    private TextData _abilityDescription;
    public TextData AbilityDescription => _abilityDescription;
}

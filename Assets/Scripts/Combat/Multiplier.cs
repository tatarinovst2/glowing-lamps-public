using UnityEngine;
using System.Collections;

public enum MultiplierType
{
    AttackDamage,
    BlockDamage
}

[System.Serializable]
public class Multiplier
{
    private MultiplierType _multiplierType;
    public MultiplierType MultiplierType => _multiplierType;

    private float _value;
    public float Value => _value;

    public Multiplier(MultiplierType multiplierType, float value)
    {
        _multiplierType = multiplierType;
        _value = value;
    }
}

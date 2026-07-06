using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NaughtyAttributes;

[System.Serializable]
public class AttackHistory
{
    private AttackType _attackType;
    public AttackType AttackType => _attackType;

    private float _timeSince = 0f;
    public float TimeSince => _timeSince;

    public void AddDeltaTime(float deltaTime)
    {
        _timeSince += deltaTime;
    }

    public AttackHistory(AttackType attackType)
    {
        _attackType = attackType;
    }
}

[System.Serializable]
public class AttackProfile
{
    [SerializeField]
    private AttackType _attackType;
    public AttackType AttackType => _attackType;

    [AllowNesting]
    [SerializeField]
    private float _blockDamage;
    public float BlockDamage => _blockDamage;

    [SerializeField]
    private float _damage;
    public float Damage => _damage;

    public AttackProfile(AttackType attackType, float blockDamage, float damage)
    {
        _attackType = attackType;
        _blockDamage = blockDamage;
        _damage = damage;
    }
}

public enum AttackResult
{
    Successful,
    Blocked
}

[CreateAssetMenu(menuName="CombatProfile")]
public class CombatProfile : ScriptableObject
{
    [Range(0f, 1f)]
    [SerializeField]
    private float _agressiveness = 0.5f;

    [SerializeField]
    private List<AttackProfile> _attackProfiles = new List<AttackProfile>();
    public List<AttackProfile> AttackProfiles => _attackProfiles;

    public AttackProfile GetAttackProfile(AttackType attackType)
    {
        for (int i = 0; i < _attackProfiles.Count; i++)
        {
            if (_attackProfiles[i].AttackType == attackType)
            {
                return _attackProfiles[i];
            }
        }

        return null;
    }

    public float GetAttackCycle()
    {
        return 5f - 3f * _agressiveness;
    }
}

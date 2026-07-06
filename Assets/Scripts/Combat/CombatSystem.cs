using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CombatSystem : MonoBehaviour
{
    private static CombatSystem _instance;
    public static CombatSystem Instance => _instance;

    private GameObject _defaultAttackPrefab;
    private GameObject _heavyFromDownAttackPrefab;

    private void Awake()
    {
        _instance = this;

        _defaultAttackPrefab = Resources.Load<GameObject>("AttackObjects/DefaultAttackObject");
        _heavyFromDownAttackPrefab = Resources.Load<GameObject>("AttackObjects/HeavyFromLowAttackObject");
    }

    private void OnDestroy()
    {
        _instance = null;
    }

    public GameObject ReturnAttackPrefab(AttackType attackType)
    {
        if (attackType == AttackType.HeavyFromDown)
        {
            return _heavyFromDownAttackPrefab;
        }
        
        return _defaultAttackPrefab;
    }
}

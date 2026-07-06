using System.Collections.Generic;
using UnityEngine;

public class AbilitySystem : MonoBehaviour
{
    private static AbilitySystem _instance;
    public static AbilitySystem Instance => _instance;

    [System.NonSerialized]
    public List<Ability> abilities = new List<Ability>();

    public List<Ability> allAbilities = new List<Ability>();

    private void Awake()
    {
        _instance = this;
    }

    public void AddAbility(Ability ability)
    {
        for (int i = 0; i < abilities.Count; i++)
        {
            if (abilities[i].AbilityType == ability.AbilityType)
            {
                Debug.Log("Ability already added: " + ability.AbilityType);
                return;
            }
        }

        abilities.Add(ability);
    }

    public void LoadAbility(AbilityType abilityType)
    {
        for (int i = 0; i < allAbilities.Count; i++)
        {
            if (allAbilities[i].AbilityType == abilityType)
            {
                abilities.Add(allAbilities[i]);
            }
        }
    }

    public bool AbilityTaken(AbilityType abilityType)
    {
        for (int i = 0; i < abilities.Count; i++)
        {
            if (abilities[i].AbilityType == abilityType)
            {
                return true;
            }
        }

        return false;
    }

    private void OnDestroy()
    {
        _instance = null;
    }
}

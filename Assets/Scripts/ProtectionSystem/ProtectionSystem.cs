using System;
using System.Collections.Generic;
using Kit.Saving;
using UnityEngine;

public class ProtectionSystem : MonoBehaviour, ISaveable
{
    private static ProtectionSystem _instance;
    public static ProtectionSystem Instance => _instance;

    [SerializeField]
    private List<ProtectionGroup> _protectionGroups = new();

    private Dictionary<BotScript, AssaultedBot> _assaultedBots = new();

    private float _timeToCheckForPlayerVisibility = 5f;

    private void Awake()
    {
        if (_instance != null)
        {
            Debug.LogError("ProtectionSystem: Instance already exists! Destroying the old one.");
            Destroy(_instance.gameObject);
        }

        _instance = this;
    }

    private void Start()
    {
        foreach (ProtectionGroup protectionGroup in _protectionGroups)
        {
            foreach (BotScript botScript in protectionGroup.BotsUnderProtection)
            {
                botScript.OnGetDamageEvent += BotHasGottenDamage;
            }
        }

        BotScript.OnSeesPlayerTransportingBodyEvent += OnSeesPlayerTransportingBodyEvent;
        PlayerVisibilityTriggerScript.OnPlayerVisibilityTriggerFiredEvent += OnPlayerVisibilityTriggerFiredEvent;
    }

    private void OnDestroy()
    {
        foreach (ProtectionGroup protectionGroup in _protectionGroups)
        {
            foreach (BotScript botScript in protectionGroup.BotsUnderProtection)
            {
                botScript.OnGetDamageEvent -= BotHasGottenDamage;
            }
        }

        BotScript.OnSeesPlayerTransportingBodyEvent -= OnSeesPlayerTransportingBodyEvent;
        PlayerVisibilityTriggerScript.OnPlayerVisibilityTriggerFiredEvent -= OnPlayerVisibilityTriggerFiredEvent;

        if (_instance == this)
        {
            _instance = null;
        }
    }

    private void OnPlayerVisibilityTriggerFiredEvent(PlayerVisibilityTriggerScript playerVisibilityTriggerScript)
    {
        // TODO
    }

    private void OnSeesPlayerTransportingBodyEvent(BotScript botScript)
    {
        foreach (ProtectionGroup protectionGroup in _protectionGroups)
        {
            if (protectionGroup.BotsUnderProtection.Contains(botScript))
            {
                if (_assaultedBots.ContainsKey(botScript) == false)
                {
                    _assaultedBots.Add(botScript, new AssaultedBot(botScript, protectionGroup));
                }
                else
                {
                    _assaultedBots[botScript].ResetTimeSinceAssault();
                }
            }
        }
    }

    private void BotHasGottenDamage(HumanoidScript humanoidScript, float damage, HumanoidScript attackerScript, bool lethal)
    {
        if (humanoidScript is not BotScript botScript)
        {
            return;
        }

        foreach (ProtectionGroup protectionGroup in _protectionGroups)
        {
            if (protectionGroup.BotsUnderProtection.Contains(botScript))
            {
                if (_assaultedBots.ContainsKey(botScript) == false)
                {
                    _assaultedBots.Add(botScript, new AssaultedBot(botScript, protectionGroup));
                }
                else
                {
                    _assaultedBots[botScript].ResetTimeSinceAssault();
                }
            }
        }
    }

    public void TriggerProtection(ProtectionGroup protectionGroup)
    {
        if (protectionGroup.IsProtectionTriggered)
        {
            return;
        }

        protectionGroup.TriggerProtection();
    }

    public void TriggerProtection(string protectionGroupName)
    {
        ProtectionGroup protectionGroup = _protectionGroups.Find(group => group.ProtectionGroupName == protectionGroupName);

        if (protectionGroup == null)
        {
            Debug.LogError("ProtectionGroup with name " + protectionGroupName + " doesn't exist!");
            return;
        }

        TriggerProtection(protectionGroup);
    }

    private void Update()
    {
        foreach (KeyValuePair<BotScript, AssaultedBot> assaultedBot in _assaultedBots)
        {
            if (assaultedBot.Value.IsRegistered)
            {
                continue;
            }

            assaultedBot.Value.OuterUpdate();

            if (assaultedBot.Value.TimeSinceAssault < _timeToCheckForPlayerVisibility)
            {
                if (assaultedBot.Key.PlayerRelationship.IsSeen())
                {
                    assaultedBot.Value.SetHasSeenPlayerBeingAggressive(true);
                }
            }

            if (PathFinding.DistanceOnPointsBetween(assaultedBot.Key.transform.position, PlayerScript.Instance.transform.position) > 5f && // TODO: So this means if the bot managed to get away from the player, only then we register the assault
                assaultedBot.Key.State is not State.Dead and not State.Inactive and not State.Sleeping and not State.Unconscious)
            {
                if (assaultedBot.Value.HasSeenPlayerBeingAggressive)
                {
                    assaultedBot.Value.Register();
                }
            }
        }
    }

    public void Save()
    {

    }

    public void Load()
    {

    }
}

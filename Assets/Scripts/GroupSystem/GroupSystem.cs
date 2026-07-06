using System;
using UnityEngine;
using System.Collections.Generic;
using System.Text;
using Kit.Saving;

public class GroupSystem : MonoBehaviour, ISaveable
{
    private static GroupSystem _instance;
    public static GroupSystem Instance => _instance;

    [SerializeField]
    private List<Group> _groups = new();
    public List<Group> Groups => _groups;

    private Dictionary<BotScript, Group> _botScriptGroupDictionary = new();

    private void Awake()
    {
        _instance = this;
    }

    private void Start()
    {
        foreach (Group group in _groups)
        {
            foreach (BotScript botScript in group.EnumerateAllBotScripts())
            {
                botScript.SetGroup(group);
                _botScriptGroupDictionary[botScript] = group;
            }

            group.Validate();
        }

        ValidateGroupPresenceInBotScripts();
    }

    private void ValidateGroupPresenceInBotScripts()
    {
        List<BotScript> botScriptsWithoutGroup = new List<BotScript>();

        foreach (BotScript botScript in MainScript.Instance.BotScripts)
        {
            if (botScript is CombatBotScript)
            {
                if (botScript.Group == null)
                {
                    botScriptsWithoutGroup.Add(botScript);
                }
            }
        }

        if (botScriptsWithoutGroup.Count == 0)
        {
            return;
        }

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("BotScripts without group! It is highly recommended to assign a group to the bots:");

        foreach (BotScript botScript in botScriptsWithoutGroup)
        {
            sb.AppendLine($"{botScript.BotTag} - {botScript.gameObject.name}");
        }

        Debug.LogError(sb.ToString());
    }

    private void OnDestroy()
    {
        _instance = null;
    }

    private void UpdateGroups()
    {
        foreach (Group group in _groups)
        {
            group.OuterUpdate();
        }
    }

    private void Update()
    {
        UpdateGroups();
    }

    public Group GetGroup(string groupName)
    {
        foreach (Group group in _groups)
        {
            if (group.GroupName == groupName)
            {
                return group;
            }
        }

        return null;
    }

    public static bool InTheSameGroup(BotScript botScript, BotScript otherBotScript)
    {
        if (Instance is null)
        {
            return false;
        }

        if (!Instance._botScriptGroupDictionary.TryGetValue(botScript, out Group botScriptGroup))
        {
            return false;
        }

        if (!Instance._botScriptGroupDictionary.TryGetValue(otherBotScript, out Group otherBotScriptGroup))
        {
            return false;
        }

        return botScriptGroup == otherBotScriptGroup;
    }

    public void Load()
    {
        foreach (Group group in _groups)
        {
            group.Load();
        }
    }

    public void Save()
    {
        foreach (Group group in _groups)
        {
            group.Save();
        }
    }
}
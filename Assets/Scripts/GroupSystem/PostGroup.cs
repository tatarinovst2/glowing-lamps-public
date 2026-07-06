using System.Collections.Generic;
using Kit.Saving;
using UnityEngine;

[System.Serializable]
public class PostGroup
{
    private List<BotScript> _patrollingBotScripts = new();
    public IReadOnlyList<BotScript> PatrollingBotScripts => _patrollingBotScripts;
    private BotScript _standingBotScript;
    public BotScript StandingBotScript => _standingBotScript;
    private Vector2 _originPosition;
    public Vector2 OriginPosition => _originPosition;

    private Dictionary<BotScript, Vector2> _patrolSeedPositions = new();
    public IReadOnlyDictionary<BotScript, Vector2> PatrolSeedPositions => _patrolSeedPositions;

    public PostGroup()
    {

    }

    public PostGroup(BotScript patrollingBotScript, Vector2 originPosition)
    {
        _originPosition = originPosition;
        _patrollingBotScripts.Add(patrollingBotScript);
    }

    public void RegisterPatrollingBot(BotScript botScript, Vector2 seedPosition)
    {
        if (_patrollingBotScripts.Contains(botScript) == false)
        {
            _patrollingBotScripts.Add(botScript);
        }

        _patrolSeedPositions[botScript] = seedPosition;
    }

    public void RegisterStandingBot(BotScript botScript)
    {
        _standingBotScript = botScript;
    }

    public void ForgetBot(BotScript botScript)
    {
        if (_patrolSeedPositions.ContainsKey(botScript))
        {
            _patrolSeedPositions.Remove(botScript);
        }

        if (_patrollingBotScripts.Contains(botScript))
        {
            _patrollingBotScripts.Remove(botScript);
        }

        if (_standingBotScript == botScript)
        {
            _standingBotScript = null;
        }
    }

    public void Save(string postGroupId)
    {
        SaveSystem.SavePrefs.SetVector2(postGroupId + "OriginPosition", _originPosition);

        SaveSystem.SavePrefs.SetInt(postGroupId + "PatrollingBotCount", _patrollingBotScripts.Count);

        for (int i = 0; i < _patrollingBotScripts.Count; i++)
        {
            BotScript botScript = _patrollingBotScripts[i];
            SaveSystem.SavePrefs.SetInt(postGroupId + "PatrollingBotTag" + i, botScript.BotTag);
            SaveSystem.SavePrefs.SetVector2(postGroupId + "PatrolSeed" + i, _patrolSeedPositions[botScript]);
        }

        if (_standingBotScript != null)
        {
            SaveSystem.SavePrefs.SetInt(postGroupId + "StandingBotTag", _standingBotScript.BotTag);
        }
        else
        {
            SaveSystem.SavePrefs.SetInt(postGroupId + "StandingBotTag", -1);
        }
    }

    public void Load(string postGroupId)
    {
        _originPosition = SaveSystem.SavePrefs.GetVector2(postGroupId + "OriginPosition", Vector2.zero);

        int patrollingBotCount = SaveSystem.SavePrefs.GetInt(postGroupId + "PatrollingBotCount", 0);

        for (int i = 0; i < patrollingBotCount; i++)
        {
            int botTag = SaveSystem.SavePrefs.GetInt(postGroupId + "PatrollingBotTag" + i, -1);
            Vector2 seedPosition = SaveSystem.SavePrefs.GetVector2(postGroupId + "PatrolSeed" + i, Vector2.zero);

            BotScript botScript = UsefulFunctions.BotScriptWithTag(botTag);

            if (botScript != null)
            {
                _patrollingBotScripts.Add(botScript);
                _patrolSeedPositions[botScript] = seedPosition;
            }
        }

        int standingBotTag = SaveSystem.SavePrefs.GetInt(postGroupId + "StandingBotTag", -1);

        if (standingBotTag != -1)
        {
            _standingBotScript = UsefulFunctions.BotScriptWithTag(standingBotTag);
        }
    }
}

using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Kit.Localization;
using Kit.Saving;
using Kit.Camera;
using Kit.Utility;
using Debug = UnityEngine.Debug;

public enum AlarmResult
{
    WillManageOnHisOwn,
    NoAnswerFromOfficer,
    Success,
    None
}

[System.Serializable]
public class GroupArea
{
    [SerializeField]
    private Transform _lowerLeft;
    public Transform LowerLeft => _lowerLeft;
    [SerializeField]
    private Transform _upperRight;
    public Transform UpperRight => _upperRight;

    public bool IsPositionInArea(Vector2 position)
    {
        if (position.x < LowerLeft.position.x || position.x > UpperRight.position.x)
        {
            return false;
        }

        if (position.y < LowerLeft.position.y || position.y > UpperRight.position.y)
        {
            return false;
        }

        return true;
    }
}

[System.Serializable]
public class Group
{
    [SerializeField]
    private BotScript _leaderScript;
    public BotScript LeaderScript => _leaderScript;

    [SerializeField]
    private List<BotScript> _botScripts;
    public List<BotScript> BotScripts => _botScripts;

    [SerializeField]
    private List<BotScript> _reinforcementScripts;
    public List<BotScript> ReinforcementScripts => _reinforcementScripts;

    [SerializeField]
    private List<SpawnScript> _spawnScripts;
    public List<SpawnScript> SpawnScripts => _spawnScripts;

    [SerializeField]
    private bool _doesUseCctvByDefault;
    public bool DoesUseCctvByDefault => _doesUseCctvByDefault;

    [SerializeField]
    private string _groupName;
    public string GroupName => _groupName;

    [SerializeField] 
    private TextData _groupData;
    public TextData GroupData => _groupData;

    [SerializeField]
    private List<GroupArea> _groupAreas;
    public List<GroupArea> GroupAreas => _groupAreas;

    private bool _isAlarmed;
    public bool IsAlarmed => _isAlarmed;

    private float _timeSinceAlarmed;
    public float TimeSinceAlarmed => _timeSinceAlarmed;

    private bool _startedReinforcing;
    public bool StartedReinforcing => _startedReinforcing;

    private bool _finishedReinforcing;
    public bool FinishedReinforcing => _finishedReinforcing;

    private float _timeSinceLastReinforced;
    private Vector2 _reinforcementTargetPosition;

    private List<PostGroup> _postGroups = new List<PostGroup>();
    public List<PostGroup> PostGroups => _postGroups;

    private float _timeBetweenSpawningBots = 0f;

    public void Validate()
    {
        if (_leaderScript != null && _botScripts.Contains(_leaderScript))
        {
            Debug.LogError("Leader script is also in bot scripts list for group: " + GroupName);
        }
    }

    public void SetAlarmed(bool alarmed)
    {
        if ((_isAlarmed == false) && alarmed)
        {
            MainScript.Instance.GroupHasBeenAlarmed(this);
        }

        _isAlarmed = alarmed;
    }

    public List<BotScript> GetAllBotScripts(bool getOnlyActiveOnes = false)
    {
        List<BotScript> result = new List<BotScript>();

        foreach (BotScript botScript in BotScripts)
        {
            result.Add(botScript);
        }

        if (LeaderScript)
        {
            result.Add(LeaderScript);
        }

        foreach (BotScript reinforcementScript in ReinforcementScripts)
        {
            if (reinforcementScript.isReinforcement == false)
            {
                result.Add(reinforcementScript);
            }
        }

        if (getOnlyActiveOnes)
        {
            for (int i = result.Count - 1; i >= 0; i--)
            {
                BotScript botScript = result[i];

                if (botScript.State is State.Dead or State.Unconscious or State.BeingStealthAttacked ||
                    botScript.IsSmoked || botScript.IsStunned)
                {
                    result.Remove(botScript);
                }
            }
        }

        return result;
    }

    public IEnumerable<BotScript> EnumerateAllBotScripts(bool getOnlyActiveOnes = false)
    {
        foreach (BotScript botScript in BotScripts)
        {
            if (getOnlyActiveOnes)
            {
                if (botScript.State is State.Dead or State.Unconscious or State.BeingStealthAttacked ||
                    botScript.IsSmoked || botScript.IsStunned)
                {
                    continue;
                }
            }

            yield return botScript;
        }

        if (LeaderScript)
        {
            if (getOnlyActiveOnes)
            {
                if (LeaderScript.State is not (State.Dead or State.Unconscious or State.BeingStealthAttacked) &&
                    LeaderScript.IsSmoked == false && LeaderScript.IsStunned == false)
                {
                    yield return LeaderScript;
                }
            }
            else
            {
                yield return LeaderScript;
            }
        }

        foreach (BotScript reinforcementScript in ReinforcementScripts)
        {
            if (reinforcementScript.isReinforcement == false)
            {
                if (getOnlyActiveOnes)
                {
                    if (reinforcementScript.State is not (State.Dead or State.Unconscious or State.BeingStealthAttacked) &&
                        reinforcementScript.IsSmoked == false && reinforcementScript.IsStunned == false)
                    {
                        yield return reinforcementScript;
                    }
                }
                else
                {
                    yield return reinforcementScript;
                }
            }
        }
    }

    private List<BotScript> GetClosestKBotScripts(List<BotScript> botScripts, Vector2 position, int k,
        List<BotScript> exceptionBotScripts = null)
    {
        if (exceptionBotScripts is not null)
        {
            foreach (BotScript stopBotScript in exceptionBotScripts)
            {
                botScripts.Remove(stopBotScript);
            }
        }

        botScripts.Sort((botScript1, botScript2) => Vector2.Distance(botScript1.Position(), position).
            CompareTo(Vector2.Distance(botScript2.Position(), position)));

        if (k > botScripts.Count)
        {
            k = botScripts.Count;
        }

        return botScripts.GetRange(0, k);
    }

    public List<BotScript> GetClosestKBotScripts(Vector2 position, int k, bool getOnlyActiveOnes = false,
        List<BotScript> exceptionBotScripts = null)
    {
        List<BotScript> botScripts = GetAllBotScripts(getOnlyActiveOnes);

        return GetClosestKBotScripts(botScripts, position, k, exceptionBotScripts);
    }

    public AlarmResult TryAlarm(BotScript rootScript, Vector2 possibleHostileTargetPosition)
    {
        if (LeaderScript is null)
        {
            return AlarmResult.WillManageOnHisOwn;
        }

        if (LeaderScript.State == State.Dead)
        {
            if (LeaderScript.hasBeenSeenDeadByTeammates)
            {
                return AlarmResult.WillManageOnHisOwn;
            }
            else
            {
                return AlarmResult.NoAnswerFromOfficer;
            }
        }

        // If did see any dead/unconsious teammates, reinforce

        if (rootScript.didSeeDeathsOfTeammates && _startedReinforcing == false &&
            ReinforcementScripts.Count > 0)
        {
            RequestReinforce(possibleHostileTargetPosition);
        }

        // Call others

        if (_isAlarmed)
        {
            return AlarmResult.None;
        }

        SetAlarmed(true);

        List<BotScript> activeGroupBotScripts = GetAllBotScripts(getOnlyActiveOnes: true);

        List<BotScript> closestBotScripts = GetClosestKBotScripts(activeGroupBotScripts, 
            possibleHostileTargetPosition, 2, exceptionBotScripts: new List<BotScript>(new []{ rootScript }));

        foreach (BotScript otherBotScript in closestBotScripts)
        {
            otherBotScript.SetBotState(State.GoingToCheck, possibleHostileTargetPosition);
        }

        foreach (BotScript botScript in activeGroupBotScripts)
        {
            if (botScript.State == State.Standing && closestBotScripts.Contains(botScript) == false)
            {
                botScript.StartPostPatroling(botScript.BasePosition, false, 30f);
            }
        }

        return AlarmResult.Success;
    }

    public void RequestReinforce(Vector2 targetPosition)
    {
        if (SpawnScripts.Count == 0)
        {
            Debug.LogError("No spawn scripts found for group: " + GroupName);
            return;
        }

        if (ReinforcementScripts.Count == 0)
        {
            Debug.LogError("No reinforcement scripts found for group: " + GroupName);
            return;
        }

        _startedReinforcing = true;
        _finishedReinforcing = false;
        _reinforcementTargetPosition = targetPosition;

        GroupSystem.Instance.StartCoroutine(ReinforceCoroutine());
    }

    private IEnumerator ReinforceCoroutine()
    {
        yield return new WaitForSeconds(_timeBetweenSpawningBots);

        // Choose spawn point

        float maxDistance = 0f;
        Vector2 spawnPosition = SpawnScripts[0].Vector2();

        foreach (SpawnScript spawnScript in SpawnScripts)
        {
            float distance = Vector2.Distance(spawnScript.transform.position, CameraScript.Main.Camera.transform.position);

            if (distance > maxDistance && distance < 30f)
            {
                maxDistance = distance;
                spawnPosition = spawnScript.Vector2();
            }
        }

        // Spawn bots

        foreach (BotScript reinforcementScript in ReinforcementScripts)
        {
            if (reinforcementScript.isReinforcement == false)
            {
                continue;
            }

            reinforcementScript.SetPosition(spawnPosition);
            reinforcementScript.isReinforcement = false;
            reinforcementScript.SetBotState(State.GoingToCheck, _reinforcementTargetPosition);
            reinforcementScript.SetGroup(this);
            
            _timeSinceLastReinforced = 0f;
            
            yield return new WaitForSeconds(_timeBetweenSpawningBots);
        }

        _finishedReinforcing = true;
    }

    public bool IsPositionInGroupAreas(Vector2 position)
    {
        if (_groupAreas.Count == 0)
        {
            Debug.LogWarning("No group areas found for group: " + GroupName);
            return false;
        }

        foreach (GroupArea groupArea in _groupAreas)
        {
            if (groupArea.IsPositionInArea(position))
            {
                return true;
            }
        }

        return false;
    }

    public void EnsureViewTowardsPlayerForAllBots(ViewTowards viewTowards)
    {
        foreach (BotScript botScript in EnumerateAllBotScripts())
        {
            botScript.PlayerRelationship.SetViewTowards(viewTowards);
        }
    }

    private void UpdatePostGroups()
    {
        for (int i = _postGroups.Count - 1; i >= 0; i--)
        {
            foreach (BotScript patrollingBotScript in _postGroups[i].PatrollingBotScripts)
            {
                if (patrollingBotScript.State != State.PostPatroling)
                {
                    _postGroups[i].ForgetBot(patrollingBotScript);
                }
            }

            if (_postGroups[i].StandingBotScript)
            {
                BotScript standingScript = _postGroups[i].StandingBotScript;

                if (standingScript.State != State.PostWatch)
                {
                    _postGroups[i].ForgetBot(standingScript);
                }
            }

            if (_postGroups[i].PatrollingBotScripts.Count == 0 && _postGroups[i].StandingBotScript == null)
            {
                _postGroups.RemoveAt(i);
            }
        }
    }

    public void OuterUpdate()
    {
        if (IsAlarmed)
        {
            _timeSinceAlarmed += Time.deltaTime;
            
            // If any bot is in combat and group is alarmed, keep group alarmed

            foreach (BotScript botScript in EnumerateAllBotScripts())
            {
                if (botScript.State is State.Combat)
                {
                    _timeSinceAlarmed = 0f;
                }
            }
        }
        else
        {
            _timeSinceAlarmed = 0f;
        }

        if (StartedReinforcing && (FinishedReinforcing == false))
        {
            _timeSinceLastReinforced += Time.deltaTime;
        }

        if (TimeSinceAlarmed > 30f)
        {
            SetAlarmed(false);
            _timeSinceAlarmed = 0f;
        }

        UpdatePostGroups();
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool("Group" + GroupName + "Alarmed", _isAlarmed, sceneSensitive: true);
        SaveSystem.SavePrefs.SetFloat("Group" + GroupName + "TimeSinceAlarmed", _timeSinceAlarmed, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool("Group" + GroupName + "StartedReinforcing", _startedReinforcing, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool("Group" + GroupName + "FinishedReinforcing", _finishedReinforcing, sceneSensitive: true);
        SaveSystem.SavePrefs.SetFloat("Group" + GroupName + "TimeSinceLastReinforced", _timeSinceLastReinforced, sceneSensitive: true);

        SaveSystem.SavePrefs.SetInt("Group" + GroupName + "PostGroupsNumber", PostGroups.Count, sceneSensitive: true);

        for (int postGroupNumber = 0; postGroupNumber < PostGroups.Count; postGroupNumber++)
        {
            PostGroup postGroup = PostGroups[postGroupNumber];

            string postGroupId = "Group" + GroupName + "PostGroup" + postGroupNumber;
            postGroup.Save(postGroupId);
        }
    }

    public void Load()
    {
        _isAlarmed = SaveSystem.SavePrefs.GetBool("Group" + GroupName + "Alarmed", sceneSensitive: true);
        _timeSinceAlarmed = SaveSystem.SavePrefs.GetFloat("Group" + GroupName + "TimeSinceAlarmed", sceneSensitive: true);
        _startedReinforcing = SaveSystem.SavePrefs.GetBool("Group" + GroupName + "StartedReinforcing", sceneSensitive: true);
        _finishedReinforcing = SaveSystem.SavePrefs.GetBool("Group" + GroupName + "FinishedReinforcing", sceneSensitive: true);
        _timeSinceLastReinforced = SaveSystem.SavePrefs.GetFloat("Group" + GroupName + "TimeSinceLastReinforced", sceneSensitive: true);

        int postGroupsCount = SaveSystem.SavePrefs.GetInt("Group" + GroupName + "PostGroupsNumber", sceneSensitive: true);

        for (int postGroupNumber = 0; postGroupNumber < postGroupsCount; postGroupNumber++)
        {
            string postGroupId = "Group" + GroupName + "PostGroup" + postGroupNumber;

            PostGroup postGroup = new PostGroup();
            postGroup.Load(postGroupId);

            PostGroups.Add(postGroup);
        }
    }
}

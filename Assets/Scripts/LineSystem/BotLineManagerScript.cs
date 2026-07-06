using System;
using System.Collections.Generic;
using System.Linq;
using Kit.Dialogue;
using Kit.Lines;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;


public class BotLineManagerScript : MonoBehaviour
{
    private BotScript _botScript;
    private float _timeSinceLastGeneralUpdateLine;

    private static float _staticTimeOfLastGeneralUpdateLine;
    private static Dictionary<Line, float> _recentlyUsedLinesDictionary = new();

    [SerializeField]
    private float _lineCooldown = 30f;

    private List<Line> _customGeneralLinesQueue = new();

    public void EnqueueCustomGeneralLine(Line line)
    {
        _customGeneralLinesQueue.Add(line);
    }

    public void EnqueueCustomGeneralLines(List<Line> lines)
    {
        _customGeneralLinesQueue.AddRange(lines);
    }

    public void ResetCustomGeneralLinesQueue()
    {
        _customGeneralLinesQueue.Clear();
    }

    public void ForceAllowNewLines()
    {
        _timeSinceLastGeneralUpdateLine = 100f;
        _staticTimeOfLastGeneralUpdateLine = Time.time - 100f;
        _recentlyUsedLinesDictionary.Clear();
    }

    private void Awake()
    {
        _botScript = GetComponent<BotScript>();
        _botScript.OnAwarenessPointsSetEvent += OnAwarenessPointsSet;
        _botScript.OnTemporaryActionEndedEvent += OnTemporaryActionEnded;
        _botScript.OnStateSetEvent += OnStateSet;
        _botScript.OnSawTeammateBodyEvent += OnSawTeammateBody;
        _botScript.OnAlarmTriedEvent += OnAlarmTried;
        _botScript.OnFoundNothingSuspiciousEvent += OnFoundNothingSuspicious;
        _botScript.OnHeardShatteredObjectEvent += OnHeardShatteredObject;
        _botScript.OnSawPlayerRespawnEvent += OnSawPlayerRespawn;
        _botScript.OnPlayerAccusedEvent += OnPlayerAccused;
        _botScript.OnEncounteredBlockedDoorEvent += OnEncounteredBlockedDoor;

        if (_botScript is CombatBotScript combatBotScript)
        {
            combatBotScript.OnFoundBlockingTeleporterObjectEvent += OnFoundBlockingTeleporterObject;
        }

        GenerateGeneralUpdateTimeExecutionMultiplier();

        if (_botScript.CommonLinesConfiguration == null)
        {
            Debug.LogError("BotLineManagerScript: CommonLinesConfiguration is null for " + gameObject.name);
            return;
        }
    }

    private void OnDestroy()
    {
        _botScript.OnAwarenessPointsSetEvent -= OnAwarenessPointsSet;
        _botScript.OnTemporaryActionEndedEvent -= OnTemporaryActionEnded;
        _botScript.OnStateSetEvent -= OnStateSet;
        _botScript.OnSawTeammateBodyEvent -= OnSawTeammateBody;
        _botScript.OnAlarmTriedEvent -= OnAlarmTried;
        _botScript.OnFoundNothingSuspiciousEvent -= OnFoundNothingSuspicious;
        _botScript.OnHeardShatteredObjectEvent -= OnHeardShatteredObject;
        _botScript.OnSawPlayerRespawnEvent -= OnSawPlayerRespawn;
        _botScript.OnPlayerAccusedEvent -= OnPlayerAccused;
        _botScript.OnEncounteredBlockedDoorEvent -= OnEncounteredBlockedDoor;

        if (_botScript is CombatBotScript combatBotScript)
        {
            combatBotScript.OnFoundBlockingTeleporterObjectEvent -= OnFoundBlockingTeleporterObject;
        }
    }

    private void PlayRandom(IReadOnlyList<Line> lines, Colors colors = Colors.Gray,
        IReadOnlyCollection<Line> linesToIgnore = null)
    {
        if (lines.Count == 0)
        {
            Debug.LogError("Trying to play a random line out of zero lines.");
            return;
        }

        CleanupRecentlyUsedLines();

        Line selected = null;
        int candidateCount = 0;

        for (int i = 0; i < lines.Count; i++)
        {
            Line line = lines[i];

            if (linesToIgnore?.Contains(line) == true)
            {
                continue;
            }

            if (_recentlyUsedLinesDictionary.ContainsKey(line))
            {
                continue;
            }

            candidateCount += 1;

            if (Random.Range(0, candidateCount) == 0)  // Reservoir sampling
            {
                selected = line;
            }
        }

        if (selected == null)
        {
            Debug.LogWarning("No available lines to play after applying ignore and cooldown.");
            return;
        }

        _botScript.DialogueableNpcScript.SayLinesWrapper(selected, colors);

        _recentlyUsedLinesDictionary[selected] = Time.time;
    }

    private void CleanupRecentlyUsedLines()
    {
        float currentTime = Time.time;
        List<Line> linesToRemove = new List<Line>();

        foreach (var kvp in _recentlyUsedLinesDictionary)
        {
            if (currentTime - kvp.Value >= _lineCooldown)
            {
                linesToRemove.Add(kvp.Key);
            }
        }

        foreach (Line line in linesToRemove)
        {
            _recentlyUsedLinesDictionary.Remove(line);
        }
    }

    private bool CanBotActivateLines(float xMaxDistance = 6f, float yMaxDistance = 4f)
    {
        if (PlayerScript.Instance.FrozenState != FrozenState.None)
        {
            return false;
        }

        if (_botScript.State is State.Dead or State.Unconscious or State.BeingStealthAttacked or State.Sleeping)
        {
            return false;
        }

        if (_botScript.IsStunned || _botScript.IsSmoked ||
            _botScript.DialogueableNpcScript.InDialogue ||
            _botScript.DialogueableNpcScript.InConversation)
        {
            return false;
        }

        if (_botScript.IsConversationStart)
        {
            return false;
        }

        // If any active conversation is in the camera range, let us not interfere with it
        if (ConversationScript.Active.Count > 0)
        {
            foreach (ConversationScript conversationScript in ConversationScript.Active)
            {
                if (UsefulFunctions.IsInCameraRange(conversationScript.gameObject, xMaxDistance, yMaxDistance))
                {
                    return false;
                }
            }
        }
        //

        if (UsefulFunctions.IsInCameraRange(gameObject, xMaxDistance, yMaxDistance) == false)
        {
            return false;
        }

        return true;
    }

    private float _generalUpdateTimeExecutionMultiplier = 1f;

    private void GenerateGeneralUpdateTimeExecutionMultiplier()
    {
        _timeSinceLastGeneralUpdateLine = 0f;
        _staticTimeOfLastGeneralUpdateLine = Time.time;
        _generalUpdateTimeExecutionMultiplier = Random.Range(0.5f, 1.5f);
    }

    private IReadOnlyList<Line> GetGeneralLines()
    {
        if (_botScript.OverrideGeneralLinesFromConfiguration)
        {
            return _botScript.GeneralLines;
        }

        if (_botScript.CommonLinesConfiguration == null)
        {
            return new List<Line>();
        }

        return _botScript.CommonLinesConfiguration.GeneralLines;
    }

    private void GeneralUpdate()
    {
        _timeSinceLastGeneralUpdateLine += Time.deltaTime;

        if (CanBotActivateLines() == false ||
            _botScript.isReinforcement ||
            _botScript.CommonLinesConfiguration == null)
        {
            return;
        }

        // TODO: This conflicts with DialoguableNpcScript: Remove this?
        /*
        if (_botScript.ViewTowardsThePlayer() != ViewTowards.AttackOnSight && 
                _botScript.DialogueableNpcScript.TalkToLinePack.DialogueStarter && _botScript.hostileTarget != null && 
                DialogueSystem.Instance.InDialogue == false)
        {
            if (_botScript.DialogueableNpcScript.TalkToLinePack.DialogueStarter.WasExecuted == false &&
                    _botScript.DialogueableNpcScript.TalkToLinePack.DialogueStarter.IsOutdated == false &&
                    _botScript.DialogueableNpcScript.TalkToLinePack.SparkDialogueLines.Length > 0 &&
                    _botScript.hostileTarget.ReturnHumanoidType() == HumanoidType.Player && _botScript.hostileTarget.IsSeen())
            {
                if (_timeSinceLastGeneralUpdateLine > 16f * _generalUpdateTimeExecutionMultiplier || _botScript.askingForDialogueTalkToLinesExecutedOnce == false)
                {
                    _botScript.askingForDialogueTalkToLinesExecutedOnce = true;
                    PlayRandom(_botScript.DialogueableNpcScript.TalkToLinePack.SparkDialogueLines);
                    GenerateGeneralUpdateTimeExecutionMultiplier();
                }
            }
        }
        */

        if (_customGeneralLinesQueue.Count > 0 && _botScript.State is State.Standing or State.Walking)
        {
            if (_timeSinceLastGeneralUpdateLine > 20f * _generalUpdateTimeExecutionMultiplier &&
                Time.time - _staticTimeOfLastGeneralUpdateLine > 5f * _generalUpdateTimeExecutionMultiplier)
            {
                Line lineToPlay = _customGeneralLinesQueue[0];
                _customGeneralLinesQueue.RemoveAt(0);
                List<Line> customLines = new List<Line> { lineToPlay };

                PlayRandom(customLines);
                GenerateGeneralUpdateTimeExecutionMultiplier();
            }
        }
        if (_botScript.IsExecutingBaseAction())
        {
            if (_timeSinceLastGeneralUpdateLine > 20f * _generalUpdateTimeExecutionMultiplier &&
                Time.time - _staticTimeOfLastGeneralUpdateLine > 5f * _generalUpdateTimeExecutionMultiplier)
            {
                IReadOnlyList<Line> currentGeneralLines = GetGeneralLines();

                if (currentGeneralLines.Count != 0)
                {
                    List<Line> linesToIgnore = new List<Line>();

                    PlayRandom(currentGeneralLines, linesToIgnore: linesToIgnore);
                    GenerateGeneralUpdateTimeExecutionMultiplier();
                }
            }
        }
        else if (_botScript.State == State.PostPatroling)
        {
            if (_timeSinceLastGeneralUpdateLine > 10f * _generalUpdateTimeExecutionMultiplier &&
                Time.time - _staticTimeOfLastGeneralUpdateLine > 5f * _generalUpdateTimeExecutionMultiplier && _botScript.CommonLinesConfiguration.PostLines.Count > 0)
            {
                PlayRandom(_botScript.CommonLinesConfiguration.PostLines, Colors.Yellow);
                GenerateGeneralUpdateTimeExecutionMultiplier();
            }
        }
        else if (_botScript.State == State.Combat)
        {
            if (_timeSinceLastGeneralUpdateLine > 15f * _generalUpdateTimeExecutionMultiplier &&
                Time.time - _staticTimeOfLastGeneralUpdateLine > 5f * _generalUpdateTimeExecutionMultiplier && _botScript.CommonLinesConfiguration.ActionLines.Count > 0)
            {
                PlayRandom(_botScript.CommonLinesConfiguration.ActionLines, Colors.Red);
                GenerateGeneralUpdateTimeExecutionMultiplier();
            }
        }
    }

    private void OnStateSet(State state, State oldState)
    {
        if (state is State.Dead or State.Unconscious or State.BeingStealthAttacked)
        {
            _botScript.DialogueableNpcScript.ClearLinePresenters();
            return;
        }

        if (_botScript.CommonLinesConfiguration == null ||
            CanBotActivateLines() == false)
        {
            return;
        }

        if (state == State.Combat &&
            (_botScript.TimeSinceStateEnded(State.Combat) > 4f || oldState != State.GoingToCheck) &&
            _botScript.CommonLinesConfiguration.SawPlayerLines.Count > 0)
        {
            PlayRandom(_botScript.CommonLinesConfiguration.SawPlayerLines, Colors.Red);
        }
        else if (oldState is State.PostPatroling or State.PostWatch &&
                 state is State.Walking or State.Standing &&
                 _botScript.CommonLinesConfiguration.LeftPostLines.Count > 0)
        {
            PlayRandom(_botScript.CommonLinesConfiguration.LeftPostLines);
        }
        else if (oldState is State.Walking or State.Standing &&
                 state == State.GoingToCheck &&
                 _botScript.CommonLinesConfiguration.GoingToCheckLines.Count > 0)
        {
            PlayRandom(_botScript.CommonLinesConfiguration.GoingToCheckLines, Colors.Orange);
        }
    }

    private void OnTemporaryActionEnded(Action action)
    {
        if (_botScript.CommonLinesConfiguration == null ||
            CanBotActivateLines() == false)
        {
            return;
        }

        if (action.ActionName == "Runman_ignore_check")
        {
            if (_botScript.CommonLinesConfiguration.RunmanIgnoreLines.Count == 0)
            {
                return;
            }

            PlayRandom(_botScript.CommonLinesConfiguration.RunmanIgnoreLines);
        }
    }

    private void OnAwarenessPointsSet(float awarenessPoints, float oldAwarenessPoints, DisturbanceReason disturbanceReason)
    {
        if (_botScript.CommonLinesConfiguration == null ||
            CanBotActivateLines() == false)
        {
            return;
        }

        if (awarenessPoints > 40f && oldAwarenessPoints < 40f && _botScript.DisturbanceReason != DisturbanceReason.StaresTooMuch &&
            _botScript.State != State.Combat && _botScript.State != State.GoingToCheck)
        {
            if (_botScript.timeSinceLastSpokeLine > 2f && _botScript.CommonLinesConfiguration.HighAwarenessLines.Count > 0)
            {
                PlayRandom(_botScript.CommonLinesConfiguration.HighAwarenessLines, Colors.Yellow);
            }
        }
    }

    private void OnSawTeammateBody()
    {
        if (_botScript.CommonLinesConfiguration == null ||
            CanBotActivateLines(12f, 5f) == false)
        {
            return;
        }

        if (_botScript.CommonLinesConfiguration.SawTeammateBodyLines.Count == 0)
        {
            return;
        }

        PlayRandom(_botScript.CommonLinesConfiguration.SawTeammateBodyLines, Colors.Red);
    }

    private void OnAlarmTried(AlarmResult alarmResult)
    {
        if (_botScript.CommonLinesConfiguration == null ||
            CanBotActivateLines(12f, 5f) == false)
        {
            return;
        }

        if (alarmResult is AlarmResult.Success &&
            _botScript.CommonLinesConfiguration.AlarmSuccessLines.Count > 0)
        {
            PlayRandom(_botScript.CommonLinesConfiguration.AlarmSuccessLines, Colors.Red);
        }
        else if (alarmResult is AlarmResult.NoAnswerFromOfficer &&
                 _botScript.CommonLinesConfiguration.NoOfficerAnswerForAlarmLines.Count > 0)
        {
            PlayRandom(_botScript.CommonLinesConfiguration.NoOfficerAnswerForAlarmLines, Colors.Yellow);
        }
        else if (alarmResult is AlarmResult.WillManageOnHisOwn &&
                 _botScript.CommonLinesConfiguration.NoAlarmManageOnOnesOwnLines.Count > 0)
        {
            PlayRandom(_botScript.CommonLinesConfiguration.NoAlarmManageOnOnesOwnLines, Colors.Yellow);
        }
    }

    private void OnHeardShatteredObject()
    {
        if (_botScript.CommonLinesConfiguration == null ||
            CanBotActivateLines(10f, 4f) == false)
        {
            return;
        }

        if (_botScript.CommonLinesConfiguration.HeardShatteredObjectLines.Count > 0)
        {
            PlayRandom(_botScript.CommonLinesConfiguration.HeardShatteredObjectLines);
        }
    }

    private void OnFoundNothingSuspicious()
    {
        if (_botScript.CommonLinesConfiguration == null ||
            CanBotActivateLines(10f, 4f) == false)
        {
            return;
        }

        if (_botScript.CommonLinesConfiguration.FoundNothingSuspicious.Count > 0)
        {
            PlayRandom(_botScript.CommonLinesConfiguration.FoundNothingSuspicious);
        }
    }

    private void OnSawPlayerRespawn()
    {
        if (_botScript.CommonLinesConfiguration == null || CanBotActivateLines() == false)
        {
            return;
        }

        if (_botScript.CommonLinesConfiguration.SawPlayerRespawnLines.Count > 0)
        {
            PlayRandom(_botScript.CommonLinesConfiguration.SawPlayerRespawnLines);
        }
    }

    private void OnPlayerAccused(BotScript botScript, EntityRelationship entityRelationship)
    {
        if (_botScript.CommonLinesConfiguration == null || CanBotActivateLines() == false)
        {
            return;
        }

        if (_botScript.CommonLinesConfiguration.AccusingPlayerLines.Count > 0)
        {
            PlayRandom(_botScript.CommonLinesConfiguration.AccusingPlayerLines);
        }
    }

    private void OnFoundBlockingTeleporterObject(TeleporterScript teleporterScript)
    {
        if (_botScript.CommonLinesConfiguration == null ||
            CanBotActivateLines(10f, 4f) == false)
        {
            return;
        }

        if (_botScript.CommonLinesConfiguration.ObjectBlockingTeleporterFoundLines.Count > 0)
        {
            PlayRandom(_botScript.CommonLinesConfiguration.ObjectBlockingTeleporterFoundLines);
        }
    }

    private void OnEncounteredBlockedDoor(DoorScript doorScript)
    {
        if (_botScript.CommonLinesConfiguration == null ||
            CanBotActivateLines(10f, 4f) == false)
        {
            return;
        }

        if (doorScript.DoorState is DoorState.Locked && doorScript.IsBlockedByObject == false)
        {
            if (_botScript.CommonLinesConfiguration.MissingKeyLines.Count > 0)
            {
                PlayRandom(_botScript.CommonLinesConfiguration.MissingKeyLines);
            }
        }
        else
        {
            if (_botScript.CommonLinesConfiguration.LockedDoorLines.Count > 0)
            {
                PlayRandom(_botScript.CommonLinesConfiguration.LockedDoorLines);
            }
        }
    }

    private void Update()
    {
        GeneralUpdate();
    }
}

using System.Collections;
using System.Collections.Generic;
using Kit.Camera;
using Kit.Dialogue;
using Kit.Effects;
using Kit.Lines;
using UnityEngine;
using UnityEngine.SceneManagement;

internal enum DemoCheckpointDialogueVersion
{
    Default,
    DefaultWithExtraNakedCop,
    CopLyingOnTheRoad,
    CopLyingNakedOnTheRoad,
    CopTakingPart
}

public class DemoCheckpointLevelAreaScript : LevelAreaScript
{
    [SerializeField]
    private CarScript _ladaScript;
    [SerializeField]
    private Line _startingLine;
    [SerializeField]
    private TriggerKeyInteractableScript _toCutsceneTriggerScript;
    [SerializeField]
    private Line _haveToWearUniformLine;
    [SerializeField]
    private Line _grenadeLine;
    [SerializeField]
    private Line _doorLockedCouldTryPipe;
    [SerializeField]
    private List<Line> _haveToMoveCopLines = new();
    [SerializeField]
    private CarScript _gazelleScript;
    [SerializeField]
    private AudioSource _gazelleMusic;
    [SerializeField]
    private AudioSource _buttonSwitchSound;
    [SerializeField]
    private CarScript _mercedesScript;
    [SerializeField]
    private GameObject _tomatoes;
    [SerializeField]
    private GameObject _punchSoundObject;
    [SerializeField]
    private GameObject _tinnitusSoundObject;
    [SerializeField]
    private StashScript _outhouseStashScript;
    [SerializeField]
    private SpriteMask _outhouseSpriteMask;
    [SerializeField]
    private WindowConnectionScript _outhouseWindowConnectionScript;
    [SerializeField]
    private AudioSource _doorBangingSource;
    [SerializeField]
    private Line _copBangingLine;
    [SerializeField]
    private List<Line> _newOuthouseCopGeneralLines = new();
    [SerializeField]
    private AudioSource _gettingCapturedSource;

    private DemoCheckpointDialogueVersion _dialogueVersion = DemoCheckpointDialogueVersion.Default;

    private bool _outhouseDestroyed = false;
    private bool _copLeftOuthouse = false;
    private bool _copEnteredCheckpoint;

    protected override void Start()
    {
        base.Start();

        if (OutfitSystem.Instance.HasUnlockedOutfit("Police"))
        {
            _toCutsceneTriggerScript.gameObject.SetActive(true);
        }

        PrepareBotsForCutscene();
        PrepareOuthouse();
    }

    public override void WillNotLoadSave()
    {
        StartCoroutine(LevelStartCoroutine());
    }

    private IEnumerator LevelStartCoroutine()
    {
        yield return new WaitForEndOfFrame();

        PlayerScript.Instance.SetFrozenState(FrozenState.Cutscene);
        _ladaScript.AddHumanoid(PlayerScript.Instance, HumanoidInCarState.Driver, new Vector2(0.366667f, 0.13333f));
        _ladaScript.ConfigureAsMoving(-3f);
        _ladaScript.MoveTo(new Vector2(9f, _ladaScript.gameObject.transform.position.y), 10f, 2f);

        // Wait until the car is near the target position
        while (Vector2.Distance(_ladaScript.gameObject.transform.position, new Vector2(9f, _ladaScript.gameObject.transform.position.y)) > 0.1f)
        {
            yield return null;
        }

        yield return new WaitForSeconds(1f);

        // Leave the car
        _ladaScript.RemoveHumanoid(PlayerScript.Instance);
        _ladaScript.CycleDoor(0);
        PlayerScript.Instance.SetPosition(new Vector2(9.366667f, 100.1367f));
        PlayerScript.Instance.SetIsFlipped(true);
        EffectsScript.Instance.BlackScreenTransition.Play();

        yield return new WaitForSeconds(0.5f);

        PlayerDialogueableScript.Instance.SayLinesWrapper(_startingLine, colors: Colors.Blue);
        PlayerScript.Instance.SetFrozenState(FrozenState.None);
    }

    private void PrepareBotsForCutscene()
    {
        BotScript gazelleDriverScript = UsefulFunctions.BotScriptWithTag(101);
        BotScript gazelleBandit1Script = UsefulFunctions.BotScriptWithTag(102);
        BotScript gazelleBandit2Script = UsefulFunctions.BotScriptWithTag(103);

        _gazelleScript.AddHumanoid(gazelleDriverScript, HumanoidInCarState.Driver, new Vector2(1.5f, -0.13333f));
        _gazelleScript.AddHumanoid(gazelleBandit1Script, HumanoidInCarState.Hidden, new Vector2(-0.1f, 0.13333f));
        _gazelleScript.AddHumanoid(gazelleBandit2Script, HumanoidInCarState.Hidden, new Vector2(-0.4f, 0.13333f));

        BotScript mercedesDriverScript = UsefulFunctions.BotScriptWithTag(104);
        BotScript mercedesBandit1Script = UsefulFunctions.BotScriptWithTag(105);
        BotScript mercedesBandit2Script = UsefulFunctions.BotScriptWithTag(106);

        _mercedesScript.AddHumanoid(mercedesDriverScript, HumanoidInCarState.Driver, new Vector2(0.366667f, 0.13333f));
        _mercedesScript.AddHumanoid(mercedesBandit1Script, HumanoidInCarState.Hidden, new Vector2(-0.1f, 0.13333f));
        _mercedesScript.AddHumanoid(mercedesBandit2Script, HumanoidInCarState.Hidden, new Vector2(-0.2f, 0.13333f));
    }

    private void PrepareOuthouse()
    {
        if (_outhouseDestroyed == false)
        {
            if (_outhouseStashScript != null)
            {
                _outhouseStashScript.enabled = false;

                foreach (IStashable stashable in _outhouseStashScript.Stashables)
                {
                    if (stashable.IsTaken == false)
                    {
                        stashable.Deactivate();
                    }
                }
            }
        }
    }

    protected override void TriggerDamageHasFired(TriggerDamageScript triggerDamageScript, GameObject initiatorObject)
    {
        if (triggerDamageScript.TriggerName == "toilet_trigger")
        {
            _outhouseDestroyed = true;

            if (_copLeftOuthouse == false)
            {
                BotScript copInOuthouseScript = UsefulFunctions.BotScriptWithTag(201);
                copInOuthouseScript.Spawn(new Vector2(6f, 100.7f));

                _outhouseSpriteMask.gameObject.SetActive(false);
                _outhouseWindowConnectionScript.gameObject.SetActive(false);

                copInOuthouseScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("Demo_CopInOuthouseStarting_starter").Execute(copInOuthouseScript.DialogueableNpcScript);
            }

            foreach (IStashable stashable in _outhouseStashScript.Stashables)
            {
                if (stashable.IsTaken == false)
                {
                    stashable.Activate();
                }
            }
        }
    }

    protected override void PlayerVisibilityTriggerHasFired(PlayerVisibilityTriggerScript playerVisibilityTriggerScript)
    {
        if (playerVisibilityTriggerScript.PlayerVisibilityTriggerName == "checkpoint_cop_sees_player")
        {
            BotScript copScript = UsefulFunctions.BotScriptWithTag(200);

            if (OutfitSystem.Instance.HasUnlockedOutfit("Police") == false)
            {
                EffectsScript.Instance.BlackScreenTransition.Play();
                copScript.Teleport(new Vector2(-7f, 0.76f));
                copScript.SetIsFlipped(false);
                PlayerScript.Instance.Teleport(new Vector2(-5f, 0.76f));
                PlayerScript.Instance.SetIsFlipped(true);

                copScript.BotTalkKeyInteractableScript.EnsureNotOverlappingByTeleportation();
                copScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("Demo_CopStarting_starter")
                    .Execute(copScript.DialogueableNpcScript);
            }

            copScript.PlayerRelationship.SetViewTowards(ViewTowards.AttackOnSight);
        }
        else if (playerVisibilityTriggerScript.PlayerVisibilityTriggerName == "outhouse_cop_sees_player")
        {
            BotScript outhouseCopScript = UsefulFunctions.BotScriptWithTag(201);

            if (OutfitSystem.Instance.CurrentOutfit.OutfitName.Contains("Police"))
            {
                if (outhouseCopScript.didSeeDeathsOfTeammates)
                {
                    DialogueStarter dialogueStarter = outhouseCopScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("Demo_CopFromOuthouseDirectConfrontation_starter");
                    outhouseCopScript.BotTalkKeyInteractableScript.EnsureNotOverlappingByTeleportation();
                    dialogueStarter.Execute(outhouseCopScript.DialogueableNpcScript);
                }
                else
                {
                    DialogueStarter dialogueStarter = outhouseCopScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("Demo_CopFromOuthouseDisguised_starter");
                    outhouseCopScript.BotTalkKeyInteractableScript.EnsureNotOverlappingByTeleportation();
                    dialogueStarter.Execute(outhouseCopScript.DialogueableNpcScript);
                }
            }
            else
            {
                DialogueStarter dialogueStarter = outhouseCopScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("Demo_CopFromOuthouseDirectConfrontationShort_starter");
                outhouseCopScript.BotTalkKeyInteractableScript.EnsureNotOverlappingByTeleportation();
                dialogueStarter.Execute(outhouseCopScript.DialogueableNpcScript);
            }
        }
    }

    protected override void OutfitHasBeenUnlocked(Outfit outfit)
    {
        if (outfit.OutfitName.Contains("Police"))
        {
            _toCutsceneTriggerScript.gameObject.SetActive(true);
        }
    }

    public override void TriggerKeyHasFired(TriggerKeyInteractableScript triggerKeyInteractableScript)
    {
        if (triggerKeyInteractableScript.TriggerName == "to_cutscene")
        {
            if (OutfitSystem.Instance.CurrentOutfit.OutfitName.Contains("Police") == false)
            {
                PlayerDialogueableScript.Instance.SayLinesWrapper(_haveToWearUniformLine, colors: Colors.Blue);
                return;
            }

            BotScript copScript = UsefulFunctions.BotScriptWithTag(200);
            BotScript outhouseCopScript = UsefulFunctions.BotScriptWithTag(201);

            if ((copScript.State is State.Dead or State.Unconscious && IsBotOnTheRoad(copScript)) ||
                (outhouseCopScript.State is State.Dead or State.Unconscious && IsBotOnTheRoad(outhouseCopScript)))
            {
                Line randomHaveToMoveCopLine = _haveToMoveCopLines[Random.Range(0, _haveToMoveCopLines.Count)];
                PlayerDialogueableScript.Instance.SayLinesWrapper(randomHaveToMoveCopLine, colors: Colors.Blue);
                return;
            }

            _dialogueVersion = DetermineDialogueVersion();

            StartCoroutine(StartCutsceneCoroutine());
            _toCutsceneTriggerScript.gameObject.SetActive(false);
        }

        bool IsBotOnTheRoad(BotScript botScript)
        {
            return botScript.Position().y > 100.04f && botScript.Position().y < 100.2f;
        }
    }

    protected override void TeleporterCouldNotBeOpened(TeleporterScript teleporterScript)
    {
        if (teleporterScript.TeleporterTag == 100)
        {
            PlayerDialogueableScript.Instance.SayLinesWrapper(_doorLockedCouldTryPipe, colors: Colors.Blue);
        }
    }

    protected override void TeleporterStateHasChangedStatic(TeleporterScript teleporterScript, TeleporterState teleporterState,
        TeleporterState previousTeleporterState)
    {
        if (teleporterScript.TeleporterTag == 100 &&
            teleporterState == TeleporterState.Unlocked)
        {
            BotScript copInOuthouseScript = UsefulFunctions.BotScriptWithTag(201);

            if (_copLeftOuthouse && _copEnteredCheckpoint == false)// &&
                // copInOuthouseScript.GetCurrentAnyActionName() == "outhouse_cop_banging")
            {
                copInOuthouseScript.WipeAllTemporaryActions(); // This will force him to go to position inside the checkpoint
                copInOuthouseScript.ReturnToBaseAction();
                _copEnteredCheckpoint = true;
            }
        }
    }

    protected override void CarHasExploded(CarScript carScript)
    {
        if (carScript == _mercedesScript)
        {
            if (_tomatoes != null)
            {
                foreach (Transform tomato in _tomatoes.transform)
                {
                    if (Vector2.Distance(tomato.position, _mercedesScript.transform.position) < 5f)
                    {
                        if (tomato.TryGetComponent<Rigidbody2D>(out Rigidbody2D tomatoRigidbody))
                        {
                            Vector2 direction = (tomato.position - _mercedesScript.transform.position).normalized;
                            tomatoRigidbody.velocity = direction * 5f + new Vector2(0f, 1f);
                        }
                    }
                }
            }
        }
    }

    private DemoCheckpointDialogueVersion DetermineDialogueVersion()
    {
        BotScript copScript = UsefulFunctions.BotScriptWithTag(200);
        BotScript outhouseCopScript = UsefulFunctions.BotScriptWithTag(201);

        if (outhouseCopScript.State is not State.Dead and not State.Unconscious &&
            outhouseCopScript.PlayerRelationship.GetViewTowards() == ViewTowards.Friendly &&
            IsBotBlockedOff(outhouseCopScript) == false)
        {
            return DemoCheckpointDialogueVersion.CopTakingPart;
        }

        if (TryGetCopLyingOnTheRoadForCutscene(out BotScript preferableCopLyingScript))
        {
            if (preferableCopLyingScript.BotInventoryScript.OutfitLooted)
            {
                return DemoCheckpointDialogueVersion.CopLyingNakedOnTheRoad;
            }

            return DemoCheckpointDialogueVersion.CopLyingOnTheRoad;
        }

        if ((copScript.InHideout == false && copScript.BotInventoryScript.OutfitLooted && IsBotBlockedOff(copScript) == false) ||
            (outhouseCopScript.InHideout == false && outhouseCopScript.BotInventoryScript.OutfitLooted) && IsBotBlockedOff(outhouseCopScript) == false)
        {
            return DemoCheckpointDialogueVersion.DefaultWithExtraNakedCop;
        }

        return DemoCheckpointDialogueVersion.Default;
    }

    private bool IsBotBlockedOff(BotScript botScript)
    {
        TeleporterScript checkpointTeleporterScript = UsefulFunctions.TeleporterScriptWithTag(100);

        if (checkpointTeleporterScript.TeleporterState is TeleporterState.Locked &&
            botScript.Position().y < 30f)
        {
            return true;
        }

        return false;
    }

    private bool IsBotVisibleAroundTheRoad(BotScript botScript)
    {
        Vector2 position = botScript.Position();

        if (position.y > 99f && position.y < 101f && position.x > -20f && position.x < 0f)
        {
            return true;
        }

        return false;
    }

    private bool TryGetCopLyingOnTheRoadForCutscene(out BotScript preferableCopLyingScript) // Will return the one naked
    {
        preferableCopLyingScript = null;
        BotScript copScript = UsefulFunctions.BotScriptWithTag(200);
        BotScript outhouseCopScript = UsefulFunctions.BotScriptWithTag(201);

        if (copScript.State is State.Dead or State.Unconscious &&
            IsBotVisibleAroundTheRoad(copScript))
        {
            preferableCopLyingScript = copScript;
        }

        if (outhouseCopScript.State is State.Dead or State.Unconscious &&
            IsBotVisibleAroundTheRoad(outhouseCopScript))
        {
            if (preferableCopLyingScript != null && preferableCopLyingScript.BotInventoryScript.OutfitLooted)
            {
                return true;
            }

            preferableCopLyingScript = outhouseCopScript;
        }

        return preferableCopLyingScript != null;
    }

    public override void LineHasBeenReceived(Line line, TalkingScript talkingScript)
    {
        if (line.LineName == "Demo_RoadCutscene_bandit1_cough1_0" ||
            line.LineName == "Demo_RoadCutscene_bandit1_throat_hurts_0" ||
            line.LineName == "Demo_RoadCutscene_bandit1_heard_code_0")
        {
            DialogueSystem.Instance.SetCustomCameraPosition(new Vector2(-12.5f, 101.5f));
        }
        else if (line.LineName == "Demo_RoadCutscene_anton_what_is_that_0")
        {
            DialogueSystem.Instance.SetCustomCameraPosition(new Vector2(-12f, 101f));
        }
        else if (line.LineName == "Demo_RoadCutscene_driver_dont_need_0")
        {
            _mercedesScript.ConfigureAsMoving(1f);
            _mercedesScript.MoveTo(new Vector2(-21.5f, _mercedesScript.gameObject.transform.position.y), 6f, 1f);

            PlayerScript.Instance.WipeAllTemporaryActions();
            PlayerScript.Instance.AddTemporaryActionLast(new Action(ActionState.Walking, new Vector2(-13.5f, 100f), 0f, Direction.Left, "", true));
            PlayerScript.Instance.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(-13.5f, 100f), float.PositiveInfinity, Direction.Right, "", true));
        }
        else if (line.LineName == "Demo_RoadCutscene_driver_bribe_offer_0")
        {
            DialogueSystem.Instance.SetCustomCameraPosition(new Vector2(-12f, 101f));

            if (_dialogueVersion == DemoCheckpointDialogueVersion.CopTakingPart) // V4 cop taking place
            {
                BotScript outhouseCopScript = UsefulFunctions.BotScriptWithTag(201);

                outhouseCopScript.WipeAllTemporaryActions();
                outhouseCopScript.Spawn(new Vector2(-4f, 100.933f), shouldOpenAndCloseTargetTeleporter: true);
                outhouseCopScript.AddTemporaryActionLast(new Action(ActionState.Walking, new Vector2(-9.5f, 100.3f), 0f,
                    Direction.Left, "", true));
                outhouseCopScript.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(-9.5f, 100.3f),
                    float.PositiveInfinity, Direction.Left, "", true));
                outhouseCopScript.PlayerVisibilityTriggerScript.SetIsAbleToFire(false);
                outhouseCopScript.PlayerRelationship.SetViewTowards(ViewTowards.TotallyNeutral);
            }
        }
        else if (line.LineName == "Demo_RoadCutscene_bandit3_scared_0") // Optional cop ending
        {
            if (_dialogueVersion == DemoCheckpointDialogueVersion.DefaultWithExtraNakedCop)
            {
                BotScript copScript = UsefulFunctions.BotScriptWithTag(200);
                BotScript outhouseCopScript = UsefulFunctions.BotScriptWithTag(201);

                BotScript chosenCopScript = null;

                if (copScript.InHideout == false && copScript.BotInventoryScript.OutfitLooted)
                {
                    chosenCopScript = copScript;
                }
                else if (outhouseCopScript.InHideout == false && outhouseCopScript.BotInventoryScript.OutfitLooted)
                {
                    chosenCopScript = outhouseCopScript;
                }

                if (chosenCopScript == null)
                {
                    Debug.LogError("No cop found for optional cop ending in DemoCheckpointLevelAreaScript!");
                    return;
                }

                chosenCopScript.Spawn(new Vector2(-4f, 100.933f), shouldOpenAndCloseTargetTeleporter: true);
                chosenCopScript.AddTemporaryActionLast(new Action(ActionState.Running, new Vector2(-11f, 100.3f), 0f, Direction.Left, "", true));
                chosenCopScript.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(-11f, 100.3f), 4f, Direction.Left, "", true));
                chosenCopScript.AddTemporaryActionLast(new Action(ActionState.Running, new Vector2(20f, 100.3f), 0f, Direction.Right, "", true));
                chosenCopScript.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(20f, 100.3f), float.PositiveInfinity, Direction.Right, "", true));
                chosenCopScript.PlayerVisibilityTriggerScript.SetIsAbleToFire(false);

                chosenCopScript.PlayerRelationship.SetViewTowards(ViewTowards.TotallyNeutral);
            }
        }
    }

    public override void LinesWrapperHasEnded(LinesWrapper linesWrapper, TalkingScript talkingScript)
    {
        if (linesWrapper.LastLineName() == "Demo_RoadCutscene_anton_open_truck_0")
        {
            if (_dialogueVersion == DemoCheckpointDialogueVersion.CopLyingOnTheRoad ||
                _dialogueVersion == DemoCheckpointDialogueVersion.CopLyingNakedOnTheRoad)
            {
                DialogueSystem.Instance.PauseDialogue();
                StartCoroutine(ShowCopLyingCoroutine());
            }
        }
        if (linesWrapper.LastLineName() == "Demo_RoadCutscene_anton_what_is_that_0")
        {
            DialogueSystem.Instance.PauseDialogue();
            StartCoroutine(DriverAfraidCoroutine());
        }
        else if (linesWrapper.LastLineName() == "Demo_RoadCutscene_bandit2_im_from_ural_0")
        {
            if (_punchSoundObject != null)
            {
                _punchSoundObject.SetActive(true);
            }
        }
        else if (linesWrapper.LastLineName() == "Demo_RoadCutscene_driver_dont_need_0")
        {
            DialogueSystem.Instance.PauseDialogue();
            DialogueSystem.Instance.SetCustomCameraPosition(new Vector2(-12f, 101f));
            StartCoroutine(MercedesEnterCoroutine());
        }
        else if ((linesWrapper.LastLineName() == "Demo_RoadCutscene_driver_ripe_tomatoes_0" && _dialogueVersion != DemoCheckpointDialogueVersion.CopTakingPart) ||
                 (linesWrapper.LastLineName() == "Demo_RoadCutscene_cop_capture_him_0" && _dialogueVersion == DemoCheckpointDialogueVersion.CopTakingPart))
        {
            BotScript driverScript = UsefulFunctions.BotScriptWithTag(101);
            _gazelleScript.AddHumanoid(driverScript, HumanoidInCarState.Driver, new Vector2(1.5f, -0.13333f));
            _gazelleScript.CycleDoor(0);
        }
        else if (linesWrapper.LastLineName() == "Demo_RoadCutscene_bandit1_heard_code_0")
        {
            StartCoroutine(JumpingFromGazelleCoroutine());
        }
        else if (linesWrapper.LastLineName() == "Demo_RoadCutscene_gang_leader_on_knees_0")
        {
            StartCoroutine(MoveCameraBackToAfghansCoroutine());
        }
        else if (linesWrapper.LastLineName() == "Demo_RoadCutscene_bandit2_kill_them_0")
        {
            StartCoroutine(EngagingFireCoroutine());
        }
        else if (linesWrapper.LastLineName() == "Demo_RoadCutscene_gang_leader_one_enough_0")
        {
            StartCoroutine(KillTheCopCoroutine()); // V4
        }
    }

    protected override void DialogueHasExited(DialogueStarter dialogueStarter, ScriptableObject lastNode, bool force = false)
    {
        if (dialogueStarter.DialogueStarterName == "Demo_RoadCutscene_starter")
        {
            if (_dialogueVersion == DemoCheckpointDialogueVersion.DefaultWithExtraNakedCop)
            {
                BotScript gangLeaderScript = UsefulFunctions.BotScriptWithTag(104);
                gangLeaderScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("Demo_RoadCutsceneExtra_starter").Execute(gangLeaderScript.DialogueableNpcScript);
            }
        }
        else if (dialogueStarter.DialogueStarterName == "Demo_CopFromOuthouseDirectConfrontation_starter" ||
                 dialogueStarter.DialogueStarterName == "Demo_CopFromOuthouseDirectConfrontationShort_starter")
        {
            BotScript outhouseCopScript = UsefulFunctions.BotScriptWithTag(201);
            outhouseCopScript.PlayerRelationship.SetViewTowards(ViewTowards.AttackOnSight);
        }
        else if (dialogueStarter.DialogueStarterName == "Demo_CopFromOuthouseDisguised_starter")
        {
            TeleporterScript checkpointTeleporterScript = UsefulFunctions.TeleporterScriptWithTag(100);

            if (lastNode is NpcResponse npcResponse)
            {
                if (npcResponse.NpcResponseName == "Demo_CopFromOuthouseDisguised_cop_hands_up_response")
                {
                    BotScript outhouseCopScript = UsefulFunctions.BotScriptWithTag(201);
                    outhouseCopScript.PlayerRelationship.SetViewTowards(ViewTowards.AttackOnSight);

                    return;
                }
            }

            if (DoorKeySystem.IsDoorKeyWithNameTaken("Demo_CheckpointBoothKey", out _) &&// DoorKeySystem.IsDoorKeyOfTypeTaken(100, out _) &&
                checkpointTeleporterScript.TeleporterState is TeleporterState.Locked) // Means the teleporter is still locked and blocking the cop
            {
                BotScript outhouseCopScript = UsefulFunctions.BotScriptWithTag(201);

                DialogueStarter extraDialogueStarter = outhouseCopScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("Demo_CopFromOuthouseDisguisedExtra_starter");
                outhouseCopScript.BotTalkKeyInteractableScript.EnsureNotOverlappingByTeleportation();
                extraDialogueStarter.Execute(outhouseCopScript.DialogueableNpcScript);
            }
            else
            {
                BotScript outhouseCopScript = UsefulFunctions.BotScriptWithTag(201);
                outhouseCopScript.PlayerRelationship.SetViewTowards(ViewTowards.Friendly);
                outhouseCopScript.SetGeneralLines(_newOuthouseCopGeneralLines);
            }
        }
        else if (dialogueStarter.DialogueStarterName == "Demo_CopFromOuthouseDisguisedExtra_starter")
        {
            if (lastNode is PlayerResponse playerResponse)
            {
                if (playerResponse.PlayerResponseName == "Demo_CopFromOuthouseDisguisedExtra_player_give_key_response")
                {
                    DoorKeyScript doorKeyScript = DoorKeySystem.Instance.DoorKeyScriptWithTag(100);

                    if (doorKeyScript == null)
                    {
                        Debug.LogError("There is no DoorKeyScript with tag 100!");
                        return;
                    }

                    BotScript outhouseCopScript = UsefulFunctions.BotScriptWithTag(201);
                    DoorKeySystem.Instance.MoveKeyToBot(doorKeyScript, outhouseCopScript);

                    outhouseCopScript.PlayerRelationship.SetViewTowards(ViewTowards.Friendly);
                    outhouseCopScript.SetGeneralLines(_newOuthouseCopGeneralLines);
                }
            }
            else if (lastNode is NpcResponse npcResponse)
            {
                if (npcResponse.NpcResponseName == "Demo_CopFromOuthouseDisguisedExtra_cop_who_are_you_response")
                {
                    BotScript outhouseCopScript = UsefulFunctions.BotScriptWithTag(201);
                    outhouseCopScript.PlayerRelationship.SetViewTowards(ViewTowards.AttackOnSight);
                }
            }
        }
        else if (dialogueStarter.DialogueStarterName.Contains("Demo_RoadCutscene"))
        {
            PlayerScript.Instance.SetFrozenState(FrozenState.Cutscene);
            StartCoroutine(EndCutsceneCoroutine());
        }
    }

    private IEnumerator StartCutsceneCoroutine()
    {
        PlayerScript.Instance.SetFrozenState(FrozenState.Cutscene);
        PlayerScript.Instance.WipeAllTemporaryActions();
        PlayerScript.Instance.AddTemporaryActionLast(new Action(ActionState.Walking, new Vector2(-12.5f, 100f), 0f, Direction.Left, "", true));
        PlayerScript.Instance.AddTemporaryActionLast(new Action(ActionState.Custom, new Vector2(-12.5f, 100f), float.PositiveInfinity, Direction.Left, "", true, animationName: "Custom_Smoking", actsAsActionState: ActionState.Standing));

        yield return new WaitForSeconds(3f);

        _gazelleScript.ConfigureAsMoving(4f);
        _gazelleScript.MoveTo(new Vector2(-13f, _gazelleScript.gameObject.transform.position.y), 4f, 1f);
        _gazelleMusic.Play();

        EffectsScript.Instance.BlackScreenTransition.Play();
        PlayerScript.Instance.SetPosition(new Vector2(-12.5f, 100f));

        // Wait until the car is near the target position

        while (Mathf.Abs(_gazelleScript.gameObject.transform.position.x - (-13f)) > 0.5f)
        {
            yield return null;
        }

        PlayerScript.Instance.WipeAllTemporaryActions();
        PlayerScript.Instance.SetIsFlipped(false);
        yield return new WaitForSeconds(3f);

        PlayerScript.Instance.SetFrozenState(FrozenState.None);

        BotScript driverScript = UsefulFunctions.BotScriptWithTag(101);

        switch (_dialogueVersion)
        {
            case DemoCheckpointDialogueVersion.CopLyingOnTheRoad:
                driverScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("Demo_RoadCutsceneV2_starter").Execute(driverScript.DialogueableNpcScript);
                break;
            case DemoCheckpointDialogueVersion.CopLyingNakedOnTheRoad:
                driverScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("Demo_RoadCutsceneV3_starter").Execute(driverScript.DialogueableNpcScript);
                break;
            case DemoCheckpointDialogueVersion.CopTakingPart:
                driverScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("Demo_RoadCutsceneV4_starter").Execute(driverScript.DialogueableNpcScript);
                break;
            default:
                driverScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("Demo_RoadCutscene_starter").Execute(driverScript.DialogueableNpcScript);
                break;
        }

        DialogueSystem.Instance.SetCustomCameraPosition(new Vector2(-12f, 101f));
        _gazelleMusic.Stop();
        _buttonSwitchSound.Play();

        yield return new WaitForSeconds(0.5f);

        _gazelleScript.RemoveHumanoid(driverScript);
        _gazelleScript.CycleDoor(0);
        driverScript.SetPosition(new Vector2(-11.5f, 100f));

        driverScript.AddTemporaryActionFirst(new Action(ActionState.Standing, driverScript.Position(), float.PositiveInfinity, Direction.Left, "", true));
    }

    private IEnumerator ShowCopLyingCoroutine()
    {
        Vector2 previousCameraCustomPosition = DialogueSystem.Instance.CustomCameraPosition;

        if (TryGetCopLyingOnTheRoadForCutscene(out BotScript copLyingScript) == false)
        {
            Debug.LogError("No cop lying on the road found for ShowCopLyingCoroutine in DemoCheckpointLevelAreaScript!");
            DialogueSystem.Instance.UnpauseDialogue();
            yield break;
        }

        DialogueSystem.Instance.SetCustomCameraPosition(copLyingScript.Position() + new Vector2(0f, 1f));
        CameraScript.Main.SetDesiredCameraSize(2.5f);

        yield return new WaitForSeconds(2f);

        DialogueSystem.Instance.SetCustomCameraPosition(previousCameraCustomPosition);
        CameraScript.Main.SetDesiredCameraSize(3f);

        DialogueSystem.Instance.UnpauseDialogue();
    }

    private IEnumerator DriverAfraidCoroutine()
    {
        DialogueSystem.Instance.SetCustomCameraPosition(new Vector2(-11.5f, 101f));
        CameraScript.Main.SetDesiredCameraSize(2.5f);

        yield return new WaitForSeconds(0.5f);

        EffectsScript.Instance.VignetteTransition.PlayWithDuration(3f);
        _tinnitusSoundObject.SetActive(true);

        float timeSinceLastShake = 0f;
        float shakesPerSecond = 10f;

        while (EffectsScript.Instance.VignetteTransition.IsPlaying)
        {
            timeSinceLastShake += Time.deltaTime;

            if (timeSinceLastShake > 1f / shakesPerSecond)
            {
                timeSinceLastShake = 0f;
                CameraScript.Main.TriggerScreenShake(0.1f, 0.06f);
            }

            yield return null;
        }

        CameraScript.Main.SetDesiredCameraSize(3f);
        _tinnitusSoundObject.SetActive(false);
        DialogueSystem.Instance.UnpauseDialogue();

        MusicLevelController.Instance.PlayCustomMusicTrack("high");
    }

    private IEnumerator MercedesEnterCoroutine()
    {
        PlayerScript.Instance.SetIsFlipped(true);

        // Wait until the car is near the target position

        while (Mathf.Abs(_mercedesScript.gameObject.transform.position.x - (-21.75f)) > 0.5f)
        {
            if (_mercedesScript.gameObject.transform.position.x > -28f)
            {
                DialogueSystem.Instance.SetCustomCameraPosition(new Vector2(-19.5f, 101f));
            }

            yield return null;
        }

        MusicLevelController.Instance.PlayCustomMusicTrack("extra");

        yield return new WaitForSeconds(1f);

        _mercedesScript.CycleDoor(0);

        BotScript bandit1Script = UsefulFunctions.BotScriptWithTag(104);
        BotScript bandit2Script = UsefulFunctions.BotScriptWithTag(105);
        BotScript bandit3Script = UsefulFunctions.BotScriptWithTag(106);

        _mercedesScript.RemoveHumanoid(bandit1Script);
        _mercedesScript.RemoveHumanoid(bandit2Script);
        _mercedesScript.RemoveHumanoid(bandit3Script);

        bandit1Script.SetPosition(new Vector2(-21.25f, 100f));
        bandit2Script.SetPosition(new Vector2(-21.75f, 100.1f));
        bandit3Script.SetPosition(new Vector2(-22.25f, 100f));

        bandit1Script.SetIsFlipped(false);
        bandit2Script.SetIsFlipped(false);
        bandit3Script.SetIsFlipped(false);

        bandit1Script.WipeAllTemporaryActions();
        bandit2Script.WipeAllTemporaryActions();
        bandit3Script.WipeAllTemporaryActions();
        bandit1Script.AddTemporaryActionLast(new Action(ActionState.Standing, bandit1Script.Position(), 0.5f, Direction.Right, "", true));
        bandit1Script.AddTemporaryActionLast(new Action(ActionState.Walking, new Vector2(-18.25f, 100f), 0f, Direction.Right, "", true));
        bandit1Script.AddTemporaryActionLast(new Action(ActionState.Custom, new Vector2(-18.25f, 100f), float.PositiveInfinity, Direction.Right, "", true, animationName: "Bot_Aiming_WithGun_Straight", actsAsActionState: ActionState.Standing));
        bandit2Script.AddTemporaryActionLast(new Action(ActionState.Standing, bandit2Script.Position(), 0.5f, Direction.Right, "", true));
        bandit2Script.AddTemporaryActionLast(new Action(ActionState.Walking, new Vector2(-18.75f, 100.1f), 0f, Direction.Right, "", true));
        bandit2Script.AddTemporaryActionLast(new Action(ActionState.Custom, new Vector2(-18.75f, 100.1f), float.PositiveInfinity, Direction.Right, "", true, animationName: "Bot_Aiming_WithGun_Straight", actsAsActionState: ActionState.Standing));
        bandit3Script.AddTemporaryActionFirst(new Action(ActionState.Standing, bandit3Script.Position(), float.PositiveInfinity, Direction.Right, "", true));

        yield return new WaitForSeconds(0.2f);

        _mercedesScript.CycleDoor(1);

        yield return new WaitForSeconds(1.8f);

        DialogueSystem.Instance.SetCustomCameraPosition(new Vector2(-12f, 101f));
        DialogueSystem.Instance.UnpauseDialogue();
    }

    private IEnumerator JumpingFromGazelleCoroutine()
    {
        // Make sure player is facing left
        PlayerScript.Instance.WipeAllTemporaryActions();
        PlayerScript.Instance.SetIsFlipped(true);
        //

        DialogueSystem.Instance.PauseDialogue();

        BotScript bandit1Script = UsefulFunctions.BotScriptWithTag(102);
        BotScript bandit2Script = UsefulFunctions.BotScriptWithTag(103);

        _gazelleScript.MoveTo(new Vector2(100f, _gazelleScript.gameObject.transform.position.y), 10f, 2f);

        yield return new WaitForSeconds(0.5f);

        _gazelleScript.RemoveHumanoid(bandit1Script);
        _gazelleScript.RemoveHumanoid(bandit2Script);

        bandit1Script.SetPosition(new Vector2(-15f, 100f));
        bandit2Script.SetPosition(new Vector2(-15.5f, 100.1f));

        bandit1Script.SetIsFlipped(true);
        bandit2Script.SetIsFlipped(true);

        if (_tomatoes != null)
        {
            _tomatoes.SetActive(true);
        }

        DialogueSystem.Instance.SetCustomCameraPosition(new Vector2(-17.5f, 101f));

        bandit1Script.WipeAllTemporaryActions();
        bandit1Script.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(bandit1Script.Position().x, 100f), float.PositiveInfinity, Direction.Left, "", true));
        bandit2Script.WipeAllTemporaryActions();
        bandit2Script.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(bandit2Script.Position().x, 100f), float.PositiveInfinity, Direction.Left, "", true));

        yield return new WaitForSeconds(1f);

        CameraScript.Main.SetDesiredCameraSize(2.5f);
        DialogueSystem.Instance.SetCustomCameraPosition(new Vector2(-18f, 101f));
        yield return new WaitForSeconds(1f);

        DialogueSystem.Instance.UnpauseDialogue();
        // DialogueSystem.Instance.SetCustomCameraPosition(new Vector2(-21f, 101f));
    }

    private IEnumerator MoveCameraBackToAfghansCoroutine()
    {
        DialogueSystem.Instance.PauseDialogue();
        DialogueSystem.Instance.SetCustomCameraPosition(new Vector2(-17f, 101f));

        yield return new WaitForSeconds(0.5f);

        DialogueSystem.Instance.UnpauseDialogue();
    }

    private IEnumerator EngagingFireCoroutine()
    {
        DialogueSystem.Instance.PauseDialogue();
        CameraScript.Main.SetDesiredCameraSize(3f, useCustomSize: false);
        DialogueSystem.Instance.SetCustomCameraPosition(new Vector2(-17.5f, 101f));

        // DialogueSystem.Instance.SetCustomCameraPosition(new Vector2(-18f, 101f));

        RangedCombatBotScript banditGazelle1Script = UsefulFunctions.BotScriptWithTag(102) as RangedCombatBotScript;
        RangedCombatBotScript banditGazelle2Script = UsefulFunctions.BotScriptWithTag(103) as RangedCombatBotScript;

        RangedCombatBotScript banditMercedes1Script = UsefulFunctions.BotScriptWithTag(104) as RangedCombatBotScript;
        RangedCombatBotScript banditMercedes2Script = UsefulFunctions.BotScriptWithTag(105) as RangedCombatBotScript;
        RangedCombatBotScript banditMercedes3Script = UsefulFunctions.BotScriptWithTag(106) as RangedCombatBotScript;

        banditGazelle1Script.WipeAllTemporaryActions();
        banditGazelle1Script.AddTemporaryActionLast(new Action(ActionState.Custom, banditGazelle1Script.Position(), 0.5f, Direction.Left, "", true, animationName: "Bot_Aiming_WithGun_Up", ActionState.Standing));
        banditGazelle1Script.AddTemporaryActionLast(new Action(ActionState.Standing, banditGazelle1Script.Position(), float.PositiveInfinity, Direction.Left, "", true));

        banditGazelle2Script.WipeAllTemporaryActions();
        banditGazelle2Script.AddTemporaryActionLast(new Action(ActionState.Custom, banditGazelle2Script.Position(), 0.5f, Direction.Left, "", true, animationName: "Bot_Aiming_WithGun_Down", ActionState.Standing));
        banditGazelle2Script.AddTemporaryActionLast(new Action(ActionState.Standing, banditGazelle2Script.Position(), float.PositiveInfinity, Direction.Left, "", true));

        yield return new WaitForSeconds(0.5f);

        banditGazelle1Script.ForceShoot(banditMercedes2Script.Position() + new Vector2(0f, 1f));
        banditGazelle2Script.ForceShoot(banditMercedes2Script.Position() + new Vector2(0f, 1f));

        yield return new WaitForSeconds(0.5f);

        banditGazelle1Script.WipeAllTemporaryActions();
        banditGazelle1Script.AddTemporaryActionLast(new Action(ActionState.Custom, banditGazelle1Script.Position(), 0.5f, Direction.Left, "", true, animationName: "Bot_ThrowingGrenade", ActionState.Standing));
        banditGazelle1Script.AddTemporaryActionLast(new Action(ActionState.Standing, banditGazelle1Script.Position(), float.PositiveInfinity, Direction.Left, "", true));

        banditMercedes1Script.WipeAllTemporaryActions();
        banditMercedes1Script.AddTemporaryActionLast(new Action(ActionState.Custom, banditMercedes1Script.Position(), 1f, Direction.Right, "", true, animationName: "Bot_Aiming_WithGun_Straight", ActionState.Standing));
        banditMercedes1Script.AddTemporaryActionLast(new Action(ActionState.Standing, banditMercedes1Script.Position(), float.PositiveInfinity, Direction.Right, "", true));

        banditMercedes2Script.WipeAllTemporaryActions();
        banditMercedes2Script.AddTemporaryActionLast(new Action(ActionState.Custom, banditMercedes2Script.Position(), 1f, Direction.Right, "", true, animationName: "Bot_Aiming_WithGun_Straight", ActionState.Standing));
        banditMercedes2Script.AddTemporaryActionLast(new Action(ActionState.Standing, banditMercedes2Script.Position(), float.PositiveInfinity, Direction.Right, "", true));

        yield return new WaitForSeconds(0.5f);
        banditGazelle1Script.ForceThrowGrenade(new Vector2(-6f, 4f));

        yield return new WaitForSeconds(0.5f);
        banditMercedes1Script.ForceShoot(banditGazelle2Script.Position() + new Vector2(0f, 0.5f));
        banditMercedes2Script.ForceShoot(banditGazelle1Script.Position() + new Vector2(0f, 0.5f));
        banditMercedes3Script.DialogueableNpcScript.SayLinesWrapper(_grenadeLine);

        yield return new WaitForSeconds(2f);

        banditMercedes2Script.WipeAllTemporaryActions();
        banditMercedes2Script.AddTemporaryActionLast(new Action(ActionState.Standing, banditMercedes2Script.Position(), 1f, Direction.Left, "", true));

        yield return new WaitForSeconds(1f);

        banditMercedes1Script.WipeAllTemporaryActions();
        banditMercedes2Script.WipeAllTemporaryActions();

        banditMercedes1Script.AddTemporaryActionLast(new Action(ActionState.Walking, new Vector2(-16.5f, 100f), 0f, Direction.Right, "", true));
        banditMercedes1Script.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(-16.5f, 100f), float.PositiveInfinity, Direction.Right, "", true));
        banditMercedes2Script.AddTemporaryActionLast(new Action(ActionState.Walking, new Vector2(-17.5f, 100f), 0f, Direction.Right, "", true));
        banditMercedes2Script.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(-17.5f, 100f), float.PositiveInfinity, Direction.Right, "", true));

        if (_dialogueVersion == DemoCheckpointDialogueVersion.CopTakingPart) // Move the cop into the future camera size
        {
            BotScript outhouseCopScript = UsefulFunctions.BotScriptWithTag(201);

            outhouseCopScript.WipeAllTemporaryActions();
            outhouseCopScript.AddTemporaryActionLast(new Action(ActionState.Running, new Vector2(-14f, 100.3f), 0f,
                Direction.Left, "", true));
            outhouseCopScript.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(-14f, 100.3f),
                float.PositiveInfinity, Direction.Left, "", true));
        }

        yield return new WaitForSeconds(2f);

        DialogueSystem.Instance.UnpauseDialogue();
        DialogueSystem.Instance.SetCustomCameraPosition(new Vector2(-14f, 101f));
    }

    private IEnumerator KillTheCopCoroutine()
    {
        DialogueSystem.Instance.PauseDialogue();
        RangedCombatBotScript banditMercedes2Script = UsefulFunctions.BotScriptWithTag(105) as RangedCombatBotScript;

        banditMercedes2Script.WipeAllTemporaryActions();
        banditMercedes2Script.AddTemporaryActionLast(new Action(ActionState.Custom, banditMercedes2Script.Position(), 1f, Direction.Right, "", true, animationName: "Bot_Aiming_WithGun_Straight", ActionState.Standing));
        banditMercedes2Script.AddTemporaryActionLast(new Action(ActionState.Standing, banditMercedes2Script.Position(), float.PositiveInfinity, Direction.Right, "", true));

        yield return new WaitForSeconds(1f);

        ShotScript shotScript = banditMercedes2Script.ForceShoot(UsefulFunctions.BotScriptWithTag(201).Position() + new Vector2(0f, 0.5f));

        yield return new WaitForSeconds(1f);
        DialogueSystem.Instance.UnpauseDialogue();
    }

    protected override void BotHasDiedOrBecameUnconsious(BotScript botScript)
    {
        if (botScript.BotTag == 200 && _outhouseDestroyed == false)
        {
            _copLeftOuthouse = true;
            BotScript copInOuthouseScript = UsefulFunctions.BotScriptWithTag(201);
            copInOuthouseScript.PlayerVisibilityTriggerScript.SetIsAbleToFire(true);

            StartCoroutine(CopBangingCoroutine());
        }
        if (botScript.BotTag == 106)
        {
            // Make sure he is dead
            botScript.Die(lethal: true);
        }
    }

    private IEnumerator CopBangingCoroutine()
    {
        yield return new WaitForSeconds(0.5f);
        PlayerScript.Instance.SetFrozenState(FrozenState.Cutscene);

        MusicLevelController.Instance.PlayCustomMusicTrack("medium");

        _doorBangingSource.Play();
        yield return new WaitForSeconds(1f);
        CameraScript.Main.SetCameraMode<StaticCameraModeScript>();
        EffectsScript.Instance.BlackScreenTransition.Play();
        CameraScript.Main.ForceSetCameraPosition(new Vector2(-4f, 101.5f));
        CameraScript.Main.SetDesiredCameraPosition(new Vector2(-4f, 101.5f));
        BotScript copFromOuthouseScript = UsefulFunctions.BotScriptWithTag(201);
        copFromOuthouseScript.SetPosition(new Vector2(-4f, 100.93f));
        copFromOuthouseScript.DialogueableNpcScript.SayLinesWrapper(_copBangingLine);
        copFromOuthouseScript.WipeAllTemporaryActions();
        copFromOuthouseScript.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(-4f, 100.93f),
            float.PositiveInfinity, Direction.Left, "outhouse_cop_banging", true));

        copFromOuthouseScript.DialogueableNpcScript.TalkToLinePack.SetGeneralTalkToLines(new List<LineSet>());
        copFromOuthouseScript.SetGeneralLines(_newOuthouseCopGeneralLines);

        // Set the outhouse

        if (_outhouseStashScript != null && _outhouseDestroyed == false)
        {
            _outhouseStashScript.enabled = true;

            foreach (IStashable stashable in _outhouseStashScript.Stashables)
            {
                if (stashable.IsTaken == false)
                {
                    stashable.Activate();
                }
            }
        }

        //

        yield return new WaitForSeconds(5f);

        PlayerScript.Instance.SetFrozenState(FrozenState.None);
        CameraScript.Main.SetCameraMode<FollowPlayerCameraModeScript>();
        CameraScript.Main.ForceSetCameraPosition(PlayerScript.Instance.Position() + new Vector2(0f, 1f));
        EffectsScript.Instance.BlackScreenTransition.Play();
    }

    private IEnumerator EndCutsceneCoroutine()
    {
        EffectsScript.Instance.IntoBlackScreenTransition.Play();

        yield return new WaitForSeconds(1f);

        if (_gettingCapturedSource == null)
        {
            Debug.LogError("Getting captured source is null in DemoCheckpointLevelAreaScript!");
        }
        else
        {
            _gettingCapturedSource.Play();
        }

        yield return new WaitForSeconds(5f);

        SceneManager.LoadScene("Scenes/Demo/Basement/Demo Basement");
    }
}

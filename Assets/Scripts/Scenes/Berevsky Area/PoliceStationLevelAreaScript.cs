using System.Collections;
using UnityEngine;
using Kit.Saving;
using Kit.Camera;
using Kit.Dialogue;
using Kit.Lines;
using Kit.Interaction;
using Kit.Documents;
using Kit.Effects;
using Kit.Saving.PersistantVariables;

public class PoliceStationLevelAreaScript : LevelAreaScript, ISaveable
{
    [SerializeField]
    private DocumentScript nepilnyNote;
    [SerializeField]
    private GameObject passedOutCop;
    [SerializeField]
    private DoorScript _cellDoor;
    [SerializeField]
    private TeleporterScript toiletTeleporter;
    [SerializeField]
    private TeleporterScript cabinetTeleporter;
    [SerializeField]
    private AudioSource _punchAudioSource;
    [SerializeField]
    private Line _policemaneWillComebackLine;

    private BotScript _nepilnyScript;
    private BotScript _receptionCopScript;

    private TriggerStayScript _playerStandsNearBarsTriggerStayScript;

    protected override void Start()
    {
        base.Start();

        _receptionCopScript = UsefulFunctions.BotScriptWithTag(400);
        _nepilnyScript = UsefulFunctions.BotScriptWithTag(401);

        _playerStandsNearBarsTriggerStayScript = UsefulFunctions.TriggerStayWithName("player_stands_near_bars");
    }

    protected override void TriggerStayHasFired(TriggerStayScript triggerStayScript, GameObject initiatorObject)
    {
        if (triggerStayScript.TriggerName == "player_stands_near_bars")
        {
            _nepilnyScript.AddTemporaryActionLast(
                new Action(ActionState.Standing, _nepilnyScript.Position(), 2f, Direction.Left, "prisoner_looking_at_player", true));
            _nepilnyScript.AddTemporaryActionLast(
                new Action(ActionState.Standing, new Vector2(72.7f, 60.85f), 2f, Direction.Left, "prisoner_walked_up_to_player", true));
            //prisonerScript.AddTemporaryAction(new Action(ActionState.Standing, new Vector2(72.4f, 0.85f), 2f, IsFlipped.True, "standing_near_player", true));
            //prisonerScript.AddTemporaryAction(new Action(ActionState.Standing, new Vector2(72.4f, 0.85f), 9999f, IsFlipped.True, "", true));
        }
    }

    private bool _cellDoorUnlocked = false;

    protected override void DoorStateHasChanged(DoorScript doorScript, DoorState doorState, DoorState previousDoorState)
    {
        if (doorScript == _cellDoor && doorState == DoorState.Closed && previousDoorState == DoorState.Locked &&
            _cellDoorUnlocked == false)
        {
            _nepilnyScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("prisoner_freed_starter").
                Execute(_nepilnyScript.DialogueableNpcScript);
            _cellDoorUnlocked = true;
        }
    }

    protected override void DoorKeyHasBeenTaken(DoorKeyScript doorKeyScript)
    {
        if (doorKeyScript.DoorKeyTag == 400)
        {
            NotebookSystem.Instance.NoteWithName("BerevskyArea_Goal_NepilnyQuest_distract_or_break_in_note")?.CrossOut();
            NotebookSystem.Instance.NoteWithName("BerevskyArea_Goal_NepilnyQuest_free_nepilny_note")?.Use();
        }
    }

    protected override void ConversationHasExited(ConversationScript conversationScript, bool forced = false)
    {
        if (conversationScript.ConversationName == "police_requisitioned_items_conversation" && forced == false)
        {
            BotScript policemanToGoAway = UsefulFunctions.BotScriptWithTag(403);

            if (policemanToGoAway == null)
            {
                Debug.LogError("Police officer with tag 403 not found.");
                return;
            }

            policemanToGoAway.AddTemporaryActionLast(new Action(ActionState.Walking, new Vector2(65.6f, 77.83334f),
                direction: Direction.Right, actionName: "policeman_went_away"));
            policemanToGoAway.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(65.6f, 77.83334f),
                direction: Direction.Right, timeForExecution: 10f));

            NotebookSystem.Instance.NoteWithName("BerevskyArea_Fact_upper_room_weapons_note")?.Use();
        }
    }

    protected override void DialogueHasExited(DialogueStarter dialogueStarter, ScriptableObject lastNode, bool force = false)
    {
        if (dialogueStarter.DialogueStarterName == "police_receptionist_starter")
        {
            if (lastNode is NpcResponse)
            {
                NpcResponse npcResponse = (NpcResponse)lastNode;

                if (npcResponse.NpcResponseName == "police_receptionist_pipe_response")
                {
                    _receptionCopScript.WipeAllTemporaryActions();
                    _receptionCopScript.AddTemporaryActionLast(
                        new Action(ActionState.Walking, new Vector2(70.4f, 60.85f), 0f, Direction.DontCare, "cop_exiting_reception", true));
                    _receptionCopScript.AddTemporaryActionLast(
                        new Action(ActionState.Running, new Vector2(73.2f, -9.15f+60f), 0f, Direction.DontCare, "cop_going_into_bathroom", true));
                    _receptionCopScript.AddTemporaryActionLast(
                        new Action(ActionState.Standing, new Vector2(73.2f, -9.15f+60f), 5f, Direction.DontCare, "cop_standing_in_the_bathroom", true));

                    _receptionCopScript.SetForgetsToCloseDoorsAndTeleporters(true);
                    _receptionCopScript.DialogueableNpcScript.SetIsTalkingToDisabled(true);

                    StartCoroutine(CountTime());

                    _nepilnyScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("police_receptonist_pipe_nepilny_starter").
                        Execute(_nepilnyScript.DialogueableNpcScript);

                    if (_playerStandsNearBarsTriggerStayScript.IsAbleToFire)
                    {
                        _playerStandsNearBarsTriggerStayScript.SetIsAbleToFire(false);
                    }
                }
            }
        }
        else if (dialogueStarter.DialogueStarterName == "prisoner_freed_starter")
        {
            if (lastNode is NpcResponse)
            {
                NpcResponse npcResponse = (NpcResponse)lastNode;

                if (npcResponse.NpcResponseName == "prisoner_freed_ending_good_luck_response") // When freed Nepilny overall
                {
                    _didFreeNepilny = true;
                    toiletTeleporter.SetTeleporterState(TeleporterState.Blocked);

                    BotScript policemanScript = UsefulFunctions.BotScriptWithTag(400);Debug.Log("FREEING NEPILNYY");

                    _nepilnyScript.WipeAllTemporaryActions();

                    if (policemanScript.State is State.Dead or State.Unconscious)
                    {
                        _nepilnyScript.AddTemporaryActionLast(
                            new Action(ActionState.Running, new Vector2(66f, 60.85f), 0f, Direction.DontCare, "nepilny_leaves_police_station", true));
                    }
                    else
                    {
                        _nepilnyScript.AddTemporaryActionLast(
                            new Action(ActionState.Walking, new Vector2(72.5f, 63.85f), 0f, Direction.DontCare, "nepilny_reaches_the_bathroom", true));
                    }

                    NotebookSystem.Instance.NoteWithName("BerevskyArea_Goal_NepilnyQuest_free_nepilny_note")?.CrossOut();
                    NotebookSystem.Instance.NoteWithName("BerevskyArea_Goal_NepilnyQuest_visit_kosyan_note")?.Use(); // TODO: If already visited Kosyan? Then shouldn't do this. Check!!
                }
            }
        }
    }

    protected override void DialogueWillExecute(DialogueStarter dialogueStarter, DialogueableNpcScript dialogueableNpcScript)
    {
        if (dialogueStarter.DialogueStarterName == "police_receptionist_starter")
        {
            bool wasAttackedByNepilny = PersistantVariablesScript.Instance.GetVariable<bool>("WasAttackedByNepilny");
            bool knowsAboutYellingInThePark = PersistantVariablesScript.Instance.GetVariable<bool>("KnowsAboutYellingInThePark");

            dialogueStarter.GetPlayerResponseWithName("police_receptionist_prisoner_anton_0_response").SetHidden(wasAttackedByNepilny);
            dialogueStarter.GetPlayerResponseWithName("police_receptionist_prisoner_full_anton_0_response").SetHidden(wasAttackedByNepilny == false);
            dialogueStarter.GetPlayerResponseWithName("police_receptionist_park_anton_0_response").SetHidden(knowsAboutYellingInThePark == false);
        }
    }

    protected override void TemporaryActionHasEnded(Action temporaryAction, HumanoidScript humanoidScript)
    {
        if (temporaryAction.ActionName == "prisoner_walked_up_to_player")
        {
            _nepilnyScript.AddTemporaryActionLast(
                new Action(ActionState.Custom, new Vector2(72.7f, 60.85f), 0.25f, Direction.Left, "prisoner_prepare_to_punch", true, "Bot_PrepareToHeavyAttack", ActionState.Standing));
            _nepilnyScript.AddTemporaryActionLast(
                new Action(ActionState.Custom, new Vector2(72.7f, 60.85f), 0.25f, Direction.Left, "prisoner_punch", true, "Bot_HeavyAttack", ActionState.Standing));
        }
        else if (temporaryAction.ActionName == "prisoner_punch")
        {
            if (_playerStandsNearBarsTriggerStayScript.IsCurrentlyActive == false)
            {
                _nepilnyScript.WipeAllTemporaryActions();
                _nepilnyScript.ReturnToBaseAction();

                _playerStandsNearBarsTriggerStayScript.Reset();
            }
            else
            {
                CameraScript.Main.TriggerScreenShake(0.5f, 0.5f);
                _punchAudioSource.Play();

                PlayerScript.Instance.SetFrozenState(FrozenState.Cutscene);

                _receptionCopScript.AddTemporaryActionLast(
                    new Action(ActionState.Running, new Vector2(70.8f, 60.85f), 0f, Direction.DontCare, "cop_running_towards_prisoner", true));
                _receptionCopScript.AddTemporaryActionLast(
                    new Action(ActionState.Standing, new Vector2(70.8f, 60.85f), 2f, Direction.Right, "cop_assessing_the_situation_after_fight", true));

                PlayerScript.Instance.WipeAllTemporaryActions();
                PlayerScript.Instance.Teleport(new Vector2(70f, 60.85f), shouldOpenAndCloseOriginTeleporter: false, shouldOpenAndCloseTargetTeleporter: false);
                EffectsScript.Instance.BlackScreenTransition.Play();
                PlayerScript.Instance.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(70f, 60.85f), float.PositiveInfinity, Direction.Right, "", true));
            }
        }
        else if (temporaryAction.ActionName == "cop_running_towards_prisoner")
        {
            _nepilnyScript.WipeAllTemporaryActions();
            _nepilnyScript.ReturnToBaseAction();
        }
        else if (temporaryAction.ActionName == "cop_assessing_the_situation_after_fight")
        {
            _receptionCopScript.WipeAllTemporaryActions();
            _receptionCopScript.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(70.8f, 60.85f), float.PositiveInfinity, Direction.Right, "", true));

            _receptionCopScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("prisoner_fight_starter").
                Execute(_receptionCopScript.DialogueableNpcScript);
        }
        else if (temporaryAction.ActionName == "cop_going_towards_door")
        {
            
        }
        else if (temporaryAction.ActionName == "cop_exiting_reception")
        {
            cabinetTeleporter.SetTeleporterState(TeleporterState.Unlocked);
            cabinetTeleporter.ConnectedTeleporterScript.SetTeleporterState(TeleporterState.Unlocked);
        }
        else if (temporaryAction.ActionName == "cop_going_into_bathroom")
        {
            toiletTeleporter.SetTeleporterState(TeleporterState.Blocked);
        }
        else if (temporaryAction.ActionName == "cop_standing_in_the_bathroom")
        {
            if (_copWillLeaveTheBathroom)
            {
                _receptionCopScript.WipeAllTemporaryActions();
                _receptionCopScript.ReturnToBaseAction();

                _receptionCopScript.BotRelationships[0].SetViewTowards(ViewTowards.AttackOnSight);
                _nepilnyScript.BotRelationships[0].SetViewTowards(ViewTowards.AttackOnSight);

                toiletTeleporter.SetTeleporterState(TeleporterState.Unlocked);
            }
            else
            {
                _receptionCopScript.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(73.2f, -9.15f+60f), 1f, Direction.DontCare, "cop_standing_in_the_bathroom", true));
            }
        }
        else if (temporaryAction.ActionName == "nepilny_leaves_police_station")
        {
            _nepilnyScript.Despawn(new Vector2(30f, 50.85f), shouldOpenAndCloseOriginTeleporter: true);
        }
        else if (temporaryAction.ActionName == "nepilny_reaches_the_bathroom")
        {
            _nepilnyScript.Despawn(new Vector2(30f, 50.85f));

            _receptionCopScript.Despawn(new Vector2(30f, 50.85f));

            passedOutCop.SetActive(true);

            toiletTeleporter.SetTeleporterState(TeleporterState.Unlocked);
        }
        else if (temporaryAction.ActionName == "policeman_went_away")
        {
            BotScript policemanToGoAway = UsefulFunctions.BotScriptWithTag(403);

            if (policemanToGoAway == null)
            {
                Debug.LogError("Police officer with tag 403 not found.");
                return;
            }

            policemanToGoAway.DialogueableNpcScript.SayLinesWrapper(_policemaneWillComebackLine);
        }
    }

    protected override void BotHasDiedOrBecameUnconsious(BotScript botScript)
    {
        if (botScript.BotTag == _receptionCopScript.BotTag)
        {
            _nepilnyScript.WipeAllTemporaryActions();
            _nepilnyScript.AddTemporaryActionFirst(
                new Action(ActionState.Running, new Vector2(66f, 60.85f), 0f, Direction.DontCare, "nepilny_leaves_police_station", true));
            StartCoroutine(FIXDELETETHISLATERCoroutine());
        }
    }

    private IEnumerator FIXDELETETHISLATERCoroutine()
    {
        yield return new WaitForSeconds(0.5f);
        _nepilnyScript.WipeAllTemporaryActions();
        _nepilnyScript.AddTemporaryActionFirst(
            new Action(ActionState.Running, new Vector2(66f, 60.85f), 0f, Direction.DontCare, "nepilny_leaves_police_station", true));
        _nepilnyScript.PlayerRelationship.SetViewTowards(ViewTowards.TotallyNeutral);
    }

    protected override void DocumentHasBeenRead(DocumentScript documentScript, bool firstTime)
    {
        if (documentScript.DocumentName == "nepilny_note" && firstTime)
        {
            documentScript.SetHidden(true);
            NotebookSystem.Instance.NoteWithName("BerevskyArea_Goal_NepilnyQuest_distract_or_break_in_note")?.Use();
        }
        else if (documentScript.DocumentName == "police_reports" && firstTime)
        {
            NotebookSystem.Instance.NoteWithName("BerevskyArea_Fact_police_report_note")?.Use();
        }
        else if (documentScript.DocumentName == "calendar_police" && firstTime)
        {
            NotebookSystem.Instance.NoteWithName("BerevskyArea_Fact_police_station_code_note")?.Use();
        }
    }

    public override void LinesWrapperHasEnded(LinesWrapper linesWrapper, TalkingScript talkingScript)
    {
        if (linesWrapper.LastLineName() == "prisoner_fight_anton_0") // Cop finished his speech (after Nepilny hit the player)
        {
            _receptionCopScript.WipeAllTemporaryActions();
            _receptionCopScript.AddTemporaryActionLast(new Action(ActionState.Walking, new Vector2(70.3f, 60.85f), 
                0f, Direction.DontCare, "cop_going_towards_door", true));

            nepilnyNote.SetHidden(false);
            PersistantVariablesScript.Instance.SetVariable("WasAttackedByNepilny", true);
            PlayerScript.Instance.WipeAllTemporaryActions();
        }
        else if (linesWrapper.LastLineName() == "prisoner_freed_no_1")
        {
            NotebookSystem.Instance.NoteWithName("BerevskyArea_Fact_nepilny_about_kosyan_advice_note")?.Use();
        }
    }

    public override void LineHasBeenReceived(Line line, TalkingScript talkingScript)
    {
        if (line.LineName == "prisoner_fight_2") // Cop starts talking to the player after talking to Nepilny
        {
            _receptionCopScript.WipeAllTemporaryActions();
            _receptionCopScript.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(70.8f, 60.85f), float.PositiveInfinity, Direction.Left, "", true));
        }
    }

    protected override void TriggerDamageHasFired(TriggerDamageScript triggerDamageScript, GameObject initiatorObject)
    {
        if (triggerDamageScript.TriggerName == "pipe_cracked")
        {
            DialogueStarter receptionCopStarter = _receptionCopScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("police_receptionist_starter");

            receptionCopStarter.GetPlayerResponseWithName("police_receptionist_pipe_anton_0_response").SetHidden(false);
        }
    }

    private float _timeSinceCopWentToTheBathroom;
    private bool _copWillLeaveTheBathroom;
    private bool _didFreeNepilny;

    private IEnumerator CountTime()
    {
        while (_copWillLeaveTheBathroom == false)
        {
            _timeSinceCopWentToTheBathroom += Time.deltaTime;

            if ((_timeSinceCopWentToTheBathroom > 120f) && _didFreeNepilny)
            {
                _copWillLeaveTheBathroom = true;
            }

            yield return null;
        }
    }

    private void Update()
    {
        // if (nepilnyNote.DocumentScript.IsHidden == false && nepilnyNote.DocumentScript.HasBeenRead == false)
        // {
        //     nepilnyNote.transform.position = new Vector3(PlayerScript.Instance.Position().x, PlayerScript.Instance.Position().y, nepilnyNote.transform.position.z);
        // }
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetFloat("LevelAreaScript" + "PoliceStation" + "TimeSinceCopWentToTheBathroom", _timeSinceCopWentToTheBathroom, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool("LevelAreaScript" + "PoliceStation" + "CopWillLeaveTheBathroom", _copWillLeaveTheBathroom, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool("LevelAreaScript" + "PoliceStation" + "DidFreeNepilny", _didFreeNepilny, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool("LevelAreaScript" + "PoliceStation" + "CellDoorUnlocked", _cellDoorUnlocked, sceneSensitive: true);
    }

    public void Load()
    {
        _timeSinceCopWentToTheBathroom = SaveSystem.SavePrefs.GetFloat("LevelAreaScript" + "PoliceStation" + "TimeSinceCopWentToTheBathroom", sceneSensitive: true);
        _copWillLeaveTheBathroom = SaveSystem.SavePrefs.GetBool("LevelAreaScript" + "PoliceStation" + "CopWillLeaveTheBathroom", sceneSensitive: true);
        _didFreeNepilny = SaveSystem.SavePrefs.GetBool("LevelAreaScript" + "PoliceStation" + "DdidFreeNepilny", sceneSensitive: true);
        _cellDoorUnlocked = SaveSystem.SavePrefs.GetBool("LevelAreaScript" + "PoliceStation" + "CellDoorUnlocked", sceneSensitive: true);
    }
}

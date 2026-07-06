using System.Collections;
using System.Collections.Generic;
using Kit.Camera;
using Kit.Dialogue;
using Kit.Effects;
using UnityEngine;
using Kit.Saving;
using Kit.Lines;
using Kit.Saving.PersistantVariables;

public class HOAGrandmaQuestAreaScript : LevelAreaScript, ISaveable
{
    [SerializeField]
    private Line _nowCanGoToKosyanLine;
    [SerializeField]
    private List<Line> _grandmaFoundPigsHeadLines;
    [SerializeField]
    private TriggerKeyInteractableScript _takeBackroomPhotoTrigger;
    [SerializeField]
    private DoorKey _masterKey;
    [SerializeField]
    private ArtifactAdderScript _kgbGlassesAdderScript;
    [SerializeField]
    private DoorKeyScript _apartmentKeyScript;
    [SerializeField]
    private Line _whereIsHowLine;

    private GameObject _pigsHeadObject;

    private bool _talkedMainWithGrandma;
    private bool _didGrandmaSeePigsHead;

    protected override void PlayerVisibilityTriggerHasFired(PlayerVisibilityTriggerScript playerVisibilityTriggerScript)
    {
        if (playerVisibilityTriggerScript.PlayerVisibilityTriggerName.Contains("hoa_grandma"))
        {
            BotScript grandmaScript = UsefulFunctions.BotScriptWithTag(204);
            Vector2 grandmaPosition = grandmaScript.Position();

            if (_didGrandmaSeePigsHead)
            {
                DialogueStarter pigsHeadStarter = grandmaScript.DialogueableNpcScript.TalkToLinePack.
                    GetDialogueStarterWithName("BerevskyArea_GrandmaSwinehead_starter");
                pigsHeadStarter.Execute(grandmaScript.DialogueableNpcScript);
            }
            else if (grandmaPosition.x > 97f)
            {
                DialogueStarter stairsIntroduction = grandmaScript.DialogueableNpcScript.TalkToLinePack.
                    GetDialogueStarterWithName("BerevskyArea_GrandmaStairsIntroduction_starter");
                stairsIntroduction.Execute(grandmaScript.DialogueableNpcScript);
            }
            else
            {
                DialogueStarter randomEncounterStarter = grandmaScript.DialogueableNpcScript.TalkToLinePack.
                    GetDialogueStarterWithName("BerevskyArea_GrandmaRandomEncounter_starter");
                randomEncounterStarter.Execute(grandmaScript.DialogueableNpcScript);
            }

            grandmaScript.BotTalkKeyInteractableScript.EnsureNotOverlappingByTeleportation();
        }
    }

    public override void LinesWrapperHasEnded(LinesWrapper linesWrapper, TalkingScript talkingScript)
    {
        if (linesWrapper.LastLineName() == "BerevskyArea_GrandmaStairsIntroduction_grandma_no_refusals_0")
        {
            DialogueSystem.Instance.SetCustomScriptingEnabled(true);
            DialogueSystem.Instance.SetAutoFlipped(false);

            StartCoroutine(StairsIntroductionApartmentEntryCoroutine());
        }
        else if (linesWrapper.LastLineName() is "BerevskyArea_GrandmaStairsIntroduction_anton_not_much_time_0" or
                 "BerevskyArea_GrandmaRandomEncounter_grandma_where_did_you_appear_0")
        {
            GrandmaCocksTheGun();
        }
        else if (linesWrapper.LastLineName() == "BerevskyArea_GrandmaMain_babka_are_you_cop_0")
        {
            DialogueSystem.Instance.SetCustomScriptingEnabled(false);

            if (MusicLevelController.Instance.gameObject.activeSelf == false)
            {
                MusicLevelController.Instance.gameObject.SetActive(true);
            }

            BotScript grandmaScript = UsefulFunctions.BotScriptWithTag(204);
            grandmaScript.WipeAllTemporaryActions();
        }
        else if (linesWrapper.LastLineName() == "BerevskyArea_GrandmaMain_player_take_pills_0")
        {
            if (MusicLevelController.Instance.gameObject.activeSelf)
            {
                MusicLevelController.Instance.gameObject.SetActive(false);
            }
        }
        else if (linesWrapper.LastLineName() == "BerevskyArea_GrandmaMain_babka_sewer_or_password_1")
        {
            NotebookSystem.Instance.NoteWithName("BerevskyArea_Fact_sellers_apartment_worth_checking_note")?.Use();
        }
        else if (linesWrapper.LastLineName() == "BerevskyArea_GrandmaSwinehead_grandma_here_you_are_0")
        {
            if (_talkedMainWithGrandma)
            {
                DialogueSystem.Instance.ForceExitDialogue();
            }
        }
        else if (linesWrapper.LastLineName() == "BerevskyArea_GrandmaQuest_grandma_servelat_took_him_2")
        {
            if (_apartmentKeyScript.IsTaken || _kgbGlassesAdderScript.IsTaken)
            {
                DialogueSystem.Instance.ForceExitDialogue();
                BotScript grandmaScript = UsefulFunctions.BotScriptWithTag(204);
                grandmaScript.BotLineManagerScript.EnqueueCustomGeneralLine(_whereIsHowLine);
                grandmaScript.BotLineManagerScript.ForceAllowNewLines();

                grandmaScript.DialogueableNpcScript.SetIsTalkingToDisabled(true);
                NotebookSystem.Instance.NoteWithName("BerevskyArea_Goal_GrandmaQuest_report_to_grandma_note")?.CrossOut();
            }
            else
            {
                StartCoroutine(GrandmaGivesKGBGlassesCoroutine());
            }

            NotebookSystem.Instance.NoteWithName("BerevskyArea_Fact_general_about_klimov_note")?.Use();
        }
    }

    private void GrandmaCocksTheGun()
    {
        BotScript grandmaScript = UsefulFunctions.BotScriptWithTag(204);
        grandmaScript.WipeAllTemporaryActions();
        grandmaScript.AddTemporaryActionFirst(new Action(ActionState.Custom, new Vector2(83f, 21.85f), float.PositiveInfinity,
            direction: Direction.Right, isProtected: true, animationName: "Bot_Aiming_WithGun_Straight", actsAsActionState: ActionState.Standing));

        if (MusicLevelController.Instance.gameObject.activeSelf)
        {
            MusicLevelController.Instance.gameObject.SetActive(false);
        }

        ((RangedCombatBotScript)grandmaScript).ProduceGunCockSound();
    }

    private IEnumerator StairsIntroductionApartmentEntryCoroutine()
    {
        DialogueSystem.Instance.PauseDialogue();

        EffectsScript.Instance.LongerBlackScreenTransition.Play();
        PlayerScript.Instance.Teleport(new Vector2(88f, 21.85f), false, false);
        PlayerScript.Instance.SetIsFlipped(true);
        PlayerScript.Instance.WipeTemporaryActions();
        PlayerScript.Instance.AddTemporaryActionLast(new Action(ActionState.Walking, new Vector2(85f, 21.85f), isProtected: true));
        PlayerScript.Instance.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(85f, 21.85f), isProtected: true));
        PlayerScript.Instance.SetCustomCutsceneSpeed(true, 1.75f);

        BotScript grandmaScript = UsefulFunctions.BotScriptWithTag(204);
        grandmaScript.Teleport(new Vector2(87f, 21.85f));
        grandmaScript.WipeAllTemporaryActions();
        grandmaScript.AddTemporaryActionLast(new Action(ActionState.Walking, new Vector2(83f, 21.85f), isProtected: true));
        grandmaScript.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(83f, 21.85f), float.PositiveInfinity,
            direction: Direction.Left, isProtected: true));
        grandmaScript.PlayerVisibilityTriggerScript.SetIsAbleToFire(false);

        yield return new WaitForSeconds(3f);

        DialogueSystem.Instance.UnpauseDialogue();
    }

    private IEnumerator GrandmaGivesKGBGlassesCoroutine()
    {
        DialogueSystem.Instance.PauseDialogue();

        yield return new WaitForSeconds(1f);
        EffectsScript.Instance.BlackScreenTransition.Play();

        BotScript grandmaScript = UsefulFunctions.BotScriptWithTag(204);
        grandmaScript.Teleport(new Vector2(90.5f, 21.85f));

        yield return new WaitForSeconds(1f);

        _kgbGlassesAdderScript.TryTake();

        yield return new WaitForSeconds(0.5f);

        DialogueSystem.Instance.UnpauseDialogue();
    }

    protected override void DialogueHasExited(DialogueStarter dialogueStarter, ScriptableObject lastNode, bool force = false)
    {
        if (lastNode is PlayerResponse playerResponse)
        {
            if (playerResponse.PlayerResponseName is "BerevskyArea_GrandmaStairsIntroduction_anton_looking_scientist_truth_response" or 
                     "BerevskyArea_GrandmaRandomEncounter_anton_detective_response")
            {
                BotScript grandmaScript = UsefulFunctions.BotScriptWithTag(204);
                grandmaScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("BerevskyArea_GrandmaMain_starter"
                    ).Execute(grandmaScript.DialogueableNpcScript);
            }
            else if (playerResponse.PlayerResponseName ==
                     "BerevskyArea_GrandmaStairsIntroduction_anton_nowhere_leave_response")
            {
                PlayerScript.Instance.Teleport(new Vector2(99.6f, 18.85f));
                EffectsScript.Instance.BlackScreenTransition.Play();

                BotScript grandmaScript = UsefulFunctions.BotScriptWithTag(204);
                grandmaScript.WipeAllTemporaryActions();
                grandmaScript.ReturnToBaseAction();
            }
            else if (playerResponse.PlayerResponseName is "BerevskyArea_GrandmaRandomEncounter_anton_fight_response")
            {
                AggroGrandma();
            }
        }
        else if (lastNode is NpcResponse npcResponse)
        {
            if (npcResponse.NpcResponseName == "BerevskyArea_GrandmaMain_babka_shoots_response" ||
                     npcResponse.NpcResponseName == "BerevskyArea_GrandmaStairsIntroduction_grandma_youre_lying_response")
            {
                AggroGrandma();
            }
            else if (npcResponse.NpcResponseName is "BerevskyArea_GrandmaMain_babka_come_back_response" or // Quest given
                     "BerevskyArea_GrandmaMain_babka_dont_think_too_long_response")
            {
                BotScript grandmaScript = UsefulFunctions.BotScriptWithTag(204);
                grandmaScript.DialogueableNpcScript.SetIsTalkingToDisabled(false);
                PersistantVariablesScript.Instance.SetVariable("HOAGrandmaQuestGiven", true);
                _takeBackroomPhotoTrigger.gameObject.SetActive(true);

                NotebookSystem.Instance.NoteWithName("BerevskyArea_Goal_GrandmaQuest_get_into_seller_backroom_note")?.Use();
                NotebookSystem.Instance.NoteWithName("BerevskyArea_Fact_grandma_mentioned_gift")?.Use();
            }
            else if (npcResponse.NpcResponseName == "BerevskyArea_GrandmaSwinehead_why_skulking_around_response")
            {
                BotScript grandmaScript = UsefulFunctions.BotScriptWithTag(204);
                grandmaScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName(
                    "BerevskyArea_GrandmaMain_starter").Execute(grandmaScript.DialogueableNpcScript);
            }
            else if (npcResponse.NpcResponseName == "BerevskyArea_GrandmaQuest_grandma_come_for_tea_response")
            {
                BotScript grandmaScript = UsefulFunctions.BotScriptWithTag(204);
                grandmaScript.DialogueableNpcScript.SetIsTalkingToDisabled(true);
                NotebookSystem.Instance.NoteWithName("BerevskyArea_Goal_GrandmaQuest_report_to_grandma_note")?.CrossOut();
                NotebookSystem.Instance.NoteWithName("BerevskyArea_Fact_grandma_mentioned_gift")?.CrossOut();
            }
        }
    }

    protected override void BotViewTowardsPlayerSet(BotScript botScript, ViewTowards viewTowards, ViewTowardsUpdateRule viewTowardsUpdateRule)
    {
        if (botScript.BotTag is 204 && viewTowards is ViewTowards.AttackOnSight)
        {
            NotebookSystem.Instance.NoteWithName("BerevskyArea_Goal_GrandmaQuest_get_into_seller_backroom_note")?.CrossOut();
            NotebookSystem.Instance.NoteWithName("BerevskyArea_Goal_GrandmaQuest_blackmail_seller_for_discount_note")?.CrossOut();
            NotebookSystem.Instance.NoteWithName("BerevskyArea_Goal_GrandmaQuest_report_to_grandma_note")?.CrossOut();
        }
    }

    private void AggroGrandma()
    {
        BotScript grandmaScript = UsefulFunctions.BotScriptWithTag(204);

        grandmaScript.WipeAllTemporaryActions();
        grandmaScript.PlayerRelationship.SetViewTowards(ViewTowards.AttackOnSight);
        grandmaScript.RaiseAwareness(100f, PlayerScript.Instance.Position());

        if (MusicLevelController.Instance.gameObject.activeSelf == false)
        {
            MusicLevelController.Instance.gameObject.SetActive(true);
        }
    }

    protected override void DoorCouldNotBeOpened(DoorScript doorScript)
    {
        if (doorScript.DoorTag == 220) // Metal bars to the roof
        {
            BotScript grandmaScript = UsefulFunctions.BotScriptWithTag(204);

            if (grandmaScript.PlayerVisibilityTriggerScript.IsAbleToFire == false) // Already spoken to
            {
                return;
            }

            Vector2 closerPosition = new Vector2(90f, 21.85f);

            if (CameraScript.Main.IsWorldPositionInCameraView(closerPosition) == false)
            {
                grandmaScript.Teleport(closerPosition, false, false);
                grandmaScript.SetIsFlipped(false);
            }

            grandmaScript.WipeAllTemporaryActions();
            grandmaScript.AddTemporaryActionLast(new Action(ActionState.Walking, new Vector2(100.6f, 27.85f), isProtected: true));
        }
    }

    protected override void DialogueWillExecute(DialogueStarter dialogueStarter, DialogueableNpcScript dialogueableNpcScript)
    {
        if (dialogueStarter.DialogueStarterName == "BerevskyArea_GrandmaMain_starter")
        {
            BotScript grandmaScript = UsefulFunctions.BotScriptWithTag(204);
            grandmaScript.PlayerVisibilityTriggerScript.SetIsAbleToFire(false);
            _talkedMainWithGrandma = true;
        }
        else if (dialogueStarter.DialogueStarterName == "BerevskyArea_GrandmaRandomEncounter_starter")
        {
            if (MusicLevelController.Instance.gameObject.activeSelf)
            {
                MusicLevelController.Instance.gameObject.SetActive(false);
            }
        }
        else if (dialogueStarter.DialogueStarterName == "BerevskyArea_GrandmaQuest_starter")
        {
            dialogueStarter.GetPlayerResponseWithName("BerevskyArea_GrandmaQuest_player_show_photo_response").SetHidden(
                PersistantVariablesScript.Instance.GetVariable<bool>("HOAGrandmaQuestPhotoMade") == false);
            dialogueStarter.GetPlayerResponseWithName("BerevskyArea_GrandmaQuest_player_not_yet_granny_response").SetHidden(
                PersistantVariablesScript.Instance.GetVariable<bool>("HOAGrandmaQuestPhotoMade"));

            bool hasMasterKey = DoorKeySystem.IsDoorKeyTaken(_masterKey, out _);
            dialogueStarter.GetPlayerResponseWithName("BerevskyArea_GrandmaQuest_player_one_request_response").SetHidden(hasMasterKey);
        }
        else if (dialogueStarter.DialogueStarterName == "BerevskyArea_GrandmaSwinehead_starter")
        {
            BotScript grandmaScript = UsefulFunctions.BotScriptWithTag(204);
            grandmaScript.PlayerVisibilityTriggerScript.SetIsAbleToFire(false);
        }
    }

    protected override void ChooserHasBeenConfigured(Chooser chooser)
    {
        if (chooser.ChooserName == "BerevskyArea_GrandmaQuest_warehouse_discussion_chooser")
        {
            chooser.GetPlayerResponseWithName("BerevskyArea_GrandmaQuest_player_threatened_and_negotiated_response").SetHidden(
                PersistantVariablesScript.Instance.GetVariable<bool>("HOAGrandmaQuestPhotoShownToSeller") == false);
        }
    }

    protected override void ObjectVisibilityTriggerHasFired(ObjectVisibilityTriggerScript objectVisibilityTriggerScript,
        HumanoidScript initiatorHumanoid)
    {
        if (objectVisibilityTriggerScript.TriggerName == "pigs_head_trigger" && initiatorHumanoid is BotScript botScript && // HOA Grandma
            botScript.BotTag == 204)
        {
            Vector2? objectVisibilityTriggerPositionOnLines =
                PathFinding.PositionOnLines(objectVisibilityTriggerScript.transform.position);

            Vector2 objectVisibilityTriggerPosition;

            if (objectVisibilityTriggerPositionOnLines.HasValue)
            {
                objectVisibilityTriggerPosition = objectVisibilityTriggerPositionOnLines.Value;
            }
            else
            {
                objectVisibilityTriggerPosition = objectVisibilityTriggerScript.transform.position;
            }

            botScript.WipeAllTemporaryActions();
            botScript.AddTemporaryActionLast(new Action(ActionState.Walking, objectVisibilityTriggerPosition, isProtected: true));
            botScript.AddTemporaryActionLast(new Action(ActionState.Standing, objectVisibilityTriggerPosition, 5f,
                direction: Direction.DontCare, isProtected: true));

            botScript.BotLineManagerScript.EnqueueCustomGeneralLines(_grandmaFoundPigsHeadLines);
            botScript.BotLineManagerScript.ForceAllowNewLines();

            botScript.PlayerVisibilityTriggerScript.SetIsAbleToFire(true);

            _didGrandmaSeePigsHead = true;

            GLDialogueableNpcScript glDialogueableNpcScript = (GLDialogueableNpcScript)botScript.DialogueableNpcScript;

            if (glDialogueableNpcScript.DidInterrogate == false)
            {
                botScript.PlayerRelationship.SetViewTowards(ViewTowards.Friendly);
            }
        }
    }

    protected override void PlaceableWeaponHasBeenSpawned(PlaceableWeaponScript placeableWeaponScript, GameObject placedObject)
    {
        if (placeableWeaponScript.Weapon.WeaponName == "Pig's head")
        {
            _pigsHeadObject = placedObject;

            if (IsPigsHeadPlacedInGrandmaApartment()) // TODO: Disable the script so it does not get moved later?
            {
                PlayerDialogueableScript.Instance.SayLinesWrapper(_nowCanGoToKosyanLine);
                NotebookSystem.Instance.NoteWithName("BerevskyArea_Goal_KosyanQuest_drop_at_grandma_apartment_note")?.CrossOut();
                NotebookSystem.Instance.NoteWithName("BerevskyArea_Goal_KosyanQuest_return_to_kosyan_note")?.Use();
            }
        }
    }

    private bool IsPigsHeadPlacedInGrandmaApartment()
    {
        if (_pigsHeadObject == null)
        {
            return false;
        }

        return _pigsHeadObject.transform.position.x > 80f && _pigsHeadObject.transform.position.x < 97f &&
               _pigsHeadObject.transform.position.y > 21f && _pigsHeadObject.transform.position.y < 24f;
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool("HOAGrandmaQuestTalkedMainWithGrandma", _talkedMainWithGrandma, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool("HOAGrandmaQuestDidGrandmaSeePigsHead", _didGrandmaSeePigsHead, sceneSensitive: true);
    }

    public void Load()
    {
        if (PersistantVariablesScript.Instance.GetVariable<bool>("HOAGrandmaQuestGiven"))
        {
            _takeBackroomPhotoTrigger.gameObject.SetActive(true);
        }

        _talkedMainWithGrandma = SaveSystem.SavePrefs.GetBool("HOAGrandmaQuestTalkedMainWithGrandma", sceneSensitive: true);
        _didGrandmaSeePigsHead = SaveSystem.SavePrefs.GetBool("HOAGrandmaQuestDidGrandmaSeePigsHead", sceneSensitive: true);
    }
}

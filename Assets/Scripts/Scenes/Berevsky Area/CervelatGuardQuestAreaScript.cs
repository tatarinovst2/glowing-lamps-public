using System.Collections;
using System.Collections.Generic;
using Kit.Camera;
using Kit.Dialogue;
using Kit.Documents;
using Kit.Effects;
using Kit.Lines;
using Kit.Saving;
using UnityEngine;

public class CervelatGuardQuestAreaScript : LevelAreaScript, ISaveable
{
    private bool _knowsAboutThePlumberJob;
    private bool _firstTimeTalkingToCervelatGuard = true;
    private bool _logbookUpdated;

    [SerializeField]
    private Line _iCouldBypassHimAlongTheLedgeLine;
    [SerializeField]
    private ConversationScript _conversationAboutArticle;
    [SerializeField]
    private Document _updatedLogbookDocument;
    [SerializeField]
    private DocumentScript _documentScriptToUpdate;

    public override void LinesWrapperHasEnded(LinesWrapper linesWrapper, TalkingScript talkingScript)
    {
        if (linesWrapper.LastLineName() == "BerevskyArea_CervelatGangGuard_lets_go_comrade_0")
        {
            StartCoroutine(EnteringTheFactoryBuildingCoroutine());
        }
        else if (linesWrapper.LastLineName() == "BerevskyArea_CervelatGangGuard_story_part2_0")
        {
            StartCoroutine(EnteringTheRestroomCoroutine());
        }
    }

    protected override void DocumentHasBeenRead(DocumentScript documentScript, bool firstTime)
    {
        if (documentScript.DocumentName == "residential_notice_plumber" && firstTime)
        {
            _knowsAboutThePlumberJob = true;
        }
    }

    protected override void PlayerVisibilityTriggerHasFired(PlayerVisibilityTriggerScript playerVisibilityTriggerScript)
    {
        if (playerVisibilityTriggerScript.PlayerVisibilityTriggerName == "cervelat_guard_trigger")
        {
            if (playerVisibilityTriggerScript.BotScript.DialogueableNpcScript.TalkToLinePack
                .GetDialogueStarterWithName("BerevskyArea_CervelatGangGuardGoingToTheToilet_starter").IsOutdated) // Means we are done with the quest and inside the restroom
            {
                playerVisibilityTriggerScript.BotScript.DialogueableNpcScript.TalkToLinePack
                    .GetDialogueStarterWithName("BerevskyArea_CervelatGangGuardLeaving_starter").Execute(playerVisibilityTriggerScript.BotScript.DialogueableNpcScript);
                playerVisibilityTriggerScript.SetIsAbleToFire(false);
                playerVisibilityTriggerScript.BotScript.BotTalkKeyInteractableScript.EnsureNotOverlappingByTeleportation();
                return;
            }

            bool talkingToSuccessful = playerVisibilityTriggerScript.BotScript.BotTalkKeyInteractableScript.TryToTalkTo();

            if (talkingToSuccessful)
            {
                playerVisibilityTriggerScript.BotScript.BotTalkKeyInteractableScript.EnsureNotOverlappingByTeleportation();
            }
            else
            {
                Debug.LogError("Failed to start talk to cervelat guard from visibility trigger!");
            }
        }
        else if (playerVisibilityTriggerScript.PlayerVisibilityTriggerName == "other_cervelat_guards")
        {
            DialogueStarter dialogueStarter = playerVisibilityTriggerScript.BotScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName(
                "BerevskyArea_CervelatOtherGangGuards_starter");
            dialogueStarter.Execute(playerVisibilityTriggerScript.BotScript.DialogueableNpcScript);
            playerVisibilityTriggerScript.BotScript.BotTalkKeyInteractableScript.EnsureNotOverlappingByTeleportation();
        }
    }

    protected override void DialogueWillExecute(DialogueStarter dialogueStarter, DialogueableNpcScript dialogueableNpcScript)
    {
        if (dialogueStarter.DialogueStarterName == "BerevskyArea_CervelatGangGuard_starter")
        {
            PlayerResponse defaultOutfitResponse = dialogueStarter.GetPlayerResponseWithName("BerevskyArea_CervelatGangGuard_player_about_job_no_uniform_response");
            PlayerResponse plumberOutfitResponse =
                dialogueStarter.GetPlayerResponseWithName(
                    "BerevskyArea_CervelatGangGuard_player_about_job_with_uniform_response");

            if (_knowsAboutThePlumberJob == false)
            {
                defaultOutfitResponse.SetHidden(true);
                plumberOutfitResponse.SetHidden(true);
            }
            else
            {
                if (OutfitSystem.Instance.CurrentOutfit.OutfitName == "Plumber")
                {
                    defaultOutfitResponse.SetHidden(true);
                    plumberOutfitResponse.SetHidden(false);
                }
                else
                {
                    defaultOutfitResponse.SetHidden(false);
                    plumberOutfitResponse.SetHidden(true);
                }
            }
        }
    }

    protected override void DialogueHasExited(DialogueStarter dialogueStarter, ScriptableObject lastNode, bool force = false)
    {
        if (dialogueStarter.DialogueStarterName == "BerevskyArea_CervelatGangGuardGoingToTheToilet_starter")
        {
            _conversationAboutArticle.gameObject.SetActive(true);
        }
        else if (dialogueStarter.DialogueStarterName == "BerevskyArea_CervelatGangGuardNoDoorKey_starter")
        {
            BotScript cervelatGuardScript = UsefulFunctions.BotScriptWithTag(319);
            cervelatGuardScript.WipeAllTemporaryActions();
            cervelatGuardScript.ReturnToBaseAction();

            EffectsScript.Instance.BlackScreenTransition.Play();
            PlayerScript.Instance.Teleport(new Vector2(131f, 100.3f), false, false);
            PlayerScript.Instance.WipeAllTemporaryActions();
        }

        if (lastNode is NpcResponse npcResponse)
        {
            if (npcResponse.NpcResponseName == "BerevskyArea_CervelatGangGuard_thank_god_response")
            {
                PlayerScript.Instance.WipeAllTemporaryActions();

                BotScript cervelatGuardScript = UsefulFunctions.BotScriptWithTag(319);
                cervelatGuardScript.WipeAllTemporaryActions();
                cervelatGuardScript.AddTemporaryActionLast(new Action(ActionState.Custom, new Vector2(158f, -39.15f),
                    float.PositiveInfinity, Direction.Left, isProtected: true, actionName: "Smoking_In_Restroom",
                    animationName: "Bot_Custom_Smoking", actsAsActionState: ActionState.Standing));

                cervelatGuardScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("BerevskyArea_CervelatGangGuardGoingToTheToilet_starter"
                    ).Outdate();

                // cervelatGuardScript.PlayerVisibilityTriggerScript.SetIsAbleToFire(true);
            }
            else if (npcResponse.NpcResponseName == "BerevskyArea_CervelatOtherGangGuards_the_other_way_response")
            {
                PlayerScript.Instance.Teleport(new Vector2(157f, 0.85f), false, false);
                PlayerScript.Instance.SetIsFlipped(true);
            }
        }

        if (lastNode is PlayerResponse playerResponse)
        {
            if (playerResponse.PlayerResponseName == "BerevskyArea_CervelatGangGuard_player_turn_around_response")
            {
                PlayerScript.Instance.Teleport(new Vector2(131f, 100.4f), false, false);
                EffectsScript.Instance.BlackScreenTransition.Play();
                PlayerScript.Instance.SetIsFlipped(true);
                CameraScript.Main.SetDesiredCameraPosition(new Vector2(PlayerScript.Instance.Position().x - 1f, PlayerScript.Instance.Position().y + 1f)); // TODO: Why does this not work???
                CameraScript.Main.ForceSetCameraPosition(new Vector2(PlayerScript.Instance.Position().x - 1f, PlayerScript.Instance.Position().y + 1f)); // TODO: Why does this not work???

                if (_firstTimeTalkingToCervelatGuard)
                {
                    _firstTimeTalkingToCervelatGuard = false;
                    StartCoroutine(ShowTheLedgeCoroutine());
                }
            }
            else if (playerResponse.PlayerResponseName == "BerevskyArea_CervelatGangGuard_player_start_fight_response")
            {
                BotScript cervelatGuardScript = UsefulFunctions.BotScriptWithTag(319);
                cervelatGuardScript.PlayerVisibilityTriggerScript.SetIsAbleToFire(false);
                cervelatGuardScript.PlayerRelationship.SetViewTowards(ViewTowards.AttackOnSight);
            }
            else if (playerResponse.PlayerResponseName == "BerevskyArea_CervelatGangGuard_player_about_job_with_uniform_response")
            {
                BotScript cervelatGuardScript = UsefulFunctions.BotScriptWithTag(319);
                cervelatGuardScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("BerevskyArea_CervelatGangGuardGoingToTheToilet_starter"
                    ).Execute(cervelatGuardScript.DialogueableNpcScript);
                _conversationAboutArticle.gameObject.SetActive(false);

                // Set all cervelat gang members to neutral
                // Group cervelatGangGroup = GroupSystem.Instance.GetGroup("cervelat gang");

                // foreach (BotScript botScript in cervelatGangGroup.GetAllBotScripts())
                foreach (BotScript botScript in UsefulFunctions.BotScriptsWithTags(
                             new List<int> {300, 302, 303, 304, 305, 306, 307, 308, 310, 311, 312, 313, 314, 315, 317, 318, 319}))
                {
                    botScript.PlayerRelationship.AddOutfitException(OutfitSystem.Instance.GetOutfitByName("Plumber"), ViewTowards.TotallyNeutral);
                }
            }
            else if (playerResponse.PlayerResponseName == "BerevskyArea_CervelatOtherGangGuards_player_start_combat_response")
            {
                foreach (BotScript botScript in UsefulFunctions.BotScriptsWithTags(new List<int> { 307, 308, 309, 311 }))
                {
                    botScript.PlayerRelationship.SetViewTowards(ViewTowards.AttackOnSight, ViewTowardsUpdateRule.ActiveOnly);
                }
            }
        }
    }

    private IEnumerator ShowTheLedgeCoroutine()
    {
        PlayerScript.Instance.SetFrozenState(FrozenState.Cutscene);

        CameraScript.Main.SetCameraMode<StaticCameraModeScript>();
        CameraScript.Main.SetDesiredCameraPosition(new Vector2(129f, 103f));

        PlayerDialogueableScript.Instance.SayLinesWrapper(_iCouldBypassHimAlongTheLedgeLine);

        yield return new WaitForSeconds(5f);

        CameraScript.Main.SetCameraMode<FollowPlayerCameraModeScript>();
        PlayerScript.Instance.SetFrozenState(FrozenState.None);
    }

    private IEnumerator EnteringTheFactoryBuildingCoroutine()
    {
        DialogueSystem.Instance.PauseDialogue();

        BotScript cervelatGuardScript = UsefulFunctions.BotScriptWithTag(319);
        cervelatGuardScript.WipeAllTemporaryActions();
        cervelatGuardScript.AddTemporaryActionLast(new Action(ActionState.Walking, new Vector2(136.6f, 100.3f), isProtected: true));
        cervelatGuardScript.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(136.6f, 100.3f), float.PositiveInfinity, isProtected: true));
        PlayerScript.Instance.WipeAllTemporaryActions();
        PlayerScript.Instance.AddTemporaryActionLast(new Action(ActionState.Walking, new Vector2(135.8f, 100.3f), isProtected: true));
        PlayerScript.Instance.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(135.8f, 100.3f), float.PositiveInfinity, isProtected: true));
        PlayerScript.Instance.SetCustomCutsceneSpeed(true, 1.75f);

        yield return new WaitForSeconds(3f);

        TeleporterScript teleporterScript = UsefulFunctions.TeleporterScriptWithTag(611);

        if (teleporterScript.TeleporterState == TeleporterState.Locked &&
            cervelatGuardScript.BotInventoryScript.HasDoorKey(teleporterScript.DoorKeyToOpen) == false)
        {
            DialogueSystem.Instance.ForceExitDialogue();
            cervelatGuardScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("BerevskyArea_CervelatGangGuardNoDoorKey_starter").Execute(cervelatGuardScript.DialogueableNpcScript);
            yield break;
        }

        teleporterScript.UnlockWithKey();
        teleporterScript.ConnectedTeleporterScript?.SetTeleporterState(TeleporterState.Unlocked);

        yield return new WaitForSeconds(1f);

        PlayerScript.Instance.Teleport(new Vector2(136f, 0.85f));
        cervelatGuardScript.Teleport(new Vector2(136.5f, 0.85f));
        EffectsScript.Instance.BlackScreenTransition.Play();

        cervelatGuardScript.WipeAllTemporaryActions();
        cervelatGuardScript.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(136.5f, 0.85f), 1f, isProtected: true));
        cervelatGuardScript.AddTemporaryActionLast(new Action(ActionState.Walking, new Vector2(157.3f, 0.85f), isProtected: true));
        cervelatGuardScript.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(157.3f, 0.85f),
            float.PositiveInfinity, Direction.Left, isProtected: true));
        PlayerScript.Instance.WipeAllTemporaryActions();
        PlayerScript.Instance.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(136f, 0.85f), 1f, isProtected: true));
        PlayerScript.Instance.AddTemporaryActionLast(new Action(ActionState.Walking, new Vector2(156.7f, 0.85f), isProtected: true));
        PlayerScript.Instance.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(156.7f, 0.85f), float.PositiveInfinity, isProtected: true));

        yield return new WaitForSeconds(1f);

        DialogueSystem.Instance.UnpauseDialogue();

        yield return new WaitForSeconds(1f);

        BotScript ilyaScript = UsefulFunctions.BotScriptWithTag(300);
        ilyaScript.WipeAllTemporaryActions();
        ilyaScript.AddTemporaryActionLast(new Action(ActionState.Walking, new Vector2(138f, 0.85f), isProtected: true));
        ilyaScript.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(138f, 0.85f), 1f, isProtected: true));

        _logbookUpdated = true;
        _documentScriptToUpdate.UpdateDocument(_updatedLogbookDocument);
    }

    private IEnumerator EnteringTheRestroomCoroutine()
    {
        DialogueSystem.Instance.PauseDialogue();

        BotScript cervelatGuardScript = UsefulFunctions.BotScriptWithTag(319);

        PlayerScript.Instance.Teleport(new Vector2(157.5f, -39.15f));
        cervelatGuardScript.Teleport(new Vector2(157.0f, -39.15f));
        EffectsScript.Instance.BlackScreenTransition.Play();

        cervelatGuardScript.WipeAllTemporaryActions();
        cervelatGuardScript.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(157.0f, -39.15f), 1f, isProtected: true));
        cervelatGuardScript.AddTemporaryActionLast(new Action(ActionState.Walking, new Vector2(158f, -39.15f), isProtected: true));
        cervelatGuardScript.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(158f, -39.15f),
            float.PositiveInfinity, Direction.Right, isProtected: true));
        PlayerScript.Instance.WipeAllTemporaryActions();
        PlayerScript.Instance.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(157.5f, -39.15f), 1f, isProtected: true));
        PlayerScript.Instance.AddTemporaryActionLast(new Action(ActionState.Walking, new Vector2(160f, -39.15f), isProtected: true));
        PlayerScript.Instance.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(160f, -39.15f),
            float.PositiveInfinity, Direction.Left, isProtected: true));

        yield return new WaitForSeconds(1f);

        DialogueSystem.Instance.UnpauseDialogue();
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool("CervelatGuardQuest" + "KnowsAboutThePlumberJob", _knowsAboutThePlumberJob, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool("CervelatGuardQuest" + "FirstTimeTalkingToCervelatGuard", _firstTimeTalkingToCervelatGuard, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool("CervelatGuardQuest" + "LogbookUpdated", _logbookUpdated, sceneSensitive: true);
    }

    public void Load()
    {
        _knowsAboutThePlumberJob = SaveSystem.SavePrefs.GetBool("CervelatGuardQuest" + "KnowsAboutThePlumberJob", sceneSensitive: true);
        _firstTimeTalkingToCervelatGuard = SaveSystem.SavePrefs.GetBool("CervelatGuardQuest" + "FirstTimeTalkingToCervelatGuard",
            defaultValue: _firstTimeTalkingToCervelatGuard, sceneSensitive: true);
        _logbookUpdated = SaveSystem.SavePrefs.GetBool("CervelatGuardQuest" + "LogbookUpdated", sceneSensitive: true);

        if (_logbookUpdated)
        {
            _documentScriptToUpdate.UpdateDocument(_updatedLogbookDocument);
        }
    }
}

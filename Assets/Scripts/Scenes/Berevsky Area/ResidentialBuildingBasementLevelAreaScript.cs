using Kit.Dialogue;
using Kit.Lines;
using UnityEngine;

public class ResidentialBuildingBasementLevelAreaScript : LevelAreaScript
{
    // protected override void PlayerVisibilityTriggerHasFired(PlayerVisibilityTriggerScript playerVisibilityTriggerScript)
    // {
    //     if (playerVisibilityTriggerScript.PlayerVisibilityTriggerName == "hobo_nikita_intro")
    //     {
    //         BotScript hoboScript = UsefulFunctions.BotScriptWithTag(700);
    //
    //         if (hoboScript.IsExecutingBaseAction() == false)
    //         {
    //             return;
    //         }
    //
    //         hoboScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("hobo_nikita_intro_starter").Execute(hoboScript.DialogueableNpcScript);
    //     }
    // }

    protected override void PlayerResponseHasBeenChosen(PlayerResponse playerResponse)
    {
        if (playerResponse.PlayerResponseName == "BerevskyArea_Hobo_player_looking_for_person_response")
        {
            NotebookSystem.Instance.NoteWithName("BerevskyArea_Fact_hobo_asks_for_vodka_note")?.Use();
        }
        else if (playerResponse.PlayerResponseName == "BerevskyArea_Hobo_player_give_vodka_response")
        {
            NotebookSystem.Instance.NoteWithName("BerevskyArea_Fact_hobo_asks_for_vodka_note")?.CrossOut();
        }
    }

    protected override void DialogueWillExecute(DialogueStarter dialogueStarter, DialogueableNpcScript dialogueableNpcScript)
    {
        if (dialogueStarter.DialogueStarterName == "BerevskyArea_Hobo_starter")
        {
            PlayerResponse giveVodkaResponse = dialogueStarter.GetPlayerResponseWithName("BerevskyArea_Hobo_player_give_vodka_response");
            PlayerResponse whyVodkaResponse = dialogueStarter.GetPlayerResponseWithName("BerevskyArea_Hobo_player_why_vodka_response");

            PlayerResponse lookingForAManResponse =
                dialogueStarter.GetPlayerResponseWithName("BerevskyArea_Hobo_player_looking_for_person_response");

            giveVodkaResponse.SetHidden(lookingForAManResponse.HasBeenUsed == false);
            whyVodkaResponse.SetHidden(lookingForAManResponse.HasBeenUsed == false);
        }
        else if (dialogueStarter.DialogueStarterName == "BerevskyArea_HoboInterrogation_starter")
        {
            BotScript hoboScript = UsefulFunctions.BotScriptWithTag(700);
            DialogueStarter introductoryDialogueStarter = hoboScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("BerevskyArea_HoboIntroductory_starter");

            introductoryDialogueStarter.Outdate();
        }
    }

    public override void LinesWrapperHasEnded(LinesWrapper linesWrapper, TalkingScript talkingScript)
    {
        if (linesWrapper.LastLineName() == "BerevskyArea_Hobo_tells_story_4")
        {
            NotebookSystem.Instance.NoteWithName("BerevskyArea_Fact_general_about_klimov_note")?.Use();
        }
    }

    protected override void DialogueHasExited(DialogueStarter dialogueStarter, ScriptableObject lastNode, bool force = false)
    {
        if (dialogueStarter.DialogueStarterName == "BerevskyArea_HoboIntroductory_starter")
        {
            BotScript hoboScript = UsefulFunctions.BotScriptWithTag(700);

            hoboScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("BerevskyArea_Hobo_starter").Execute(hoboScript.DialogueableNpcScript);
        }
    }

    public override void TriggerKeyHasFired(TriggerKeyInteractableScript triggerKeyInteractableScript)
    {
        if (triggerKeyInteractableScript.TriggerName == "passage_explained_by_hobo")
        {
            BotScript hoboScript = UsefulFunctions.BotScriptWithTag(700);

            hoboScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("BerevskyArea_HoboPassage_starter").Execute(hoboScript.DialogueableNpcScript);
        }
    }

    // TODO: If the 702 is gone, then we should exit the introductory dialogue prematurely

    protected override void TeleporterStateHasChangedStatic(TeleporterScript teleporterScript, TeleporterState teleporterState,
        TeleporterState previousTeleporterState)
    {
        if (teleporterScript.TeleporterTag == 706 && teleporterState is TeleporterState.Unlocked or TeleporterState.Smashed)
        {
            BotScript sellerScript = UsefulFunctions.BotScriptWithTag(500);
            DialogueStarter dialogueStarter = sellerScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("seller_starter");

            dialogueStarter.GetPlayerResponseWithName("store_door_anton_opened_0_response").SetHidden(false);

            NotebookSystem.Instance.NoteWithName("BerevskyArea_Goal_SellerQuest_find_a_way_to_open_basement_door_note")?.CrossOut();
            NotebookSystem.Instance.NoteWithName("BerevskyArea_Goal_SellerQuest_report_to_seller_note")?.Use();
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.Localization;
using Kit.Dialogue;
using Kit.Lines;
using Kit.UI;

public class TestBuildingScript : MainScript
{
    protected override void Start()
    {
        base.Start();
    }

    protected override void WillNotLoadSave()
    {
        base.WillNotLoadSave();

        //Quest troublesOfATesterQuest = QuestSystem.Instance.FindQuestWithName("Troubles_of_a_tester");
        //troublesOfATesterQuest.FindGoalWithName("Talk_to_a_stranger").SetGoalState(GoalOrQuestState.Active);
    }

    public override void CustomActionIsBeingPerformedByBot(BotScript botScript, string actionName)
    {
        base.CustomActionIsBeingPerformedByBot(botScript, actionName);

        //botScript._movementDirection = MovementDirection.None;
        botScript.TryChangeAnimationName("Bot_Smoking_00");
    }

    // public override void TemporaryActionHasEnded(Action temporaryAction)
    // {
    //     base.TemporaryActionHasEnded(temporaryAction);
    //
    //     if (temporaryAction.ActionName == "Standing_after_running_0")
    //     {
    //         PlayerScript.Instance.SetFrozenState(FrozenState.None);
    //     }
    // }

    private bool playerTalkedToAStranger = false;

    // TODO: This was uncommented. Fix if need to play the level again.
    // public override void LinesWrapperHasEnded(LinesWrapper linesWrapper, TalkingScript talkingScript)
    // {
    //     base.LinesWrapperHasEnded(linesWrapper, talkingScript);
    //     string lineSetName = linesWrapper.LastLineName();
    //
    //     if (lineSetName is "Line_wont_threaten_me" or "Line_what_the_hell")
    //     {
    //         BotScript targetBotScript = UsefulFunctions.BotScriptWithTag(100);
    //
    //         // Set enemy to attack the player immediatly
    //
    //         targetBotScript.SetState(State.Combat);
    //
    //         // Set attitude towards player to attack the player
    //
    //         if (targetBotScript.TryReturnPlayerHostile(out var playerHostile))
    //         {
    //             playerHostile.SetViewTowards(ViewTowards.AttackOnSight);
    //         }
    //     }
    //     else if (lineSetName == "Line_ok_go_then")
    //     {
    //         BotScript targetBotScript = UsefulFunctions.BotScriptWithTag(100);
    //
    //         // Set enemyState to chill
    //
    //         targetBotScript.SetState(State.Standing);
    //
    //         // Set attitude to neutralOnWatch for all bots under N104's command
    //
    //         for (int i = 0; i < BotScripts.Count; i++)
    //         {
    //             BotScript oneBotScript = BotScripts[i].GetComponent<BotScript>();
    //
    //             if (oneBotScript.DoesBelongToGroup)
    //             {
    //                 if (oneBotScript.GetGroup().GroupName == "House Security")
    //                 {
    //                     if (oneBotScript.TryReturnPlayerHostile(out var playerHostile))
    //                     {
    //                         playerHostile.SetViewTowards(ViewTowards.NeutralButOnWatch);
    //                     }
    //                 }
    //             }
    //         }
    //
    //         // Show message
    //
    //         TextData messageData = new TextData("Нейтральная территория"); // TODO: Temporary solution
    //         UIMessagePresenterControllerScript.Instance.ShowMessage(messageData, UIMessageColorScheme.Default, 3f);
    //     }
    //
    //     if (lineSetName == "Line_test_smth")
    //     {
    //         BotScript targetBotScript = UsefulFunctions.BotScriptWithTag(112);
    //
    //         targetBotScript.WipeAllTemporaryActions();
    //         targetBotScript.AddTemporaryActionLast(new Action(ActionState.Walking, new Vector2(-20f, -1f), isProtected:true));
    //         targetBotScript.AddTemporaryActionLast(new Action(ActionState.MovingBasedOnPlayer, new Vector2(32f, -2.5f), isProtected:true));
    //
    //         PlayerScript.Instance.SetFrozenState(FrozenState.Cutscene);
    //         PlayerScript.Instance.AddTemporaryActionLast(new Action(ActionState.Walking, new Vector2(-15f, -1f), isProtected:true));
    //         PlayerScript.Instance.AddTemporaryActionLast(new Action(ActionState.Running, new Vector2(32f, -2.5f), isProtected:true));
    //         PlayerScript.Instance.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(32f, -2.5f), timeForExecution:1f, actionName:"Standing_after_running_0", isProtected:true));
    //     }
    //
    //     if (lineSetName is "Line_review_button" or "Line_combat_explanation1" or "Line_test_smth")
    //     {
    //         playerTalkedToAStranger = true;
    //     }
    //
    //     if ((lineSetName == "Line_goodbye_then") && playerTalkedToAStranger)
    //     {
    //         //QuestSystem.Instance.FindQuestWithName("Troubles_of_a_tester").FindGoalWithName("Talk_to_a_stranger").SetGoalState(GoalOrQuestState.Finished);
    //     }
    // }

    public DialogueStarter dialogueStarter;

    protected override void Update()
    {
        base.Update();
    }
}

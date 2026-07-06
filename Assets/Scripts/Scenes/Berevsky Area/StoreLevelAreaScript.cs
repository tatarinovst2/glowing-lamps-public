using System.Collections;
using UnityEngine;
using Kit.Saving;
using Kit.Dialogue;
using Kit.Effects;
using Kit.Lines;
using Kit.Saving.PersistantVariables;

public class StoreLevelAreaScript : LevelAreaScript
{
    [SerializeField]
    private StoreScript _storeScript;
    [SerializeField]
    private DoorScript _illegalPartStoreDoor;
    [SerializeField]
    private Line _letsShowThisToTheSellerLine;

    protected override void DialogueHasExited(DialogueStarter dialogueStarter, ScriptableObject lastNode, bool force = false)
    {
        if (dialogueStarter.DialogueStarterName == "BerevskyArea_StoreSeller_starter")
        {
            if (lastNode is NpcResponse npcResponse)
            {
                if (npcResponse.NpcResponseName == "BerevskyArea_StoreSeller_door_seller_opened_4_response")
                {
                    _illegalPartStoreDoor.SetDoorState(DoorState.OpenedLeft, playSound: true);
                    _storeScript.ProvideAccessToIllegalZone();
                }
            }
            else if (lastNode is PlayerResponse playerResponse)
            {
                if (playerResponse.PlayerResponseName ==
                    "BerevskyArea_StoreSeller_grandma_quest_anton_lenins_wit_response")
                {
                    NotebookSystem.Instance.NoteWithName("BerevskyArea_Goal_GrandmaQuest_blackmail_seller_for_discount_note")?.CrossOut();
                    NotebookSystem.Instance.NoteWithName("BerevskyArea_Goal_GrandmaQuest_report_to_grandma_note")?.Use();
                }
            }
        }
    }

    protected override void ChooserHasBeenConfigured(Chooser chooser)
    {
        if (chooser.ChooserName == "BerevskyArea_StoreSeller_story_chooser")
        {
            PlayerResponse playerResponse = chooser.GetPlayerResponseWithName("BerevskyArea_StoreSeller_story_anton_two_men_response");

            if (PersistantVariablesScript.Instance.GetVariable<bool>("DidTalkToWomanInThePark") ||
                PersistantVariablesScript.Instance.GetVariable<bool>("OverheardWomanInThePark"))
            {
                playerResponse.SetHidden(false);
            }
            else
            {
                playerResponse.SetHidden(true);
            }
        }
    }

    public override void LinesWrapperHasEnded(LinesWrapper linesWrapper, TalkingScript talkingScript)
    {
        if (linesWrapper.LastLineName() == "BerevskyArea_StoreSeller_seller_open_the_door_4")
        {
            NotebookSystem.Instance.NoteWithName("BerevskyArea_Goal_SellerQuest_find_a_way_to_open_basement_door_note")?.Use();
        }
    }

    protected override void ConversationHasExited(ConversationScript conversationScript, bool forced = false)
    {
        if (conversationScript.ConversationName == "grandma_inflation")
        {
            BotScript grandmaScript = UsefulFunctions.BotScriptWithTag(502);

            grandmaScript.WipeAllTemporaryActions();

            grandmaScript.AddTemporaryActionLast(new Action(ActionState.Walking, new Vector2(52.9f, 0.85f),
                isProtected: true, actionName: "store_grandma_leaving"));
        }
    }

    protected override void TemporaryActionHasEnded(Action temporaryAction, HumanoidScript humanoidScript)
    {
        if (temporaryAction.ActionName == "store_grandma_leaving")
        {
            BotScript botScript = UsefulFunctions.BotScriptWithTag(502);
            botScript.Despawn(new Vector2(31f, 50.85f), true);
        }
    }

    public override void TriggerKeyHasFired(TriggerKeyInteractableScript triggerKeyInteractableScript)
    {
        if (triggerKeyInteractableScript.TriggerName == "make_a_backroom_photo")
        {
            PersistantVariablesScript.Instance.SetVariable("HOAGrandmaQuestPhotoMade", true);
            StartCoroutine(MakingAPhotoCoroutine());
        }
    }

    private IEnumerator MakingAPhotoCoroutine()
    {
        EffectsScript.Instance.LongerBlackScreenTransition.Play();

        yield return new WaitForSeconds(1f);

        PlayerDialogueableScript.Instance.SayLinesWrapper(_letsShowThisToTheSellerLine);

        NotebookSystem.Instance.NoteWithName("BerevskyArea_Goal_GrandmaQuest_get_into_seller_backroom_note")?.CrossOut();
        NotebookSystem.Instance.NoteWithName("BerevskyArea_Goal_GrandmaQuest_blackmail_seller_for_discount_note")?.Use();
    }

    protected override void PlayerResponseHasBeenChosen(PlayerResponse playerResponse)
    {
        if (playerResponse.PlayerResponseName == "BerevskyArea_StoreSeller_grandma_quest_anton_show_photo_response")
        {
            PersistantVariablesScript.Instance.SetVariable("HOAGrandmaQuestPhotoShownToSeller", true);
        }
        else if (playerResponse.PlayerResponseName is "BerevskyArea_StoreSeller_door_anton_opened_0_response" or "BerevskyArea_StoreSeller_door_anton_opened_and_entered_0_response")
        {
            NotebookSystem.Instance.NoteWithName("BerevskyArea_Goal_SellerQuest_report_to_seller_note")?.CrossOut();
        }
    }

    protected override void BotViewTowardsPlayerSet(BotScript botScript, ViewTowards viewTowards, ViewTowardsUpdateRule viewTowardsUpdateRule)
    {
        if (botScript.BotTag is 500 && viewTowards == ViewTowards.AttackOnSight)
        {
            NotebookSystem.Instance.NoteWithName("BerevskyArea_Goal_SellerQuest_find_a_way_to_open_basement_door_note")?.CrossOut();
            NotebookSystem.Instance.NoteWithName("BerevskyArea_Goal_SellerQuest_report_to_seller_note")?.CrossOut();
        }
    }

    protected override void DialogueWillExecute(DialogueStarter dialogueStarter, DialogueableNpcScript dialogueableNpcScript)
    {
        if (dialogueStarter.DialogueStarterName == "BerevskyArea_StoreSeller_starter")
        {
            dialogueStarter.GetPlayerResponseWithName("BerevskyArea_StoreSeller_grandma_quest_anton_show_photo_response").
                SetHidden(PersistantVariablesScript.Instance.GetVariable<bool>("HOAGrandmaQuestPhotoMade") == false);
        }
    }
}

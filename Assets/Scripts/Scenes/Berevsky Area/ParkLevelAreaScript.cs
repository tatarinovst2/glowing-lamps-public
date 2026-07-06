using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using Kit.Saving;
using UnityEngine.Serialization;
using Kit.Dialogue;
using Kit.Effects;
using Kit.Lines;
using Kit.Items;
using Kit.Interaction;
using Kit.Saving.PersistantVariables;

public class ParkLevelAreaScript : LevelAreaScript, ISaveable
{
    [Header("Main variables")]
    
    [SerializeField]
    [FormerlySerializedAs("parkWomanRandomLines")]
    private List<Line> _parkWomanRandomLines = new();
    [SerializeField]
    [FormerlySerializedAs("parkManRandomLines")]
    private List<Line> _parkManRandomLines = new();

    [SerializeField]
    private DialogueStarter _alterantiveDialogueStarter;

    private bool _vityaTookMoney;

    private IEnumerator ActivateParkManLine()
    {
        yield return new WaitForSeconds(2f);

        BotScript manScript = UsefulFunctions.BotScriptWithTag(606);
        DialogueableNpcScript dialogueableManNpcScript = manScript.GetComponent<DialogueableNpcScript>();

        if (dialogueableManNpcScript.InDialogue == false)
        {
            dialogueableManNpcScript.SayLinesWrapper(_parkManRandomLines[Random.Range(0, _parkManRandomLines.Count)]);
        }
    }

    protected override void TemporaryActionHasEnded(Action temporaryAction, HumanoidScript humanoidScript)
    {
        if (temporaryAction.ActionName == "woman_walking_to_residential_building")
        {
            BotScript womanWithTodlerScript = UsefulFunctions.BotScriptWithTag(603);

            womanWithTodlerScript.Despawn(new Vector2(30f, 50.85f), true);
        }
        else if (temporaryAction.ActionName == "husband_walking_to_residential_building")
        {
            BotScript husbandScript = UsefulFunctions.BotScriptWithTag(604);

            husbandScript.Despawn(new Vector2(30f, 50.85f), true);
        }
        else if (temporaryAction.ActionName == "bandits_walking")
        {
            BotScript vityaScript = UsefulFunctions.BotScriptWithTag(606);

            PlayerScript.Instance.SetFrozenState(FrozenState.None);
            vityaScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("bandits_appear_starter").Execute(vityaScript.DialogueableNpcScript);
        }
    }

    protected override void PlayerResponseHasBeenChosen(PlayerResponse playerResponse)
    {
        if (playerResponse.PlayerResponseName == "park_men_vodka_anton_0_response")
        {
            ItemSystem.Instance.TryUseItem(ItemType.Vodka, 1);
            BotScript vityaScript = UsefulFunctions.BotScriptWithTag(606);
            vityaScript.BotInventoryScript.TryAddItem(ItemType.Vodka, 1);
        }
        else if (playerResponse.PlayerResponseName == "park_men_who_money_anton_0_response")
        {
            _vityaTookMoney = true;
            ItemSystem.Instance.TryUseItem(ItemType.Money, 50);
            BotScript vityaScript = UsefulFunctions.BotScriptWithTag(606);
            vityaScript.BotInventoryScript.TryAddItem(ItemType.Money, 50);
        }
        else if (playerResponse.PlayerResponseName is "park_men_who_end_fight" or "park_men_command_fight_0_response")
        {
            BotScript vityaScript = UsefulFunctions.BotScriptWithTag(606);
            BotScript kolyaScript = UsefulFunctions.BotScriptWithTag(605);

            vityaScript.PlayerRelationship.SetViewTowards(ViewTowards.AttackOnSight);
            kolyaScript.PlayerRelationship.SetViewTowards(ViewTowards.AttackOnSight);

            vityaScript.Attackable = true;
            kolyaScript.Attackable = true;
        }
    }

    protected override void CustomInterrogationHasStarted(GLDialogueableNpcScript dialogueableNpcScript)
    {
        if (dialogueableNpcScript.DialogueableTag is 605 or 606)
        {
            BotScript vityaScript = UsefulFunctions.BotScriptWithTag(606);
            BotScript kolyaScript = UsefulFunctions.BotScriptWithTag(605);

            PlayerScript.Instance.SetPosition(45f, 100.4f);
            PlayerScript.Instance.SetIsFlipped(false, 0.5f);

            vityaScript.Spawn(new Vector2(46f, 100.4f));
            kolyaScript.Spawn(new Vector2(47f, 100.4f));

            vityaScript.WipeAllTemporaryActions();
            kolyaScript.WipeAllTemporaryActions();

            vityaScript.PlayerRelationship.SetViewTowards(ViewTowards.TotallyNeutral);
            kolyaScript.PlayerRelationship.SetViewTowards(ViewTowards.TotallyNeutral);

            vityaScript.SetIsFlipped(true);
            kolyaScript.SetIsFlipped(true);

            EffectsScript.Instance.BlackScreenTransition.Play();

            if (PersistantVariablesScript.Instance.GetVariable<bool>("DidTalkToWomanInThePark") ||
                PersistantVariablesScript.Instance.GetVariable<bool>("DidTalkToMenInThePark"))
            {
                DialogueStarter dialogueStarter =
                    vityaScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName(
                        "park_men_by_force_starter");
                dialogueStarter.Execute(vityaScript.DialogueableNpcScript);
            }
            else
            {
                DialogueStarter dialogueStarter =
                    vityaScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName(
                        "park_men_by_batshit_force_starter");
                dialogueStarter.Execute(vityaScript.DialogueableNpcScript);
            }

            dialogueableNpcScript.SetIsInterrogationOutdated(true);

            //

            BotScript womanWithToddlerScript = UsefulFunctions.BotScriptWithTag(603);

            if (womanWithToddlerScript.GetCurrentBaseActionName() != "woman_cooking" &&
                womanWithToddlerScript.State is not State.Inactive)
            {
                SendWomanWithHusbandHome();
            }
        }
    }

    protected override void BotHasDiedOrBecameUnconsious(BotScript botScript)
    {
        if (botScript.BotTag == 606)
        {
            // In case the player did not speak to the woman, but started the fight as the first thing
            botScript.DialogueableNpcScript.SetIsTalkingToDisabled(false);
        }
    }

    protected override void TriggerSpaceHasFired(TriggerSpaceScript triggerSpaceScript, GameObject initiatorObject)
    {
        if (triggerSpaceScript.TriggerName == "park_people_trigger")
        {
            BotScript womanScript = UsefulFunctions.BotScriptWithTag(603);
            DialogueableNpcScript dialogueableWomanNpcScript = womanScript.GetComponent<DialogueableNpcScript>();

            // if (PlayerScript.Instance.PlayerPositionState == PlayerPositionState.InArea)
            if (PlayerScript.Instance.Position().y > 102.5f)
            {
                _alterantiveDialogueStarter.Execute(dialogueableWomanNpcScript);
                dialogueableWomanNpcScript.TalkToLinePack.DialogueStarter.Outdate();
            }
            else
            {
                dialogueableWomanNpcScript.SayLinesWrapper(_parkWomanRandomLines[Random.Range(0, _parkWomanRandomLines.Count)]);
                StartCoroutine(ActivateParkManLine());
            }
        }
    }

    protected override void PlayerVisibilityTriggerHasFired(PlayerVisibilityTriggerScript playerVisibilityTriggerScript)
    {
        if (playerVisibilityTriggerScript.PlayerVisibilityTriggerName == "kosyan_gang_protection")
        {
            BotScript mainProtectionBotScript = UsefulFunctions.BotScriptWithTag(108);
            BotScript secondaryProtectionBotScript = UsefulFunctions.BotScriptWithTag(109);

            if (mainProtectionBotScript == null || secondaryProtectionBotScript == null)
            {
                Debug.LogError("Kosyan gang protection bot scripts are not set up properly!");
                return;
            }

            PlayerRelationship mainProtectionPlayerRelationship = mainProtectionBotScript.PlayerRelationship;
            PlayerRelationship secondaryProtectionPlayerRelationship = secondaryProtectionBotScript.PlayerRelationship;

            if (mainProtectionBotScript.State is State.Dead or State.Unconscious ||
                secondaryProtectionBotScript.State is State.Dead or State.Unconscious)
            {
                // One of them is dead, can't do proper dialogue. Just do aggression
                mainProtectionPlayerRelationship.SetViewTowards(ViewTowards.AttackOnSight);
                secondaryProtectionPlayerRelationship.SetViewTowards(ViewTowards.AttackOnSight);
                OutdateKosyanGangProtection();
                return;
            }

            if (mainProtectionPlayerRelationship.GetViewTowards() is ViewTowards.AttackOnSight ||
                secondaryProtectionPlayerRelationship.GetViewTowards() is ViewTowards.AttackOnSight)
            {
                // One of them is already aggressive, can't do proper dialogue. Just do aggression
                mainProtectionPlayerRelationship.SetViewTowards(ViewTowards.AttackOnSight);
                secondaryProtectionPlayerRelationship.SetViewTowards(ViewTowards.AttackOnSight);
                OutdateKosyanGangProtection();
            }
            else
            {
                DialogueStarter kosyanGangDialogueStarter = mainProtectionBotScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("kosyan_gang_protection_starter");
                kosyanGangDialogueStarter.Execute(mainProtectionBotScript.DialogueableNpcScript);
                OutdateKosyanGangProtection();
            }
        }
    }

    private void OutdateKosyanGangProtection()
    {
        BotScript mainProtectionBotScript = UsefulFunctions.BotScriptWithTag(108);
        BotScript secondaryProtectionBotScript = UsefulFunctions.BotScriptWithTag(109);

        if (mainProtectionBotScript != null && secondaryProtectionBotScript != null)
        {
            mainProtectionBotScript.PlayerVisibilityTriggerScript.SetIsAbleToFire(false);
            secondaryProtectionBotScript.PlayerVisibilityTriggerScript.SetIsAbleToFire(false);
        }
    }

    public override void LineHasBeenReceived(Line line, TalkingScript talkingScript)
    {
        if (line.LineName == "park_men_vodka_7" || line.LineName == "park_men_by_force_anton_2" || line.LineName == "park_men_by_batshit_force_anton_1")
        {
            List<BotScript> servelatBandits = new List<BotScript>();
            servelatBandits.Add(UsefulFunctions.BotScriptWithTag(608));
            servelatBandits.Add(UsefulFunctions.BotScriptWithTag(609));

            for (int i = 0; i < servelatBandits.Count; i++)
            {
                servelatBandits[i].gameObject.SetActive(true);
                servelatBandits[i].isReinforcement = false;
            }

            servelatBandits[0].Spawn(new Vector2(65f, 100.4f));
            servelatBandits[1].Spawn(new Vector2(66f, 100.4f));

            // Make sure they are neutral towards player
            servelatBandits[0].PlayerRelationship.SetViewTowards(ViewTowards.TotallyNeutral);
            servelatBandits[1].PlayerRelationship.SetViewTowards(ViewTowards.TotallyNeutral);
            //

            servelatBandits[0].WipeAllTemporaryActions();
            servelatBandits[1].WipeAllTemporaryActions();

            servelatBandits[0].AddTemporaryActionLast(new Action(ActionState.Walking, new Vector2(48f, 100.4f), isProtected:true));
            servelatBandits[1].AddTemporaryActionLast(new Action(ActionState.Walking, new Vector2(43f, 100.4f), actionName:"bandits_walking", isProtected:true));
            servelatBandits[0].AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(48f, 100.4f), isProtected:true));
            servelatBandits[1].AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(43f, 100.4f), isProtected:true));

            MusicLevelController.Instance.gameObject.SetActive(false);

            // Make sure park men stay at default places during the cutscene
            BotScript vityaScript = UsefulFunctions.BotScriptWithTag(606);
            BotScript kolyaScript = UsefulFunctions.BotScriptWithTag(605);

            vityaScript.WipeAllTemporaryActions();
            kolyaScript.WipeAllTemporaryActions();
        }
    }

    private void SendWomanWithHusbandHome()
    {
        BotScript womanWithToddlerScript = UsefulFunctions.BotScriptWithTag(603);
        BotScript husbandScript = UsefulFunctions.BotScriptWithTag(604);

        womanWithToddlerScript.WipeAllTemporaryActions();
        husbandScript.WipeAllTemporaryActions();

        List<Action> newWomanWithToddlerActions = new List<Action>();
        newWomanWithToddlerActions.Add(new Action(ActionState.Standing, new Vector2(82.2f, 3.85f),
            timeForExecution: 5f, direction: Direction.Left, actionName: "woman_cooking"));
        newWomanWithToddlerActions.Add(new Action(ActionState.Walking, new Vector2(80.6f, 3.85f)));
        newWomanWithToddlerActions.Add(new Action(ActionState.Standing, new Vector2(80.6f, 3.85f),
            timeForExecution: 5f, direction: Direction.Left));
        newWomanWithToddlerActions.Add(new Action(ActionState.Walking, new Vector2(82.2f, 3.85f)));
        womanWithToddlerScript.SetActions(newWomanWithToddlerActions);

        List<Action> newHusbandActions = new List<Action>();
        newHusbandActions.Add(new Action(ActionState.Sleeping, new Vector2(87f, 3.85f), direction: Direction.Right));
        husbandScript.SetActions(newHusbandActions);

        NotebookSystem.Instance.NoteWithName("BerevskyArea_Fact_park_woman_claim_note")?.Use();
    }

    protected override void DialogueHasExited(DialogueStarter dialogueStarter, ScriptableObject lastNode, bool force = false)
    {
        if (dialogueStarter.DialogueStarterName is "park_starter" or "park_alternative_starter")
        {
            SendWomanWithHusbandHome();
        }
        else if (dialogueStarter.DialogueStarterName == "bandits_appear_starter")
        {
            EffectsScript.Instance.BlackScreenTransition.PlayWithDuration(3f);

            PlayerScript.Instance.Teleport(new Vector2(77.5f, 130f));

            List<BotScript> thugScripts = new List<BotScript>();
            thugScripts.Add(UsefulFunctions.BotScriptWithTag(608));
            thugScripts.Add(UsefulFunctions.BotScriptWithTag(609));

            thugScripts[0].Teleport(new Vector2(81f, 132f));
            thugScripts[1].Teleport(new Vector2(82f, 132f));

            thugScripts[1].DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("captured_by_bandits_dialogue_starter").Execute(thugScripts[1].DialogueableNpcScript);

            // Despawn park's men

            List<BotScript> parkMenScripts = new();
            parkMenScripts.Add(UsefulFunctions.BotScriptWithTag(605));
            parkMenScripts.Add(UsefulFunctions.BotScriptWithTag(606));

            foreach (BotScript parkMan in parkMenScripts)
            {
                parkMan.Despawn(new Vector2(30f, 50.85f));
            }
        }
        else if (dialogueStarter.DialogueStarterName is "park_men_by_force_starter" or "park_men_by_batshit_force_starter" ||
                 lastNode is NpcResponse npcResponse && npcResponse.NpcResponseName is "park_men_vodka_7_response")
        {
            PlayerScript.Instance.SetFrozenState(FrozenState.Cutscene);
            PlayerScript.Instance.ResetTargetPosition();
        }
        else if (dialogueStarter.DialogueStarterName is "goo_call_phone_dialogue_starter" &&
                 lastNode is NpcResponse && ((NpcResponse)lastNode).NpcResponseName is "goo_call_npc_ok_meet_response")
        {
            // Set dialogue starter as outdated
            dialogueStarter.Outdate();

            // Spawn the bot on one of two positions away from the player
            BotScript gooSellerScript = UsefulFunctions.BotScriptWithTag(614);
            Vector2 spawnPosition = (PlayerScript.Instance.Position().x > 37f)
                ? new Vector2(30f, 100.4f)
                : new Vector2(44f, 100.4f);

            gooSellerScript.Spawn(spawnPosition);
        }
        // Goo seller: outdating the dialogue after the player has bought all the goo
        else if (dialogueStarter.DialogueStarterName == "goo_seller_dialogue_starter")
        {
            BotScript gooSellerScript = UsefulFunctions.BotScriptWithTag(614);
            BotInventoryScript botInventoryScript = gooSellerScript.BotInventoryScript;
            int botGoo = botInventoryScript.ReturnItemAmount(ItemType.Goo);

            if (botGoo == 0)
            {
                dialogueStarter.Outdate();
            }
        }
        // Kosyan protection: set bots hostile to player
        else if (dialogueStarter.DialogueStarterName == "kosyan_gang_protection_starter")
        {
            if (lastNode is NpcResponse kosyanProtectionNpcResponse &&
                kosyanProtectionNpcResponse.NpcResponseName == "kosyan_gang_protection_npc_fight_response")
            {
                BotScript mainProtectionBotScript = UsefulFunctions.BotScriptWithTag(108);
                BotScript secondaryProtectionBotScript = UsefulFunctions.BotScriptWithTag(109);

                mainProtectionBotScript.PlayerRelationship.SetViewTowards(ViewTowards.AttackOnSight);
                secondaryProtectionBotScript.PlayerRelationship.SetViewTowards(ViewTowards.AttackOnSight);
            }
        }
    }

    protected override void DialogueWillExecute(DialogueStarter dialogueStarter, DialogueableNpcScript dialogueableNpcScript)
    {
        if (dialogueStarter.DialogueStarterName is "park_starter" or "park_alternative_starter")
        {
            BotScript vityaScript = UsefulFunctions.BotScriptWithTag(606);
            vityaScript.DialogueableNpcScript.SetIsTalkingToDisabled(false);

            if (dialogueStarter.DialogueStarterName == "park_starter")
            {
                PersistantVariablesScript.Instance.SetVariable("DidTalkToWomanInThePark", true);
            }
            else
            {
                PersistantVariablesScript.Instance.SetVariable("OverheardWomanInThePark", true);
            }

            PersistantVariablesScript.Instance.SetVariable("KnowsAboutYellingInThePark", true);
        }
    }

    protected override void ChooserHasBeenConfigured(Chooser chooser) // TODO: THIS WAS SUPPOSED TO BE AUTOMATED
    {
        // Goo seller: hiding the player responses if the bot doesn't have enough goo
        if (chooser.ChooserName is "goo_seller_dollars_amount_chooser" or "goo_seller_rubles_amount_chooser")
        {
            BotScript gooSellerScript = UsefulFunctions.BotScriptWithTag(614);
            BotInventoryScript botInventoryScript = gooSellerScript.BotInventoryScript;

            foreach (PlayerResponse playerResponse in chooser.PlayerResponses)
            {
                Match match = Regex.Match(playerResponse.PlayerResponseName, @"goo_seller_(\d+)");

                if (match.Success && int.TryParse(match.Groups[1].Value, out int gooAmount))
                {
                    if (botInventoryScript != null)
                    {
                        int botGoo = botInventoryScript.ReturnItemAmount(ItemType.Goo);
                        playerResponse.SetHidden(botGoo < gooAmount);
                    }
                }
            }
        }
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool("ParkLevelAreaScript" + "VityaTookMoney", _vityaTookMoney, sceneSensitive: true);
    }

    public void Load()
    {
        _vityaTookMoney = SaveSystem.SavePrefs.GetBool("ParkLevelAreaScript" + "VityaTookMoney", sceneSensitive: true);
    }
}

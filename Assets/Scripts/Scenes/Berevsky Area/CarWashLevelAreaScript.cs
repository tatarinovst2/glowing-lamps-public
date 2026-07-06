using System;
using System.Collections;
using System.Collections.Generic;
using Backgammon;
using UnityEngine;
using Kit.Dialogue;
using Kit.Documents;
using Kit.Lines;
using Kit.Effects;
using Kit.Items;
using Kit.Interaction;
using Kit.Saving;

[System.Serializable]
internal class ScriptableAmbientLine
{
    [SerializeField]
    private Line _line;
    public Line Line => _line;

    [SerializeField]
    private TalkingScript _talkingScript;
    public TalkingScript TalkingScript => _talkingScript;
}

public class CarWashLevelAreaScript : LevelAreaScript, ISaveable
{
    [SerializeField]
    private GameObject _diceFlyingObject;
    private bool _nardiDialogueExecuted;
    private List<BotScript> _backgammonBotScripts;

    [SerializeField]
    private Line _iCouldBringThisToPoliceLine;
    [SerializeField]
    private AnimatedInteractableScript _waterDispenserAnimatedInteractableScript;

    [SerializeField]
    private List<ScriptableAmbientLine> _backgammonAmbientLines;
    [SerializeField]
    private float _timeBetweenBackgammonAmbientLines = 8f;

    private int _currentLineIndex = 0;
    private float _timeSinceLastBackgammonAmbientLine = 10f;

    private bool _didFreeNepilny;
    private bool _didTip;
    private bool _canKosyanInterrogateAnton = true;
    private bool _didDamageGuard;

    protected override void Start()
    {
        base.Start();

        // Add temporary action to guard script to make him stay where he is
        BotScript guardScript = UsefulFunctions.BotScriptWithTag(101);
        guardScript.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(4.9f, 3.85f),
            timeForExecution: float.MaxValue, direction: Direction.Right, isProtected: true));
    }

    private void UpdateBackgammonAmbience()
    {
        // IMPORTANT: AudioSource must be kept active because Unity does not allow to set audio as playing for inactive GameObjects - degenarate design
        if (_backgammonBotScripts == null)
        {
            _backgammonBotScripts = UsefulFunctions.BotScriptsWithTags(new List<int> {103, 104, 105});
        }

        if (_backgammonBotScripts.TrueForAll(botScript => botScript.IsExecutingBaseAction()))
        {
            _diceFlyingObject.SetActive(true);
        }
        else
        {
            _diceFlyingObject.SetActive(false);
        }
    }

    public override bool PlayerWillDie(HumanoidScript attackerScript)
    {
        if (attackerScript is BotScript botScript)
        {
            if (botScript.BotTag is 100 or 101 or 102 or 103 or 104 or 105 or 106 or 107 or 110)
            {
                if (_canKosyanInterrogateAnton)
                {
                    StartCoroutine(FallsToInterrogationCoroutine());
                }
                else
                {
                    StartCoroutine(FallsToGettingKickedOutCoroutine());
                }

                return false;
            }
        }

        return base.PlayerWillDie(attackerScript);
    }

    protected override void HumanoidGotDamage(HumanoidScript humanoidScript, float damage, HumanoidScript attackerScript, bool lethal)
    {
        if (humanoidScript is BotScript botScript)
        {
            if (botScript.BotTag == 101 && attackerScript == PlayerScript.Instance)
            {
                _didDamageGuard = true;
            }
        }
    }

    protected override void PlayerVisibilityTriggerHasFired(PlayerVisibilityTriggerScript playerVisibilityTriggerScript)
    {
        BotScript botScript = playerVisibilityTriggerScript.BotScript;

        if (botScript.BotTag is 103 or 104 or 105 && playerVisibilityTriggerScript.PlayerVisibilityTriggerName == "armenians_playing_backgammon")
        {
            if (_nardiDialogueExecuted || botScript.IsExecutingBaseAction() == false)
            {
                return;
            }

            if (botScript.PlayerRelationship.GetViewTowards() == ViewTowards.AttackOnSight)
            {
                return;
            }

            if (PlayerScript.Instance.AlreadyToVerticalLadder)
            {
                PlayerScript.Instance.Teleport(new Vector2(10f, 9.8333f), false, false);
                EffectsScript.Instance.BlackScreenTransition.Play();
                PlayerScript.Instance.TryUnlinkVerticalLadder();
            }

            botScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("BerevskyArea_KosyanovtsiNardi_starter"
                ).Execute(botScript.DialogueableNpcScript);
            _nardiDialogueExecuted = true;

            if (_backgammonBotScripts == null)
            {
                _backgammonBotScripts = UsefulFunctions.BotScriptsWithTags(new List<int> {103, 104, 105});
            }

            foreach (BotScript backgammonBotScript in _backgammonBotScripts)
            {
                if (backgammonBotScript.PlayerVisibilityTriggerScript == null)
                {
                    Debug.LogError("PlayerVisibilityTriggerScript not found for: " + backgammonBotScript.name);
                    return;
                }

                backgammonBotScript.PlayerVisibilityTriggerScript.SetIsAbleToFire(false);
            }
        }
        else if (playerVisibilityTriggerScript.PlayerVisibilityTriggerName == "car_wash_guard_trigger")
        {
            botScript.SetIsFlipped(PlayerScript.Instance.Position().x < botScript.transform.position.x);
            PlayerScript.Instance.SetIsFlipped(botScript.transform.position.x < PlayerScript.Instance.Position().x);

            botScript.DialogueableNpcScript.TalkToLinePack.OtherDialogueStarters[0].Execute(
                botScript.DialogueableNpcScript);
        }
        else if (playerVisibilityTriggerScript.PlayerVisibilityTriggerName == "armenians_making_shashlik")
        {
            botScript.BotTalkKeyInteractableScript.EnsureNotOverlappingByTeleportation();
            botScript.DialogueableNpcScript.TalkToLinePack.OtherDialogueStarters[0].Execute(
                botScript.DialogueableNpcScript);
        }
        else if (playerVisibilityTriggerScript.PlayerVisibilityTriggerName == "kosyan_seeing_player")
        {
            BotScript kosyanScript = UsefulFunctions.BotScriptWithTag(106);

            kosyanScript.BotTalkKeyInteractableScript.EnsureNotOverlappingByTeleportation();
            kosyanScript.SetIsFlipped(PlayerScript.Instance.Position().x < kosyanScript.transform.position.x);
            PlayerScript.Instance.SetIsFlipped(kosyanScript.transform.position.x < PlayerScript.Instance.Position().x);
            kosyanScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("BerevskyArea_MeetingKosyan_dialogue_starter"
                ).Execute(kosyanScript.DialogueableNpcScript);
        }
    }

    protected override void BaseActionHasStarted(BotScript botScript)
    {
        if (botScript.BotTag is 103 or 104 or 105)
        {
            UpdateBackgammonAmbience();
        }
    }

    protected override void BaseActionHasEnded(BotScript botScript)
    {
        if (botScript.BotTag is 103 or 104 or 105)
        {
            UpdateBackgammonAmbience();
        }
    }

    private void MakeKosyanHostileAndCallVaza()
    {
        BotScript kosyanScript = UsefulFunctions.BotScriptWithTag(106);

        kosyanScript.PlayerRelationship.SetViewTowards(ViewTowards.AttackOnSight);
        kosyanScript.RaiseAwareness(100f, PlayerScript.Instance.Position());

        BotScript vazgenScript = UsefulFunctions.BotScriptWithTag(101);

        vazgenScript.PlayerRelationship.SetViewTowards(ViewTowards.AttackOnSight);
        vazgenScript.RaiseAwareness(100f, PlayerScript.Instance.Position());
    }

    protected override void DialogueWillExecute(DialogueStarter dialogueStarter, DialogueableNpcScript dialogueableNpcScript)
    {
        if (dialogueStarter.DialogueStarterName == "BerevskyArea_KosyanovtsiGuard_dialogue_starter")
        {
            // Make him stay where he is during the dialogue
            BotScript guardScript = UsefulFunctions.BotScriptWithTag(101);
            guardScript.WipeAllTemporaryActions();
            guardScript.AddTemporaryActionFirst(new Action(ActionState.Standing, guardScript.Position(), float.PositiveInfinity));

            dialogueStarter.GetPlayerResponseWithName("BerevskyArea_KosyanovtsiGuard_from_nepilny_response").SetHidden(_didFreeNepilny == false);
        }
        else if (dialogueStarter.DialogueStarterName == "BerevskyArea_KosyanDetective_starter")
        {
            // Check whether previously tipped
            dialogueStarter.GetPlayerResponseWithName("BerevskyArea_KosyanDetective_player_yes_left_tips_response")
                .SetHidden(_didTip == false);
            dialogueStarter.GetPlayerResponseWithName("BerevskyArea_KosyanDetective_player_yes_lying_tips_response")
                .SetHidden(_didTip);
            // dialogueStarter.GetPlayerResponseWithName("BerevskyArea_KosyanDetective_player_no_not_me_response")
            //     .SetHidden(_didTip);

            _canKosyanInterrogateAnton = false;
        }
        else if (dialogueStarter.DialogueStarterName == "BerevskyArea_AntonGettingInterrogatedByKosyan_starter")
        {
            dialogueStarter.GetPlayerResponseWithName("BerevskyArea_AntonGettingInterrogatedByKosyan_anton_from_nepylny_response"
                ).SetHidden(_didFreeNepilny == false);
            dialogueStarter.GetPlayerResponseWithName("BerevskyArea_AntonGettingInterrogatedByKosyan_anton_really_accidentally_no_damage_response"
                ).SetHidden(_didDamageGuard);
            dialogueStarter.GetPlayerResponseWithName("BerevskyArea_AntonGettingInterrogatedByKosyan_anton_really_accidentally_with_damage_response"
            ).SetHidden(_didDamageGuard == false);
        }
    }

    protected override void DialogueHasExited(DialogueStarter dialogueStarter, ScriptableObject lastNode, bool force = false)
    {
        // Dialogues overall
        if (dialogueStarter.DialogueStarterName == "BerevskyArea_KosyanovtsiGuard_dialogue_starter")
        {
            // Continue base action
            BotScript guardScript = UsefulFunctions.BotScriptWithTag(101);
            guardScript.WipeAllTemporaryActions();
        }
        else if (dialogueStarter.DialogueStarterName == "BerevskyArea_AntonGettingInterrogatedByKosyan_starter")
        {
            _canKosyanInterrogateAnton = false; // Can not do it twice

            if (lastNode is NpcResponse npcResponse && npcResponse.NpcResponseName == "BerevskyArea_AntonGettingInterrogatedByKosyan_kosyan_farewell_response")
            {
                StartCoroutine(KosyanMurdersAntonCoroutine());
            }
            else
            {
                WrapUpGettingInterrogatedByKosyan();
            }
        }

        // ----------
        // Specific endings

        if (dialogueStarter.DialogueStarterName == "car_wash_bmw_starter")
        {
            BotScript guardScript = UsefulFunctions.BotScriptWithTag(101);

            if (guardScript.HasTemporaryActionWithName("second_after_punched_bmw_driver") == false)
            {
                Debug.LogWarning("Did the actions go faster than expected or was there an error?");
                return;
            }

            PlayerScript.Instance.SetFrozenState(FrozenState.Cutscene); // Taking over from FrozenState.InDialogue to wrap up the punch without player meddling
        }
        else if (dialogueStarter.DialogueStarterName == "car_wash_payment_starter")
        {
            // Make sure Vazgen goes up to the water dispenser right away
            StartCoroutine(GoToTheWaterDispenserCoroutine());
        }
        else if (lastNode is PlayerResponse playerResponse)
        {
            if (playerResponse.PlayerResponseName == "BerevskyArea_KosyanovtsiNardi_anton_ponyal_response")
            {
                BotScript botScript104 = UsefulFunctions.BotScriptWithTag(104);

                if (botScript104.BackgammonOpponentScript == null)
                {
                    Debug.LogError("BackgammonOpponentScript not found");
                    return;
                }

                BackgammonSystem.Instance.NewGame(botScript104.BackgammonOpponentScript, gameTag: "meeting_men_of_kosyan");
            }
            else if (playerResponse.PlayerResponseName ==
                     "BerevskyArea_KosyanovtsiNardiIntermediate_anton_agree_response")
            {
                BotScript kosyanScript = UsefulFunctions.BotScriptWithTag(106);

                if (kosyanScript.BackgammonOpponentScript == null)
                {
                    Debug.LogError("BackgammonOpponentScript not found");
                    return;
                }

                BackgammonSystem.Instance.NewGame(kosyanScript.BackgammonOpponentScript, gameTag: "meeting_kosyan");
            }
            // Discuss quest
            else if (playerResponse.PlayerResponseName == "BerevskyArea_KosyanDetective_player_pig_quest_yes_response")
            {
                BotScript kosyanScript = UsefulFunctions.BotScriptWithTag(106);

                kosyanScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("BerevskyArea_KosyanTask_starter"
                ).Execute(kosyanScript.DialogueableNpcScript);
            }
        }
        else if (lastNode is NpcResponse npcResponse)
        {
            if (npcResponse.NpcResponseName == "BerevskyArea_KosyanovtsiNardi_armenian3_uroyu_response" ||
                npcResponse.NpcResponseName == "BerevskyArea_KosyanovtsiNardiPlayerLost_deal_is_deal_response" ||
                npcResponse.NpcResponseName == "BerevskyArea_KosyanovtsiNardiIntermediate_kojan_capture_response")
            {
                MakeBackgammonArmeniansHostile();
            }
            else if (npcResponse.NpcResponseName == "BerevskyArea_KosyanovtsiShashlik_armenian_suspicious_response")
            {
                BotScript botScript = UsefulFunctions.BotScriptWithTag(110);

                botScript.PlayerRelationship.SetViewTowards(ViewTowards.AttackOnSight);
                botScript.RaiseAwareness(100f, PlayerScript.Instance.Position());
            }
            else if (dialogueStarter.DialogueStarterName == "prisoner_freed_starter")
            {
                if (npcResponse.NpcResponseName == "prisoner_freed_ending_good_luck_response") // When freed Nepilny overall
                {
                    _didFreeNepilny = true;
                }
            }
            // Teleport to cabinet to meet Kosyan
            else if (npcResponse.NpcResponseName == "BerevskyArea_KosyanovtsiNardiWithKosyanPlayerWon_lets_go_response" ||
                     npcResponse.NpcResponseName == "BerevskyArea_KosyanovtsiNardiIntermediate_talk_response")
            {
                StartCoroutine(SetUpWalkingIntoKosyanCabinetCoroutine());
            }
            // Teleport to cabinet to discuss detective work directly
            else if (npcResponse.NpcResponseName == "BerevskyArea_KosyanovtsiGuard_detective_nepilny_response")
            {
                StartCoroutine(SetUpWalkingIntoKosyanCabinetCoroutine("BerevskyArea_KosyanDetective_starter"));
            }
            // Discuss detective work when met by accident
            else if (npcResponse.NpcResponseName == "BerevskyArea_MeetingKosyan_detective_response")
            {
                BotScript kosyanScript = UsefulFunctions.BotScriptWithTag(106);

                kosyanScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("BerevskyArea_KosyanDetective_starter"
                    ).Execute(kosyanScript.DialogueableNpcScript);
            }
            // Go into fight with Kosyan
            else if (npcResponse.NpcResponseName == "BerevskyArea_KosyanDetective_kosyan_call_vaza_response" ||
                     npcResponse.NpcResponseName == "BerevskyArea_KosyanDetective_kosyan_call_vaza_lying_response" ||
                     npcResponse.NpcResponseName == "BerevskyArea_MeetingKosyan_problem_response")
            {
                MakeKosyanHostileAndCallVaza();
            }
            // Discuss quest
            else if (npcResponse.NpcResponseName == "BerevskyArea_KosyanDetective_kosyan_agree_response")
            {
                BotScript kosyanScript = UsefulFunctions.BotScriptWithTag(106);

                kosyanScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("BerevskyArea_KosyanTask_starter"
                ).Execute(kosyanScript.DialogueableNpcScript);
            }
        }
    }

    private void MakeBackgammonArmeniansHostile(bool withKosyan = false)
    {
        List<BotScript> botScripts = UsefulFunctions.BotScriptsWithTags(new List<int> {103, 104, 105});

        if (withKosyan)
        {
            BotScript kosyanScript = UsefulFunctions.BotScriptWithTag(106);
            botScripts.Add(kosyanScript);
        }

        foreach (BotScript botScript in botScripts)
        {
            botScript.PlayerRelationship.SetViewTowards(ViewTowards.AttackOnSight);
            botScript.RaiseAwareness(100f, PlayerScript.Instance.Position());
        }
    }

    protected override void PlayerResponseHasBeenChosen(PlayerResponse playerResponse)
    {
        // KosyanovtsiGuard
        if (playerResponse.PlayerResponseName == "BerevskyArea_KosyanovtsiGuard_leave_response")
        {
            EffectsScript.Instance.BlackScreenTransition.Play();
            PlayerScript.Instance.Teleport(new Vector2(10.95f, 0.85f));
            PlayerScript.Instance.SetIsFlipped(false);
        }
        else if (playerResponse.PlayerResponseName == "BerevskyArea_KosyanovtsiGuard_fight_response")
        {
            BotScript guardScript = UsefulFunctions.BotScriptWithTag(101);

            guardScript.PlayerRelationship.SetViewTowards(ViewTowards.AttackOnSight);
            guardScript.RaiseAwareness(100f, PlayerScript.Instance.Position());

            if (guardScript.PlayerVisibilityTriggerScript == null)
            {
                Debug.LogError("PlayerVisibilityTriggerScript not found for guard script.");
            }
            else
            {
                guardScript.PlayerVisibilityTriggerScript.SetIsAbleToFire(false);
            }
        }
        else if (playerResponse.PlayerResponseName == "BerevskyArea_KosyanovtsiGuard_from_nepilny_response")
        {
            BotScript vazgenScript = UsefulFunctions.BotScriptWithTag(101);
            BotScript kosyanScript = UsefulFunctions.BotScriptWithTag(106);

            if (kosyanScript.State is State.Dead or State.Unconscious)
            {
                DialogueSystem.Instance.ForceExitDialogue();
            }
            else
            {
                kosyanScript.WipeAllTemporaryActions();

                if (PlayerScript.Instance.Position().y < 6.8f && vazgenScript.Position().y < 6.8f)
                {
                    kosyanScript.AddTemporaryActionFirst(new Action(ActionState.Standing, new Vector2(11.6f, 6.85f),
                        float.PositiveInfinity, Direction.Left));
                }
                else
                {
                    kosyanScript.AddTemporaryActionFirst(new Action(ActionState.Standing, new Vector2(6.5f, 9.85f),
                        float.PositiveInfinity, Direction.Right));
                }
            }
        }
        //
        else if (playerResponse.PlayerResponseName == "car_wash_full_ending_0_anton_response")
        {
            ItemSystem.Instance.TryUseItem(ItemType.Money, 95);
            _didTip = false;
        }
        else if (playerResponse.PlayerResponseName == "car_wash_full_ending_1_anton_response")
        {
            ItemSystem.Instance.TryUseItem(ItemType.Money, 100);
            _didTip = true;
        }
        else if (playerResponse.PlayerResponseName == "car_wash_no_interior_ending_0_anton_response")
        {
            ItemSystem.Instance.TryUseItem(ItemType.Money, 65);
            _didTip = false;
        }
        else if (playerResponse.PlayerResponseName == "car_wash_no_interior_ending_1_anton_response")
        {
            ItemSystem.Instance.TryUseItem(ItemType.Money, 70);
            _didTip = true;
        }
    }

    public override void LineHasBeenReceived(Line line, TalkingScript talkingScript)
    {
        if (line.LineName == "BerevskyArea_AntonGettingInterrogatedByKosyan_kosyan_vaza_come_here_2_0" ||
            line.LineName == "BerevskyArea_AntonGettingInterrogatedByKosyan_kosyan_vaza_come_here_1_0")
        {
            BotScript kosyanScript = UsefulFunctions.BotScriptWithTag(106);
            kosyanScript.SetIsFlipped(true);
        }
    }

    public override void LinesWrapperHasEnded(LinesWrapper linesWrapper, TalkingScript talkingScript)
    {
        // Receptionist
        if (linesWrapper.LastLineName() == "car_wash_bmw_seller_3")
        {
            BotScript botScript = UsefulFunctions.BotScriptWithTag(101);

            botScript.Teleport(new Vector2(4.9f, 3.85f));
            botScript.WipeAllTemporaryActions();
            botScript.ForceReturnToBaseAction();
            botScript.AddTemporaryActionLast(new Action(ActionState.Walking, new Vector2(10.3f, 1.6f),
                isProtected: true));
            botScript.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(10.3f, 1.6f), 
                timeForExecution: 1f, actionName: "in_fight_with_bmw_driver", isProtected: true));
            botScript.AddTemporaryActionLast(new Action(ActionState.Custom, new Vector2(10.3f, 1.6f),
                timeForExecution: 1f, actionName: "punch_bmw_driver", direction: Direction.Right, isProtected: true,
                actsAsActionState: ActionState.Standing, animationName: "Bot_HeavyAttack"));
            botScript.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(10.3f, 1.6f), isProtected: true, 
                timeForExecution: 1f, actionName: "second_after_punched_bmw_driver"));
        }
        // Guard
        if (linesWrapper.LastLineName() == "BerevskyArea_KosyanovtsiGuard_dont_know_him_0")
        {
            StartCoroutine(StopDialogueForSecondsCoroutine(5f));
        }
        // Backgammon
        if (linesWrapper.LastLineName() == "BerevskyArea_KosyanovtsiNardi_armenian3_tiho_0")
        {
            List<BotScript> botScripts = UsefulFunctions.BotScriptsWithTags(new List<int> {103, 104, 105});

            foreach (BotScript botScript in botScripts)
            {
                botScript.SetIsFlipped(PlayerScript.Instance.Position().x < botScript.transform.position.x);
            }

            _diceFlyingObject.SetActive(false);
        }
        // Player Getting Interrogated
        if (linesWrapper.LastLineName() == "BerevskyArea_AntonGettingInterrogatedByKosyan_kosyan_vaza_come_here_2_0" ||
            linesWrapper.LastLineName() == "BerevskyArea_AntonGettingInterrogatedByKosyan_kosyan_vaza_come_here_1_0")
        {
            StartCoroutine(VazaComeUpToPlayerGettingInterrogatedCoroutine());
        }
        else if (linesWrapper.LastLineName() == "BerevskyArea_AntonGettingInterrogatedByKosyan_kosyan_vaza_leave_now_0" ||
                 linesWrapper.LastLineName() == "BerevskyArea_AntonGettingInterrogatedByKosyan_kosyan_thanks_vaza_0")
        {
            VazaLeaveFromPlayerGettingInterrogated();
        }
        else if (linesWrapper.LastLineName() == "BerevskyArea_AntonGettingInterrogatedByKosyan_kosyan_apology_gift_0")
        {
            ItemSystem.Instance.TryAddItem(ItemType.Dollars, 10);
            ItemSystem.Instance.TryAddItem(ItemType.Goo, 2);
        }
    }

    private IEnumerator GoToTheWaterDispenserCoroutine()
    {
        yield return new WaitForSeconds(10f);

        BotScript botScript = UsefulFunctions.BotScriptWithTag(101);

        while (botScript.DialogueableNpcScript.InDialogue) // In case he has stopped the player
        {
            yield return null;
        }

        if (botScript.GetCurrentAnyActionName() == "base_standing")
        {
            botScript.ForceNextAction();
        }
    }

    // Player getting interrogated by Kosyan

    private IEnumerator FallsToInterrogationCoroutine()
    {
        // Make player fall
        PlayerScript.Instance.SetFrozenState(FrozenState.Cutscene);
        PlayerScript.Instance.ForceChangeAnimationName("Player_Falls", 2f);

        // Reset kosyanovtsi aggression
        foreach (BotScript botScript in UsefulFunctions.BotScriptsWithTags(new List<int> {100, 101, 102, 103, 104, 105, 106, 110})) // TODO: 107?
        {
            botScript.PlayerRelationship.SetViewTowards(ViewTowards.TotallyNeutral);

            if (botScript.State is State.Combat or State.GoingToCheck)
            {
                botScript.ForceReturnToBaseAction();
            }
        }

        yield return new WaitForSeconds(0.5f);

        EffectsScript.Instance.IntoBlackScreenTransition.Play();

        yield return new WaitForSeconds(1f);

        // Reset player
        PlayerScript.Instance.ResetAnimationName();
        PlayerScript.Instance.ForceSetHealth(PlayerScript.Instance.MaxHealth);

        // Effects
        EffectsScript.Instance.IntoBlackScreenTransition.ResetAnimation();
        EffectsScript.Instance.WakingUpBlackScreenTransition.Play();

        // Move and set player
        PlayerScript.Instance.Teleport(new Vector2(16.4f, 3.83f));
        PlayerScript.Instance.WipeAllTemporaryActions();
        PlayerScript.Instance.AddTemporaryActionFirst(new Action(ActionState.Custom, new Vector2(16.4f, 3.83f), float.PositiveInfinity, Direction.Left, isProtected: true, actsAsActionState: ActionState.Standing, animationName: "Custom_TiedUp"));

        // Set Kosyan
        BotScript kosyanScript = UsefulFunctions.BotScriptWithTag(106);
        kosyanScript.Teleport(new Vector2(15.4f, 3.83f));
        kosyanScript.WipeAllTemporaryActions();
        kosyanScript.AddTemporaryActionFirst(new Action(ActionState.Standing, new Vector2(15.4f, 3.83f), float.PositiveInfinity, Direction.DontCare, isProtected: true));
        kosyanScript.SetState(State.Standing); // To prevent Combat staying for some time
        kosyanScript.SetIsFlipped(false);
        kosyanScript.DialogueableNpcScript.ResetTalking();
        kosyanScript.PlayerVisibilityTriggerScript.enabled = false; // Temporary!!!

        // Set guard
        BotScript guardScript = UsefulFunctions.BotScriptWithTag(101);
        guardScript.Teleport(new Vector2(4.9f, 3.83f));
        guardScript.WipeAllTemporaryActions();
        guardScript.ForceReturnToBaseAction();

        // Open door
        DoorScript doorIntoInterrogationRoomScript = UsefulFunctions.DoorScriptWithTag(100);
        doorIntoInterrogationRoomScript.SetDoorState(DoorState.OpenedLeft);
        doorIntoInterrogationRoomScript.TrySetOpenedPercentage(1f);

        yield return new WaitForSeconds(1f);

        // Start dialogue
        kosyanScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("BerevskyArea_AntonGettingInterrogatedByKosyan_starter"
            ).Execute(kosyanScript.DialogueableNpcScript);
    }

    private IEnumerator FallsToGettingKickedOutCoroutine()
    {
        PlayerScript.Instance.SetFrozenState(FrozenState.Cutscene);
        PlayerScript.Instance.WipeAllTemporaryActions();
        PlayerScript.Instance.ForceChangeAnimationName("Player_Falls", 1.6f);

        yield return new WaitForSeconds(0.5f);

        EffectsScript.Instance.IntoBlackScreenTransition.Play();

        yield return new WaitForSeconds(1f);

        EffectsScript.Instance.IntoBlackScreenTransition.ResetAnimation();
        EffectsScript.Instance.BlackScreenTransition.Play();

        PlayerScript.Instance.Teleport(new Vector2(15.34f, 100.47f));
        PlayerScript.Instance.ForceChangeAnimationName("Player_Falls", 1f, forceFromStart: true);

        yield return new WaitForSeconds(1f);

        PlayerScript.Instance.ForceChangeAnimationName("Player_GetsUp", PlayerScript.Instance.GetAnimationDuration("Player_GetsUp"));
        PlayerScript.Instance.SetFrozenState(FrozenState.None);
    }

    private IEnumerator VazaComeUpToPlayerGettingInterrogatedCoroutine()
    {
        DialogueSystem.Instance.PauseDialogue();

        BotScript vazgenScript = UsefulFunctions.BotScriptWithTag(101);
        vazgenScript.WipeAllTemporaryActions();
        vazgenScript.AddTemporaryActionLast(new Action(ActionState.Walking, new Vector2(11.4f, 3.83f), 0f, isProtected: true));
        vazgenScript.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(11.4f, 3.83f), float.PositiveInfinity, isProtected: true));

        DialogueSystem.Instance.SetAutoCamera(false);
        DialogueSystem.Instance.SetCustomCameraPosition(new Vector2(13f, 4.83f));

        yield return new WaitForSeconds(3f);

        DialogueSystem.Instance.UnpauseDialogue();
    }

    private void VazaLeaveFromPlayerGettingInterrogated()
    {
        // Send Vaza
        BotScript vazgenScript = UsefulFunctions.BotScriptWithTag(101);
        vazgenScript.WipeAllTemporaryActions();
        vazgenScript.ForceReturnToBaseAction();

        // Flip Kosyan
        BotScript kosyanScript = UsefulFunctions.BotScriptWithTag(106);
        kosyanScript.SetIsFlipped(false);

        DialogueSystem.Instance.SetAutoCamera(true);
    }

    private void WrapUpGettingInterrogatedByKosyan()
    {
        BotScript kosyanScript = UsefulFunctions.BotScriptWithTag(106);

        kosyanScript.WipeAllTemporaryActions();
        kosyanScript.Teleport(new Vector2(0f, 9.85f));
        kosyanScript.ForceReturnToBaseAction();

        kosyanScript.PlayerVisibilityTriggerScript.enabled = true;

        PlayerScript.Instance.WipeAllTemporaryActions();
        EffectsScript.Instance.BlackScreenTransition.Play();
    }

    //

    private IEnumerator StopDialogueForSecondsCoroutine(float seconds)
    {
        DialogueSystem.Instance.PauseDialogue();

        yield return new WaitForSeconds(seconds);

        DialogueSystem.Instance.UnpauseDialogue();
    }

    private IEnumerator SetUpWalkingIntoKosyanCabinetCoroutine(string dialogueStarterName = "BerevskyArea_MeetingKosyan_dialogue_starter")
    {
        PlayerScript.Instance.SetFrozenState(FrozenState.Cutscene);

        EffectsScript.Instance.BlackScreenTransition.Play();

        BotScript kosyanScript = UsefulFunctions.BotScriptWithTag(106);

        kosyanScript.PlayerVisibilityTriggerScript.SetIsAbleToFire(false);

        kosyanScript.WipeAllTemporaryActions();
        kosyanScript.Teleport(new Vector2(0f, 9.85f));
        kosyanScript.ForceReturnToBaseAction();

        DoorScript doorIntoCabinetScript = UsefulFunctions.DoorScriptWithTag(103);
        doorIntoCabinetScript.SetDoorState(DoorState.OpenedLeft);
        doorIntoCabinetScript.TrySetOpenedPercentage(1f);

        PlayerScript.Instance.WipeAllTemporaryActions();
        PlayerScript.Instance.Teleport(new Vector2(2f, 9.85f));
        PlayerScript.Instance.AddTemporaryActionLast(new Action(ActionState.Walking, new Vector2(0f, 9.85f), 
            0f, Direction.Left, isProtected: true));
        PlayerScript.Instance.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(0f, 9.85f), 
            float.PositiveInfinity, Direction.Left, isProtected: true));

        yield return new WaitForSeconds(3f);

        PlayerScript.Instance.SetFrozenState(FrozenState.None);

        DialogueStarter meetingKosyanStarter =
            kosyanScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName(
                dialogueStarterName
            );

        meetingKosyanStarter.Execute(kosyanScript.DialogueableNpcScript);
    }

    private IEnumerator WrapUpScene()
    {
        EffectsScript.Instance.BlackScreenTransition.Play();
        BotScript driverScript = UsefulFunctions.BotScriptWithTag(102);
        driverScript.Teleport(new Vector2(13f, 100.4f));
        driverScript.SetIsFlipped(false);
        driverScript.SetState(State.Dead);

        BotScript guardScript = UsefulFunctions.BotScriptWithTag(101);
        guardScript.Teleport(new Vector2(15.3f, 0.85f), shouldOpenAndCloseTargetTeleporter: true);
        guardScript.WipeAllTemporaryActions();
        guardScript.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(15.3f, 0.85f),
            timeForExecution: 0.5f, direction: Direction.Left, isProtected: true));
        guardScript.AddTemporaryActionLast(new Action(ActionState.Walking, new Vector2(4.9f, 3.85f),
            timeForExecution: 0f, direction: Direction.DontCare, isProtected: true));

        yield return new WaitForSeconds(2f);

        EffectsScript.Instance.BlackScreenTransition.Play();
        guardScript.WipeAllTemporaryActions();
        guardScript.Teleport(new Vector2(4.9f, 3.85f));
        guardScript.ForceReturnToBaseAction();

        PlayerScript.Instance.SetFrozenState(FrozenState.None);
    }

    private IEnumerator KosyanMurdersAntonCoroutine()
    {
        PlayerScript.Instance.SetFrozenState(FrozenState.Cutscene);

        BotScript kosyanScript = UsefulFunctions.BotScriptWithTag(106);

        kosyanScript.WipeAllTemporaryActions();
        kosyanScript.AddTemporaryActionLast(new Action(ActionState.Standing, kosyanScript.Position(), 0.5f, Direction.Left, "", true));
        kosyanScript.AddTemporaryActionLast(new Action(ActionState.Custom, kosyanScript.Position(), 0.5f, Direction.Right, "", true, animationName: "Bot_Custom_1", ActionState.Standing));
        kosyanScript.AddTemporaryActionLast(new Action(ActionState.Custom, kosyanScript.Position(), float.PositiveInfinity, Direction.Right, "", true, animationName: "Bot_Custom_3", ActionState.Standing));

        yield return new WaitForSeconds(1f);

        kosyanScript.WipeAllTemporaryActions();
        kosyanScript.ForceReturnToBaseAction();
        kosyanScript.PlayerVisibilityTriggerScript.enabled = true;
        PlayerScript.Instance.SetFrozenState(FrozenState.None);
        PlayerScript.Instance.Die();
    }

    protected override void TemporaryActionHasEnded(Action temporaryAction, HumanoidScript humanoidScript)
    {
        if (temporaryAction.ActionName == "bmw_driver_getting_punched")
        {
            BotScript bmwDriverScript = UsefulFunctions.BotScriptWithTag(102);

            bmwDriverScript.Die(lethal: true);
        }
        else if (temporaryAction.ActionName == "second_after_punched_bmw_driver")
        {
            StartCoroutine(WrapUpScene());
            // BotScript guardScript = UsefulFunctions.BotScriptWithTag(101);
            // guardScript.Teleport(new Vector2(4.9f, 3.85f));
            //
            // BotScript driverScript = UsefulFunctions.BotScriptWithTag(102);
            //
            // EffectsScript.Instance.BlackScreenTransition.Play();
            //
            // driverScript.Teleport(new Vector2(13f, 100.4f));
            // driverScript.SetIsFlipped(false);
            // driverScript.SetState(State.Dead);
            //
            // PlayerScript.Instance.SetFrozenState(FrozenState.None);
        }
        else if (temporaryAction.ActionName == "in_fight_with_bmw_driver")
        {
            BotScript bmwDriverScript = UsefulFunctions.BotScriptWithTag(102);
            bmwDriverScript.AddTemporaryActionLast(new Action(ActionState.Custom, new Vector2(11.13f, 0.85f),
                timeForExecution: 1f, actionName: "bmw_driver_getting_punched", direction: Direction.Left,
                isProtected: true, actsAsActionState: ActionState.Standing, animationName: "Bot_Block"));
        }
    }

    protected override void DocumentHasBeenRead(DocumentScript documentScript, bool firstTime)
    {
        if (documentScript.DocumentName == "finance_report_kosyan" && firstTime)
        {
            PlayerDialogueableScript.Instance.SayLinesWrapper(_iCouldBringThisToPoliceLine);
            documentScript.SetHidden(true);

            BotScript policemanScript = UsefulFunctions.BotScriptWithTag(400);
            DialogueableNpcScript dialogueableNpcScript = policemanScript.DialogueableNpcScript;
            DialogueStarter dialogueStarter = dialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("police_receptionist_starter");
            PlayerResponse playerResponse = dialogueStarter.GetPlayerResponseWithName("police_receptionist_kosyan_info_anton_0_response");
            playerResponse.SetHidden(false);
        }
    }

    protected override void BaseActionHasBeenSwitched(BotScript botScript, Action currentAction, Action previousAction)
    {
        if (previousAction.ActionName == "walked_to_water_dispenser")
        {
            _waterDispenserAnimatedInteractableScript.TryPlay();
        }
    }

    protected override void TriggerSpaceHasFired(TriggerSpaceScript triggerSpaceScript, GameObject initiatorObject)
    {
        if (triggerSpaceScript.TriggerName == "car_wash_bmw_trigger")
        {
            BotScript botScript = UsefulFunctions.BotScriptWithTag(102);
            
            botScript.DialogueableNpcScript.TalkToLinePack.OtherDialogueStarters[0].Execute(
                botScript.DialogueableNpcScript);
        }
        else if (triggerSpaceScript.TriggerName == "car_wash_seller_trigger")
        {
            BotScript botScript = UsefulFunctions.BotScriptWithTag(100);

            botScript.SetIsFlipped(PlayerScript.Instance.Position().x < botScript.transform.position.x);
            PlayerScript.Instance.SetIsFlipped(botScript.transform.position.x < PlayerScript.Instance.Position().x);

            botScript.BotTalkKeyInteractableScript.TryToTalkTo();
        }
    }

    public override void BackgammonGameHasEnded(BackgammonPlayer winner, BackgammonOpponentScript backgammonOpponentScript, int bet, string gameTag)
    {
        if (backgammonOpponentScript.TryGetComponent(out BotScript botScript))
        {
            if (botScript.BotTag == 104) // Kosyan's men
            {
                if (winner == BackgammonPlayer.Player)
                {
                    BotScript kosyanScript = UsefulFunctions.BotScriptWithTag(106);

                    kosyanScript.Teleport(new Vector2(8.5f, 9.85f));
                    kosyanScript.SetIsFlipped(false);
                    kosyanScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("BerevskyArea_KosyanovtsiNardiIntermediate_starter"
                        ).Execute(kosyanScript.DialogueableNpcScript);
                    
                    kosyanScript.PlayerVisibilityTriggerScript.SetIsAbleToFire(false);
                }
                else
                {
                    botScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("BerevskyArea_KosyanovtsiNardiPlayerLost_starter"
                        ).Execute(botScript.DialogueableNpcScript);

                    MakeBackgammonArmeniansHostile();
                }
            }
            else if (botScript.BotTag == 106) // Kosyan
            {
                BotScript kosyanScript = UsefulFunctions.BotScriptWithTag(106);

                if (winner == BackgammonPlayer.Player)
                {
                    kosyanScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("BerevskyArea_KosyanovtsiNardiWithKosyanPlayerWon_starter"
                        ).Execute(kosyanScript.DialogueableNpcScript);
                }
                else
                {
                    kosyanScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("BerevskyArea_KosyanovtsiNardiWithKosyanPlayerLost_starter"
                    ).Execute(kosyanScript.DialogueableNpcScript);

                    MakeBackgammonArmeniansHostile(withKosyan: true);
                }

                kosyanScript.PlayerVisibilityTriggerScript.SetIsAbleToFire(false);
            }
        }
    }

    private void Update()
    {
        if (_nardiDialogueExecuted)
        {
            return; // TODO: Will have to enable afterwards
        }

        _timeSinceLastBackgammonAmbientLine += Time.deltaTime;

        if (_timeSinceLastBackgammonAmbientLine > _timeBetweenBackgammonAmbientLines)
        {
            _timeSinceLastBackgammonAmbientLine = 0f;

            if (_currentLineIndex >= _backgammonAmbientLines.Count)
            {
                _currentLineIndex = 0;
            }

            _backgammonAmbientLines[_currentLineIndex].TalkingScript.SayLinesWrapper(_backgammonAmbientLines[_currentLineIndex].Line);
            _currentLineIndex++;
        }
    }

    public void NoLoad()
    {
        UpdateBackgammonAmbience();
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool("CarWash" + "NardiDialogueExecuted", _nardiDialogueExecuted, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool("CarWash" + "DidFreeNepilny", _didFreeNepilny, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool("CarWash" + "DidTip", _didTip, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool("CarWash" + "CanKosyanInterrogateAnton", _canKosyanInterrogateAnton, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool("CarWash" + "DidDamageGuard", _didDamageGuard, sceneSensitive: true);
    }

    public void Load()
    {
        UpdateBackgammonAmbience();

        _nardiDialogueExecuted = SaveSystem.SavePrefs.GetBool("CarWash" + "NardiDialogueExecuted", sceneSensitive: true);
        _didFreeNepilny = SaveSystem.SavePrefs.GetBool("CarWash" + "DidFreeNepilny", sceneSensitive: true);
        _didTip = SaveSystem.SavePrefs.GetBool("CarWash" + "DidTip", sceneSensitive: true);
        _canKosyanInterrogateAnton = SaveSystem.SavePrefs.GetBool("CarWash" + "CanKosyanInterrogateAnton", sceneSensitive: true);
        _didDamageGuard = SaveSystem.SavePrefs.GetBool("CarWash" + "DidDamageGuard", sceneSensitive: true);
    }
}

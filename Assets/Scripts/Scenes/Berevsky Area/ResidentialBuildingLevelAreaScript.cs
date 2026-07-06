using System.Collections;
using Kit.Camera;
using Kit.Dialogue;
using Kit.Documents;
using Kit.Effects;
using UnityEngine;
using UnityEngine.Serialization;
using Kit.Saving;
using Kit.Interaction;
using Kit.Items;
using Kit.Lines;
using Kit.Saving.PersistantVariables;

public class ResidentialBuildingLevelAreaScript : LevelAreaScript, ISaveable
{
    [SerializeField]
    private Line _whatWouldTheSellerSayLine;
    [SerializeField]
    private ItemAdderScript _rewardForFeedingTheCat;
    [SerializeField]
    private Line _findThePlumberUniformLine;
    [SerializeField]
    private Line _nowCanPretendToBeAPlumberLine;
    [SerializeField]
    private GameObject _vodkaBottleForDrinkingCervelatBandits;
    [SerializeField]
    private ConversationScript _drinkingCervelatBanditsConversation;
    [SerializeField]
    private GasStoveScript _firstFloorGasStoveScript;
    [SerializeField]
    private TVScript _firstFloorTVScript;

    private bool _rewardActivated;
    private bool _banditsVodkaGiven;
    private int _sellerApartmentDocumentsRead;

    protected override void TriggerSpaceHasFired(TriggerSpaceScript triggerSpaceScript, GameObject initiatorObject)
    {
        if (triggerSpaceScript.TriggerName == "walked_into_cat_trigger")
        {
            BotScript catScript = UsefulFunctions.BotScriptWithTag(201);

            DialogueStarter dialogueStarter =
                catScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("feed_the_cat_starter");

            if (dialogueStarter != null)
            {
                dialogueStarter.Execute(catScript.DialogueableNpcScript);
            }
        }
        else if (triggerSpaceScript.TriggerName == "treasure_hunt_trigger")
        {
            BotScript botScript = UsefulFunctions.BotScriptWithTag(200);

            botScript.SetIsFlipped(PlayerScript.Instance.Position().x < botScript.transform.position.x);
            PlayerScript.Instance.SetIsFlipped(botScript.transform.position.x < PlayerScript.Instance.Position().x);

            botScript.BotTalkKeyInteractableScript.TryToTalkTo();
        }
        else if (triggerSpaceScript.TriggerName == "entered_renovation_apartment")
        {
            BotScript botScript = UsefulFunctions.BotScriptWithTag(202);
            BotScript botScript2 = UsefulFunctions.BotScriptWithTag(203);

            if (botScript.IsExecutingBaseAction() == false ||
                botScript2.IsExecutingBaseAction() == false)
            {
                return;
            }

            if (botScript.BotTalkKeyInteractableScript.TryToTalkTo())
            {
                EffectsScript.Instance.BlackScreenTransition.Play();
                PlayerScript.Instance.Teleport(new Vector2(96.5f, 18.85f));
            }
        }
        // BOTS
        else if (triggerSpaceScript.TriggerName == "woman_with_toddler_to_leave_stroller")
        {
            BotScript womanWithToddlerScript = UsefulFunctions.BotScriptWithTag(603);

            womanWithToddlerScript.WipeAllTemporaryActions();
            womanWithToddlerScript.AddTemporaryActionLast(new Action(ActionState.Walking, new Vector2(83f, -79.15f),
                isProtected: true));
            womanWithToddlerScript.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(83f, -79.15f),
                isProtected: true, actionName: "woman_with_toddler_leaving_stroller", timeForExecution: 1f));
        }
        else if (triggerSpaceScript.TriggerName == "woman_with_toddler_to_enter_kitchen")
        {
            _firstFloorGasStoveScript.SetBurnerState(GasStoveBurner.Left, GasStoveState.Lit);
        }
        else if (triggerSpaceScript.TriggerName == "husband_passed_by_tv")
        {
            BotScript husbandScript = UsefulFunctions.BotScriptWithTag(604);

            husbandScript.AddTemporaryActionFirst(new Action(ActionState.Standing, husbandScript.Position(),
                timeForExecution: 1f, direction: Direction.Left, isProtected: true));

            _firstFloorTVScript.SetTVState(TVState.OnWithoutText);
        }
    }

    protected override void PlayerVisibilityTriggerHasFired(PlayerVisibilityTriggerScript playerVisibilityTriggerScript)
    {
        // Drinking Cervleat bandits
        if (playerVisibilityTriggerScript.PlayerVisibilityTriggerName.Contains("drinking_cervelat_bandits_seeing_player"))
        {
            BotScript olegScript = UsefulFunctions.BotScriptWithTag(205);
            BotScript igorScript = UsefulFunctions.BotScriptWithTag(206);

            if (olegScript.State is State.Dead or State.Unconscious ||
                igorScript.State is State.Dead or State.Unconscious)
            {
                olegScript.PlayerRelationship.SetViewTowards(ViewTowards.AttackOnSight);
                igorScript.PlayerRelationship.SetViewTowards(ViewTowards.AttackOnSight);
                return;
            }

            if (olegScript.PlayerRelationship.GetViewTowards() == ViewTowards.AttackOnSight ||
                igorScript.PlayerRelationship.GetViewTowards() == ViewTowards.AttackOnSight)
            {
                return;
            }

            olegScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("BerevskyArea_DrinkingCervelatBandits_starter").Execute(olegScript.DialogueableNpcScript);
        }
    }

    public override void LinesWrapperHasEnded(LinesWrapper linesWrapper, TalkingScript talkingScript)
    {
        // DrinkingCervelatBandits
        if (linesWrapper.LastLineName() == "BerevskyArea_DrinkingCervelatBandits_igor_for_you_courier_agree_0")
        {
            StartCoroutine(DrinkingVodkaCoroutine(true));
        }
        else if (linesWrapper.LastLineName() == "BerevskyArea_DrinkingCervelatBandits_igor_for_you_courier_pills_0")
        {
            StartCoroutine(DrinkingVodkaCoroutine(false));
        }
        else if (linesWrapper.LastLineName() == "BerevskyArea_DrinkingCervelatBandits_igor_day_before_yesterday_2")
        {
            PersistantVariablesScript.Instance.SetVariable("KnowsAboutYellingInThePark", true);
        }
        else if (linesWrapper.LastLineName() == "BerevskyArea_DrinkingCervelatBandits_oleg_take_care_0")
        {
            BotScript olegScript = UsefulFunctions.BotScriptWithTag(205);

            if (olegScript.BotInventoryScript.ReturnItemAmount(ItemType.Dollars) < 5) // Then it was looted by the player
            {
                DialogueSystem.Instance.ForceExitDialogue(); // No "for your trouble" line

                BotScript igorScript = UsefulFunctions.BotScriptWithTag(206);

                olegScript.PlayerVisibilityTriggerScript.SetIsAbleToFire(false);
                igorScript.PlayerVisibilityTriggerScript.SetIsAbleToFire(false);

                NotebookSystem.Instance.NoteWithName("BerevskyArea_Fact_gangsters_ask_for_vodka_note")?.CrossOut();
            }
        }
    }

    private IEnumerator DrinkingVodkaCoroutine(bool doesPlayerDrink)
    {
        DialogueSystem.Instance.PauseDialogue();

        if (doesPlayerDrink)
        {
            EffectsScript.Instance.BlackScreenTransition.Play();
            PlayerScript.Instance.SetPosition(new Vector2(92f, 6.85f));

            yield return new WaitForSeconds(1f);
        }

        BotScript olegScript = UsefulFunctions.BotScriptWithTag(205);
        BotScript igorScript = UsefulFunctions.BotScriptWithTag(206);

        olegScript.WipeAllTemporaryActions();
        igorScript.WipeAllTemporaryActions();

        if (olegScript.GetCurrentAction().ActionState == ActionState.Custom)
        {
            olegScript.AddTemporaryActionLast(new Action(ActionState.Custom, olegScript.Position(), timeForExecution: 1.25f,
                direction: Direction.DontCare, isProtected: true, animationName: "Bot_Custom_2", actsAsActionState: ActionState.Standing));
        }
        else
        {
            olegScript.AddTemporaryActionLast(new Action(ActionState.Custom, olegScript.Position(), timeForExecution: 1.25f,
                direction: Direction.DontCare, isProtected: true, animationName: "Bot_Custom_1", actsAsActionState: ActionState.Standing));
        }

        if (igorScript.GetCurrentAction().ActionState == ActionState.Custom)
        {
            igorScript.AddTemporaryActionLast(new Action(ActionState.Custom, igorScript.Position(), timeForExecution: 1.25f,
                direction: Direction.DontCare, isProtected: true, animationName: "Bot_Custom_2", actsAsActionState: ActionState.Standing));
        }
        else
        {
            igorScript.AddTemporaryActionLast(new Action(ActionState.Custom, igorScript.Position(), timeForExecution: 1.25f,
                direction: Direction.DontCare, isProtected: true, animationName: "Bot_Custom_1", actsAsActionState: ActionState.Standing));
        }

        if (doesPlayerDrink)
        {
            PlayerScript.Instance.WipeAllTemporaryActions();
            PlayerScript.Instance.AddTemporaryActionLast(new Action(ActionState.Custom, PlayerScript.Instance.Position(), timeForExecution: 1.25f,
                direction: Direction.DontCare, isProtected: true, animationName: "Custom_Drinking", actsAsActionState: ActionState.Standing));
        }

        yield return new WaitForSeconds(1.25f);

        if (doesPlayerDrink)
        {
            CameraScript.Main.TriggerScreenShake(1f, 0.5f);
            yield return new WaitForSeconds(1f);
        }

        DialogueSystem.Instance.UnpauseDialogue();
    }

    private bool _hasTheFood = false;
    private bool _fedTheCat = false;
    [FormerlySerializedAs("catBowl")] 
    [SerializeField]
    private GameObject _catBowl;

    protected override void PlayerResponseHasBeenChosen(PlayerResponse playerResponse)
    {
        base.PlayerResponseHasBeenChosen(playerResponse);

        if (playerResponse.PlayerResponseName == "renovation_gastarbeiter_anton_give_two_packs_cigarettes_response")
        {
            ItemSystem.Instance.TryUseItem(ItemType.Cigarettes, 2);
        }
        else if (playerResponse.PlayerResponseName == "BerevskyArea_DrinkingCervelatBandits_player_courier_with_vodka_response")
        {
            _vodkaBottleForDrinkingCervelatBandits.SetActive(true);
            _banditsVodkaGiven = true;
        }
    }

    protected override void TemporaryActionHasEnded(Action temporaryAction, HumanoidScript humanoidScript)
    {
        if (temporaryAction.ActionName == "gastarbeiter_1_leaving")
        {
            BotScript botScript = UsefulFunctions.BotScriptWithTag(202);
            botScript.Despawn(new Vector2(30f, 50.85f), true);
        }
        else if (temporaryAction.ActionName == "gastarbeiter_2_leaving")
        {
            BotScript botScript = UsefulFunctions.BotScriptWithTag(203);
            botScript.Despawn(new Vector2(30f, 50.85f), true);
        }
        // BOTS
        else if (temporaryAction.ActionName == "woman_with_toddler_leaving_stroller")
        {
            BotScript womanWithToddlerScript = UsefulFunctions.BotScriptWithTag(603);
            womanWithToddlerScript.BotAttachmentScript.SetShouldBeAttached(false);
        }
    }

    protected override void DocumentHasBeenRead(DocumentScript documentScript, bool firstTime)
    {
        if (documentScript.DocumentName == "seller_note" && firstTime)
        {
            BotScript sellerScript = UsefulFunctions.BotScriptWithTag(500);
            DialogueStarter dialogueStarter = sellerScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("BerevskyArea_StoreSeller_starter");
            dialogueStarter.GetPlayerResponseWithName("BerevskyArea_StoreSeller_player_interesting_goods_response").SetHidden(false);

            PlayerDialogueableScript.Instance.SayLinesWrapper(_whatWouldTheSellerSayLine);

            _sellerApartmentDocumentsRead += 1;
        }
        else if (documentScript.DocumentName == "residential_notice_plumber" && firstTime)
        {
            PlayerDialogueableScript.Instance.SayLinesWrapper(_findThePlumberUniformLine);
            NotebookSystem.Instance.NoteWithName("BerevskyArea_Fact_cervelat_gang_looking_for_plumber")?.Use();
        }
        else if (documentScript.DocumentName == "grandma_diary" && firstTime)
        {
            PersistantVariablesScript.Instance.SetVariable("KnowsAboutYellingInThePark", true);
            NotebookSystem.Instance.NoteWithName("BerevskyArea_Fact_grandma_diary_note")?.Use();
        }
        else if (documentScript.DocumentName == "store_code" && firstTime)
        {
            NotebookSystem.Instance.NoteWithName("BerevskyArea_Fact_sellers_backroom_code_note")?.Use();

            _sellerApartmentDocumentsRead += 1;
        }

        if (_sellerApartmentDocumentsRead == 2)
        {
            NotebookSystem.Instance.NoteWithName("BerevskyArea_Fact_sellers_apartment_worth_checking_note")?.CrossOut();
        }
    }

    protected override void OutfitHasBeenUnlocked(Outfit outfit)
    {
        if (outfit.OutfitName == "Plumber")
        {
            PlayerDialogueableScript.Instance.SayLinesWrapper(_nowCanPretendToBeAPlumberLine);
        }
    }

    protected override void DialogueHasExited(DialogueStarter dialogueStarter, ScriptableObject lastNode, bool force = false)
    {
        if (dialogueStarter.DialogueStarterName == "renovation_gastarbeiter_starter")
        {
            if (lastNode is PlayerResponse)
            {
                PlayerResponse playerNpcResponse = (PlayerResponse)lastNode;

                if (playerNpcResponse.PlayerResponseName == "renovation_gastarbeiter_anton_aga_response" ||
                    playerNpcResponse.PlayerResponseName == "renovation_gastarbeiter_anton_thank_response")
                {
                    BotScript migrantOneScript = UsefulFunctions.BotScriptWithTag(202);
                    BotScript migrantTwoScript = UsefulFunctions.BotScriptWithTag(203);

                    migrantOneScript.WipeAllTemporaryActions();
                    migrantTwoScript.WipeAllTemporaryActions();

                    migrantOneScript.AddTemporaryActionLast(new Action(ActionState.Walking, new Vector2(90.75f, 0.85f),
                        isProtected: true, actionName: "gastarbeiter_1_leaving"));
                    migrantTwoScript.AddTemporaryActionLast(new Action(ActionState.Walking, new Vector2(90.75f, 0.85f),
                        isProtected: true, actionName: "gastarbeiter_2_leaving"));

                    migrantOneScript.DialogueableNpcScript.SetIsTalkingToDisabled(true);

                    NotebookSystem.Instance.NoteWithName("BerevskyArea_Fact_workers_need_cigarettes_note")?.CrossOut();
                    return;
                }
            }

            PlayerScript.Instance.Teleport(new Vector2(96.5f, 18.85f));
            NotebookSystem.Instance.NoteWithName("BerevskyArea_Fact_workers_need_cigarettes_note")?.Use();
        }

        if (lastNode is PlayerResponse playerResponse)
        {
            if (playerResponse.PlayerResponseName == "BerevskyArea_DrinkingCervelatBandits_player_start_combat_response")
            {
                AggroDrinkingBandits();
            }
        }
        else if (lastNode is NpcResponse npcResponse)
        {
            if (npcResponse.NpcResponseName == "BerevskyArea_DrinkingCervelatBandits_igor_raid_cops_response")
            {
                AggroDrinkingBandits();
            }
            else if (npcResponse.NpcResponseName == "BerevskyArea_DrinkingCervelatBandits_oleg_wait_with_latch_response")
            {
                PlayerScript.Instance.Teleport(new Vector2(98f, 6.85f), false, false);
                PlayerScript.Instance.SetIsFlipped(false);

                EffectsScript.Instance.BlackScreenTransition.Play();

                NotebookSystem.Instance.NoteWithName("BerevskyArea_Fact_gangsters_ask_for_vodka_note")?.Use();
            }
            else if (npcResponse.NpcResponseName == "BerevskyArea_DrinkingCervelatBandits_oleg_for_your_trouble_response")
            {
                BotScript olegScript = UsefulFunctions.BotScriptWithTag(205);
                BotScript igorScript = UsefulFunctions.BotScriptWithTag(206);

                olegScript.PlayerVisibilityTriggerScript.SetIsAbleToFire(false);
                igorScript.PlayerVisibilityTriggerScript.SetIsAbleToFire(false);

                NotebookSystem.Instance.NoteWithName("BerevskyArea_Fact_gangsters_ask_for_vodka_note")?.CrossOut();
            }
        }
    }

    private void AggroDrinkingBandits()
    {
        BotScript olegScript = UsefulFunctions.BotScriptWithTag(205);
        BotScript igorScript = UsefulFunctions.BotScriptWithTag(206);

        olegScript.PlayerRelationship.SetViewTowards(ViewTowards.AttackOnSight);
        olegScript.RaiseAwareness(100f, PlayerScript.Instance.Position());
        igorScript.PlayerRelationship.SetViewTowards(ViewTowards.AttackOnSight);
        igorScript.RaiseAwareness(100f, PlayerScript.Instance.Position());
    }

    protected override void DialogueWillExecute(DialogueStarter dialogueStarter, DialogueableNpcScript dialogueableNpcScript)
    {
        if (dialogueStarter.DialogueStarterName == "BerevskyArea_DrinkingCervelatBandits_starter")
        {
            PlayerResponse deliveryManNoVodkaResponse = dialogueStarter.GetPlayerResponseWithName(
                "BerevskyArea_DrinkingCervelatBandits_player_courier_no_vodka_response");
            PlayerResponse deliveryManWithVodkaResponse = dialogueStarter.GetPlayerResponseWithName(
                "BerevskyArea_DrinkingCervelatBandits_player_courier_with_vodka_response");

            deliveryManNoVodkaResponse.SetHidden(_drinkingCervelatBanditsConversation.WasFinished == false ||
                                                 _drinkingCervelatBanditsConversation.WasFinishedForcefully);
            deliveryManWithVodkaResponse.SetHidden(_drinkingCervelatBanditsConversation.WasFinished == false ||
                                                   _drinkingCervelatBanditsConversation.WasFinishedForcefully);
        }
    }

    protected override void BotViewTowardsPlayerSet(BotScript botScript, ViewTowards viewTowards, ViewTowardsUpdateRule viewTowardsUpdateRule)
    {
        if (botScript.BotTag is 202 or 203 && viewTowards is ViewTowards.AttackOnSight)
        {
            NotebookSystem.Instance.NoteWithName("BerevskyArea_Fact_workers_need_cigarettes_note")?.CrossOut();
        }
        else if (botScript.BotTag is 205 or 206 && viewTowards is ViewTowards.AttackOnSight)
        {
            NotebookSystem.Instance.NoteWithName("BerevskyArea_Fact_gangsters_ask_for_vodka_note")?.CrossOut();
        }
    }

    public override void TriggerKeyHasFired(TriggerKeyInteractableScript triggerKeyInteractableScript)
    {
        if (triggerKeyInteractableScript.TriggerName == "cat_bowl")
        {
            if (_hasTheFood)
            {
                triggerKeyInteractableScript.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("Room/Bowl/BowlFull");
                _fedTheCat = true;

                BotScript catScript = UsefulFunctions.BotScriptWithTag(201);

                catScript.AddTemporaryActionLast(new Action(ActionState.Walking, new Vector2(95.35f, 6.85f), isProtected:true));
                catScript.AddTemporaryActionLast(new Action(ActionState.Custom, new Vector2(95.35f, 6.85f),
                    timeForExecution:999f, direction:Direction.Right, actionName:"", isProtected:true, animationName:"Bot_Eating", actsAsActionState:ActionState.Standing));

                _rewardForFeedingTheCat.gameObject.SetActive(true);
                _rewardActivated = true;
            }
        }

        if (triggerKeyInteractableScript.TriggerName == "cat_food")
        {
            _hasTheFood = true;
            _catBowl.GetComponent<TriggerKeyInteractableScript>().IsAbleToFire = true;
        }
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool("ResidentialBuildingLevelArea" + "FedTheCat", _fedTheCat, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool("ResidentialBuildingLevelArea" + "HasTheFood", _hasTheFood, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool("ResidentialBuildingLevelArea" + "RewardActivated", _rewardActivated, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool("ResidentialBuildingLevelArea" + "BanditsVodkaGiven", _banditsVodkaGiven, sceneSensitive: true);
        SaveSystem.SavePrefs.SetInt("ResidentialBuildingLevelArea" + "SellerApartmentDocumentsRead", _sellerApartmentDocumentsRead, sceneSensitive: true);
    }

    public void Load()
    {
        _fedTheCat = SaveSystem.SavePrefs.GetBool("ResidentialBuildingLevelArea" + "FedTheCat", sceneSensitive: true);

        if (_fedTheCat)
        {
            _catBowl.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("Room/Bowl/BowlFull");
        }

        _hasTheFood = SaveSystem.SavePrefs.GetBool("ResidentialBuildingLevelArea" + "HasTheFood", sceneSensitive: true);

        _rewardActivated = SaveSystem.SavePrefs.GetBool("ResidentialBuildingLevelArea" + "RewardActivated", sceneSensitive: true);

        if (_rewardActivated && _rewardForFeedingTheCat.IsTaken == false)
        {
            _rewardForFeedingTheCat.gameObject.SetActive(true);
        }

        _banditsVodkaGiven = SaveSystem.SavePrefs.GetBool("ResidentialBuildingLevelArea" + "BanditsVodkaGiven", sceneSensitive: true);

        if (_banditsVodkaGiven)
        {
            _vodkaBottleForDrinkingCervelatBandits.SetActive(true);
            _vodkaBottleForDrinkingCervelatBandits.GetComponent<ObjectAdderScript>().Load();
        }

        _sellerApartmentDocumentsRead = SaveSystem.SavePrefs.GetInt("ResidentialBuildingLevelArea" + "SellerApartmentDocumentsRead", sceneSensitive: true);
    }
}

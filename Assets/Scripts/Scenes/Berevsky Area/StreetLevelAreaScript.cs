using System.Collections;
using System.Collections.Generic;
using Backgammon;
using UnityEngine;
using Kit.Camera;
using Kit.Dialogue;
using Kit.Documents;
using Kit.Effects;
using Kit.Lines;
using Kit.Interaction;
using Kit.Items;
using Kit.Saving;
using Kit.Weapons;

[System.Serializable]
internal class BerevskyAreaPsychicOffers
{
    private bool _hasCompass = true;
    public bool HasCompass => _hasCompass;

    public void MarkCompassAsTaken()
    {
        _hasCompass = false;
    }

    public bool HasAnythingToOffer()
    {
        return _hasCompass;
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool("PsychicOffers" + "HasCompass", _hasCompass, sceneSensitive: false);
    }

    public void Load()
    {
        SaveSystem.SavePrefs.GetBool("PsychicOffers" + "HasCompass", defaultValue: _hasCompass, sceneSensitive: false);
    }
}

public class StreetLevelAreaScript : LevelAreaScript, ISaveable
{
    private bool _hasBeatenThugs; // TODO: Make them hang out somewhere afterwards
    private bool _thugsInteractionFinished;
    private bool _didGiveMoneyToThugs;
    private bool _canAskForPigsHead;
    private int _psychicDisappearCount;
    private bool _knowsAboutThePlumberJob;
    private bool _firstTimeTalkingToCervelatGuard = true;

    private bool _hasLisovAlreadySentPlayerBack;

    private BerevskyAreaPsychicOffers _berevskyAreaPsychicOffers = new();

    [SerializeField]
    private ConversationScript _thugsAfterLootingPlayerConversation;
    [SerializeField]
    private BotScript _psychicScript;

    private List<BotScript> GetThugScripts()
    {
        List<BotScript> thugScripts = new List<BotScript>();
        thugScripts.Add(UsefulFunctions.BotScriptWithTag(602));
        thugScripts.Add(UsefulFunctions.BotScriptWithTag(600));
        thugScripts.Add(UsefulFunctions.BotScriptWithTag(601));

        return thugScripts;
    }

    public override bool PlayerWillDie(HumanoidScript attackerScript)
    {
        if (attackerScript is BotScript)
        {
            BotScript attackerBotScript = (BotScript)attackerScript;

            if (attackerBotScript.BotTag is 600 or 601 or 602)
            {
                ItemCell moneyCell = ItemSystem.Instance.ReturnItemCellWithName(ItemType.Money);
                ItemSystem.Instance.TryUseItem(ItemType.Money, moneyCell.CurrentAmount);

                EffectsScript.Instance.BlackScreenTransition.Play();

                List<BotScript> thugScripts = GetThugScripts();

                for (int i = 0; i < thugScripts.Count; i++)
                {
                    BotScript thugScript = thugScripts[i];
                    thugScript.Despawn(new Vector2(32f + i, 50.66f));
                }

                _thugsInteractionFinished = true;

                // TODO: Make them hang out somewhere afterwards

                return false;
            }
        }

        return base.PlayerWillDie(attackerScript);
    }

    protected override void BotHasDiedOrBecameUnconsious(BotScript botScript)
    {
        if (botScript.BotTag is 600 or 601 or 602)
        {
            List<BotScript> thugScripts = GetThugScripts();

            bool allDead = true;

            foreach (BotScript thugScript in thugScripts)
            {
                if (thugScript.State is not State.Unconscious and not State.Dead)
                {
                    allDead = false;
                    break;
                }
            }

            if (allDead && _didGiveMoneyToThugs == false)
            {
                StartCoroutine(ThugsFleeingCoroutine());
            }
        }
    }

    public override void BotHasDisappearedAfterDeath(BotScript botScript)
    {
        if (botScript.BotTag == 617)
        {
            _psychicDisappearCount += 1;

            if (_psychicDisappearCount == 1)
            {
                PlacePsychicOnTheRoof();
            }
        }
    }

    private void PlacePsychicOnTheRoof()
    {
        Vector2 roofPosition = new Vector2();

        _psychicScript.Spawn(roofPosition);
        _psychicScript.WipeAllTemporaryActions();
        _psychicScript.AddTemporaryActionLast(new Action(ActionState.Standing, roofPosition, float.PositiveInfinity,
            Direction.DontCare, isProtected: true));
    }

    private IEnumerator ThugsFleeingCoroutine()
    {
        PlayerScript.Instance.SetFrozenState(FrozenState.Cutscene);

        yield return new WaitForSeconds(0.5f);

        Vector2 playerPosition = PlayerScript.Instance.Position();

        List<BotScript> thugScripts = GetThugScripts();

        for (int i = 0; i < thugScripts.Count; i++)
        {
            BotScript thugScript = thugScripts[i];

            thugScript.PlayerRelationship.SetViewTowards(ViewTowards.TotallyNeutral);

            thugScript.Spawn(new Vector2(26f + i, 100.37f));
            thugScript.SetIsFlipped(true, protectionTime: 0.5f);
        }

        PlayerScript.Instance.SetPosition(new Vector2(30f, 100.37f));
        PlayerScript.Instance.SetState(State.Standing);

        EffectsScript.Instance.BlackScreenTransition.Play();

        yield return new WaitForSeconds(1f);

        for (int i = 0; i < thugScripts.Count; i++)
        {
            BotScript thugScript = thugScripts[i];

            thugScript.WipeAllTemporaryActions();
            thugScript.AddTemporaryActionLast(new Action(ActionState.Running, new Vector2(15f, 100.37f),
                direction: Direction.Left, actionName:"thugs_hold_up_fleeing", isProtected:true));
        }

        yield return new WaitForSeconds(3f);

        // Despawn thugs and move player back to original position

        for (int i = 0; i < thugScripts.Count; i++)
        {
            BotScript thugScript = thugScripts[i];
            thugScript.Despawn(new Vector2(32f + i, 50.66f));
        }

        PlayerScript.Instance.SetPosition(playerPosition);

        PlayerScript.Instance.SetFrozenState(FrozenState.None);
        EffectsScript.Instance.BlackScreenTransition.Play();

        _thugsInteractionFinished = true;
        _hasBeatenThugs = true;
    }

    protected override void PlayerResponseWillBeChosen(PlayerResponse playerResponse)
    {
        if (playerResponse.PlayerResponseName == "thugs_hold_up_walks_anton_response")
        {
            StartCoroutine(WalkToThugsCoroutine());
        }
    }

    protected override void PlayerResponseHasBeenChosen(PlayerResponse playerResponse)
    {
        if (playerResponse.PlayerResponseName == "thugs_hold_up_giving_up_money_anton_response")
        {
            List<BotScript> thugScripts = GetThugScripts();

            thugScripts[0].BotInventoryScript.TryAddItem(ItemType.Money, 15);
            thugScripts[1].BotInventoryScript.TryAddItem(ItemType.Money, 15);
            thugScripts[2].BotInventoryScript.TryAddItem(ItemType.Money, 20);

            _didGiveMoneyToThugs = true;
        }
        else if (playerResponse.PlayerResponseName == "BerevskyArea_ArmenianSeller_player_paying_response")
        {
            Weapon pigsHead = WeaponsSystem.Instance.GetWeaponWithName("Pig's head");

            if (pigsHead == null)
            {
                Debug.LogError("Pig's head weapon not found!");
                return;
            }

            BotScript armenianSellerScript = UsefulFunctions.BotScriptWithTag(612);
            armenianSellerScript.BotInventoryScript.TryUseWeapon(pigsHead, 1);

            WeaponsSystem.Instance.TryAddWeapon(pigsHead);
            NotebookSystem.Instance.NoteWithName("BerevskyArea_Goal_KosyanQuest_buy_at_market_note")?.CrossOut();
            NotebookSystem.Instance.NoteWithName("BerevskyArea_Goal_KosyanQuest_drop_at_grandma_apartment_note")?.Use();
        }
        // Accept task from Kosyan
        else if (playerResponse.PlayerResponseName == "BerevskyArea_KosyanTask_anton_no_problem_response")
        {
            _canAskForPigsHead = true;
            NotebookSystem.Instance.NoteWithName("BerevskyArea_Goal_KosyanQuest_buy_at_market_note")?.Use();
        }
    }

    protected override void DialogueWillExecute(DialogueStarter dialogueStarter, DialogueableNpcScript dialogueableNpcScript)
    {
        if (dialogueStarter.DialogueStarterName == "BerevskyArea_ArmenianSeller_starter")
        {
            PlayerResponse askForPigsHeadResponse = dialogueStarter.GetPlayerResponseWithName("BerevskyArea_ArmenianSeller_player_business_from_kosyan_response");

            BotScript armenianSellerScript = UsefulFunctions.BotScriptWithTag(612);
            bool isAvailable = _canAskForPigsHead && 
                armenianSellerScript.BotInventoryScript.ReturnWeaponAmount("Pig's head") > 0;

            askForPigsHeadResponse.SetHidden(isAvailable == false);
        }
        else if (dialogueStarter.DialogueStarterName == "Common_Psychic_starter")
        {
            PlayerResponse playerResponse = dialogueStarter.GetPlayerResponseWithName("Common_Psychic_player_pay_100_rubles_response");

            playerResponse.SetHidden(_berevskyAreaPsychicOffers.HasCompass == false);
        }
    }

    private IEnumerator WalkToThugsCoroutine()
    {
        DialogueSystem.Instance.PauseDialogue();

        PlayerScript.Instance.WipeAllTemporaryActions();

        List<BotScript> thugScripts = GetThugScripts();

        int isLeftOrRightBalance = 0;

        foreach (BotScript thugScript in thugScripts)
        {
            if (thugScript.Position().x < PlayerScript.Instance.Position().x)
            {
                isLeftOrRightBalance++;
            }
            else
            {
                isLeftOrRightBalance--;
            }
        }

        // Get position 1 unit away from the closest thug
        if (isLeftOrRightBalance < 0)
        {
            Vector2 mostLeftThugPosition = thugScripts[0].Position();

            if (thugScripts[1].Position().x < mostLeftThugPosition.x)
            {
                mostLeftThugPosition = thugScripts[1].Position();
            }
            if (thugScripts[2].Position().x < mostLeftThugPosition.x)
            {
                mostLeftThugPosition = thugScripts[2].Position();
            }

            mostLeftThugPosition.x -= 1f;

            PlayerScript.Instance.AddTemporaryActionLast(new Action(ActionState.Walking, mostLeftThugPosition,
                timeForExecution: 0f, isProtected: true, direction: Direction.Right));
            PlayerScript.Instance.AddTemporaryActionLast(new Action(ActionState.Standing, mostLeftThugPosition,
                timeForExecution: 1f, isProtected: true, direction: Direction.Right));
        }
        else
        {
            Vector2 mostRightThugPosition = thugScripts[0].Position();

            if (thugScripts[1].Position().x > mostRightThugPosition.x)
            {
                mostRightThugPosition = thugScripts[1].Position();
            }
            if (thugScripts[2].Position().x > mostRightThugPosition.x)
            {
                mostRightThugPosition = thugScripts[2].Position();
            }

            mostRightThugPosition.x += 1f;

            PlayerScript.Instance.AddTemporaryActionLast(new Action(ActionState.Walking, mostRightThugPosition,
                timeForExecution: 0f, isProtected: true, direction: Direction.Left));
            PlayerScript.Instance.AddTemporaryActionLast(new Action(ActionState.Standing, mostRightThugPosition,
                timeForExecution: 1f, isProtected: true, direction: Direction.Left));
        }

        yield return new WaitForSeconds(3f);

        // PlayerScript.Instance.WipeAllTemporaryActions();
        PlayerScript.Instance.SetState(State.Standing);

        DialogueSystem.Instance.UnpauseDialogue();
    }

    public override void LinesWrapperHasEnded(LinesWrapper linesWrapper, TalkingScript talkingScript)
    {
        if (linesWrapper.LastLineName() == "thugs_hold_up_aggressive_0" || 
            linesWrapper.LastLineName() == "thugs_hold_up_walks_1" || 
            linesWrapper.LastLineName() == "thugs_hold_up_witty_0")
        {
            List<BotScript> thugScripts = GetThugScripts();

            for (int i = 0; i < thugScripts.Count; i++)
            {
                thugScripts[i].PlayerRelationship.SetViewTowards(ViewTowards.AttackOnSight);
                thugScripts[i].WipeAllTemporaryActions();
                thugScripts[i].RaiseAwareness(60f, PlayerScript.Instance.Position());
            }

            PlayerScript.Instance.SetFrozenState(FrozenState.None);
        }
        else if (linesWrapper.LastLineName() == "thugs_hold_up_giving_money_up_1")
        {
            _thugsAfterLootingPlayerConversation.gameObject.SetActive(true);

            List<BotScript> thugScripts = GetThugScripts();

            for (int i = 0; i < thugScripts.Count; i++)
            {
                thugScripts[i].RenewForConversation(_thugsAfterLootingPlayerConversation);
                thugScripts[i].WipeAllTemporaryActions();
            }

            thugScripts[0].Teleport(new Vector2(29f, 100.47f));
            thugScripts[0].SetIsFlipped(false);
            thugScripts[1].Teleport(new Vector2(30f, 100.47f));
            thugScripts[2].Teleport(new Vector2(31f, 100.47f));

            PlayerScript.Instance.SetFrozenState(FrozenState.None);
            EffectsScript.Instance.BlackScreenTransition.Play();
        }
        // Money Exchange
        else if (linesWrapper.LastLineName() == "BerevskyArea_CurrencyExchange_npc_exchange_rubles_0")
        {
            ItemSystem.Instance.TryAddItem(ItemType.Dollars, 10);
            ItemSystem.Instance.TryAddItem(ItemType.Money, -66);
        }
        else if (linesWrapper.LastLineName() == "BerevskyArea_CurrencyExchange_npc_exchange_dollars_0")
        {
            ItemSystem.Instance.TryAddItem(ItemType.Dollars, -10);
            ItemSystem.Instance.TryAddItem(ItemType.Money, 62);
        }
    }

    public override void LineHasBeenReceived(Line line, TalkingScript talkingScript)
    {
        if (line.LineName == "Common_Psychic_psychic_gives_compass_1")
        {
            Weapon compass = WeaponsSystem.Instance.GetWeaponWithName("Compass");
            WeaponsSystem.Instance.TryAddWeapon(compass);
            _berevskyAreaPsychicOffers.MarkCompassAsTaken();

            if (_berevskyAreaPsychicOffers.HasAnythingToOffer() == false)
            {
                DialogueStarter dialogueStarter = _psychicScript.DialogueableNpcScript.TalkToLinePack.
                    GetDialogueStarterWithName("Common_Psychic_starter");
                dialogueStarter.Outdate();

                if (_psychicScript.GetCurrentAnyActionName() == "psychic_raising_hand")
                {
                    _psychicScript.WipeAllTemporaryActions();
                }
            }
        }
    }

    protected override void TemporaryActionHasEnded(Action temporaryAction, HumanoidScript humanoidScript)
    {
        if (temporaryAction.ActionName == "waiting_for_thugs")
        {
            CameraScript.Main.SetDesiredCameraPosition(new Vector3(PlayerScript.Instance.Position().x - 2f, PlayerScript.Instance.Position().y + 1f));
        }
    }

    protected override void TriggerSpaceHasFired(TriggerSpaceScript triggerSpaceScript, GameObject initiatorObject)
    {
        if (triggerSpaceScript.TriggerName == "lisov_leaving_area")
        {
            StartCoroutine(TurnPlayerBack(_hasLisovAlreadySentPlayerBack == false));
            _hasLisovAlreadySentPlayerBack = true;
        }
    }

    private IEnumerator TurnPlayerBack(bool firstTime = true)
    {
        PlayerScript.Instance.SetFrozenState(FrozenState.Cutscene);

        if (firstTime)
        {
            PlayerScript.Instance.WalkieTalkieScript.Activate("Common_LisovLeavingAreaLong_starter");
            yield return new WaitForSeconds(2f);
        }
        else
        {
            PlayerScript.Instance.WalkieTalkieScript.Activate("Common_LisovLeavingArea_starter");
            yield return new WaitForSeconds(1f);
        }

        PlayerScript.Instance.SetFrozenState(FrozenState.None);
        PlayerScript.Instance.WalkieTalkieScript.ForceAnswer();
    }

    protected override void PlayerVisibilityTriggerHasFired(PlayerVisibilityTriggerScript playerVisibilityTriggerScript)
    {
        if (playerVisibilityTriggerScript.PlayerVisibilityTriggerName == "thugs_seeing_player_trigger")
        {
            // Check that all bots are alive
            List<BotScript> thugScripts = GetThugScripts();

            bool allAlive = true;
            for (int i = 0; i < thugScripts.Count; i++)
            {
                if (thugScripts[i].State is State.Dead or State.Unconscious)
                {
                    allAlive = false;
                }
            }

            if (allAlive == false)
            {
                foreach (BotScript thugScript in thugScripts)
                {
                    thugScript.PlayerRelationship.SetViewTowards(ViewTowards.AttackOnSight);
                    thugScript.PlayerVisibilityTriggerScript.SetIsAbleToFire(false);
                }

                return;
            }

            // Start dialogue
            if (thugScripts[0].IsExecutingBaseAction() == false ||
                thugScripts[1].IsExecutingBaseAction() == false ||
                thugScripts[2].IsExecutingBaseAction() == false)
            {
                Debug.Log("Thugs are not executing base action");
                return;
            }

            foreach (BotScript thugScript in thugScripts)
            {
                if (thugScript.PlayerVisibilityTriggerScript == null)
                {
                    Debug.LogError("PlayerVisibilityTriggerScript not found for: " + thugScript.name);
                    return;
                }

                thugScript.PlayerVisibilityTriggerScript.SetIsAbleToFire(false);
                thugScript.WipeAllTemporaryActions();
                thugScript.AddTemporaryActionFirst(new Action(ActionState.Standing, thugScript.Position(), 0f, Direction.DontCare, 
                    "thugs_hold_up_dialogue_action", isProtected: true));
            }

            BotScript thugScriptWithDialogue = UsefulFunctions.BotScriptWithTag(600);
            DialogueStarter dialogueStarter = thugScriptWithDialogue.DialogueableNpcScript.TalkToLinePack.
                GetDialogueStarterWithName("thugs_hold_up_starter");

            // If the player is between the thugs, move the player to the left or right of the thugs
            float mostLeftThugPosition = thugScripts[0].Position().x;
            float mostRightThugPosition = thugScripts[0].Position().x;

            foreach (BotScript thugScript in thugScripts)
            {
                if (thugScript.Position().x < mostLeftThugPosition)
                {
                    mostLeftThugPosition = thugScript.Position().x;
                }
                if (thugScript.Position().x > mostRightThugPosition)
                {
                    mostRightThugPosition = thugScript.Position().x;
                }
            }

            if (PlayerScript.Instance.Position().x > mostLeftThugPosition &&
                PlayerScript.Instance.Position().x < mostRightThugPosition)
            {
                if (PlayerScript.Instance.Position().x < (mostLeftThugPosition + mostRightThugPosition) / 2f)
                {
                    PlayerScript.Instance.SetPosition(new Vector2(mostLeftThugPosition - 1f,
                        PlayerScript.Instance.Position().y));
                }
                else
                {
                    PlayerScript.Instance.SetPosition(new Vector2(mostRightThugPosition + 1f,
                        PlayerScript.Instance.Position().y));
                }

                EffectsScript.Instance.BlackScreenTransition.Play();
            }

            dialogueStarter.Execute(thugScriptWithDialogue.DialogueableNpcScript);

            foreach (BotScript thugScript in thugScripts)
            {
                thugScript.SetIsFlipped((PlayerScript.Instance.Position().x - thugScript.Position().x) < 0, protectionTime: 0.5f);
            }
        }
    }

    protected override void DialogueHasExited(DialogueStarter dialogueStarter, ScriptableObject lastNode, bool force = false)
    {
        // Dialogues
        if (dialogueStarter.DialogueStarterName == "Common_LisovLeavingArea_starter" ||
            dialogueStarter.DialogueStarterName == "Common_LisovLeavingAreaLong_starter")
        {
            PlayerScript.Instance.Teleport(new Vector2(-10f, 100.4f));
            PlayerScript.Instance.SetIsFlipped(false);
            EffectsScript.Instance.BlackScreenTransition.Play();
            CameraScript.Main.SetDesiredCameraPosition(new Vector2(PlayerScript.Instance.Position().x + 1f, PlayerScript.Instance.Position().y + 1f)); // TODO: Why does this not work???
            CameraScript.Main.ForceSetCameraPosition(new Vector2(PlayerScript.Instance.Position().x + 1f, PlayerScript.Instance.Position().y + 1f)); // TODO: Why does this not work???
        }

        // Specific responses
        if (lastNode is PlayerResponse playerResponse)
        {
            if (playerResponse.PlayerResponseName == "BerevskyArea_ArmenianSeller_player_yes_response")
            {
                BotScript armenianSellerScript = UsefulFunctions.BotScriptWithTag(612);
                BackgammonSystem.Instance.StartSetUp(armenianSellerScript.DialogueableNpcScript);
            }
        }
    }

    protected override void DocumentHasBeenRead(DocumentScript documentScript, bool firstTime)
    {
        if (documentScript.DocumentName == "berevsky_area_map" && firstTime)
        {
            NotebookSystem.Instance.MakeMapAvailable();
        }
    }

    private void Update()
    {
        if (_psychicScript.DialogueableNpcScript.CanAnyStartersBeExecuted() &&
            Mathf.Abs(_psychicScript.Position().x - PlayerScript.Instance.Position().x) > 0.5f &&
            _berevskyAreaPsychicOffers.HasAnythingToOffer())
        {
            _psychicScript.SetIsFlipped(PlayerScript.Instance.Position().x - _psychicScript.Position().x < 0);
        }
    }

    public void NoLoad()
    {
        _psychicScript.WipeAllTemporaryActions();
        _psychicScript.AddTemporaryActionLast(new Action(ActionState.Custom, _psychicScript.Position(), float.PositiveInfinity,
            Direction.DontCare, actionName: "psychic_raising_hand", isProtected: true, animationName: "Bot_Custom_1", actsAsActionState: ActionState.Standing));

        _berevskyAreaPsychicOffers.Load(); // Do it anyway as it's not scene sensitive (has info from previous scenes)
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool("Street" + "ThugsInteractionFinished", _thugsInteractionFinished, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool("Street" + "DidGiveMoneyToThugs", _didGiveMoneyToThugs, sceneSensitive: true);
        // SaveSystem.SavePrefs.SetBool("Street" + "HasBeatenThugs", _hasBeatenThugs, sceneSensitive: true); // TODO: Figure out how this should load
        SaveSystem.SavePrefs.SetBool("Street" + "CanAskForPigsHead", _canAskForPigsHead, sceneSensitive: true);
        SaveSystem.SavePrefs.SetInt("Street" + "PsychicDisappearCount", _psychicDisappearCount, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool("Street" + "HasLisovAlreadySentPlayerBack", _hasLisovAlreadySentPlayerBack, sceneSensitive: true);

        _berevskyAreaPsychicOffers.Save();
    }

    public void Load()
    {
        _thugsInteractionFinished = SaveSystem.SavePrefs.GetBool("Street" + "ThugsInteractionFinished", sceneSensitive: true);

        if (_thugsInteractionFinished)
        {
            List<BotScript> thugScripts = GetThugScripts();

            for (int i = 0; i < thugScripts.Count; i++)
            {
                thugScripts[i].gameObject.SetActive(false);
            }
        }

        _didGiveMoneyToThugs = SaveSystem.SavePrefs.GetBool("Street" + "DidGiveMoneyToThugs", sceneSensitive: true);
        _canAskForPigsHead = SaveSystem.SavePrefs.GetBool("Street" + "CanAskForPigsHead", sceneSensitive: true);
        _psychicDisappearCount = SaveSystem.SavePrefs.GetInt("Street" + "PsychicDisappearCount", sceneSensitive: true);
        _hasLisovAlreadySentPlayerBack = SaveSystem.SavePrefs.GetBool("Street" + "HasLisovAlreadySentPlayerBack", sceneSensitive: true);

        _berevskyAreaPsychicOffers.Load();

        if (_psychicDisappearCount == 1)
        {
            PlacePsychicOnTheRoof();
        }
        else if (_berevskyAreaPsychicOffers.HasAnythingToOffer() == false)
        {
            _psychicScript.WipeAllTemporaryActions();
            _psychicScript.AddTemporaryActionLast(new Action(ActionState.Custom, _psychicScript.Position(), float.PositiveInfinity,
                Direction.DontCare, isProtected: true, actionName: "psychic_raising_hand", animationName: "Bot_Custom_1", actsAsActionState: ActionState.Standing));
        }
    }
}

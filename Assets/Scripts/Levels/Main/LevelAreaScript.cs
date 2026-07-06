using System;
using System.Collections;
using System.Collections.Generic;
using Backgammon;
using Kit.Configuration;
using UnityEngine;
using Kit.Dialogue;
using Kit.Documents;
using Kit.Lines;
using Kit.Interaction;
using Kit.UI;

public class LevelAreaScript : MonoBehaviour, IConfigurable
{
    private static List<LevelAreaScript> _actives = new();
    public static List<LevelAreaScript> Actives => _actives;

    public virtual void Configure()
    {
        // MainScript.Instance.LevelAreaScripts.Add(this); // TODO: Think about this – need this bc of Start() overriden in StartConfiguration
    }

    protected virtual void Awake()
    {
        _actives.Add(this);
    }

    protected virtual void Start()
    {
        DialogueSystem.OnPlayerResponseHasBeenChosenEvent += PlayerResponseHasBeenChosen;
        DialogueSystem.OnPlayerResponseWillBeChosenEvent += PlayerResponseWillBeChosen;
        DialogueStarter.OnDialogueExecuteEvent += DialogueWillExecute;
        TalkingScript.OnLinesWrapperEndedEvent += LinesWrapperHasEnded;
        TalkingScript.OnLineReceivedEvent += LineHasBeenReceived;
        PlayerDialogueableScript.OnChooserConfiguredEvent += ChooserHasBeenConfigured;
        TriggerKeyInteractableScript.OnTriggerKeyFireEvent += TriggerKeyHasFired;
        TriggerSpaceScript.OnTriggerSpaceFireEvent += TriggerSpaceHasFired;
        TriggerStayScript.OnTriggerStayFireEvent += TriggerStayHasFired;
        TriggerDamageScript.OnTriggerDamageFireEvent += TriggerDamageHasFired;
        TriggerDoorScript.OnTriggerDoorFireEvent += TriggerDoorHasFired;
        DocumentScript.OnDocumentReadEvent += DocumentHasBeenRead;
        DialogueSystem.OnDialogueDidExitEvent += DialogueHasExited;
        ConversationScript.OnConversationDidExitEvent += ConversationHasExited;
        HumanoidScript.OnGetDamageStaticEvent += HumanoidGotDamage;
        BotScript.OnDeathOrUnconsiousStaticEvent += BotHasDiedOrBecameUnconsious;
        BotScript.OnBaseActionSwitchedEvent += BaseActionHasBeenSwitched;
        BotScript.OnTemporaryActionEndedStaticEvent += TemporaryActionHasEnded;
        BotScript.OnStartedExecutingBaseActionStaticEvent += BaseActionHasStarted;
        BotScript.OnEndedExecutingBaseActionStaticEvent += BaseActionHasEnded;
        BotScript.OnHostileVisibilityChangedStaticEvent += HostileVisibilityHasChangedStatic;
        BotScript.OnDidDisappearAfterDeathEvent += BotHasDisappearedAfterDeath;
        BotScript.OnBotViewTowardsPlayerSetEvent += BotViewTowardsPlayerSet;
        PlayerVisibilityTriggerScript.OnPlayerVisibilityTriggerFiredEvent += PlayerVisibilityTriggerHasFired;
        ObjectVisibilityTriggerScript.OnObjectVisibilityTriggerFireEvent += ObjectVisibilityTriggerHasFired;
        PlaceableWeaponScript.OnPlaceableWeaponSpawnedEvent += PlaceableWeaponHasBeenSpawned;
        DoorScript.OnDoorStateChangedStaticEvent += DoorStateHasChanged;
        DoorScript.OnDoorCouldNotBeOpenedEvent += DoorCouldNotBeOpened;
        TeleporterScript.OnTeleporterStateChangedStaticEvent += TeleporterStateHasChangedStatic;
        TeleporterScript.OnCouldNotOpenTeleporterEvent += TeleporterCouldNotBeOpened;
        BackgammonSystem.OnGameEndedEvent += BackgammonGameHasEnded;
        BotTalkKeyInteractableScript.OnCustomInterrogationStartedEvent += CustomInterrogationHasStarted;
        OutfitSystem.OnOutfitUnlockedEvent += OutfitHasBeenUnlocked;
        ArtifactAdderScript.OnArtifactTakenEvent += ArtifactHasBeenTaken;
        DoorKeyScript.OnDoorKeyTakenEvent += DoorKeyHasBeenTaken;
        CarScript.OnCarExplodedEvent += CarHasExploded;
    }

    protected virtual void OnDestroy()
    {
        DialogueSystem.OnPlayerResponseHasBeenChosenEvent -= PlayerResponseHasBeenChosen;
        DialogueSystem.OnPlayerResponseWillBeChosenEvent -= PlayerResponseWillBeChosen;
        DialogueStarter.OnDialogueExecuteEvent -= DialogueWillExecute;
        TalkingScript.OnLinesWrapperEndedEvent -= LinesWrapperHasEnded;
        TalkingScript.OnLineReceivedEvent -= LineHasBeenReceived;
        PlayerDialogueableScript.OnChooserConfiguredEvent -= ChooserHasBeenConfigured;
        TriggerKeyInteractableScript.OnTriggerKeyFireEvent -= TriggerKeyHasFired;
        TriggerSpaceScript.OnTriggerSpaceFireEvent -= TriggerSpaceHasFired;
        TriggerStayScript.OnTriggerStayFireEvent -= TriggerStayHasFired;
        TriggerDamageScript.OnTriggerDamageFireEvent -= TriggerDamageHasFired;
        TriggerDoorScript.OnTriggerDoorFireEvent -= TriggerDoorHasFired;
        DocumentScript.OnDocumentReadEvent -= DocumentHasBeenRead;
        DialogueSystem.OnDialogueDidExitEvent -= DialogueHasExited;
        ConversationScript.OnConversationDidExitEvent -= ConversationHasExited;
        HumanoidScript.OnGetDamageStaticEvent -= HumanoidGotDamage;
        BotScript.OnDeathOrUnconsiousStaticEvent -= BotHasDiedOrBecameUnconsious;
        BotScript.OnBaseActionSwitchedEvent -= BaseActionHasBeenSwitched;
        BotScript.OnTemporaryActionEndedStaticEvent -= TemporaryActionHasEnded;
        BotScript.OnStartedExecutingBaseActionStaticEvent -= BaseActionHasStarted;
        BotScript.OnEndedExecutingBaseActionStaticEvent -= BaseActionHasEnded;
        BotScript.OnHostileVisibilityChangedStaticEvent -= HostileVisibilityHasChangedStatic;
        BotScript.OnDidDisappearAfterDeathEvent -= BotHasDisappearedAfterDeath;
        BotScript.OnBotViewTowardsPlayerSetEvent += BotViewTowardsPlayerSet;
        PlayerVisibilityTriggerScript.OnPlayerVisibilityTriggerFiredEvent -= PlayerVisibilityTriggerHasFired;
        ObjectVisibilityTriggerScript.OnObjectVisibilityTriggerFireEvent -= ObjectVisibilityTriggerHasFired;
        PlaceableWeaponScript.OnPlaceableWeaponSpawnedEvent -= PlaceableWeaponHasBeenSpawned;
        DoorScript.OnDoorStateChangedStaticEvent -= DoorStateHasChanged;
        DoorScript.OnDoorCouldNotBeOpenedEvent -= DoorCouldNotBeOpened;
        TeleporterScript.OnTeleporterStateChangedStaticEvent -= TeleporterStateHasChangedStatic;
        TeleporterScript.OnCouldNotOpenTeleporterEvent -= TeleporterCouldNotBeOpened;
        BackgammonSystem.OnGameEndedEvent -= BackgammonGameHasEnded;
        BotTalkKeyInteractableScript.OnCustomInterrogationStartedEvent -= CustomInterrogationHasStarted;
        OutfitSystem.OnOutfitUnlockedEvent -= OutfitHasBeenUnlocked;
        ArtifactAdderScript.OnArtifactTakenEvent -= ArtifactHasBeenTaken;
        DoorKeyScript.OnDoorKeyTakenEvent -= DoorKeyHasBeenTaken;
        CarScript.OnCarExplodedEvent -= CarHasExploded;

        if (_actives.Contains(this))
        {
            _actives.Remove(this);
        }
    }

    // Configuring

    public virtual void WillNotLoadSave()
    {

    }

    // Action System

    public virtual void CustomActionIsBeingPerformedByBot(BotScript botScript, string actionName)
    {

    }

    public virtual void CustomActionIsBeingPerformedByPlayer(string actionName)
    {

    }

    protected virtual void BaseActionHasBeenSwitched(BotScript botScript, Action currentAction, Action previousAction)
    {

    }

    protected virtual void TemporaryActionHasEnded(Action temporaryAction, HumanoidScript humanoidScript)
    {

    }

    public virtual bool BotHasNewBehaviourAfterTemporaryActionHasEnded(Action temporaryAction)
    {
        return false; //TODO thinks about this one // Create both "action will end" and "action has ended"
    }

    protected virtual void BaseActionHasStarted(BotScript botScript)
    {
        
    }

    protected virtual void BaseActionHasEnded(BotScript botScript)
    {
        
    }

    // Group

    public virtual void GroupHasBeenAlarmed(Group group)
    {
        
    }

    // Visibility

    protected virtual void HostileVisibilityHasChangedStatic(BotScript botScript, EntityRelationship entityRelationship,
        Visibility visibility, Visibility oldVisibility)
    {
        
    }

    // Triggers

    public virtual void TriggerKeyHasFired(TriggerKeyInteractableScript triggerKeyInteractableScript)
    {

    }

    protected virtual void TriggerSpaceHasFired(TriggerSpaceScript triggerSpaceScript, GameObject initiatorObject)
    {

    }

    protected virtual void TriggerStayHasFired(TriggerStayScript triggerStayScript, GameObject initiatorObject)
    {

    }

    protected virtual void TriggerDamageHasFired(TriggerDamageScript triggerDamageScript, GameObject initiatorObject)
    {

    }

    protected virtual void TriggerDoorHasFired(TriggerDoorScript triggerDoorScript)
    {

    }

    protected virtual void PlayerVisibilityTriggerHasFired(PlayerVisibilityTriggerScript playerVisibilityTriggerScript)
    {

    }

    protected virtual void ObjectVisibilityTriggerHasFired(ObjectVisibilityTriggerScript objectVisibilityTriggerScript, HumanoidScript initiatorHumanoid)
    {

    }

    // Interactables

    protected virtual void DoorKeyHasBeenTaken(DoorKeyScript doorKeyScript)
    {

    }

    public virtual void TeleporterHasBeenUsed(TeleporterScript teleporterScript)
    {

    }

    protected virtual void DocumentHasBeenRead(DocumentScript documentScript, bool firstTime)
    {

    }

    protected virtual void DoorStateHasChanged(DoorScript doorScript, DoorState doorState, DoorState previousDoorState)
    {

    }

    protected virtual void TeleporterStateHasChangedStatic(TeleporterScript teleporterScript, TeleporterState teleporterState, TeleporterState previousTeleporterState)
    {

    }

    protected virtual void TeleporterCouldNotBeOpened(TeleporterScript teleporterScript)
    {

    }

    protected virtual void DoorCouldNotBeOpened(DoorScript doorScript)
    {

    }

    protected virtual void CustomInterrogationHasStarted(GLDialogueableNpcScript dialogueableNpcScript)
    {

    }

    protected virtual void OutfitHasBeenUnlocked(Outfit outfit)
    {

    }

    protected virtual void ArtifactHasBeenTaken(ArtifactAdderScript artifactAdderScript)
    {

    }

    // Line System

    public virtual void LinesWrapperHasEnded(LinesWrapper linesWrapper, TalkingScript talkingScript)
    {

    }

    public virtual void LineHasBeenReceived(Line line, TalkingScript talkingScript)
    {

    }

    protected virtual void PlayerResponseHasBeenChosen(PlayerResponse playerResponse)
    {
        
    }

    protected virtual void PlayerResponseWillBeChosen(PlayerResponse playerResponse)
    {
        
    }

    protected virtual void DialogueWillExecute(DialogueStarter dialogueStarter, DialogueableNpcScript dialogueableNpcScript)
    {

    }

    protected virtual void DialogueHasExited(DialogueStarter dialogueStarter, ScriptableObject lastNode, bool force = false)
    {
        
    }
    
    protected virtual void ConversationHasExited(ConversationScript conversationScript, bool forced = false)
    {
        
    }

    protected virtual void ChooserHasBeenConfigured(Chooser chooser)
    {
        
    }

    // Damage

    protected virtual void HumanoidGotDamage(HumanoidScript humanoidScript, float damage, HumanoidScript attackerScript, bool lethal)
    {

    }

    // Deaths

    public virtual bool PlayerWillDie(HumanoidScript attackerScript)
    {
        return true; // Return true if will
    }

    protected virtual void BotHasDiedOrBecameUnconsious(BotScript botScript)
    {

    }

    public virtual void DarkOneDied(DarkOneScript darkOneScript)
    {

    }

    public virtual void BotHasDisappearedAfterDeath(BotScript botScript)
    {

    }

    protected virtual void BotViewTowardsPlayerSet(BotScript botScript, ViewTowards viewTowards, ViewTowardsUpdateRule viewTowardsUpdateRule)
    {

    }

    // Backgammon

    public virtual void BackgammonGameHasEnded(BackgammonPlayer winner, BackgammonOpponentScript backgammonOpponentScript, int bet, string gameTag)
    {

    }

    // Level Events

    protected virtual void CarHasExploded(CarScript carScript)
    {

    }

    protected virtual void PlaceableWeaponHasBeenSpawned(PlaceableWeaponScript placeableWeaponScript, GameObject placedObject)
    {

    }
}

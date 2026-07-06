// TODO: Remove or move legacy behaviour. This script is messy. It should only have configuration logic, links and some overall settings.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using Kit.Controls;
using UnityEngine;
using UnityEngine.SceneManagement;
using Kit.Localization;
using Kit.Settings;
using Kit.Saving;
using Kit.Camera;
using Kit.Configuration;
using Kit.Dialogue;
using Kit.Lines;
using Kit.Effects;
using Kit.Messages;
using Kit.UI;
using Kit.Interaction;
using Kit.Documents;
using Kit.Weapons;
using RBush;
using Debug = UnityEngine.Debug;

public enum FrozenState
{
    None,
    InDialogue,
    Cutscene,
    AtCCTVCenter
}

[DefaultExecutionOrder(-150)]
public class MainScript : StartConfigurationScript, ISaveable
{
    private static MainScript _instance;
    public static MainScript Instance => _instance;

    private List<LevelAreaScript> _levelAreaScripts = new();
    public List<LevelAreaScript> LevelAreaScripts => _levelAreaScripts;

    private List<BotScript> _botScripts = new();
    public List<BotScript> BotScripts => _botScripts;

    private List<HumanoidScript> _humanoidScripts = new();
    public List<HumanoidScript> HumanoidScripts => _humanoidScripts;

    private List<DialogueableNpcScript> _dialogueableNpcScripts = new();
    public List<DialogueableNpcScript> DialogueableNpcScripts => _dialogueableNpcScripts;

    private List<DoorScript> _doorScripts = new();
    public List<DoorScript> DoorScripts => _doorScripts;

    private List<VentilationScript> _ventilationScripts = new();
    public List<VentilationScript> VentilationScripts => _ventilationScripts;

    private List<LadderScript> _ladderScripts = new();
    public List<LadderScript> LadderScripts => _ladderScripts;

    private List<FloorObjectScript> _floorObjectScripts = new();
    public List<FloorObjectScript> FloorObjectScripts => _floorObjectScripts;

    private List<HideoutScript> _hideoutScripts = new();
    public List<HideoutScript> HideoutScripts => _hideoutScripts;

    private List<CoverScript> _coverScripts = new();
    public List<CoverScript> CoverScripts => _coverScripts;

    private List<AreaCoverScript> _areaCoverScripts = new();
    public List<AreaCoverScript> AreaCoverScripts => _areaCoverScripts;

    private List<LightScript> _lightScripts = new();
    public List<LightScript> LightScripts => _lightScripts;

    private List<CCTVCenterScript> _cctvCenterScripts = new();
    public List<CCTVCenterScript> CCTVCenterScripts => _cctvCenterScripts;

    private List<LightScript> _otherLightScripts = new();
    public List<LightScript> OtherLightScripts => _otherLightScripts;

    private List<DocumentInteractableScript> _documentScripts = new();
    public List<DocumentInteractableScript> DocumentScripts => _documentScripts;

    private List<BoxColliderScript> _boxColliderScripts = new();
    public List<BoxColliderScript> BoxColliderScripts => _boxColliderScripts;

    private List<TriggerKeyInteractableScript> _triggerInteractableScripts = new();
    public List<TriggerKeyInteractableScript> TriggerInteractableScripts => _triggerInteractableScripts;

    private List<TriggerSpaceScript> _triggerSpaceScripts = new();
    public List<TriggerSpaceScript> TriggerSpaceScripts => _triggerSpaceScripts;

    private List<TriggerStayScript> _triggerStayScripts = new();
    public List<TriggerStayScript> TriggerStayScripts => _triggerStayScripts;

    private List<VerticalLadderScript> _verticalLadderScripts = new();
    public List<VerticalLadderScript> VerticalLadderScripts => _verticalLadderScripts;

    private List<ObjectAdderScript> _objectScripts = new();
    public List<ObjectAdderScript> ObjectScripts => _objectScripts;

    private List<int> _nonExistantObjectTags = new();
    public List<int> NonExistantObjectTags => _nonExistantObjectTags;

    private List<WeaponAdderScript> _weaponObjectScripts = new();
    public List<WeaponAdderScript> WeaponObjectScripts => _weaponObjectScripts;

    private List<ItemAdderScript> _resourceAdderScripts = new();
    public List<ItemAdderScript> ResourceAdderScripts => _resourceAdderScripts;

    private List<AbilityAdderScript> _abilityAdderScripts = new();
    public List<AbilityAdderScript> AbilityAdderScripts => _abilityAdderScripts;

    private List<ArtifactAdderScript> _artifactAdderScripts = new();
    public List<ArtifactAdderScript> ArtifactAdderScripts => _artifactAdderScripts;

    private List<DoorKeyScript> _doorKeyScripts = new();
    public List<DoorKeyScript> DoorKeyScripts => _doorKeyScripts;

    private List<WallWindowScript> _wallWindowScripts = new();
    public List<WallWindowScript> WallWindowScripts => _wallWindowScripts;

    private List<BalconyScript> _balconyScripts = new();
    public List<BalconyScript> BalconyScripts => _balconyScripts;

    private List<ShelfScript> _shelfScripts = new();
    public List<ShelfScript> ShelfScripts => _shelfScripts;

    private List<TeleporterScript> _teleporterScripts = new();
    public List<TeleporterScript> TeleporterScripts => _teleporterScripts;

    private List<RespawnPointScript> _respawnPointScripts = new();
    public List<RespawnPointScript> RespawnPointScripts => _respawnPointScripts;

    private List<CameraPositionLimiterScript> _cameraPositionLimiterScripts = new();
    public List<CameraPositionLimiterScript> CameraPositionLimiterScripts => _cameraPositionLimiterScripts;

    private List<CarScript> _carScripts = new();
    public List<CarScript> CarScripts => _carScripts;

    private List<CompassPositionCorrectionZoneScript> _compassPositionCorrectionZoneScripts = new();
    public List<CompassPositionCorrectionZoneScript> CompassPositionCorrectionZoneScripts => _compassPositionCorrectionZoneScripts;

    private List<ConversationScript> _conversationScripts = new();
    public List<ConversationScript> ConversationScripts => _conversationScripts;

    private List<ISaveable> _saveables = new();
    public List<ISaveable> Saveables => _saveables;

    // Optimization

    private RBush<LadderScript> _ladderRTree = new(4);
    public RBush<LadderScript> LadderRTree => _ladderRTree;

    private RBush<DoorScript> _doorsRTree = new(4);
    public RBush<DoorScript> DoorsRTree => _doorsRTree;

    private RBush<TeleporterScript> _teleportersRTree = new(4);
    public RBush<TeleporterScript> TeleportersRTree => _teleportersRTree;

    private RBush<CoverScript> _coversRTree = new(4);
    public RBush<CoverScript> CoversRTree => _coversRTree;

    //Mechanics

    [Header("Links")]
    [Space(10f)]

    // LINKS ---------------------------------------------------------------------------------------------

    [System.NonSerialized]
    public PathFinding PathFinding;

    [Header("Debug")]
    [Space(10f)]

    private bool _godMode = false;
    public bool GodMode
    {
        get => _godMode;
        set
        {
            // if (UIScript.Instance == null) return;
            // if (UIScript.Instance.UIHealthBarScript == null) return;

            _godMode = value;
            // UIScript.Instance.UIHealthBarScript.gameObject.SetActive(_godMode);
        }
    }

    [System.NonSerialized]
    public bool firstFrame = true;

    //

    protected override void Awake()
    {
        base.Awake();

        _instance = this;
    }

    protected override void Start()
    {
        Debug.Log("Start() - MainScript");

        base.Start();

        QualitySettings.vSyncCount = 1;
        Application.targetFrameRate = 9999;

        Time.fixedDeltaTime = 1f / 50f;

        LoadingScript.OnConfigureFirstLaunchEvent += ConfigureFirstLaunch;
        LoadingScript.OnNoLoadingEvent += WillNotLoadSave;

        CameraScript.Main.ForceSetCameraPosition(PlayerScript.Instance.Position().x, PlayerScript.Instance.Position().y);

        DialogueStarter.OnDialogueExecuteEvent += OnDialogueExecute;
        DialogueSystem.OnDialogueWillExitEvent += OnDialogueWillExit;

        ClassifyAndAddGameObjects();
        ConfigureLadders();

        Debug.Log("Finishing Start() - MainScript");
    }

    private void ConfigureFirstLaunch()
    {
        SettingsScript.Instance.ChoosableSettingWithName("Language").SaveValue("RUS"); // TODO: This is a temporary solution
    }

    public void ClassifyAndAddGameObjects()
    {
        _levelAreaScripts = new List<LevelAreaScript>();
        _doorScripts = new List<DoorScript>();
        _ladderScripts = new List<LadderScript>();
        _botScripts = new List<BotScript>();
        _ventilationScripts = new List<VentilationScript>();
        _verticalLadderScripts = new List<VerticalLadderScript>();
        _lightScripts = new List<LightScript>();
        _otherLightScripts = new List<LightScript>();
        _documentScripts = new List<DocumentInteractableScript>();
        _coverScripts = new List<CoverScript>();
        _areaCoverScripts = new List<AreaCoverScript>();
        _hideoutScripts = new List<HideoutScript>();
        _floorObjectScripts = new List<FloorObjectScript>();
        _teleporterScripts = new List<TeleporterScript>();
        _wallWindowScripts = new List<WallWindowScript>();
        _shelfScripts = new List<ShelfScript>();
        _objectScripts = new List<ObjectAdderScript>();
        _weaponObjectScripts = new List<WeaponAdderScript>();
        _resourceAdderScripts = new List<ItemAdderScript>();
        _abilityAdderScripts = new List<AbilityAdderScript>();
        _artifactAdderScripts = new List<ArtifactAdderScript>();
        _cctvCenterScripts = new List<CCTVCenterScript>();
        _boxColliderScripts = new List<BoxColliderScript>();
        _cameraPositionLimiterScripts = new List<CameraPositionLimiterScript>();
        _compassPositionCorrectionZoneScripts = new List<CompassPositionCorrectionZoneScript>();
        _triggerInteractableScripts = new List<TriggerKeyInteractableScript>();
        _triggerSpaceScripts = new List<TriggerSpaceScript>();
        _triggerStayScripts = new List<TriggerStayScript>();
        _respawnPointScripts = new List<RespawnPointScript>();
        _dialogueableNpcScripts = new List<DialogueableNpcScript>();
        _saveables = new List<ISaveable>();

        PathFinding = PathFinding.Instance;

        foreach (GameObject thisObject in GameObjects)
        {
            if (thisObject == null)
            {
                // Object might have been destroyed before Start().
                continue;
            }

            if (thisObject.TryGetComponent<DialogueableNpcScript>(out var dialogueableNpcScript))
            {
                _dialogueableNpcScripts.Add(dialogueableNpcScript);
            }

            if (thisObject.TryGetComponent<ISaveable>(out var saveable))
            {
                _saveables.Add(saveable);
            }

            if (thisObject.TryGetComponent<DoorScript>(out var doorScript))
            {
                _doorScripts.Add(doorScript);
            }
            else if (thisObject.TryGetComponent<LadderScript>(out var ladderScript))
            {
                _ladderScripts.Add(ladderScript);
            }
            else if (thisObject.TryGetComponent<BotScript>(out var botScript))
            {
                _botScripts.Add(botScript);
            }
            else if (thisObject.TryGetComponent<VentilationScript>(out var ventilationScript))
            {
                _ventilationScripts.Add(ventilationScript);
            }
            else if (thisObject.TryGetComponent<VerticalLadderScript>(out var verticalLadderScript))
            {
                _verticalLadderScripts.Add(verticalLadderScript);
            }
            else if (thisObject.TryGetComponent<LightScript>(out var lightScript))
            {
                if (lightScript.JustScript == false)
                {
                    _lightScripts.Add(lightScript);
                }
                else
                {
                    _otherLightScripts.Add(lightScript);
                }
            }
            else if (thisObject.TryGetComponent<DocumentInteractableScript>(out var documentScript))
            {
                _documentScripts.Add(documentScript);
            }
            else if (thisObject.TryGetComponent<ObjectAdderScript>(out var objectScript))
            {
                _objectScripts.Add(objectScript);
            }
            else if (thisObject.TryGetComponent<DoorKeyScript>(out var doorKeyScript))
            {
                _doorKeyScripts.Add(doorKeyScript);
            }
            else if (thisObject.TryGetComponent<CoverScript>(out var coverScript))
            {
                _coverScripts.Add(coverScript);
            }
            else if (thisObject.TryGetComponent<TriggerKeyInteractableScript>(out var triggerInteractableScript))
            {
                _triggerInteractableScripts.Add(triggerInteractableScript);
            }
            else if (thisObject.TryGetComponent<FloorObjectScript>(out var floorObjectScript))
            {
                _floorObjectScripts.Add(floorObjectScript);
            }
            else if (thisObject.TryGetComponent<TeleporterScript>(out var teleporterScript))
            {
                _teleporterScripts.Add(teleporterScript);
            }
            else if (thisObject.TryGetComponent<WallWindowScript>(out var wallWindowScript))
            {
                _wallWindowScripts.Add(wallWindowScript);
            }
            else if (thisObject.TryGetComponent<BalconyScript>(out var balconyScript))
            {
                _balconyScripts.Add(balconyScript);
            }
            else if (thisObject.TryGetComponent<ShelfScript>(out var shelfScript))
            {
                _shelfScripts.Add(shelfScript);
            }
            else if (thisObject.TryGetComponent<WeaponAdderScript>(out var weaponObjectScript))
            {
                _weaponObjectScripts.Add(weaponObjectScript);
            }
            else if (thisObject.TryGetComponent<ItemAdderScript>(out var resourceAdderScript))
            {
                _resourceAdderScripts.Add(resourceAdderScript);
            }
            else if (thisObject.TryGetComponent<AbilityAdderScript>(out var abilityAdderScript))
            {
                _abilityAdderScripts.Add(abilityAdderScript);
            }
            else if (thisObject.TryGetComponent<ArtifactAdderScript>(out var artifactAdderScript))
            {
                _artifactAdderScripts.Add(artifactAdderScript);
            }
            else if (thisObject.TryGetComponent<AreaCoverScript>(out var areaCoverScript))
            {
                _areaCoverScripts.Add(areaCoverScript);
            }
            else if (thisObject.TryGetComponent<CCTVCenterScript>(out var cctvCenterScript))
            {
                _cctvCenterScripts.Add(cctvCenterScript);
            }
            else if (thisObject.TryGetComponent<WireStationScript>(out _))
            {
                // You might not need to do anything for this component.
            }
            // else if (thisObject.TryGetComponent<LightingManager2D>(out var lightingManager2D))
            // {
            //      LightingSystemCameraScript.Instance.LightingManager = lightingManager2D;
            // }
            else if (thisObject.TryGetComponent<BoxColliderScript>(out var boxColliderScript))
            {
                _boxColliderScripts.Add(boxColliderScript);
            }
            else if (thisObject.TryGetComponent<HelperScript>(out _))
            {
                // Do nothing for HelperScript.
            }
            else if (thisObject.TryGetComponent<CameraPositionLimiterScript>(out var cameraPositionLimiterScript))
            {
                _cameraPositionLimiterScripts.Add(cameraPositionLimiterScript);
            }
            else if (thisObject.TryGetComponent<CompassPositionCorrectionZoneScript>(out var compassPositionCorrectionZoneScript))
            {
                _compassPositionCorrectionZoneScripts.Add(compassPositionCorrectionZoneScript);
            }
            else if (thisObject.TryGetComponent<ConversationScript>(out var conversationScript))
            {
                _conversationScripts.Add(conversationScript);
            }
            else if (thisObject.TryGetComponent<TriggerSpaceScript>(out var triggerSpaceScript))
            {
                _triggerSpaceScripts.Add(triggerSpaceScript);
            }
            else if (thisObject.TryGetComponent<TriggerStayScript>(out var triggerStayScript))
            {
                _triggerStayScripts.Add(triggerStayScript);
            }
            else if (thisObject.TryGetComponent<LevelAreaScript>(out var levelAreaScript))
            {
                _levelAreaScripts.Add(levelAreaScript);
            }
            else if (thisObject.TryGetComponent<RespawnPointScript>(out var respawnPointScript))
            {
                _respawnPointScripts.Add(respawnPointScript);
            }
            else if (thisObject.TryGetComponent<CarScript>(out var carScript))
            {
                _carScripts.Add(carScript);
            }

            if (thisObject.TryGetComponent<HideoutScript>(out var hideoutScript))
            {
                _hideoutScripts.Add(hideoutScript);
            }
        }

        _humanoidScripts = new List<HumanoidScript> { PlayerScript.Instance };
        foreach (var botScript in _botScripts)
        {
            _humanoidScripts.Add(botScript);
        }

        if (PathFinding == null)
        {
            Debug.LogError("PathFinding.Instance is null");
            return;
        }

        for (int i = 0; i < PathFinding.PointScripts.Count; i++)
        {
            PathFinding.PointScripts[i].pointTag = 10 + i;
        }

        LadderRTree.BulkLoad(_ladderScripts);
        DoorsRTree.BulkLoad(_doorScripts);
        TeleportersRTree.BulkLoad(_teleporterScripts);
        CoversRTree.BulkLoad(_coverScripts);
    }

    public void ConfigureLadders()
    {
        //Sort
        int ladderCount = _ladderScripts.Count;

        List<LadderScript> sortedLadders = new List<LadderScript>();

        while (sortedLadders.Count != ladderCount)
        {
            LadderScript lowestLadderScript = _ladderScripts[0];
            float lowestLadderY = 1000f;
            int chosenLadderNumber = 0;

            for (int i = 0; i < _ladderScripts.Count; i++)
            {
                if (_ladderScripts[i].transform.position.y < lowestLadderY)
                {
                    lowestLadderY = _ladderScripts[i].transform.position.y;
                    lowestLadderScript = _ladderScripts[i];
                    chosenLadderNumber = i;
                }
            }

            sortedLadders.Add(lowestLadderScript);

            List<LadderScript> updatedOldLadders = new List<LadderScript>();

            for (int i = 0; i < _ladderScripts.Count; i++)
            {
                if (i != chosenLadderNumber)
                {
                    updatedOldLadders.Add(_ladderScripts[i]);
                }
            }

            _ladderScripts = updatedOldLadders;
        }

        _ladderScripts = sortedLadders;
    }

    // LevelAreaScript functions

    protected virtual void WillNotLoadSave()
    {
        foreach (LevelAreaScript levelAreaScript in LevelAreaScripts)
        {
            levelAreaScript.WillNotLoadSave();
        }
    }

    public virtual void GroupHasBeenAlarmed(Group group)
    {
        TextData textData = new TextData(" – тревога"); // TODO: Temporary solution

        string messageString = group.GroupData.StringForCurrentLanguage() + "" + textData.StringForCurrentLanguage();
        UIMessagePresenterControllerScript.Instance.ShowMessage(messageString, UIMessageColorScheme.Red, 3f);

        foreach (LevelAreaScript levelAreaScript in LevelAreaScripts)
        {
            levelAreaScript.GroupHasBeenAlarmed(group);
        }
    }

    public virtual void TeleporterHasBeenUsed(TeleporterScript teleporterScript)
    {
        foreach (LevelAreaScript levelAreaScript in LevelAreaScripts)
        {
            levelAreaScript.TeleporterHasBeenUsed(teleporterScript);
        }
    }

    public virtual void LineHasBeenReceived(Line line, TalkingScript talkingScript)
    {
        foreach (LevelAreaScript levelAreaScript in LevelAreaScripts)
        {
            levelAreaScript.LineHasBeenReceived(line, talkingScript);
        }
    }

    private void OnDialogueExecute(DialogueStarter dialogueStarter, DialogueableNpcScript dialogueableNpcScript)
    {
        PlayerScript.Instance.SetFrozenState(FrozenState.InDialogue);
    }

    //

    private void OnDialogueWillExit(DialogueStarter dialogueStarter, ScriptableObject lastNode, bool force = false)
    {
        PlayerScript.Instance.SetFrozenState(FrozenState.None); // TODO: If Cutscene were enabled, should this still be called?

        // if (dialogueStarter.CustomScriptingForDialogueEnabled)
        // {
        //     Debug.LogWarning("Remember to wrap up bots' Actions in OnDialogueDidExit, if needed.");
        //     return;
        // }

        // if (DialogueSystem.Instance.MainDialogueableNpcScriptInDialogue is null) // TODO: Do I need this? Right now this only seems to throw off scripting (bot is made to do a custom action and here we returned to base)
        // {
        //     Debug.LogError($"MainDialogueableNpcScriptInDialogue is null when exiting dialogue." +
        //                    $"May cause unexpected behaviour.");
        // }
        // else if (DialogueSystem.Instance.MainDialogueableNpcScriptInDialogue.TryGetComponent<BotScript>(
        //         out var mainDialogueableNpcScriptInDialogue))
        // {
        //     mainDialogueableNpcScriptInDialogue.ReturnToBaseAction();
        // }
        //
        // foreach (DialogueableNpcScript dialogueableNpcScript in DialogueSystem.Instance.AdditionalDialogueableNpcScriptsInDialogue)
        // {
        //     if (dialogueableNpcScript.TryGetComponent<BotScript>(out var botScript))
        //     {
        //         botScript.ReturnToBaseAction();
        //     }
        // }
    }

    // Doors

    public bool IsPositionOnTheStairWay(Vector2 position)
    {
        foreach (PointScript pointScript in PathFinding.Instance.PointScripts)
        {
            if ((position.x < pointScript.maxX) && (position.x > pointScript.minX) && (position.y < pointScript.maxY - 0.3f) &&
                (position.y > pointScript.minY + 0.3f) && (pointScript.pointLocation == PointLocation.Ladder))
            {
                return true;
            }
        }

        return false;
    }

    // Player combat

    private void HideDisabledWeapons()
    {
        foreach (WeaponAdderScript weaponObjectScript in WeaponObjectScripts)
        {
            if (weaponObjectScript.IsTaken)
            {
                weaponObjectScript.gameObject.SetActive(false);
                weaponObjectScript.SetHelperMode(HelperMode.Hidden);
            }
        }
    }

    //

    public void HidingPlaceGetsChecked(HideoutScript hideoutScript, PlayerPositionState possiblePlayerPositionState)
    {
        switch (possiblePlayerPositionState)
        {
            case PlayerPositionState.InHideout:

                //TODO //hideoutScript.Open() or smth

                if ((possiblePlayerPositionState == PlayerScript.Instance.PlayerPositionState) && hideoutScript.isBeingUsed)
                {
                    LeaveHideout(hideoutScript);
                }

                break;

            default:
                break;
        }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        _instance = null;

        DialogueStarter.OnDialogueExecuteEvent -= OnDialogueExecute;
        DialogueSystem.OnDialogueWillExitEvent -= OnDialogueWillExit;

        LoadingScript.OnConfigureFirstLaunchEvent -= ConfigureFirstLaunch;
        LoadingScript.OnNoLoadingEvent -= WillNotLoadSave;
    }

    protected virtual void Update()
    {
        SetHiddenVentilations();
        HideDisabledWeapons();
    }

    private void LateUpdate()
    {
        firstFrame = false;
    }

    //

    // Useful methods

    public void TriggerAutoSave(bool hideMessage)
    {
        SaveSystem.CreateAutoSave(true);

        if (hideMessage == false)
        {
            UIMessagePresenterControllerScript.Instance.ShowMessage(MessageSystem.Instance.GetMessage("save_created"), UIMessageColorScheme.Default, 3f);
        }

        //CreateMenu("UI/AutoSave Icon/AutoSave Icon", new Vector2(850f, -360f));
    }

    public GameObject InstaniatePrefab(string gameObjectName)
    {
        return Instantiate(Resources.Load<GameObject>(gameObjectName)) as GameObject;
    }

    public GameObject InstaniatePrefab(GameObject thisGameObject)
    {
        return Instantiate(thisGameObject) as GameObject;
    }

    
    
    
    
    
    
    
    
    
    
    
    
    
    // ----- SOUNDS ------- TODO: Move into its separate thing

    public virtual void HumanoidHasFired(HumanoidScript humanoidScript)
    {
        Vector2? positionOfSoundOnLines = PathFinding.PositionOnLines(humanoidScript.Position());

        if (positionOfSoundOnLines.HasValue == false)
        {
            Debug.LogWarning("HumanoidHasFired() - positionOfSoundOnLines is null for " + humanoidScript.name);
            positionOfSoundOnLines = humanoidScript.Position();
        }

        foreach (BotScript botScript in BotScript.ActiveBotScripts)
        {
            Vector2 shootingHumanoidPosition = humanoidScript.Position();
            Vector2 botPosition = botScript.Position();

            float distance = Vector2.Distance(botPosition, shootingHumanoidPosition);

            if (humanoidScript.humanoidType == HumanoidType.Player)
            {
                if (distance < 7f && botScript.State != State.Dead && botScript.PlayerRelationship.GetViewTowards() != ViewTowards.Friendly &&
                    botScript.PlayerRelationship.GetViewTowards() != ViewTowards.TotallyNeutral)
                {
                    if ((PathFinding.OutOfAreas(PlayerScript.Instance.Position()) == false) || (Vector2.Distance(botPosition, positionOfSoundOnLines.Value) > 3.5f))
                    {
                        botScript.NewBehaviourBasedOnGoingToCheck(positionOfSoundOnLines.Value);
                        botScript.SetDisturbanceReason(DisturbanceReason.Fire);
                        botScript.didHearGunshots = true;
                        botScript.timeSinceLastVariableChange = 0f;
                    }
                }
            }
            else
            {
                BotScript firingBotScript = humanoidScript.GetComponent<BotScript>();
                Vector2 firingBotPosition = firingBotScript.Position();

                if ((botScript.State is State.PostPatroling or State.PostWatch || botScript.State.IsBasicMovingState()) &&
                     distance < 7f && distance > 0.4f)
                {
                    if (botScript.BotTag != firingBotScript.BotTag)
                    {
                        botScript.SetBotState(State.GoingToCheck, firingBotPosition);
                        botScript.SetDisturbanceReason(DisturbanceReason.Fire);
                    }
                }
            }
        }
    }

    public void MakeSound(Vector2 ellipsePosition, Vector2 ellipseRadius, float intensity,
        bool shouldNormalizeToLines = true, HumanoidScript perpetratorScript = null, DisturbanceReason disturbanceReason = DisturbanceReason.None, bool shouldGoThroughTeleporters = true, Vector2? goingToCheckPosition = null,
        List<BotScript> botScripts = null, bool alertNeutralBots = false)
    {
        if (PlayerScript.Instance.FrozenState == FrozenState.Cutscene ||
            (PlayerScript.Instance.FrozenState == FrozenState.InDialogue && DialogueSystem.Instance.CustomScriptingEnabled))
        {
            return; // Otherwise, bots will react to explosions
        }

        // Normalize sound to lines

        if (shouldNormalizeToLines)
        {
            Vector2? normalizedPosition = PathFinding.PositionOnLines(ellipsePosition);

            if (normalizedPosition.HasValue)
            {
                ellipsePosition = normalizedPosition.Value;
            }
        }

        // Find bots

        List<BotScript> allBotScripts = new List<BotScript>();

        if (botScripts != null)
        {
            allBotScripts.AddRange(botScripts);
        }
        else
        {
            allBotScripts.AddRange(BotScript.ActiveBotScripts);
            allBotScripts.AddRange(DarkOneScript.DarkOneScripts);
        }

        // Check

        foreach (BotScript botScript in allBotScripts)
        {
            if (botScript.State is State.Dead or State.Unconscious or State.Inactive)
            {
                continue;
            }

            if (perpetratorScript != null)
            {
                EntityRelationship thisRelationship = null;

                foreach (EntityRelationship entityRelationship in botScript.Relationships)
                {
                    if (perpetratorScript == entityRelationship.HumanoidScript)
                    {
                        thisRelationship = entityRelationship;
                    }
                }

                if (thisRelationship == null)
                {
                    continue;
                }

                ViewTowards viewTowards = thisRelationship.GetViewTowards();

                if (viewTowards == ViewTowards.Friendly ||
                    (viewTowards is ViewTowards.TotallyNeutral or ViewTowards.NeutralButOnWatch && alertNeutralBots == false))
                {
                    continue;
                }
            }

            float locationInEclipseMultiplier = FindInsideEllipseMultiplier(ellipsePosition, ellipseRadius, botScript.Position());

            if (locationInEclipseMultiplier > 1f)
            {
                continue;
            }

            // Apply

            float multiplier = 1 - Mathf.Pow(locationInEclipseMultiplier, 2); // Not linear
            
            Vector2 goingToCheckPoint = ellipsePosition;

            if (goingToCheckPosition != null)
            {
                goingToCheckPoint = (Vector2)goingToCheckPosition;
            }

            botScript.RaiseAwareness(intensity * multiplier, goingToCheckPoint, disturbanceReason);
        }

        // Try other teleporters

        if (shouldGoThroughTeleporters == false)
        {
            return;
        }

        foreach (TeleporterScript teleporterScript in TeleporterScripts)
        {
            float locationInEclipseMultiplier = FindInsideEllipseMultiplier(ellipsePosition, ellipseRadius, teleporterScript.transform.position);

            if (locationInEclipseMultiplier <= 0.25f)
            {
                float intensityThroughTeleporter = intensity * 0.75f;

                if (disturbanceReason is DisturbanceReason.Noise)
                {
                    intensityThroughTeleporter = intensity * 0.5f;
                }

                MakeSound(teleporterScript.ReturnTeleportPosition(), ellipseRadius * new Vector2(0.75f, 0.5f), intensityThroughTeleporter,
                    shouldNormalizeToLines: shouldNormalizeToLines, perpetratorScript: perpetratorScript, disturbanceReason: disturbanceReason, shouldGoThroughTeleporters: false, goingToCheckPosition: ellipsePosition);
            }
        }

        //

        float FindInsideEllipseMultiplier(Vector2 ellipsePosition, Vector2 ellipseRadius, Vector2 vector2)
        {
            return (Mathf.Pow(vector2.x - ellipsePosition.x, 2) / Mathf.Pow(ellipseRadius.x, 2)) + (Mathf.Pow(vector2.y - ellipsePosition.y, 2) / Mathf.Pow(ellipseRadius.y, 2));
        }
    }

    
    
    
    
    
    
    
    
    
    
    
    // -------- DEPRECATED PART --------

    public virtual void CustomActionIsBeingPerformedByBot(BotScript botScript, string actionName)
    {
        foreach (LevelAreaScript levelAreaScript in LevelAreaScripts)
        {
            levelAreaScript.CustomActionIsBeingPerformedByBot(botScript, actionName);
        }
    }

    public virtual void CustomActionIsBeingPerformedByPlayer(string actionName)
    {
        foreach (LevelAreaScript levelAreaScript in LevelAreaScripts)
        {
            levelAreaScript.CustomActionIsBeingPerformedByPlayer(actionName);
        }
    }

    public virtual bool BotHasNewBehaviourAfterTemporaryActionHasEnded(Action temporaryAction)
    {
        return false;
    }

    public virtual void DarkOneDied(DarkOneScript darkOneScript)
    {
        foreach (LevelAreaScript levelAreaScript in LevelAreaScripts)
        {
            levelAreaScript.DarkOneDied(darkOneScript);
        }
    }

    //Ranged combat //LEFT THIS IN CASE NEED BOTS TO BE ABLE TO THROW

    private void PrepareForThrowOrShot(bool isItPress, float givenExtraTimeForEnemyToMove, float movedByY)
    {
                /*
                if (((WeaponsSystem.Instance.currentWeapon.weaponType == WeaponType.Smoke) || (WeaponsSystem.Instance.currentWeapon.weaponType == WeaponType.Grenade)) &&
                    (Vector2.Distance(PlayerScript.Instance.Position(), botPosition) > 0.5f))
                {
                    Vector2 vectorTarget = new Vector2(botPosition.x + (botRigidbody.velocity.x * givenExtraTimeForEnemyToMove),
                                              botPosition.y - 0.1f + (botRigidbody.velocity.y * givenExtraTimeForEnemyToMove));

                    if (botScript.timeSinceCouldNotThrowGrenadeAt < 0.2f)
                    {
                        //Do nothing
                    }
                    else if ((vectorTarget.y > PlayerScript.Instance.Position().y - 1f) && (CustomPhysics.ReturnOtherUp(new Vector2(botPosition.x + (bots[i].GetComponent<Rigidbody2D>().velocity.x * givenExtraTimeForEnemyToMove),
                        botPosition.y - 0.1f + (botRigidbody.velocity.y * givenExtraTimeForEnemyToMove))) != new Vector2(0f, 0f)))
                    {
                        rangedCombatTargets.Add(new RangedCombatTarget(vectorTarget, botScript));
                    }
                    else if ((vectorTarget.y < PlayerScript.Instance.Position().y - 1f) && (CustomPhysics.ReturnOtherDown(new Vector2(botPosition.x + (bots[i].GetComponent<Rigidbody2D>().velocity.x * givenExtraTimeForEnemyToMove),
                        botPosition.y - 0.1f + (botRigidbody.velocity.y * givenExtraTimeForEnemyToMove))) != new Vector2(0f, 0f)))
                    {
                        rangedCombatTargets.Add(new RangedCombatTarget(vectorTarget, botScript));
                    }
                    else
                    {
                        botScript.helperScript.keyType = KeyType.Interaction;
                        botScript.timeSinceCouldNotThrowGrenadeAt = 0f;
                    }
                    
                }
                */
    }

    private void ThrowOrShoot(HumanoidScript humanoidScript, Weapon weapon) // Outdated // Might use for bots to throw smth, just replace Player with the bot who throws
    {
        Vector2 parabolaTarget2 = humanoidScript.Position();
        Vector2 parabolaStart = new Vector2(PlayerScript.Instance.Position().x + 0.2f, PlayerScript.Instance.Position().y - 0.2f);

        if (PlayerScript.Instance.IsFlipped)
        {
            parabolaStart = new Vector2(PlayerScript.Instance.Position().x - 0.2f, PlayerScript.Instance.Position().y - 0.2f);
        }

        Vector2 savedStart = parabolaStart;
        Vector2 parabolaOther3;

        if (humanoidScript.Position().y > PlayerScript.Instance.Position().y - 1f)
        {
            parabolaOther3 = CustomPhysics.ReturnOtherUp(PlayerScript.Instance, humanoidScript.Position());
        }
        else
        {
            parabolaOther3 = CustomPhysics.ReturnOtherDown(PlayerScript.Instance, humanoidScript.Position());
        }

        if (parabolaOther3 == new Vector2(0f, 0f))
        {
            Debug.Log("FatalError - greande throw is blocked");
            return;
        }

        parabolaStart = new Vector2(0f, 0f);
        parabolaTarget2 = parabolaTarget2 - savedStart;

        float a = (parabolaTarget2.y - ((parabolaOther3.y * parabolaTarget2.x) / parabolaOther3.x)) / ((parabolaTarget2.x * parabolaTarget2.x) - (parabolaOther3.x * parabolaTarget2.x));
        float b = (parabolaOther3.y / parabolaOther3.x) - (a * parabolaOther3.x);

        float yMax = (a * (-b / (2f * a)) * (-b / (2f * a))) + (b * (-b / (2f * a)));

        float deltaFromMaxY = yMax - parabolaTarget2.y;

        float timeToYMax = 0f;
        float timeFromYMax = 0f;
        float timeOfFlight = 0f;
        float yVelocity = 0f;
        float xVelocity = 0f;

        if (humanoidScript.Position().y > PlayerScript.Instance.Position().y - 1f)
        {
            timeToYMax = (Mathf.Sqrt((Mathf.Abs(yMax)) / 5f));
            timeFromYMax = (Mathf.Sqrt((Mathf.Abs(deltaFromMaxY)) / 5f));
            timeOfFlight = timeToYMax + timeFromYMax;
            yVelocity = 10f * timeToYMax;
            xVelocity = parabolaTarget2.x / timeOfFlight;
        }
        else
        {
            timeToYMax = (Mathf.Sqrt((Mathf.Abs(yMax)) / 5f));
            timeFromYMax = (Mathf.Sqrt((Mathf.Abs(deltaFromMaxY)) / 5f));
            timeOfFlight = timeFromYMax - timeToYMax;
            yVelocity = -(10f * timeToYMax);
            xVelocity = parabolaTarget2.x / timeOfFlight;
        }

        // TO BE DELETED

        /*
        if (weapon.weaponType == WeaponType.Grenade)
        {
            GameObject grenade = Instantiate(grenadePrefab) as GameObject;
            GrenadeScript grenadeScript = grenade.GetComponent<GrenadeScript>();
            grenade.transform.position = savedStart;
            grenade.GetComponent<Rigidbody2D>().velocity = new Vector2(xVelocity, yVelocity);
            grenadeScript.target = rangedCombatTarget.vector2;
            grenade.GetComponent<Rigidbody2D>().AddTorque(1f);

            if (timeOfFlight + 0.1f < grenadeScript.explosionTime)
            {
                grenadeScript.explosionTime = timeOfFlight + 0.1f;
            }

            WeaponsSystem.Instance.TryRemoveWeapon(weapon);
        }
        else if (weapon.weaponType == WeaponType.Smoke)
        {
            GameObject smoke = Instantiate(smokePrefab) as GameObject;
            smoke.transform.position = savedStart;
            smoke.GetComponent<Rigidbody2D>().velocity = new Vector2(xVelocity, yVelocity);
            smoke.GetComponent<Rigidbody2D>().AddTorque(1f);

            SmokeGrenadeScript smokeGrenadeScript = smoke.GetComponent<SmokeGrenadeScript>();

            if (timeOfFlight + 0.1f < smokeGrenadeScript.explosionTime)
            {
                smokeGrenadeScript.explosionTime = timeOfFlight + 0.1f;
            }

            WeaponsSystem.Instance.TryRemoveWeapon(weapon);
        }

        bool debug = false;

        if (debug == true)
        {
            for (float i = -10f; i < 10f; i = i + 0.1f)
            {
                Debug.Log(new Vector2(i + savedStart.x, savedStart.y + ((a * i * i) + (b * i))));
            }

            Debug.Log("____ THROW DEBUG ____");
            Debug.Log("x0 = " + (-b / (2f * a)));
            Debug.Log("a = " + a);
            Debug.Log("b = " + b);
            Debug.Log("parabolaStart = " + parabolaStart);
            Debug.Log("parabolaTarget = " + parabolaTarget2);
            Debug.Log("parabolaOther = " + parabolaOther3);
            Debug.Log("parabolaStartSaved = " + parabolaStart + savedStart);
            Debug.Log("parabolaTargetSaved = " + parabolaTarget2 + savedStart);
            Debug.Log("parabolaOtherSaved = " + parabolaOther3 + savedStart);
            Debug.Log("tameOfFlight = " + timeOfFlight);
            Debug.Log("yMax = " + yMax);
            Debug.Log("____ THROW DEBUG ____");
        }
        */
    }

    // Variables management

    public void LeaveHideout(HideoutScript hideoutScript)
    {
        hideoutScript.Clear();

        if (PlayerScript.Instance.PlayerPositionState == PlayerPositionState.InHideout)
        {
            PlayerScript.Instance.SetPlayerPositionState(PlayerPositionState.Normal);
        }
    }

    private void SetHiddenVentilations()
    {
        if (PlayerScript.Instance == null)
        {
            Debug.LogError("PlayerScript not found!");
            return;
        }

        Vector2 playerPosition = PlayerScript.Instance.Position();

        foreach (VentilationScript ventilationScript in VentilationScripts)
        {
            if (ventilationScript.isOfHiddenType)
            {
                Vector2 ventilationPosition = ventilationScript.transform.position;
                float distance = Mathf.Sqrt(((playerPosition.x - ventilationPosition.x) * (playerPosition.x - ventilationPosition.x)) +
                    ((playerPosition.y - ventilationPosition.y) * (playerPosition.y - ventilationPosition.y)));

                if ((distance < 2f) && (PlayerScript.Instance.MovementType == MovementType.Crouching))
                {
                    ventilationScript.GetComponent<SpriteRenderer>().enabled = true;
                }
                else
                {
                    ventilationScript.GetComponent<SpriteRenderer>().enabled = false;
                }
            }
        }
    }

    public void Save()
    {
        // Objects

        foreach (int nonExistantObjectTag in MainScript.Instance.NonExistantObjectTags)
        {
            SaveSystem.SavePrefs.SetBool("Object" + nonExistantObjectTag + "Exists", false, sceneSensitive: true);
        }

        // foreach (ObjectAdderScript objectScript in MainScript.Instance.objectScripts)
        // {
        //     SaveSystem.SavePrefs.SetBool("Object" + objectScript.objectTag + "Exists", objectScript.exists, sceneSensitive: true);
        //
        //     SaveSystem.SavePrefs.SetFloat("Object" + objectScript.objectTag + "X", objectScript.transform.position.x, sceneSensitive: true);
        //     SaveSystem. SavePrefs.SetFloat("Object" + objectScript.objectTag + "Y", objectScript.transform.position.y, sceneSensitive: true);
        // }

        // Abilities

        foreach (AbilityType abilityType in Enum.GetValues(typeof(AbilityType)))
        {
            SaveSystem.SavePrefs.SetBool("Ability" + (int)abilityType, AbilitySystem.Instance.AbilityTaken(abilityType), sceneSensitive: true);
        }
    }

    public void Load()
    {
        // Objects

        // List<ObjectAdderScript> newListOfObjects = new List<ObjectAdderScript>();

        // foreach (ObjectAdderScript objectScript in MainScript.Instance.objectScripts)
        // {
        //     objectScript.exists = SaveSystem.SavePrefs.GetBool("Object" + objectScript.objectTag + "Exists", sceneSensitive: true);
        //
        //     if (objectScript.exists == false)
        //     {
        //         MainScript.Instance.nonExistantObjectTags.Add(objectScript.objectTag);
        //         MainScript.Destroy(objectScript.gameObject);
        //     }
        //     else
        //     {
        //         newListOfObjects.Add(objectScript);
        //     }
        // }

        // MainScript.Instance.ObjectScripts = newListOfObjects;

        // foreach (ObjectAdderScript objectScript in MainScript.Instance.objectScripts)
        // {
        //     float objectX = SaveSystem.SavePrefs.GetFloat("Object" + objectScript.objectTag + "X", sceneSensitive: true);
        //     float objectY = SaveSystem.SavePrefs.GetFloat("Object" + objectScript.objectTag + "Y", sceneSensitive: true);
        //
        //     objectScript.transform.position = new Vector3(objectX, objectY, objectScript.transform.position.z);
        // }

        // Abilities

        foreach (AbilityType abilityType in Enum.GetValues(typeof(AbilityType)))
        {
            if (SaveSystem.SavePrefs.GetBool("Ability" + (int)abilityType, sceneSensitive: true))
            {
                AbilitySystem.Instance.LoadAbility(abilityType);
            }
        }
    }
}

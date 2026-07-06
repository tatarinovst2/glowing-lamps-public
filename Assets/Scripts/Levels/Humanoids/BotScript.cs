using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Backgammon;
using UnityEngine;
using UnityEngine.Serialization;
using Kit.Saving;
using Kit.Dialogue;
using Kit.Lines;
using Kit.UI;
using Kit.Interaction;
using Kit.Settings;
using Kit.Weapons;
using RBush;
using Random = UnityEngine.Random;

public enum ActionState
{
    Custom,
    Standing,
    Walking,
    Running,
    Sleeping,
    MovingBasedOnPlayer,
    GoingToCheck,
    AtCCTVComputer
}

public enum State
{
    Custom,
    Standing,
    Walking,
    Running,
    MovingBasedOnPlayer,
    GoingToCheck,
    AtCCTVComputer,
    PostPatroling,
    PostWatch,
    Combat,
    Unconscious,
    Dead,
    BeingStealthAttacked,
    Inactive,
    Fleeing,
    Sleeping,
    InCar,
    Possessed // DEPRECATED, move down when adding new states
}

public enum DisturbanceReason
{
    None,
    EnemyInSight,
    Noise,
    Explosion,
    Fire,
    BrokenObject,
    InappropriateBehaviour,
    StaresTooMuch,
    Runman,
    SecurityAlarm
}

public abstract class BotScript : HumanoidScript, ISaveable
{
    // STATIC

    public static List<BotScript> ActiveBotScripts = new();

    // MAIN VARIABLES ---------------------------------------------------------------------------------------------

    [Header("Main variables")]

    // MAIN

    [FormerlySerializedAs("botTag")]
    [SerializeField]
    private int _botTag;
    public int BotTag => _botTag;

    [SerializeField]
    private bool _disappearsAfterDeath;
    public bool DisappearsAfterDeath => _disappearsAfterDeath;

    // RELATIONSHIPS

    [SerializeField]
    private PlayerRelationship _playerRelationship;
    public PlayerRelationship PlayerRelationship => _playerRelationship;

    [SerializeField]
    private List<BotRelationship> _botRelationships = new();
    public List<BotRelationship> BotRelationships => _botRelationships;

    public IEnumerable<EntityRelationship> Relationships
    {
        get
        {
            if (_playerRelationship != null)
            {
                yield return _playerRelationship;
            }

            foreach (BotRelationship botRelationship in _botRelationships)
            {
                yield return botRelationship;
            }
        }
    }

    public bool isReinforcement = false;

    // CONVERSATION

    [FormerlySerializedAs("isConversationStart")]
    [SerializeField]
    [Tooltip("Freeze before conversation ends")]
    private bool _isConversationStart;
    public bool IsConversationStart => _isConversationStart;
    [SerializeField]
    private ConversationScript _conversationScriptToStart;
    [SerializeField]
    private List<ConversationScript> _otherConversationsScriptsToStart = new();

    // WINDOW CONNECTIONS

    private List<WindowConnectionScript> _windowConnectionScripts = new();
    public List<WindowConnectionScript> WindowConnectionScripts => _windowConnectionScripts;

    // Actions

    [SerializeField]
    private bool _saveActions;

    [FormerlySerializedAs("actions")]
    [SerializeField]
    private List<Action> _actions = new();
    public IReadOnlyList<Action> Actions => _actions;

    public void SetActions(List<Action> newActions)
    {
        _actions = newActions;
        _currentActionNumber = -1;
    }

    private int _currentActionNumber = -1;
    private float _timeLeftToExecuteCurrentAction;

    [FormerlySerializedAs("cctvComputerTag")]
    [SerializeField]
    private int _cctvComputerTag = 0;

    // Interaction links

    private BotInventoryScript _botInventoryScript;
    public BotInventoryScript BotInventoryScript => _botInventoryScript;
    private BodyLootKeyInteractableScript _bodyLootKeyInteractableScript;
    public BodyLootKeyInteractableScript BodyLootKeyInteractableScript => _bodyLootKeyInteractableScript;
    private BotTalkKeyInteractableScript _botTalkKeyInteractableScript;
    public BotTalkKeyInteractableScript BotTalkKeyInteractableScript => _botTalkKeyInteractableScript;
    private BodyPickUpKeyInteractableScript _bodyPickUpKeyInteractableScript;
    public BodyPickUpKeyInteractableScript BodyPickUpKeyInteractableScript => _bodyPickUpKeyInteractableScript;
    private BotStealthAttackKeyInteractableScript _botStealthAttackKeyInteractableScript;
    public BotStealthAttackKeyInteractableScript BotStealthAttackKeyInteractableScript => _botStealthAttackKeyInteractableScript;
    private BackgammonOpponentScript _backgammonOpponentScript;
    public BackgammonOpponentScript BackgammonOpponentScript => _backgammonOpponentScript;

    // Awakeness

    [SerializeField]
    private float _baseTimeToStayUnconscious = 300f;
    private float _extraTimeToStayUnconscious;

    private float _timeSinceBecameUnconscious;

    public float TimeToStayUnconscious => _baseTimeToStayUnconscious;

    // Lines

    [Header("Lines")]
    [SerializeField]
    private CommonLinesConfiguration _commonLinesConfiguration;
    public CommonLinesConfiguration CommonLinesConfiguration => _commonLinesConfiguration;
    [SerializeField]
    private bool _overrideGeneralLinesFromConfiguration;
    public bool OverrideGeneralLinesFromConfiguration => _overrideGeneralLinesFromConfiguration;
    [SerializeField]
    private List<Line> _generalLines;
    public IReadOnlyList<Line> GeneralLines => _generalLines;

    public void SetGeneralLines(List<Line> newGeneralLines, bool overrideGeneralLinesFromConfiguration = true)
    {
        _generalLines = newGeneralLines;
        _overrideGeneralLinesFromConfiguration = overrideGeneralLinesFromConfiguration;
    }

    // [System.NonSerialized]
    // public float timeSinceStoppedTalking = 0f;
    //
    // [System.NonSerialized]
    // public bool askingForDialogueTalkToLinesExecutedOnce = false;

    // LINKS ---------------------------------------------------------------------------------------------

    [Header("Links")]
    [FormerlySerializedAs("awareness")]
    [SerializeField]
    private GameObject _awareness;

    [SerializeField]
    private BotWalkingSoundScript _botWalkingSoundScript;
    public BotWalkingSoundScript BotWalkingSoundScript => _botWalkingSoundScript;

    [SerializeField]
    private List<HelperScript> _helperScripts = new();
    public List<HelperScript> HelperScripts => _helperScripts;

    private DialogueableNpcScript _dialogueableNpcScript;
    public DialogueableNpcScript DialogueableNpcScript => _dialogueableNpcScript;

    private BotLineManagerScript _botLineManagerScript;
    public BotLineManagerScript BotLineManagerScript => _botLineManagerScript;

    private PlayerVisibilityTriggerScript _playerVisibilityTriggerScript;
    public PlayerVisibilityTriggerScript PlayerVisibilityTriggerScript => _playerVisibilityTriggerScript;

    [SerializeField]
    private TimerPresenterScript _unconsciousTimerPresenterScript;
    [SerializeField]
    private GameObject _frozenUnconsciusTimerPresenterEffect;

    [SerializeField]
    private GameObject _sleepingZSign;

    [SerializeField]
    private GameObject _handcuffedSign;

    [SerializeField]
    private BotAttachmentScript _botAttachmentScript;
    public BotAttachmentScript BotAttachmentScript => _botAttachmentScript;

    // Debug info

    public static bool VisualDebugActive = false;
    [FormerlySerializedAs("debugTextMesh")] 
    [SerializeField]
    private TextMesh _debugTextMesh;

    // DEBUG OR IN-GAME VARIABLES ---------------------------------------------------------------------------------------------

    private Vector2 _basePosition;
    public Vector2 BasePosition => _basePosition;

    [Header("Debug")]
    private EntityRelationship _hostileTarget;
    public EntityRelationship HostileTarget => _hostileTarget;
    private Vector2 _goingToCheckPosition;
    public Vector2 GoingToCheckPosition => _goingToCheckPosition;
    private Vector2? _goingToCheckPositionOnLines;
    public Vector2? GoingToCheckPositionOnLines => _goingToCheckPositionOnLines;

    private float _goingToCheckTargetDistanceThreshold = 0.5f;

    public void SetGoingToCheckPosition(Vector2 goingToCheckPosition)
    {
        _goingToCheckPosition = goingToCheckPosition;
        _goingToCheckPositionOnLines = PathFinding.PositionOnLines(goingToCheckPosition);
    }

    private DisturbanceReason _disturbanceReason;
    public DisturbanceReason DisturbanceReason => _disturbanceReason;

    public void SetDisturbanceReason(DisturbanceReason disturbanceReason)
    {
        _disturbanceReason = disturbanceReason;
    }
    
    // Delegates
    
    public delegate void OnDeathStatic(BotScript botScript);
    public static event OnDeathStatic OnDeathOrUnconsiousStaticEvent;
    public delegate void OnDeath();
    public event OnDeath OnDeathOrUnconsiuousEvent;

    public delegate void OnDidDisappearAfterDeath(BotScript botScript);
    public static event OnDidDisappearAfterDeath OnDidDisappearAfterDeathEvent;

    public delegate void OnAwarenessPointsSet(float awarenessPoints, float oldAwarenessPoints, DisturbanceReason disturbanceReason);
    public event OnAwarenessPointsSet OnAwarenessPointsSetEvent;

    public delegate void OnHostileVisibilityChangedDelegate(EntityRelationship entityRelationship, Visibility visibility, Visibility oldVisibility);
    public event OnHostileVisibilityChangedDelegate OnHostileVisibilityChangedEvent;

    public delegate void OnHostileVisibilityChangedStaticDelegate(BotScript botScript, EntityRelationship entityRelationship,
        Visibility visibility, Visibility oldVisibility);
    public static event OnHostileVisibilityChangedStaticDelegate OnHostileVisibilityChangedStaticEvent;

    public delegate void OnSeesPlayerTransportingBody(BotScript botScript);
    public static event OnSeesPlayerTransportingBody OnSeesPlayerTransportingBodyEvent;

    public delegate void OnBotViewTowardsPlayerSet(BotScript botScript, ViewTowards viewTowards, ViewTowardsUpdateRule viewTowardsUpdateRule);
    public static event OnBotViewTowardsPlayerSet OnBotViewTowardsPlayerSetEvent;

    public delegate void OnEncounteredBlockedDoorDelegate(DoorScript doorScript);
    public event OnEncounteredBlockedDoorDelegate OnEncounteredBlockedDoorEvent;

    // Awareness

    private float _awarenessPoints = 0f;
    public float AwarenessPoints => _awarenessPoints;

    [System.NonSerialized]
    public float cctvAwareness = 0f;

    public void SetAwarenessPoints(float awarenessPoints, DisturbanceReason disturbanceReason = DisturbanceReason.None)
    {
        if (Math.Abs(_awarenessPoints - awarenessPoints) > 0.001f)
        {
            OnAwarenessPointsSetEvent?.Invoke(awarenessPoints, _awarenessPoints, disturbanceReason);
        }

        if (awarenessPoints >= 60f && _awarenessPoints < 60f)
        {
            SetDisturbanceReason(disturbanceReason);

            if (IsHostileTargetNull() == false)
            {
                if (_hostileTarget.IsSeen())
                {
                    NewBehaviourBasedOnHostile();
                    _awarenessPoints = 0f;
                    return;
                }
            }

            NewBehaviourBasedOnGoingToCheck(_goingToCheckPosition);
            _awarenessPoints = 0f;
            return;
        }

        // If not enough points, just go a bit towards sound and then continue normal behaviour
        if (awarenessPoints > 40f && _awarenessPoints <= 40f)
        {
            if (_state is State.Standing or State.Walking && DisturbanceReason != DisturbanceReason.StaresTooMuch)
            {
                WipeTemporaryActions();

                if (_state == State.Walking)
                {
                    AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(), timeForExecution:1f));
                }

                AddTemporaryActionLast(new Action(ActionState.Walking, _goingToCheckPosition, 1f));
                AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(), 1f));
            }
        }

        _awarenessPoints = awarenessPoints;
    }

    public void RaiseAwareness(float points, Vector2 goingToCheckPosition, DisturbanceReason disturbanceReason = DisturbanceReason.None)
    {
        if (_state is State.Combat or State.GoingToCheck or State.BeingStealthAttacked or State.Inactive or State.Dead or State.Unconscious) // TODO: Should I add Fleeing?
        {
            return;
        }

        // If the hostile bot in a hostile area has not been in Combat state for a while and if the noise is coming from the neutral area, then ignore it

        if (_nativeHostilityZoneGroup != null && CurrentHostilityZoneGroup != null &&
            disturbanceReason is DisturbanceReason.Noise && TimeSinceStateEnded(State.Combat) > 30f)
        {
            if ( _nativeHostilityZoneGroup.HostilityZoneType == HostilityZoneType.Hostile && 
                CurrentHostilityZoneGroup.HostilityZoneType == HostilityZoneType.Hostile)
            {
                if (HostilityZonesSystem.Instance.GetHostilityZoneType(goingToCheckPosition) == // TODO: Check if this is expensive
                    HostilityZoneType.Neutral)
                {
                    return;
                }
            }
        }

        // If we have only group areas set, use them instead

        if (_doesBelongToGroup &&
            disturbanceReason is DisturbanceReason.Noise && TimeSinceStateEnded(State.Combat) > 30f)
        {
            if (_group.GroupAreas.Count > 0 && _group.IsPositionInGroupAreas(goingToCheckPosition) == false)
            {
                return;
            }
        }

        //

        float plusPoints = points;
        SetGoingToCheckPosition(goingToCheckPosition);

        if (_isConversationStart)
        {
            plusPoints = plusPoints * 0.8f;
        }

        SetAwarenessPoints(_awarenessPoints + plusPoints, disturbanceReason);
        timeSinceLastAwarenessRise = 0f;
    }

    // MECHANICS 

    [System.NonSerialized]
    public bool hasFired = false;

    private bool _forgetsToCloseDoorsAndTeleporters;
    public bool ForgetsToCloseDoorsAndTeleporters => _forgetsToCloseDoorsAndTeleporters;

    public void SetForgetsToCloseDoorsAndTeleporters(bool forgetsToCloseDoors)
    {
        _forgetsToCloseDoorsAndTeleporters = forgetsToCloseDoors;
    }

    // Checking hiding places

    [System.NonSerialized]
    public bool willGetAbilityToCheckHidingPlaces = false;
    [System.NonSerialized]
    private bool wasFlippedWhenWasGonnaGetAbilityToCheckHidingPlaces = false;
    [System.NonSerialized]
    public bool shouldCheckHidingPlaces = false;
    [System.NonSerialized]
    public bool isCheckingHidingPlaces = false;
    [System.NonSerialized]
    public float timeToCheckHidingPlaces = 0f;

    // Time variables

    [System.NonSerialized]
    public float timeSinceLastAwarenessRise = 0f;
    [System.NonSerialized]
    public float timeSinceLastBehaviourChange = 0f;
    [System.NonSerialized]
    public float timeSinceLastStateChange = 0f;

    [System.NonSerialized]
    public float timeSinceLastCCTVAwarenessRise = 0f;

    [System.NonSerialized]
    public float timeSincePlayerStartedStaringAtNeutralBot = 0f;

    [System.NonSerialized]
    public float timeToWaitToSayLine = 0f;
    public Line lineToSayAfterListeningToLine = null;
    [System.NonSerialized]
    public bool canSayTheLine = false;

    [System.NonSerialized]
    public float timeSinceLastSpokeLine = 0f;

    // Hostility Zones

    private HostilityZoneGroup _nativeHostilityZoneGroup;
    public HostilityZoneGroup NativeHostilityZoneGroup => _nativeHostilityZoneGroup;

    public void SetNativeHostilityZoneGroup(HostilityZoneGroup hostilityZoneGroup)
    {
        _nativeHostilityZoneGroup = hostilityZoneGroup;
    }

    // Optimization

    private bool _isActivityFrozen = false;
    public bool IsActivityFrozen => _isActivityFrozen;

    public void SetActivityFrozen(bool isActivityFrozen)
    {
        if (isActivityFrozen == _isActivityFrozen)
        {
            return;
        }

        foreach (HelperScript helperScript in _helperScripts)
        {
            helperScript.gameObject.SetActive(!isActivityFrozen);
        }

        _isActivityFrozen = isActivityFrozen;

        UpdateAnimations();
    }

    private bool _isSoundDisabled = false;
    public bool IsSoundDisabled => _isSoundDisabled;

    public void SetSoundDisabled(bool isSoundDisabled)
    {
        if (isSoundDisabled == _isSoundDisabled)
        {
            return;
        }

        if (_botWalkingSoundScript != null)
        {
            _botWalkingSoundScript.gameObject.SetActive(!isSoundDisabled);
        }

        _isSoundDisabled = isSoundDisabled;
    }
    //

    [System.NonSerialized]
    public bool didSeePlayerAsEnemy = false;
    [System.NonSerialized]
    public bool didHearGunshots = false;
    [System.NonSerialized]
    public bool gotReallyAlertedByNoises = false;
    [System.NonSerialized]
    public float timeSinceLastVariableChange = 0f;
    [System.NonSerialized]
    public int timesHeardBlowedDoor = 0;

    public delegate void OnHeardShatteredObject();
    public event OnHeardShatteredObject OnHeardShatteredObjectEvent;

    public delegate void OnFoundNothingSuspicious();
    public event OnFoundNothingSuspicious OnFoundNothingSuspiciousEvent;

    public bool didSeeDeathsOfTeammates { get; private set; } = false;

    public delegate void OnSawTeammateBody();
    public event OnSawTeammateBody OnSawTeammateBodyEvent;

    public void SetDidSeeDeathsOfTeammates(bool didSeeDeathsOfTeammates, BotScript deadTeammate)
    {
        if (deadTeammate.hasBeenSeenDeadByTeammates == false && TimeSinceStateEnded(State.Combat) > 5f)
        {
            deadTeammate.SetHasBeenSeenDeadByTeammates(true);

            OnSawTeammateBodyEvent?.Invoke();

            WipeTemporaryActions();

            if (_doesBelongToGroup)
            {
                if (_group.IsAlarmed == false)
                {
                    AddTemporaryActionFirst(new Action(ActionState.Standing, new Vector2(), timeForExecution:2f, actionName:"Alarm_after_seeing_dead_teammate", isProtected:false));
                }
                else
                {
                    AddTemporaryActionFirst(new Action(ActionState.Standing, new Vector2(), timeForExecution:2f, actionName:"No_alarm_after_seeing_dead_teammate", isProtected:false));
                }
            }

            // Try to patch the position of the dead teammate because visually it is off to the side
            Vector2 originalDeadTeammatePosition = deadTeammate.Position();
            Vector2 patchedDeadTeammatePosition = originalDeadTeammatePosition;

            if (deadTeammate.IsFlipped)
            {
                patchedDeadTeammatePosition.x += 1f;
            }
            else
            {
                patchedDeadTeammatePosition.x -= 1f;
            }

            Vector2? possibleDeadTeammatePosition = PathFinding.PositionOnLines(patchedDeadTeammatePosition);

            if (possibleDeadTeammatePosition.HasValue && CustomPhysics.IsVisibilityBlocked(possibleDeadTeammatePosition.Value, deadTeammate.Position()) == false)
            {
                patchedDeadTeammatePosition = possibleDeadTeammatePosition.Value;
            }

            AddTemporaryActionFirst(new Action(ActionState.Running, patchedDeadTeammatePosition));
            AddTemporaryActionFirst(new Action(ActionState.Standing, new Vector2(), timeForExecution:1f));
        }

        this.didSeeDeathsOfTeammates = didSeeDeathsOfTeammates;
    }

    public void LoadDidSeeDeathsOfTeammates(bool didSeeDeathsOfTeammates)
    {
        this.didSeeDeathsOfTeammates = didSeeDeathsOfTeammates;
    }

    public delegate void OnSawPlayerRespawn();
    public event OnSawPlayerRespawn OnSawPlayerRespawnEvent;

    public delegate void OnPlayerAccused(BotScript botScript, EntityRelationship playerHostile);
    public event OnPlayerAccused OnPlayerAccusedEvent;

    [System.NonSerialized]
    public float timeSinceCouldNotThrowGrenadeAt = 0f;

    [System.NonSerialized]
    public float timeSinceStartedPost = 0f;
    [System.NonSerialized]
    public float timeToPost = 15f;

    [System.NonSerialized]
    public bool wasFlippedWhenStartedLookingAround = false;
    [System.NonSerialized]
    public float timeSinceStartedLookingAround = 0f;

    // If is dead

    public bool hasBeenSeenDeadByTeammates { get; private set; } = false;

    public void SetHasBeenSeenDeadByTeammates(bool hasBeenSeenDeadByTeammates)
    {
        this.hasBeenSeenDeadByTeammates = hasBeenSeenDeadByTeammates;
    }

    //

    private bool isActive = true;

    public void SetActive(bool isActive)
    {
        if (this.isActive != isActive)
        {
            this.isActive = isActive;

            RigidBody.simulated = isActive;
            Collider.enabled = isActive;
            Animator.enabled = isActive;
            _awareness.SetActive(isActive);

            UpdateSpriteRenderer();
        }
    }

    // Stealth

    private bool _wasBeingStealthAttackedThePreviousFrame = false;

    public void GetStealthAttacked()
    {
        _wasBeingStealthAttackedThePreviousFrame = true;
    }

    [System.NonSerialized]
    public bool shotBlockedByAnotherBot = false;
    [System.NonSerialized]
    public bool isCrouching = false;

    // Post

    [System.NonSerialized]
    public Vector2 postPatrolingPosition1;
    [System.NonSerialized]
    public Vector2 postPatrolingPosition2;

    [System.NonSerialized]
    public float timeToUpdatePath = 0f;

    [System.NonSerialized]
    public List<int> postPatrolingPointInts = new List<int>();

    // Group

    private Group _group = null;
    public Group Group => _group;

    private bool _doesBelongToGroup = false;
    public bool DoesBelongToGroup => _doesBelongToGroup;

    private bool _isLeader = false;
    public bool IsLeader => _isLeader;

    public delegate void OnAlarmTried(AlarmResult alarmResult);
    public event OnAlarmTried OnAlarmTriedEvent;

    // Body Positions

    private bool _inHideout;
    public bool InHideout => _inHideout;

    public void SetInHideout(bool inHideout)
    {
        _inHideout = inHideout;

        UpdateSpriteRenderer();

        if (inHideout == false)
        {
            if (isActive && _state is State.Unconscious or State.Dead)
            {
                ForceChangeAnimationName("Bot_Dies", 0.6f);
            }
        }
    }

    private bool _isHandcuffed = false;
    public bool IsHandcuffed => _isHandcuffed;

    public void SetIsHandcuffed(bool isHandcuffed)
    {
        if (_isHandcuffed == isHandcuffed)
        {
            return;
        }

        _isHandcuffed = isHandcuffed;

        if (_handcuffedSign == null)
        {
            Debug.LogError("BotScript: Handcuffed sign is null for " + gameObject.name +
                           ". Please assign it in the inspector.");
        }

        _handcuffedSign.SetActive(isHandcuffed);
    }

    // Setters

    public override void SetState(State state, float protectionTime = 0.0f, bool ignoreProtection = false)
    {
        if (state == State.Combat)
        {
            if (IsHostileTargetNull() == false)
            {
                if (_hostileTarget.HumanoidScript.AlreadyToVerticalLadder && _alreadyToVerticalLadder)
                {
                    return;
                }
            }
        }

        base.SetState(state, protectionTime:protectionTime, ignoreProtection:ignoreProtection);
    }

    public void SetBotState(State botState, Vector2 goingToCheckPosition) // TODO: This is used only for GoingToCheck state - refactor?
    {
        if (botState == State.Combat)
        {
            if (_hostileTarget.IsSeen())
            {
                return;
            }
        }

        SetGoingToCheckPosition(goingToCheckPosition);
        SetState(botState);
    }

    public override void SetIsFlipped(bool isFlipped, float protectionTime = 0.0f, bool ignoreProtection = false)
    {
        base.SetIsFlipped(isFlipped, protectionTime, ignoreProtection);

        UpdateAttachment();
    }

    public virtual void NewBehaviourBasedOnGoingToCheck(Vector2 goingToCheckPosition) //TODO //Add Friendly
    {
        TryBreakConversation();

        if (_disturbanceReason is DisturbanceReason.BrokenObject)
        {
            WipeTemporaryActions();

            OnHeardShatteredObjectEvent?.Invoke();

            AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(), timeForExecution: 2f));
            AddTemporaryActionLast(new Action(ActionState.GoingToCheck, _goingToCheckPosition));
            _awarenessPoints = 0f;
            return;
        }

        SetBotState(State.GoingToCheck, goingToCheckPosition);
    }

    public void NewBehaviourBasedOnHostile() //TODO //Add Friendly
    {
        if (IsHostileTargetNull())
        {
            return;
        }

        TryBreakConversation();

        if ((_hostileTarget.Visibility == Visibility.False) && (_state != State.Combat) &&
            ((_hostileTarget.IsSeen() && (Vector2.Distance(Position(), _hostileTarget.SupposedPosition) < 2f)) == false))
        {
            SetBotState(State.GoingToCheck, _hostileTarget.SupposedPosition);
        }
        else if (_hostileTarget.IsSeen() || (_hostileTarget.Visibility == Visibility.Hidden))
        {
            if (_state is State.Fleeing) // TODO: Check if this is needed
            {
                return;
            }

            SetState(State.Combat);
        }
    }

    public void AllowCheckingHidingPlaces()
    {
        willGetAbilityToCheckHidingPlaces = true;
        wasFlippedWhenWasGonnaGetAbilityToCheckHidingPlaces = IsFlipped;
    }

    public void QueueLine(Line actionLine, float timeToWait) // TODO: Do I need this?
    {
        lineToSayAfterListeningToLine = actionLine;
        canSayTheLine = true;
        timeToWaitToSayLine = timeToWait;
    }

    // Groups

    public void SetGroup(Group group)
    {
        if (group is null)
        {
            _group = null;
            _doesBelongToGroup = false;
            _isLeader = false;
            return;
        }

        _group = group;
        _doesBelongToGroup = true;
        
        if (group.LeaderScript == this)
        {
            _isLeader = true;
        }
    }

    //

    protected override void SetIsBeingTransported(bool isBeingTransported)
    {
        base.SetIsBeingTransported(isBeingTransported);

        if (isBeingTransported == false)
        {
            StartCoroutine(MakeFallingSoundCoroutine());
        }
    }

    // Actions

    public override bool TryGetCurrentAction(out Action currentAction)
    {
        currentAction = null;

        if (TemporaryActions.Count > 0)
        {
            currentAction = TemporaryActions[0];
            return true;
        }

        if (_actions.Count == 0)
        {
            return false;
        }
        
        if ((_currentActionNumber < _actions.Count) && (_currentActionNumber > -1))
        {
            currentAction = _actions[_currentActionNumber];
            return true;
        }

        return false;
    }

    public override Action GetCurrentAction()
    {
        if (TemporaryActions.Count > 0)
        {
            return TemporaryActions[0];
        }

        if (_actions.Count == 0)
        {
            return null;
        }

        if ((_currentActionNumber < _actions.Count) && (_currentActionNumber > -1))
        {
            return _actions[_currentActionNumber];
        }

        if (_currentActionNumber == -1)
        {
            // Debug.LogWarning("Bot's behaviour has not been initialized yet. Returned action is not active for bot " + gameObject.name);
            return _actions[0];
        }

        return null;
    }

    public void ForceNextAction()
    {
        NextAction();
    }

    protected virtual void NextAction()
    {
        Action previousAction = GetCurrentAction();

        if (_currentActionNumber < _actions.Count - 1)
        {
            UseAction(_actions[_currentActionNumber + 1], _currentActionNumber + 1);
        }
        else
        {
            UseAction(_actions[0], 0);
        }

        if (_actions.Count > 1)
        {
            OnBaseActionSwitchedEvent?.Invoke(this, GetCurrentAction(), previousAction);
        }
    }

    protected virtual void UseAction(Action action, int numberInArray)
    {
        _currentActionNumber = numberInArray;
        _timeLeftToExecuteCurrentAction = action.TimeForExecution;
        SetState(action.ActionState.ToState());
        _targetPosition = action.TargetPosition;
    }

    public override void AddTemporaryActionLast(Action temporaryAction)
    {
        if (_dialogueableNpcScript.InDialogue && DialogueSystem.Instance.CustomScriptingEnabled == false)
        {
            Debug.LogError("Trying to add temporary action while in dialogue without custom scripting enabled. BotTag: " + _botTag);
        }

        base.AddTemporaryActionLast(temporaryAction);
        TryBreakConversation();
    }

    public override string GetCurrentBaseActionName()
    {
        if (_actions.Count == 0)
        {
            return "";
        }

        if ((_currentActionNumber < _actions.Count) && (_currentActionNumber > -1))
        {
            return _actions[_currentActionNumber].ActionName;
        }

        return "";
    }

    public override bool HasNewBehaviourAfterTemporaryActionsHaveEnded(Action temporaryAction)
    {
        if (_state == State.Combat)
        {
            return true;
        }

        // Car alarm
        if (temporaryAction.ActionName is "Car_alarm")
        {
            float timeSinceLastAbsoluteSeen = Time.time - PlayerRelationship.TimeAbsoluteSeenLast;

            if ((timeSinceLastAbsoluteSeen < 5f || PlayerRelationship.IsSeen()) && PlayerRelationship.GetViewTowards() is not ViewTowards.Friendly and not ViewTowards.AttackOnSight)
            {
                PlayerRelationship.SetViewTowards(ViewTowards.AttackOnSight, ViewTowardsUpdateRule.ActiveOnly);
                StartPost(Position(), 20f);

                OnPlayerAccusedEvent?.Invoke(this, PlayerRelationship);

                return true;
            }

            Vector2 position = Position();

            // If found nobody, just shut it down
            foreach (CarScript carScript in MainScript.Instance.CarScripts)
            {
                if (carScript.CarAlarmScript == null || carScript.CarAlarmScript.IsAlarmActive == false)
                {
                    continue;
                }

                if (Vector2.Distance(position, carScript.transform.position) < 2f)
                {
                    carScript.CarAlarmScript.DeactivateAlarm();
                }
            }
        }

        // Dead teammate alarm
        if (temporaryAction.ActionName is "Alarm_after_seeing_dead_teammate" or "No_alarm_after_seeing_dead_teammate")
        {
            float timeSinceLastSeen = Time.time - PlayerRelationship.TimeSeenLast;

            if (timeSinceLastSeen < 5f && PlayerRelationship.GetViewTowards() is not ViewTowards.Friendly and not ViewTowards.AttackOnSight)
            {
                PlayerRelationship.SetViewTowards(ViewTowards.AttackOnSight, ViewTowardsUpdateRule.ActiveOnly);
                OnPlayerAccusedEvent?.Invoke(this, PlayerRelationship);
            }
        }

        if (temporaryAction.ActionName == "Alarm_after_seeing_dead_teammate")
        {
            StartPost(Position(), 30f);

            if (_doesBelongToGroup)
            {
                AlarmResult alarmResult = _group.TryAlarm(this, Position());
                OnAlarmTriedEvent?.Invoke(alarmResult);
            }

            return true;
        }

        if (temporaryAction.ActionName == "No_alarm_after_seeing_dead_teammate")
        {
            StartPost(Position(), 20f);
            return true;
        }

        if (temporaryAction.ActionName == "Broken_object_check")
        {
            if (_doesBelongToGroup)
            {
                if (_group.IsAlarmed)
                {
                    StartPost(Position(), 20f);
                    return true;
                }
            }

            if (didSeeDeathsOfTeammates || didHearGunshots || didSeePlayerAsEnemy)
            {
                StartPost(Position(), 20f);
                return true;
            }

            OnFoundNothingSuspiciousEvent?.Invoke();
            return false;
        }

        if (temporaryAction.ActionName == "Runman_ignore_check")
        {
            if (didSeeDeathsOfTeammates || didHearGunshots || didSeePlayerAsEnemy)
            {
                StartPost(Position(), 10f);
                return true;
            }

            ReturnToBaseAction();
            return false;
        }

        if (temporaryAction.ActionName == "return_to_base_action")
        {
            ReturnToBaseAction();
            return true;
        }

        if (MainScript.Instance.BotHasNewBehaviourAfterTemporaryActionHasEnded(temporaryAction))
        {
            return true;
        }

        return false;
    }

    protected override void OnTemporaryActionHasEnded(Action temporaryAction)
    {
        base.OnTemporaryActionHasEnded(temporaryAction);

        if (temporaryAction.ActionName == "teleporter_unlocked")
        {
            TeleporterScript teleporterScript = UsefulFunctions.TeleporterScriptFor(Position());
            Teleport(teleporterScript.ReturnTeleportPosition(this));

            if (_forgetsToCloseDoorsAndTeleporters == false)
            {
                AddTemporaryActionFirst(new Action(ActionState.Standing, new Vector2(), 1f,
                    actionName: "teleporter_locked", isProtected: false));
            }
        }

        if (temporaryAction.ActionName == "teleporter_locked")
        {
            TeleporterScript teleporterScript = UsefulFunctions.TeleporterScriptFor(Position());
            teleporterScript.LockWithKey();

            if (teleporterScript.ConnectedTeleporterScript != null)
            {
                teleporterScript.ConnectedTeleporterScript.SetTeleporterState(TeleporterState.Locked);
            }
        }

        if (temporaryAction.ActionName == "door_locked")
        {
            if (_doorScriptToLock == null)
            {
                Debug.LogError("BotScript.OnTemporaryActionHasEnded() - error - doorScriptToLock is null for " + gameObject.name);
            }

            _doorScriptToLock.LockWithKey(this);

            _doorScriptToLock = null;
            _passedThroughDoor = false;
            _startedClosingDoor = false;
        }
    }

    // Awake

    protected override void Awake()
    {
        base.Awake();

        _botInventoryScript = GetComponent<BotInventoryScript>();
        _bodyLootKeyInteractableScript = GetComponent<BodyLootKeyInteractableScript>();
        _botTalkKeyInteractableScript = GetComponent<BotTalkKeyInteractableScript>();
        _bodyPickUpKeyInteractableScript = GetComponent<BodyPickUpKeyInteractableScript>();
        _botStealthAttackKeyInteractableScript = GetComponent<BotStealthAttackKeyInteractableScript>();
        _dialogueableNpcScript = GetComponent<DialogueableNpcScript>();
        _botLineManagerScript = GetComponent<BotLineManagerScript>();
        _backgammonOpponentScript = GetComponent<BackgammonOpponentScript>();
        _playerVisibilityTriggerScript = GetComponentInChildren<PlayerVisibilityTriggerScript>();

        if (_state is not State.Inactive)
        {
            _basePosition = transform.position;
        }
        else if (_basePosition == Vector2.zero)
        {
            foreach (Action action in _actions)
            {
                if (action.TargetPosition == Vector2.zero)
                {
                    Debug.LogError("Cannot have automatic base position recognition for inactive bot " + gameObject.name + ". Set target positions for actions!");
                }
            }
        }

        // SetUpdateRate(2, 2);
    }

    // Start

    protected override void Start()
    {
        base.Start();

        _debugTextMesh.GetComponent<MeshRenderer>().sortingLayerName = "UI";
        _debugTextMesh.GetComponent<MeshRenderer>().sortingOrder = 5;

        //

        bool hasPlayerHostile = false;

        foreach (EntityRelationship entityRelationship in Relationships)
        {
            if (entityRelationship.ReturnHumanoidType() == HumanoidType.Player)
            {
                if (entityRelationship.HumanoidScript)
                {
                    if (entityRelationship.HumanoidScript.TryGetComponent<PlayerScript>(out _))
                    {
                        hasPlayerHostile = true;
                    }
                }
            }
        }

        if (hasPlayerHostile == false)
        {
            Debug.LogError("OuterStart() - fatal error - bot with name " + gameObject.name + " has no player hostileTarget, or something is off. Add it!");
        }

        //

        if (_state is not State.Inactive)
        {
            Vector2? basePositionOnLines = PathFinding.PositionOnLines(_basePosition);

            if (basePositionOnLines.HasValue)
            {
                _basePosition = basePositionOnLines.Value;
            }
        }

        //

        PlayerScript.Instance.OnPlayerDidRespawnEvent += OnPlayerDidRespawn;
        DialogueableNpcScript.OnInConversationSetEvent += OnInConversationSet;
        SettingsScript.OnSettingsAppliedEvent += OnSettingsApplied;
        PlayerRelationship.OnSetViewTowardsEvent += OnSetViewTowardsPlayer;

        if (_isConversationStart && _conversationScriptToStart == null)
        {
            Debug.LogError("BotScript.Start() - error - isConversationStart, but no conversation connected! Will not work properly!");
        }

        // 

        UpdateIsExecutingBaseAction(isStart: true);
        UpdateVisionVariables();
    }

    // OnMethods

    protected override void OnSetAttackable(bool value)
    {
        if (value && (Attackable == false))
        {
            if (TryGetComponent<BotStealthAttackKeyInteractableScript>(out var botStealthAttackInteractableScript))
            {
                botStealthAttackInteractableScript.enabled = true;
            }
        }
        else
        {
            if (TryGetComponent<BotStealthAttackKeyInteractableScript>(out var botStealthAttackInteractableScript))
            {
                botStealthAttackInteractableScript.enabled = false;
            }
        }
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        BotScript.ActiveBotScripts.Add(this);
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        BotScript.ActiveBotScripts.Remove(this);
    }

    protected virtual void OnDestroy()
    {
        if (PlayerScript.Instance != null)
        {
            PlayerScript.Instance.OnPlayerDidRespawnEvent -= OnPlayerDidRespawn;
        }

        if (DialogueableNpcScript)
        {
            DialogueableNpcScript.OnInConversationSetEvent -= OnInConversationSet;
        }

        if (SettingsScript.Instance != null)
        {
            SettingsScript.OnSettingsAppliedEvent -= OnSettingsApplied;
        }

        PlayerRelationship.OnSetViewTowardsEvent += OnSetViewTowardsPlayer;
    }

    protected override void OnSetState(State state, State oldState)
    {
        base.OnSetState(state, oldState);

        if (state == State.Unconscious)
        {
            _timeSinceBecameUnconscious = 0f;

            if (_frozenUnconsciusTimerPresenterEffect != null)
            {
                _frozenUnconsciusTimerPresenterEffect.SetActive(false);
            }

            if (_unconsciousTimerPresenterScript != null)
            {
                _unconsciousTimerPresenterScript.gameObject.SetActive(true);
            }
        }
        else
        {
            if (_frozenUnconsciusTimerPresenterEffect != null)
            {
                _frozenUnconsciusTimerPresenterEffect.SetActive(false);
            }

            if (_unconsciousTimerPresenterScript != null)
            {
                _unconsciousTimerPresenterScript.gameObject.SetActive(false);
            }
        }

        if (oldState is State.BeingStealthAttacked)
        {
            PlayerScript.Instance.SetStealthAttacking(false);
        }

        if (state is State.Dead or State.Unconscious)
        {
            OnDeathOrUnconsiousStaticEvent?.Invoke(this);
            OnDeathOrUnconsiuousEvent?.Invoke();

            StartCoroutine(MakeFallingSoundCoroutine());
        }

        if (oldState == State.Unconscious && state != State.Dead)
        {
            GetComponent<Collider2D>().enabled = true;
        }

        if (state == State.GoingToCheck && oldState != State.GoingToCheck)
        {
            _goingToCheckTargetDistanceThreshold = Random.Range(0f, 1f) + (_botTag % 20f) / 20f;
        }

        if (oldState == State.InCar && state != State.InCar)
        {
            SetCarIsIn(null, null);
        }

        timeSinceLastStateChange = 0f;
        timeSinceLastBehaviourChange = 0f;

        if (state is State.Combat or State.GoingToCheck)
        {
            TryBreakConversation();
        }

        if (oldState != State.Sleeping && state == State.Sleeping)
        {
            ForceChangeAnimationName("Bot_GoesToSleep", GetAnimationDuration(RootClipName + "_GoesToSleep"));
            _sleepingZSign.SetActive(true);
        }
        else if (oldState == State.Sleeping &&
                 state is not State.Sleeping)
        {
            _sleepingZSign.SetActive(false);

            if (state is State.Walking or State.Standing or State.Running or State.Fleeing or State.PostPatroling
                or State.PostWatch or State.GoingToCheck)
            {
                ForceChangeAnimationName("Bot_GetsUpFromSleep",
                    GetAnimationDuration(RootClipName + "_GetsUpFromSleep"));
            }
        }
    }

    private IEnumerator MakeFallingSoundCoroutine()
    {
        yield return new WaitForSeconds(0.7f);

        if (_state is State.Dead or State.Unconscious &&
            IsBeingTransported == false)
        {
            if (MainScript.Instance != null)
            {
                MainScript.Instance.MakeSound(
                    Position(), new Vector2(4f, 2f),
                    VariablesSystem.Instance.Variables.droppingBodySoundIntensity.ReturnValue(),
                    alertNeutralBots: true);
            }
        }
    }

    private void OnPlayerDidRespawn()
    {
        if (PlayerRelationship.IsSeen())
        {
            OnSawPlayerRespawnEvent?.Invoke();
            StartFleeing(PlayerRelationship.HumanoidScript.transform.position);
        }
    }

    private void OnInConversationSet(bool inConversation)
    {
        if (inConversation == false)
        {
            _isConversationStart = false;
        }
    }

    private void OnSettingsApplied()
    {
        UpdateVisionVariables();
    }

    private void OnSetViewTowardsPlayer(ViewTowards viewTowards, ViewTowardsUpdateRule viewTowardsUpdateRule)
    {
        OnBotViewTowardsPlayerSetEvent?.Invoke(this, viewTowards, viewTowardsUpdateRule);
    }

    protected override void OnEncounteredBlockedOrLockedTeleporter(TeleporterScript teleporterScript)
    {
        if (_botInventoryScript == null)
        {
            Debug.LogError("BotScript.OnMovementThroughTeleporterBlocked() - error - botInventoryScript is null");
            return;
        }

        if (teleporterScript.IsBlockedByObject)
        {
            if (teleporterScript.TeleporterAndDoorBlocking == null)
            {
                Debug.LogError("BotScript.OnEncounteredBlockedOrLockedTeleporter() - error - teleporterScript.TeleporterAndDoorBlocking is null for " + gameObject.name);
            }
            else
            {
                teleporterScript.TeleporterAndDoorBlocking.GetMovedAway(this);
                AddTemporaryActionFirst(new Action(ActionState.Standing, new Vector2(), 1f, isProtected: false)); // Just stand a bit
            }
        }
        else if (teleporterScript.TeleporterState is TeleporterState.Locked &&
              _botInventoryScript.HasDoorKey(teleporterScript.DoorKeyToOpen))
        {
            teleporterScript.UnlockWithKey();

            if (teleporterScript.ConnectedTeleporterScript != null)
            {
                teleporterScript.ConnectedTeleporterScript.SetTeleporterState(TeleporterState.Unlocked);
            }

            AddTemporaryActionFirst(new Action(ActionState.Standing, new Vector2(), 1f, actionName: "teleporter_unlocked", isProtected: false));
        }
        else
        {
            // TODO: Should returning to base actions be here?
        }

        base.OnEncounteredBlockedOrLockedTeleporter(teleporterScript);
    }

    // Body functions

    protected void TryBreakConversation()
    {
        if (_isConversationStart && _conversationScriptToStart != null)
        {
            _conversationScriptToStart.ExitByForce();
            _isConversationStart = false;
        }
        else
        {
            if (DialogueableNpcScript.InConversation)
            {
                ConversationScript.ExitConversationByForceForNpc(DialogueableNpcScript);
            }

            if (_isConversationStart)
            {
                Debug.LogError(
                    "BotScript.TryBreakConversation() - error - isConversationStart, but no conversation found");
            }
        }
    }

    public void RenewForConversation(ConversationScript conversationScript)
    {
        if (_otherConversationsScriptsToStart.Contains(conversationScript) == false)
        {
            Debug.LogError("BotScript.RenewForConversation() - error - conversationScript is not in the list! This would not allow proper saving/loading.");
        }

        _isConversationStart = true;
        _conversationScriptToStart = conversationScript;
    }

    protected override void TryUpdateMovementType()
    {
        base.TryUpdateMovementType();

        if (_state == State.GoingToCheck)
        {
            if (didHearGunshots || didSeeDeathsOfTeammates || gotReallyAlertedByNoises)
            {
                SetMovementType(MovementType.Running);
            }
            else
            {
                SetMovementType(MovementType.Medium);
            }
        }
    }

    protected override void TryUpdateSpeed()
    {
        if (_state == State.MovingBasedOnPlayer)
        {
            return;
        }

        if ((PlayerScript.Instance.FrozenState == FrozenState.Cutscene ||
             (PlayerScript.Instance.FrozenState == FrozenState.InDialogue && DialogueSystem.Instance.CustomScriptingEnabled)) &&
            CustomCutsceneSpeedEnabled)
        {
            _speed = CustomCutsceneSpeed;
        }
        else if (MovementType == MovementType.Medium)
        {
            _speed = 1.75f * SpeedMultiplier;
        }
        else
        {
            _speed = 4.5f * SpeedMultiplier;
        }
    }

    private float _visionDistanceY;
    private float _visionDistanceX;
    private float _backwardsVisionDistanceX;

    private void UpdateVisionVariables()
    {
        Variables variables = VariablesSystem.Instance.Variables;

        _visionDistanceY = variables.visionDistanceY.ReturnValue();
        _visionDistanceX = variables.visionDistanceX.ReturnValue();
        _backwardsVisionDistanceX = variables.backwardsVisionDistanceX.ReturnValue();
    }

    public bool IsWithinVision(HumanoidScript humanoidScript, out float xRatio, out float yRatio)
    {
        Vector2 ourPosition = Transform.position;
        Vector2 otherPosition = humanoidScript.transform.position;

        float extra = 0f;

        if (_state == State.Combat)
        {
            extra = 0.5f;
        }

        float verticalMultiplier = 1f;

        if (humanoidScript.AlreadyToVerticalLadder ||
            (PlayerScript.Instance.PlayerPositionState == PlayerPositionState.InVentilation && humanoidScript is PlayerScript))
        {
            verticalMultiplier = 2f;
        }

        float maxVisibilityX;
        float minVisibilityX;
        float minVisibilityY;
        float maxVisibilityY;

        if (IsFlipped == false)
        {
            maxVisibilityX = ourPosition.x + _visionDistanceX + extra;
            minVisibilityX = ourPosition.x - _backwardsVisionDistanceX;
            minVisibilityY = ourPosition.y - (_visionDistanceY * verticalMultiplier);
            maxVisibilityY = ourPosition.y + (_visionDistanceY * verticalMultiplier);
        }
        else
        {
            maxVisibilityX = ourPosition.x + _backwardsVisionDistanceX;
            minVisibilityX = ourPosition.x - _visionDistanceX - extra;
            minVisibilityY = ourPosition.y - (_visionDistanceY * verticalMultiplier);
            maxVisibilityY = ourPosition.y + (_visionDistanceY * verticalMultiplier);
        }

        float coneAngle = 35f;

        if (humanoidScript.IsGrounded == false)
        {
            coneAngle = 75f;
        }

        if ((CustomPhysics.IsPositionInsideRectangleVision(otherPosition, maxVisibilityX, minVisibilityX,
                maxVisibilityY, minVisibilityY)) &&
            (CustomPhysics.IsPositionInsideCircleVision(this, otherPosition) || CustomPhysics.IsPositionInsideDoubleConeVision(this, otherPosition, coneAngle)) &&
            (CustomPhysics.IsHostileVisibilityBlocked(this, humanoidScript) == false))
        {
            xRatio = Mathf.Abs(ourPosition.x - otherPosition.x) / (_visionDistanceX + extra);
            yRatio = Mathf.Abs(ourPosition.y - otherPosition.y) / (_visionDistanceY * verticalMultiplier);
            return true;
        }

        xRatio = 0f;
        yRatio = 0f;
        return false;
    }

    public bool IsWithinVision(Vector2 position, out float xRatio, out float yRatio, bool includeSmokeAsMask = true)
    {
        Vector2 ourPosition = Transform.position;

        float extra = 0f;

        if (_state == State.Combat)
        {
            extra = 0.5f;
        }

        float maxVisibilityX;
        float minVisibilityX;
        float minVisibilityY;
        float maxVisibilityY;

        if (IsFlipped == false)
        {
            maxVisibilityX = ourPosition.x + _visionDistanceX + extra;
            minVisibilityX = ourPosition.x - _backwardsVisionDistanceX;
            minVisibilityY = ourPosition.y - _visionDistanceY;
            maxVisibilityY = ourPosition.y + _visionDistanceY;
        }
        else
        {
            maxVisibilityX = ourPosition.x + _backwardsVisionDistanceX;
            minVisibilityX = ourPosition.x - _visionDistanceX - extra;
            minVisibilityY = ourPosition.y - _visionDistanceY;
            maxVisibilityY = ourPosition.y + _visionDistanceY;
        }

        float coneAngle = 35f;

        if ((CustomPhysics.IsPositionInsideRectangleVision(position, maxVisibilityX, minVisibilityX,
                maxVisibilityY, minVisibilityY)) &&
            (CustomPhysics.IsPositionInsideCircleVision(this, position) || CustomPhysics.IsPositionInsideDoubleConeVision(this, position, coneAngle)) &&
            (CustomPhysics.IsVisibilityBlocked(ourPosition, position, includeSmokeAsMask: includeSmokeAsMask) == false))
        {
            xRatio = Mathf.Abs(ourPosition.x - position.x) / (_visionDistanceX + extra);
            yRatio = Mathf.Abs(ourPosition.y - position.y) / (_visionDistanceY);
            return true;
        }

        xRatio = 0f;
        yRatio = 0f;
        return false;
    }

    // protected virtual void UpdateEntityRelationshipsVisibility() // TODO: DEPRECATED
    // {
    //     List<EntityRelationship> possibleHostiles = this.possibleHostiles;
    //
    //     if (IsUsingCarbomorphine)
    //     {
    //         possibleHostiles.AddRange(DarkOneScript.DarkOneHostiles);
    //     }
    //
    //     UpdateEntityRelationshipsVisibility(possibleHostiles);
    // }

    protected virtual void UpdateEntityRelationshipsVisibility()
    {
        if (_state is State.Dead or State.Unconscious or State.BeingStealthAttacked or State.InCar ||
            _isSmoked)
        {
            foreach (EntityRelationship entityRelationship in Relationships)
            {
                Visibility oldVisibility = entityRelationship.Visibility;

                entityRelationship.SetVisibility(Visibility.False);

                if (Visibility.False != oldVisibility)
                {
                    OnHostileVisibilityChangedEvent?.Invoke(entityRelationship, Visibility.False, oldVisibility);
                    OnHostileVisibilityChangedStaticEvent?.Invoke(this, entityRelationship, Visibility.False,
                        oldVisibility);
                }
            }

            return;
        }

        // Set visibilities

        foreach (EntityRelationship entityRelationship in Relationships)
        {
            Visibility resultVisibility = Visibility.False;

            Vector2 botPosition = Position();
            Vector2 hostilePosition = entityRelationship.HumanoidScript.Position();

            if (entityRelationship.IsActive() == false)
            {
                resultVisibility = Visibility.False;
                entityRelationship.SetVisibility(resultVisibility);
            }
            else if (entityRelationship.ReturnHumanoidType() == HumanoidType.Player)
            {
                if (PlayerScript.Instance.IsDead)
                {
                    entityRelationship.SetViewTowards(ViewTowards.TotallyNeutral);
                }

                if (IsWithinVision(entityRelationship.HumanoidScript, out float xRatio, out float yRatio))
                {
                    if (entityRelationship.Visibility is Visibility.False or Visibility.Hidden &&
                        PlayerScript.Instance.PlayerPositionState is PlayerPositionState.InHideout or PlayerPositionState.InVentilation 
                            or PlayerPositionState.InArea or PlayerPositionState.InGarbageDisposal)
                    {
                        resultVisibility = Visibility.Hidden;
                    }
                    else if (entityRelationship.Visibility is Visibility.False or Visibility.Hidden &&
                             ((PlayerScript.Instance.PlayerPositionState == PlayerPositionState.InCover) &&
                              ((PlayerScript.Instance.PartiallyHiddenType == CoverType.LeftFromObject) && (botPosition.x > hostilePosition.x - 0.3f))))
                    {
                        resultVisibility = Visibility.Hidden;
                    }
                    else if (entityRelationship.Visibility is Visibility.False or Visibility.Hidden &&
                             ((PlayerScript.Instance.PlayerPositionState == PlayerPositionState.InCover) &&
                              ((PlayerScript.Instance.PartiallyHiddenType == CoverType.RightFromObject) && (botPosition.x < hostilePosition.x + 0.3f))))
                    {
                        resultVisibility = Visibility.Hidden;
                    }
                    else
                    {
                        Vector2? supposedPosition = PathFinding.PositionOnLines(hostilePosition);
                        entityRelationship.SetSupposedPosition(supposedPosition ?? hostilePosition);

                        resultVisibility = Visibility.True;

                        bool targetIsToTheLeft = (hostilePosition.x < botPosition.x);

                        if ((xRatio < 0.4f) && (yRatio < 0.4f) && (targetIsToTheLeft == IsFlipped))
                        {
                            resultVisibility = Visibility.AbsoluteTrue;
                        }
                        else if (ArtifactSystem.Instance.IsArtifactEquipped(ArtifactNames.BlackTurtleneck) &&
                                 (xRatio > 0.8f || yRatio > 0.75f))
                        {
                            resultVisibility = Visibility.BorderTrue;
                        }
                        else if (xRatio > 0.9f || yRatio > 0.85f)
                        {
                            resultVisibility = Visibility.BorderTrue;
                        }
                    }
                }

                if (PlayerScript.Instance.FrozenState == FrozenState.AtCCTVCenter && resultVisibility == Visibility.True)
                {
                    PlayerScript.Instance.SetFrozenState(FrozenState.None);
                }

                Visibility oldVisibility = entityRelationship.Visibility;

                entityRelationship.SetVisibility(resultVisibility);

                if (resultVisibility != oldVisibility)
                {
                    OnHostileVisibilityChangedEvent?.Invoke(entityRelationship, resultVisibility, oldVisibility);
                    OnHostileVisibilityChangedStaticEvent?.Invoke(this, entityRelationship, resultVisibility, oldVisibility);
                }
            }
            else
            {
                if (entityRelationship.HumanoidScript.State == State.Dead) //TODO: Should I add .Inactive?
                {
                    entityRelationship.SetViewTowards(ViewTowards.TotallyNeutral);
                }

                if (IsWithinVision(entityRelationship.HumanoidScript, out float xRatio, out float yRatio))
                {
                    entityRelationship.SetSupposedPosition(hostilePosition);

                    resultVisibility = Visibility.True;

                    bool targetIsToTheLeft = hostilePosition.x < botPosition.x;

                    if (xRatio < 0.4f && yRatio < 0.4f && targetIsToTheLeft == IsFlipped)
                    {
                        resultVisibility = Visibility.AbsoluteTrue;
                    }
                    else if (xRatio > 0.9f || yRatio > 0.85f)
                    {
                        resultVisibility = Visibility.BorderTrue;
                    }
                }

                Visibility oldVisibility = entityRelationship.Visibility;

                entityRelationship.SetVisibility(resultVisibility);

                if (resultVisibility != oldVisibility)
                {
                    OnHostileVisibilityChangedEvent?.Invoke(entityRelationship, resultVisibility, oldVisibility);
                    OnHostileVisibilityChangedStaticEvent?.Invoke(this, entityRelationship, resultVisibility, oldVisibility);
                }
            }
        }

        // Set hostileTarget

        _hostileTarget = ReturnRelationshipWithTheHighestPriority();

        // Set didSeeDeathsOfTeammates

        if (_doesBelongToGroup)
        {
            foreach (BotScript teammateScript in _group.EnumerateAllBotScripts())
            {
                if (teammateScript._botTag == _botTag) // Not checking itself
                {
                    continue;
                }

                if (teammateScript.State is State.Dead or State.Unconscious) // Register dead teammates
                {
                    if (teammateScript.InHideout)
                    {
                        continue;
                    }

                    if (IsWithinVision(teammateScript, out float xRatio, out _) == false)
                    {
                        continue;
                    }

                    SetDidSeeDeathsOfTeammates(true, teammateScript);
                }
                else if (teammateScript.State is State.Combat or State.GoingToCheck && // Join teammates in combat if itself not in combat
                     _state is not State.Combat and not State.GoingToCheck &&
                     TimeSinceStateEnded(State.GoingToCheck) > 5f)
                {
                    foreach (EntityRelationship teammateEntityRelationship in teammateScript.Relationships)
                    {
                        if (teammateEntityRelationship.GetViewTowards() != ViewTowards.AttackOnSight)
                        {
                            continue;
                        }

                        foreach (EntityRelationship entityRelationship in Relationships)
                        {
                            if (entityRelationship.HumanoidScript ==
                                teammateEntityRelationship.HumanoidScript) // Found the same relationship
                            {
                                if (IsWithinVision(teammateScript, out float xRatio, out _) == false)
                                {
                                    continue;
                                }

                                if (xRatio > 0.8f)
                                {
                                    continue;
                                }

                                entityRelationship.SetViewTowards(ViewTowards.AttackOnSight,
                                    ViewTowardsUpdateRule.ActiveOnly);

                                if (teammateScript.GoingToCheckPosition != Vector2.zero &&
                                    teammateScript.State is State.GoingToCheck)
                                {
                                    SetBotState(State.GoingToCheck, teammateScript.GoingToCheckPosition);
                                }
                                else if (teammateEntityRelationship.IsSeen())
                                {
                                    SetBotState(State.GoingToCheck,
                                        teammateEntityRelationship.HumanoidScript.Position());
                                }
                                else
                                {
                                    SetBotState(State.GoingToCheck, teammateScript.TargetPosition);
                                }
                            }
                        }
                    }
                }
            }
        }
    }

    private EntityRelationship ReturnRelationshipWithTheHighestPriority()
    {
        if (BotRelationships.Count == 0)
        {
            return PlayerRelationship;
        }

        int ViewTowardsToPriority(ViewTowards viewTowards)
        {
            switch (viewTowards)
            {
                case ViewTowards.AttackOnSight:
                    return 4;

                case ViewTowards.NeutralButOnWatch:
                    return 3;

                case ViewTowards.TotallyNeutral:
                    return 2;

                case ViewTowards.Friendly:
                    return 1;

                default:
                    return 0;
            }
        }

        int highestPriority = 0;
        float minDistance = 1000f;
        EntityRelationship result = null;

        foreach (EntityRelationship entityRelationship in Relationships)
        {
            int priority = ViewTowardsToPriority(entityRelationship.GetViewTowards());

            if (entityRelationship.IsSeen())
            {
                priority += 2;
            }
            else if (Time.time - entityRelationship.TimeSeenLast < 20f)
            {
                priority += 1;
            }

            if (entityRelationship.HumanoidScript.State is State.Dead)
            {
                priority = 0;
            }

            if (highestPriority < priority)
            {
                highestPriority = priority;
                minDistance = Vector2.Distance(Position(), entityRelationship.HumanoidScript.Position());
                result = entityRelationship;
            }
            else if (highestPriority == priority)
            {
                float distance = Vector2.Distance(Position(), entityRelationship.HumanoidScript.Position());

                if (distance < minDistance)
                {
                    minDistance = distance;
                    result = entityRelationship;
                }
            }
        }

        return result;
    }

    private List<DoorScript> _doorScriptsNearby = new();
    private Vector2 _lastPositionForDoorsCache;

    private void UpdateDoorInteraction()
    {
        Vector2 currentPosition = Position();

        if ((_lastPositionForDoorsCache - currentPosition).sqrMagnitude > 0.005f ||
            _lastPositionForDoorsCache == Vector2.zero)
        {
            _lastPositionForDoorsCache = currentPosition;
            _doorScriptsNearby.Clear();
            MainScript.Instance.DoorsRTree.SearchNonAlloc(new Envelope(currentPosition.x, currentPosition.y), _doorScriptsNearby);
        }

        if (State is State.Standing or State.PostWatch)
        {
            return;
        }

        foreach (DoorScript doorScript in _doorScriptsNearby)
        {
            Vector2 doorPosition = doorScript.transform.position;

            float xDistance = Mathf.Abs(doorPosition.x - currentPosition.x);
            float yDistance = Mathf.Abs(doorPosition.y - currentPosition.y);

            if (xDistance < doorScript.XDistanceForOpenness * 1.5f && yDistance < 0.5f)
            {
                MoveThroughDoor(doorScript);
            }
        }
    }

    private DoorScript _doorScriptToLock;
    private bool _passedThroughDoor;
    private bool _startedClosingDoor;
    private float _previousXDistanceToDoor;
    private float _distanceToOpenAndCloseDoor = 0.6f;

    private void MoveThroughDoor(DoorScript doorScript)
    {
        bool doorIsToTheRight = doorScript.transform.position.x > transform.position.x;

        // Should have into to move into it
        if (State is State.Standing or State.PostWatch)
        {
            return;
        }

        if ((doorScript.DoorState is DoorState.Locked || doorScript.IsBlockedByObject) &&
            (doorIsToTheRight && Movement.Right == false || doorIsToTheRight == false && Movement.Left == false))
        {
            return;
        }
        //

        if (doorScript.IsBlockedByObject)
        {
            if (doorIsToTheRight && doorScript.TeleporterAndDoorBlockingRight != null)
            {
                OnEncounteredBlockedDoor(doorScript);
                return;
            }

            if (doorIsToTheRight == false && doorScript.TeleporterAndDoorBlockingLeft != null)
            {
                OnEncounteredBlockedDoor(doorScript);
                return;
            }
        }

        if (doorScript.DoorState is DoorState.Locked)
        {
            if (doorScript.LockType is LockType.CanBeUnlockedFromLeft && doorIsToTheRight && Movement.Right)
            {
                doorScript.SetDoorState(DoorState.Closed);
                doorScript.OnBotMovingThrough(this);
                return;
            }

            if (doorScript.LockType is LockType.CanBeUnlockedFromRight && doorIsToTheRight == false && Movement.Left)
            {
                doorScript.SetDoorState(DoorState.Closed);
                doorScript.OnBotMovingThrough(this);
                return;
            }

            if (doorScript.DoorKeyToOpen != null) // If requires key
            {
                // Check if moving towards door

                if (doorIsToTheRight && Movement.Right == false || doorIsToTheRight == false && Movement.Left == false)
                {
                    return;
                }

                //

                if (_botInventoryScript.HasDoorKey(doorScript.DoorKeyToOpen))
                {
                    if (_doorScriptToLock != doorScript)
                    {
                        _doorScriptToLock = doorScript;
                        _passedThroughDoor = false;
                        _startedClosingDoor = false;
                    }

                    float distanceToDoor = Mathf.Abs(transform.position.x - doorScript.transform.position.x);

                    if (_passedThroughDoor == false)
                    {
                        if (distanceToDoor < _distanceToOpenAndCloseDoor && _previousXDistanceToDoor >= _distanceToOpenAndCloseDoor)
                        {
                            doorScript.UnlockWithKey(this);
                            AddTemporaryActionFirst(new Action(ActionState.Standing, new Vector2(), 1f, actionName: "door_unlocked",
                                isProtected: false));
                        }
                    }

                    _previousXDistanceToDoor = distanceToDoor;
                }
                else
                {
                    OnEncounteredBlockedDoor(doorScript);
                    return;
                }
            }
            else
            {
                OnEncounteredBlockedDoor(doorScript);
                return;
            }
        }

        if (_doorScriptToLock == doorScript)
        {
            float distanceToDoor = Mathf.Abs(transform.position.x - doorScript.transform.position.x);

            if (distanceToDoor < 0.1f)
            {
                _passedThroughDoor = true;
            }
        }

        if (_doorScriptToLock == doorScript && _passedThroughDoor && _startedClosingDoor == false)
        {
            float distanceToDoor = Mathf.Abs(transform.position.x - doorScript.transform.position.x);

            if (distanceToDoor > _distanceToOpenAndCloseDoor && _previousXDistanceToDoor <= _distanceToOpenAndCloseDoor)
            {
                if (_forgetsToCloseDoorsAndTeleporters)
                {
                    doorScript.OnBotMovingThrough(this);
                    return;
                }

                doorScript.GetClosed();
                _startedClosingDoor = true;
                Direction direction = doorIsToTheRight ? Direction.Right : Direction.Left;
                AddTemporaryActionFirst(new Action(ActionState.Standing, new Vector2(), timeForExecution: 1f,
                    direction: direction, actionName: "door_locked", isProtected: false));
            }

            _previousXDistanceToDoor = distanceToDoor;
        }

        doorScript.OnBotMovingThrough(this);
    }

    protected virtual void OnEncounteredBlockedDoor(DoorScript doorScript)
    {
        OnEncounteredBlockedDoorEvent?.Invoke(doorScript);

        if (GetCurrentAnyActionName() == "walking_to_standing_point_base_action" ||
            GetCurrentAnyActionName() == "walking_to_sleeping_point_base_action" ||
            IsExecutingBaseAction()) // Probably can't go to base action, so just wander about
        {
            WipeAllTemporaryActions(); // Just to be sure
            AddTemporaryActionLast(new Action(ActionState.Standing, Position(), timeForExecution: 5f));

            List<Vector2> wanderOffPositions = MainScript.Instance.PathFinding.GetPositionsAway(Position(),
                maxDistance: Random.Range(7f, 10f), minDistance: 5f, botScript: this,
                checkForPathsBeingBlocked: true);
            Vector2 randomWanderOffPosition = wanderOffPositions[Random.Range(0, wanderOffPositions.Count)];
            AddTemporaryActionLast(new Action(ActionState.Walking, randomWanderOffPosition));
            AddTemporaryActionLast(new Action(ActionState.Standing, randomWanderOffPosition, timeForExecution: 10f));
        }
        else // Probably can't finish some command
        {
            WipeTemporaryActions();
            AddTemporaryActionLast(new Action(ActionState.Standing, Position(), timeForExecution: 3f,
                actionName: "return_to_base_action"));
        }
    }

    public void OfficerRequestTrySend(BotScript rootScript, Vector2 position, EntityRelationship hostileTarget, int numberNeeded) //TODO // don't remember what this is //Is this combatGroup?
    {
        if (rootScript.DoesBelongToGroup == false)
        {
            Debug.Log("OfficerRequestTrySend() - rootScript does not belong to a group");
            return;
        }

        Group group = rootScript.Group;

        if (group.LeaderScript == null)
        {
            return;
        }
        else
        {
            if (group.LeaderScript.State is State.Dead or State.Unconscious)
            {
                return;
            }
        }

        List<BotScript> closestBotScripts = group.GetClosestKBotScripts(position, numberNeeded, getOnlyActiveOnes: true,
            exceptionBotScripts: new List<BotScript>(new [] { rootScript }));

        foreach (BotScript scriptToSend in closestBotScripts)
        {
            if (scriptToSend._state != State.Combat && scriptToSend._state != State.GoingToCheck)
            {
                scriptToSend.SetBotState(State.GoingToCheck, position); // was .SetBotState(BotState.GoingToCheck, hostileTarget.supposedPoint);
                scriptToSend._hostileTarget = hostileTarget;
            }
        }
    }

    //Combat

    protected abstract void CombatAI();

    //

    protected virtual void PerformSmoked()
    {
        Movement = new Movement(MovementDirection.None);
    }

    protected virtual void PerformStunned()
    {
        Movement = new Movement(MovementDirection.None);
    }

    protected override void OnSetStunned(bool isStunned, bool oldIsStunned)
    {
        base.OnSetStunned(isStunned, oldIsStunned);

        if (isStunned == false)
        {
            //StartPost(Position(), 10f); //TODO: Check if correct
        }
    }

    private void PerformBeingStealthAttacked()
    {
        if (_wasBeingStealthAttackedThePreviousFrame)
        {
            Movement = new Movement(MovementDirection.None);
            _wasBeingStealthAttackedThePreviousFrame = false;
        }
        else
        {
            WipeTemporaryActions();
            AddTemporaryActionLast(new Action(ActionState.Standing, Position(), 1f, ReturnDirection(), isProtected:false));
            AddTemporaryActionLast(new Action(ActionState.Standing, Position(), 0.5f, UsefulFunctions.ReverseIsFlipped(ReturnDirection()), isProtected:false));
        }
    }

    protected CoverScript ReturnFoundCover()
    {
        CoverScript resultCoverScript = null;

        float maxX = 0f;
        float minX = 0f;

        Vector2 playerPosition = PlayerScript.Instance.Position();

        if (IsFlipped == false)
        {
            maxX = playerPosition.x - 1f;
            minX = playerPosition.x - VariablesSystem.Instance.Variables.visionForOtherBotsDistanceX + 2f;
        }
        else
        {
            minX = playerPosition.x + 1f;
            maxX = playerPosition.x + VariablesSystem.Instance.Variables.visionForOtherBotsDistanceX - 2f;
        }

        List<CoverScript> availableCovers = new List<CoverScript>();

        foreach (CoverScript coverScript in MainScript.Instance.CoverScripts)
        {
            if (coverScript.IsBeingUsed() == false)
            {
                if ((coverScript.CoverType == CoverType.LeftFromObject) &&
                    (playerPosition.x > coverScript.transform.position.x + 0.5f))
                {
                    availableCovers.Add(coverScript);
                }
                else if ((coverScript.CoverType == CoverType.RightFromObject) &&
                    (playerPosition.x < coverScript.transform.position.x - 0.5f))
                {
                    availableCovers.Add(coverScript);
                }
            }
        }

        foreach (CoverScript coverScript in availableCovers)
        {
            Vector2 coverPosition = coverScript.transform.position;

            Path path = MainScript.Instance.PathFinding.FindPath(playerPosition, coverPosition);
            bool isOnTheSameLevel = true;
            int pathPointsCount = 0;

            if (!(path is null))
            {
                if (path.Points.Count > 1)
                {
                    for (int i = 0; i < path.Points.Count - 1; i++)
                    {
                        bool leftIsNotNull = false;
                        bool rightIsNotNull = false;

                        if (!(path.Points[i].leftPoint is null))
                        {
                            leftIsNotNull = true;
                        }

                        if (!(path.Points[i].rightPoint is null))
                        {
                            rightIsNotNull = true;
                        }

                        if ((leftIsNotNull) && (rightIsNotNull))
                        {
                            if (!((path.Points[i].leftPoint.pointTag == path.Points[i + 1].pointTag) || (path.Points[i].rightPoint.pointTag == path.Points[i + 1].pointTag)))
                            {
                                isOnTheSameLevel = false;
                            }
                        }
                        else if (leftIsNotNull)
                        {
                            if (!(path.Points[i].leftPoint.pointTag == path.Points[i + 1].pointTag))
                            {
                                isOnTheSameLevel = false;
                            }
                        }
                        else if (rightIsNotNull)
                        {
                            if (!(path.Points[i].rightPoint.pointTag == path.Points[i + 1].pointTag))
                            {
                                isOnTheSameLevel = false;
                            }
                        }
                        else
                        {
                            isOnTheSameLevel = false;
                        }
                    }
                }
            }

            if (path is null)
            {
                pathPointsCount = 0;
            }
            else
            {
                pathPointsCount = path.Points.Count;
            }

            //

            if ((coverPosition.x < maxX) && (coverPosition.x > minX) &&
                (coverPosition.y - Transform.position.y < 1f) && (coverPosition.y - Transform.position.y > -1f)
                && (isOnTheSameLevel || (pathPointsCount < 3)))
            {
                resultCoverScript = coverScript;
                break;
            }
        }

        return resultCoverScript;
    }

    protected float ReturnDistanceToTeammateInFront(Vector2 targetPosition)
    {
        if (IsHostileTargetNull())
        {
            return 0f;
        }

        if (DoesBelongToGroup == false)
        {
            return 0f;
        }

        Path pathToTarget = PathFinding.Instance.FindPath(Position(), targetPosition);

        if (pathToTarget == null)
        {
            Debug.Log("pathToHostileTarget - error - is null");
            return 0f;
        }

        List<BotScript> teammateScriptsThatCanBeInFront = new List<BotScript>();

        foreach (BotScript teammateScript in _group.EnumerateAllBotScripts(getOnlyActiveOnes: true))
        {
            for (int j = 0; j < pathToTarget.Points.Count; j++)
            {
                if (pathToTarget.Points[j].IsInside(teammateScript.Position())
                    && teammateScript._botTag != _botTag)
                {
                    teammateScriptsThatCanBeInFront.Add(teammateScript);
                }
            }
        }

        List<float> distancesToTargetForTeammates = new List<float>();

        for (int i = 0; i < teammateScriptsThatCanBeInFront.Count; i++)
        {
            BotScript otherBotScript = teammateScriptsThatCanBeInFront[i];
            distancesToTargetForTeammates.Add(PathFinding.DistanceOnPointsBetween(otherBotScript.Position(), targetPosition));
        }

        float distanceForThisBot = PathFinding.DistanceOnPointsBetween(Position(), targetPosition);

        float minDifference = 1000f;

        for (int i = 0; i < distancesToTargetForTeammates.Count; i++)
        {
            if (distancesToTargetForTeammates[i] < distanceForThisBot)
            {
                float difference = distanceForThisBot - distancesToTargetForTeammates[i];

                if (difference < minDifference)
                {
                    minDifference = difference;
                }
            }
        }

        if (Mathf.Approximately(minDifference, 1000f))
        {
            return 0f;
        }

        return minDifference;
    }

    //General

    public void ConversationAI()
    {
        if (_isSmoked)
        {
            PerformSmoked();
            return;
        }

        if (_state == State.BeingStealthAttacked)
        {
            PerformBeingStealthAttacked();
            return;
        }

        if (_actions.Count > 0) // Set state to Custom, so that custom animations can be played
        {
            if (_currentActionNumber == -1)
            {
                Action currentAction = GetCurrentAction();

                if (currentAction.ActionState == ActionState.Custom && currentAction.GetActsAsCustomActionState() == ActionState.Standing)
                {
                    UseAction(currentAction, 0);
                    return;
                }
            }
        }

        UpdateHostileDecisions();
    }

    private void BotAI()
    {
        if (_isSmoked)
        {
            PerformSmoked();
            return;
        }

        if (_state == State.BeingStealthAttacked)
        {
            PerformBeingStealthAttacked();
            return;
        }

        if (IsStunned)
        {
            PerformStunned();
            return;
        }

        if (_state == State.Fleeing && TimeCurrentStateLasted() < 3f) // Just flee for 3 seconds without any other actions
        {
            PerformFleeing();
            return;
        }

        if (_dialogueableNpcScript.InDialogue && (DialogueSystem.Instance.CustomScriptingEnabled == false))
        {
            BasicInDialogueAI();
            return;
        }

        UpdateActions();

        if (_state is State.PostPatroling or State.PostWatch)
        {
            timeSinceStartedPost += UnbiasedDeltaTime;
        }
        else
        {
            timeSinceStartedPost = 0f;
        }

        if (timeSinceStartedPost > timeToPost)
        {
            ReturnToBaseAction();
        }

        UpdateHostileDecisions();

        if (_dialogueableNpcScript.InDialogue)
        {
            InDialogueAI();
        }

        PerformCurrentState();

        if (hasFired)
        {
            MainScript.Instance.HumanoidHasFired(this); //TODO //move
            hasFired = false;
        }

        //If stares at bot then bot goes to active

        if (IsHostileTargetNull() == false)
        {
            float distanceFromPlayerToBot = Vector2.Distance(PlayerScript.Instance.Position(), Position());

            if ((_hostileTarget.GetViewTowards() == ViewTowards.NeutralButOnWatch) && _hostileTarget.IsSeen() &&
                (distanceFromPlayerToBot < 1f) &&
                ((IsFlipped != PlayerScript.Instance.IsFlipped) || (distanceFromPlayerToBot < 0.2f)))
            {
                timeSincePlayerStartedStaringAtNeutralBot += UnbiasedDeltaTime;
            }
            else
            {
                if (timeSincePlayerStartedStaringAtNeutralBot <= 0f)
                {
                    timeSincePlayerStartedStaringAtNeutralBot = 0f;
                }

                timeSincePlayerStartedStaringAtNeutralBot -= 2 * UnbiasedDeltaTime;
            }
        }

        //If has a line to say

        if (((lineToSayAfterListeningToLine is null) == false) && canSayTheLine && (timeToWaitToSayLine <= 0f))
        {
            // if (lineToSayAfterListeningToLine.TextData.ENG != "") // Super weird. Commented out for now. I don't remember why I did this.
            
            _dialogueableNpcScript.SayLinesWrapper(lineToSayAfterListeningToLine);

            lineToSayAfterListeningToLine = null;
            canSayTheLine = false;
        }
    }

    protected virtual void UpdateHostileDecisions()
    {
        if (IsHostileTargetNull())
        {
            return;
        }

        if (State is State.Inactive or State.Sleeping or State.Unconscious or State.BeingStealthAttacked)
        {
            return;
        }

        if (_state == State.Combat) // TODO: Do I need this now?
        {
            if (_hostileTarget.ReturnHumanoidType() == HumanoidType.Player)
            {
                if (PlayerScript.Instance.IsDead)
                {
                    SetState(State.Standing);
                    _awarenessPoints = 0f;
                }
            }
            else if (_hostileTarget.ReturnHumanoidType() == HumanoidType.Bot)
            {
                if (_hostileTarget.HumanoidScript.GetComponent<BotScript>().State is State.Dead or State.Unconscious)
                {
                    SetState(State.Standing);Debug.Log("RETURNTING TO BASE");
                    _awarenessPoints = 0f;
                }
            }
        }

        if (_hostileTarget.GetViewTowards() == ViewTowards.AttackOnSight)
        {
            AttackOnSightVisionDecisions();
        }
        else if (_hostileTarget.GetViewTowards() == ViewTowards.NeutralButOnWatch)
        {
            NeutralButOnWatchVisionDecisions();
        }

        if (HostileTarget.ReturnHumanoidType() == HumanoidType.Player &&
            HostileTarget.GetViewTowards() is ViewTowards.TotallyNeutral or ViewTowards.NeutralButOnWatch)
        {
            if (PlayerScript.Instance.IsTransportingHumanoid)
            {
                OnSeesPlayerTransportingBodyEvent?.Invoke(this);
            }
        }
    }

    protected virtual void PerformCurrentState()
    {
        if (_state == State.AtCCTVComputer)
        {
            PerformAtCCTV();
        }
        else if (_state == State.GoingToCheck)
        {
            isCrouching = false;
            PerformGoingToCheck();
        }
        else if (_state == State.Standing)
        {
            PerformStanding();
        }
        else if (_state is State.Walking or State.Running)
        {
            PerformBasicMovingStates();
        }
        else if (_state == State.MovingBasedOnPlayer)
        {
            PerformMovingBasedOnPlayer();
        }
        else if (_state == State.Custom)
        {
            PerformCustom();
        }
        else if (_state == State.Combat)
        {
            CombatAI();
        }
        else if (_state == State.Fleeing)
        {
            PerformFleeing();
        }
    }

    private void RaiseAwarenessBecauseHostileVisible(EntityRelationship entityRelationship, float multipler = 1f)
    {
        bool inFrontOfTheBot = false;

        if (IsFlipped == false && entityRelationship.HumanoidScript.Position().x > Transform.position.x)
        {
            inFrontOfTheBot = true;
        }
        else if (IsFlipped && entityRelationship.HumanoidScript.Position().x < Transform.position.x)
        {
            inFrontOfTheBot = true;
        }

        float distanceToHostileObject = Vector2.Distance(entityRelationship.HumanoidScript.Position(), Transform.position);

        float visionAwarenessGrowth = VariablesSystem.Instance.Variables.visionAwarenessGrowth.ReturnValue();

        if (_hostileTarget.ReturnHumanoidType() == HumanoidType.Player && PlayerScript.Instance.MovementType == MovementType.Crouching)
        {
            visionAwarenessGrowth = VariablesSystem.Instance.Variables.visionAwarenessGrowthIfCrouching.ReturnValue();
        }

        if (_hostileTarget == null)
        {
            Debug.LogError("Raising awareness bc hostile is visible, but hostileTarget is null?");
            return;
        }

        // Based on is inside light
        if (_hostileTarget.HumanoidScript.IsInsideLight == IsInsideLight.Yes)
        {
            multipler *= 1.1f;
        }
        else if (_hostileTarget.HumanoidScript.IsInsideLight == IsInsideLight.Close)
        {
            multipler += 0.9f;
        }
        else
        {
            multipler *= 0.7f;
        }

        // Based on if Crouching
        if (_hostileTarget.HumanoidScript.MovementType == MovementType.Crouching)
        {
            multipler *= 0.8f;
        }

        // Based on if Player and is BlackTurtleneck equipped
        if (_hostileTarget.ReturnHumanoidType() == HumanoidType.Player)
        {
            if (ArtifactSystem.Instance.IsArtifactEquipped(ArtifactNames.BlackTurtleneck))
            {
                if (_hostileTarget.HumanoidScript.IsInsideLight == IsInsideLight.Yes)
                {
                    multipler *= 0.8f;
                }
                else if (_hostileTarget.Visibility == Visibility.BorderTrue)
                {
                    multipler *= 0.0f;  // Ignore for border true visibility
                }
                else
                {
                    multipler *= 0.5f;
                }
            }
        }

        if (_hostileTarget.Visibility == Visibility.AbsoluteTrue)
        {
            NewBehaviourBasedOnHostile();
        }
        else if (_hostileTarget.Visibility == Visibility.BorderTrue)
        {
            RaiseAwareness(visionAwarenessGrowth * UnbiasedDeltaTime * multipler, _hostileTarget.SupposedPosition, DisturbanceReason.EnemyInSight);
        }
        else
        {
            if (distanceToHostileObject < 2f && inFrontOfTheBot)
            {
                RaiseAwareness(visionAwarenessGrowth * UnbiasedDeltaTime * 2.5f * multipler, _hostileTarget.SupposedPosition, DisturbanceReason.EnemyInSight);
            }
            else if (distanceToHostileObject < 5f && inFrontOfTheBot)
            {
                RaiseAwareness(visionAwarenessGrowth * UnbiasedDeltaTime * 2f * multipler, _hostileTarget.SupposedPosition, DisturbanceReason.EnemyInSight);
            }
            else if (inFrontOfTheBot)
            {
                RaiseAwareness(visionAwarenessGrowth * UnbiasedDeltaTime * 1.5f * multipler, _hostileTarget.SupposedPosition, DisturbanceReason.EnemyInSight);
            }
            else
            {
                RaiseAwareness(visionAwarenessGrowth * UnbiasedDeltaTime * multipler, _hostileTarget.SupposedPosition, DisturbanceReason.EnemyInSight);
            }
        }

        if (_state == State.GoingToCheck && distanceToHostileObject < 7f)
        {
            SetState(State.Combat);
        }
    }

    public virtual void AttackOnSightVisionDecisions()
    {
        if (IsHostileTargetNull())
        {
            return;
        }

        if (_hostileTarget.IsSeen() && _hostileTarget.IsActive())
        {
            RaiseAwarenessBecauseHostileVisible(_hostileTarget);
        }
    }

    public void NeutralButOnWatchVisionDecisions()
    {
        if (IsHostileTargetNull())
        {
            return;
        }

        if (didSeeDeathsOfTeammates)
        {
            foreach (EntityRelationship entityRelationship in Relationships)
            {
                entityRelationship.SetViewTowards(ViewTowards.AttackOnSight, ViewTowardsUpdateRule.ActiveOnly);
            }
        }

        if (_hostileTarget.ReturnHumanoidType() == HumanoidType.Player)
        {
            if (_hostileTarget.IsSeen() && _hostileTarget.IsActive())
            {
                if ((PlayerScript.Instance.PlayerPositionState == PlayerPositionState.InVentilation) && (PlayerScript.Instance.PrePlayerPositionStateForAI != PlayerPositionState.InVentilation))
                {
                    NewBehaviourBasedOnHostile();
                    SetDisturbanceReason(DisturbanceReason.InappropriateBehaviour);
                }

                if ((PlayerScript.Instance.PlayerPositionState == PlayerPositionState.InHideout) && (PlayerScript.Instance.PrePlayerPositionStateForAI != PlayerPositionState.InHideout))
                {
                    NewBehaviourBasedOnHostile();
                    SetDisturbanceReason(DisturbanceReason.InappropriateBehaviour);
                }

                if (WeaponsSystem.Instance.CurrentWeapon != null && WeaponsSystem.Instance.CurrentWeapon.WeaponName != "No Weapon" &&
                    WeaponsSystem.Instance.CurrentWeapon.WeaponName != "Walkie Talkie" &&
                    WeaponsSystem.Instance.CurrentWeapon.WeaponName.Contains("Bottle") == false)
                {
                    RaiseAwarenessBecauseHostileVisible(_hostileTarget, multipler: 0.5f);
                }

                //Если видит другого бота и ГГ в бою
                foreach (BotScript otherBotScript in BotScript.ActiveBotScripts)
                {
                    if (otherBotScript._botTag == _botTag)
                    {
                        continue;
                    }

                    if ((CustomPhysics.ShouldSeeThePoint(this, otherBotScript.Position(), false, false,
                            VariablesSystem.Instance.Variables.visionForOtherBotsDistanceX, VariablesSystem.Instance.Variables.visionForOtherBotsDistanceY)) &&
                            _hostileTarget.IsSeen() && (otherBotScript.State == State.Combat))
                    {
                        SetState(State.Combat);
                    }
                }

                if (timeSincePlayerStartedStaringAtNeutralBot > 3f)
                {
                    //Play Line
                }

                if (timeSincePlayerStartedStaringAtNeutralBot > 5f)
                {
                    RaiseAwareness(20f * UnbiasedDeltaTime, _hostileTarget.SupposedPosition, DisturbanceReason.StaresTooMuch);
                }
            }
        }
    }

    private void PerformAtCCTV()
    {
        if (DoesBelongToGroup == false)
        {
            Debug.Log("PerformAtCCTV() - does not belong to a group");
            return;
        }

        //

        if (Vector2.Distance(Position(), _targetPosition) > 1f)
        {
            for (int i = 0; i < MainScript.Instance.CCTVCenterScripts.Count; i++)
            {
                if (MainScript.Instance.CCTVCenterScripts[i].GetComponent<CCTVCenterScript>().computerCameraTag == _cctvComputerTag)
                {
                    SetMovementTowards(_targetPosition);
                    return;
                }
            }
        }

        if (_group.DoesUseCctvByDefault == false && _group.IsAlarmed == false)
        {
            return;
        }

        // Variable management

        timeSinceLastCCTVAwarenessRise += UnbiasedDeltaTime;

        // Finding a computer that is near the bot

        CCTVCenterScript nearestCCTVCenterScript = null;

        for (int i = 0; i < MainScript.Instance.CCTVCenterScripts.Count; i++)
        {
            CCTVCenterScript CCTVCenterScript = MainScript.Instance.CCTVCenterScripts[i].GetComponent<CCTVCenterScript>();

            if (Vector2.Distance(Transform.position, MainScript.Instance.CCTVCenterScripts[i].transform.position) < 3f)
            {
                _cctvComputerTag = CCTVCenterScript.computerCameraTag;
                nearestCCTVCenterScript = CCTVCenterScript;
            }
        }

        if (nearestCCTVCenterScript == null)
        {
            Debug.Log("fatalError = PerformAIAtCCTV() - not moving and no CCTV around");
            return;
        }

        // Finding closedCurcuitCameraScripts that are connected to a chosen computer and not broken

        List<ClosedCurcuitCameraScript> closedCurcuitCameraScripts = nearestCCTVCenterScript.ReturnNotBrokenClosedCurcuitCameraScripts();

        nearestCCTVCenterScript.SetIsBeingUsed();

        // Setting awareness using the chosen cameras

        foreach (EntityRelationship entityRelationship in Relationships)
        {
            Visibility visibility = Visibility.False;
            ClosedCurcuitCameraScript activeClosedCurcuitCameraScript = null;

            for (int j = 0; j < closedCurcuitCameraScripts.Count; j++)
            {
                ClosedCurcuitCameraScript closedCurcuitCameraScript = closedCurcuitCameraScripts[j];
                Vector2 playerPosition = PlayerScript.Instance.Position();

                if ((playerPosition.x < closedCurcuitCameraScript.maxX.transform.position.x) &&
                    (playerPosition.x > closedCurcuitCameraScript.minX.transform.position.x) &&
                    (playerPosition.y < closedCurcuitCameraScript.maxY.transform.position.y) &&
                    (playerPosition.y > closedCurcuitCameraScript.minY.transform.position.y))
                {
                    if (PlayerScript.Instance.PlayerPositionState is PlayerPositionState.InHideout or PlayerPositionState.InVentilation or PlayerPositionState.InArea)
                    {
                        visibility = Visibility.False;
                    }
                    else if (((PlayerScript.Instance.PlayerPositionState == PlayerPositionState.InCover) &&
                        ((PlayerScript.Instance.PartiallyHiddenType == CoverType.LeftFromObject) && (closedCurcuitCameraScripts[j].transform.position.x > playerPosition.x - 0.3f))))
                    {
                        visibility = Visibility.False;
                    }
                    else if (((PlayerScript.Instance.PlayerPositionState == PlayerPositionState.InCover) &&
                        ((PlayerScript.Instance.PartiallyHiddenType == CoverType.RightFromObject) && (closedCurcuitCameraScripts[j].transform.position.x < playerPosition.x + 0.3f))))
                    {
                        visibility = Visibility.False;
                    }
                    else
                    {
                        visibility = Visibility.True;
                        activeClosedCurcuitCameraScript = closedCurcuitCameraScript;
                    }
                }
            }

            float alarmMultiplier = 1f;
            float playerMultiplier = 20f;

            if (entityRelationship.ReturnHumanoidType() == HumanoidType.Player)
            {
                if (PlayerScript.Instance.MovementType == MovementType.Crouching)
                {
                    playerMultiplier = 10f;
                }
                else if (PlayerScript.Instance.MovementType == MovementType.Running)
                {
                    playerMultiplier = 50f;
                }
            }

            if (_group.IsAlarmed)
            {
                alarmMultiplier = 2f;
            }

            if (visibility == Visibility.True)
            {
                cctvAwareness += UnbiasedDeltaTime * playerMultiplier * alarmMultiplier;
            }

            //Actions based on the awareness

            if ((cctvAwareness >= 60f) && (timeSinceLastCCTVAwarenessRise > 5f))
            {
                for (int j = 0; j < closedCurcuitCameraScripts.Count; j++)
                {
                    ClosedCurcuitCameraScript closedCurcuitCameraScript = closedCurcuitCameraScripts[j];

                    if (closedCurcuitCameraScript.cameraMode != CameraMode.Broken)
                    {
                        if (activeClosedCurcuitCameraScript)
                        {
                            if (activeClosedCurcuitCameraScript.cameraTag == closedCurcuitCameraScript.cameraTag)
                            {
                                activeClosedCurcuitCameraScript.cameraMode = CameraMode.Red;
                            }
                            else
                            {
                                closedCurcuitCameraScript.cameraMode = CameraMode.Green;
                            }
                        }
                        else
                        {
                            closedCurcuitCameraScript.cameraMode = CameraMode.Green;
                        }
                    }
                }

                for (int j = 0; j < MainScript.Instance.BotScripts.Count; j++)
                {
                    BotScript botScript = MainScript.Instance.BotScripts[j].GetComponent<BotScript>();

                    if (botScript.IsLeaderOfGroup() && botScript.State is not State.Dead and not State.Unconscious)
                    {
                        entityRelationship.SetVisibility(Visibility.False);

                        Vector2? playerPositionOnLines = PathFinding.PositionOnLines(PlayerScript.Instance.Position());

                        if (playerPositionOnLines.HasValue == false)
                        {
                            Debug.Log("fatalError = PerformAIAtCCTV() - playerPositionOnLines is null");
                            return;
                        }

                        if (_group.IsAlarmed == false)
                        {
                            OfficerRequestTrySend(this, playerPositionOnLines.Value, entityRelationship, 1);
                        }
                        else
                        {
                            OfficerRequestTrySend(this, playerPositionOnLines.Value, entityRelationship, 3);
                        }
                    }
                }

                cctvAwareness = 60f;
                timeSinceLastCCTVAwarenessRise = 0f;
            }
        }
    }

    private void PerformStanding()
    {
        if (TemporaryActions.Count > 0 && TemporaryActions[0].TargetPosition == new Vector2())
        {
            Movement = new Movement(MovementDirection.None);
            SetIsFlippedAccordingToCurrentAction();
            _targetPosition = Position();
        }
        else if (_targetPosition == new Vector2())
        {
            if (TemporaryActions.Count > 0)
            {
                Movement = new Movement(MovementDirection.None);
                SetIsFlippedAccordingToCurrentAction();
                _targetPosition = Position();
            }
            else
            {
                _targetPosition = _basePosition;
            }
        }
        else if (Vector2.Distance(Position(), _targetPosition) < 0.2f)
        {
            Movement = new Movement(MovementDirection.None);

            Action currentAction = GetCurrentAction();

            if (HostileTarget != null && HostileTarget.GetViewTowards() == ViewTowards.NeutralButOnWatch &&
                HostileTarget.IsSeen() && currentAction != null && currentAction.Direction == Direction.DontCare)
            {
                SetIsFlipped(HostileTarget.SupposedPosition.x < Position().x);
                return;
            }

            SetIsFlippedAccordingToCurrentAction();
        }
        else
        {
            string actionName = "walking_to_standing_point";

            if (IsExecutingBaseAction())
            {
                actionName += "_base_action";
            }

            AddTemporaryActionFirst(new Action(ActionState.Walking, _targetPosition, 0f, Direction.DontCare, actionName, false));
        }
    }

    private void SetIsFlippedAccordingToCurrentAction()
    {
        Action action = null;

        if (TemporaryActions.Count > 0)
        {
            action = TemporaryActions[0];
        }
        else if (_actions.Count > 0)
        {
            action = _actions[_currentActionNumber];
        }

        if (action != null && action.Direction != Direction.DontCare &&
           (action.ActionState.ToState() is State.Standing or State.Sleeping ||
            action.GetActsAsCustomActionState().ToState() == State.Standing))
        {
            SetIsFlipped(action.Direction == Direction.Left);
        }
    }

    private void PerformBasicMovingStates()
    {
        if (_targetPosition == new Vector2())
        {
            Movement = new Movement(MovementDirection.None);
            return;
        }

        isCrouching = false;

        Vector2? positionOnLines = PathFinding.PositionOnLines(Position());
        Vector2? targetPositionOnLines = PathFinding.PositionOnLines(_targetPosition);

        float distanceToTargetPositionOnLines = 0f;

        if (positionOnLines.HasValue && targetPositionOnLines.HasValue)
        {
            distanceToTargetPositionOnLines = Vector2.Distance(positionOnLines.Value, targetPositionOnLines.Value);
        }
        else
        {
            Debug.LogWarning("PerformBasicMovingStates() - positionOnLines or targetPositionOnLines is null for " + gameObject.name + 
                             " - Position(): " + Position() + " - _targetPosition: " + _targetPosition);
        }

        if (TemporaryActions.Count > 0)
        {
            if (TemporaryActions[0].TimeForExecution == 0f && TemporaryActions[0].ActionState.IsBasicMovingState())
            {
                if (distanceToTargetPositionOnLines < 0.1f)
                {
                    NextTemporaryAction();
                }
            }
        }
        else if (_actions.Count > 0)
        {
            if (_actions[_currentActionNumber].TimeForExecution == 0f && _actions[_currentActionNumber].ActionState.IsBasicMovingState())
            {
                if (distanceToTargetPositionOnLines < 0.1f)
                {
                    NextAction();
                }
            }
        }
        else
        {
            if (distanceToTargetPositionOnLines < 0.1f)
            {
                Debug.Log("ERROR - ");
                //ReturnToBaseAction(); // Was before SetMovementTowards(targetPosition); // Previously if (distanceToTargetPositionOnLines < 0.1f) above in actions was set to 0.5f
            }
        }

        SetMovementTowards(_targetPosition);
    }

    private void PerformMovingBasedOnPlayer()
    {
        if (_targetPosition == new Vector2())
        {
            Movement = new Movement(MovementDirection.None);
            return;
        }

        isCrouching = false;

        Vector2? playerPositionOnLines = PathFinding.PositionOnLines(PlayerScript.Instance.Position());
        Vector2? targetPositionOnLines = PathFinding.PositionOnLines(_targetPosition);

        float distanceToTargetPosition = 0f;

        if (playerPositionOnLines.HasValue && targetPositionOnLines.HasValue)
        {
            distanceToTargetPosition = Vector2.Distance(playerPositionOnLines.Value, targetPositionOnLines.Value);
        }
        else
        {
            Debug.LogWarning("PerformBasicMovingStates() - playerPositionOnLines or targetPositionOnLines is null for " + gameObject.name + 
                             " - Position(): " + Position() + " - _targetPosition: " + _targetPosition);
        }

        if (TemporaryActions.Count > 0)
        {
            if (TemporaryActions[0].TimeForExecution == 0f && TemporaryActions[0].ActionState == ActionState.MovingBasedOnPlayer)
            {
                if (distanceToTargetPosition < 0.5f)
                {
                    NextTemporaryAction();
                }
            }
        }
        else if (_actions.Count > 0)
        {
            if (_actions[_currentActionNumber].TimeForExecution == 0f && _actions[_currentActionNumber].ActionState == ActionState.MovingBasedOnPlayer)
            {
                if (distanceToTargetPosition < 0.5f)
                {
                    NextAction();
                }
            }
        }

        float distanceToPlayer = Vector2.Distance(Position(), PlayerScript.Instance.Position());
        float yDistance = Mathf.Abs(Position().y - PlayerScript.Instance.Position().y);

        MovementType playerMovementType = PlayerScript.Instance.MovementType;
        float playerSpeed = PlayerScript.Instance.Speed;

        if ((distanceToPlayer < 2f) && (yDistance < 1f)) // If is close to the player, mirror player's movement
        {
            if (Mathf.Abs(PlayerScript.Instance.RigidBody.velocity.x) > 0.4f)
            {
                SetMovementType(playerMovementType);
                _speed = playerSpeed;
            }
            else
            {
                SetMovementType(MovementType.Medium);
                _speed = 3f;
            }
        }
        else
        {
            if (_pathToFollow == null)
            {
                _pathToFollow = MainScript.Instance.PathFinding.FindPath(Position(), _targetPosition);
            }

            if (_pathToFollow == null)
            {
                return;
            }

            if (_pathToFollow.Length < 2f) // If almost near the target, then just reach it?
            {
                SetMovementType(MovementType.Medium);
                _speed = 3f;
            }
            else
            {
                PointScript playerPointScript = PathFinding.Instance.PointScriptFor(PlayerScript.Instance.Position());

                if (playerPointScript == null)
                {
                    return;
                }

                bool wasSet = false;

                for (int i = 1; i < _pathToFollow.Points.Count; i++)
                {
                    if (_pathToFollow.Points[i].pointTag == playerPointScript.pointTag) // Player is somewhere up the path
                    {
                        SetMovementType(MovementType.Running);
                        _speed = 4.5f;
                        wasSet = true;
                    }
                }

                if (wasSet == false)
                {
                    if (_pathToFollow.Points[0].pointTag == playerPointScript.pointTag) //
                    {
                        MovementDirection movementToPlayer = PathFinding.ReturnMovementInsideOnePointArea(
                            _pathToFollow.Points[0], PlayerScript.Instance.Position(), Position());
                        MovementDirection movementToTarget = PathFinding.ReturnMovementInsideOnePointArea(_pathToFollow.Points[0], _targetPosition, Position());

                        if (movementToPlayer == movementToTarget)
                        {
                            SetMovementType(MovementType.Running);
                            _speed = 4.5f;
                        }
                        else
                        {
                            Movement = new Movement(MovementDirection.None);
                            return;
                        }
                    }
                    else if (Vector2.Distance(_targetPosition, PlayerScript.Instance.Position()) < 2f) // Player probably went too far
                    {
                        SetMovementType(MovementType.Medium);
                        _speed = 3f;
                    }
                    else // Player is nowhere near the path
                    {
                        Movement = new Movement(MovementDirection.None);
                        return;
                    }
                }
            }
        }

        SetMovementTowards(_targetPosition);
    }

    private void InDialogueAI()
    {
        if (_state == State.Standing)
        {
            PerformStanding();
        }
        else if (_state == State.Custom)
        {
            PerformCustom();
        }
        else
        {
            Movement = new Movement(MovementDirection.None);
        }

        if (TemporaryActions.Count > 0)
        {
            if (TemporaryActions[0].Direction != Direction.DontCare)
            {
                return;
            }
        }

        if (DialogueSystem.Instance.AutoFlipped)
        {
            if (Vector2.Distance(PlayerScript.Instance.Position(), Position()) > 0.05f)
            {
                SetIsFlipped(Position().x > PlayerScript.Instance.Position().x);
            }
        }
    }

    private void BasicInDialogueAI()
    {
        Movement = new Movement(MovementDirection.None);

        if (DialogueSystem.Instance.AutoFlipped)
        {
            if (Vector2.Distance(PlayerScript.Instance.Position(), Position()) > 0.05f)
            {
                SetIsFlipped(Position().x > PlayerScript.Instance.Position().x);
            }
        }
    }

    protected virtual void PerformCustom() // During State.Custom no animation and movement are getting automatically updated
    {
        Action currentAction = GetCurrentAction();

        if (currentAction == null)
        {
            return;
        }

        switch (currentAction.GetActsAsCustomActionState())
        {
            case ActionState.Standing:
                PerformStanding();
                break;

            case ActionState.Running:
                PerformBasicMovingStates();
                break;

            case ActionState.Walking:
                PerformBasicMovingStates();
                break;

            default:
                break;
        }

        MainScript.Instance.CustomActionIsBeingPerformedByBot(this, GetCurrentBaseActionName());
    }

    private void PerformGoingToCheck()
    {
        if (_goingToCheckPosition == Vector2.zero)
        {
            Debug.Log("EnemyAIGoingToCheck() - serious error - is ordered to go check but no point is set");
            return;
        }

        Vector2 position = Position();

        float distanceToCheck = Vector2.Distance(_goingToCheckPosition, position);
        float distanceToCheckOnLines = _goingToCheckPositionOnLines.HasValue 
            ? Vector2.Distance(_goingToCheckPositionOnLines.Value, position) 
            : float.MaxValue;

        float minDistance = Mathf.Min(distanceToCheck, distanceToCheckOnLines);

        if (minDistance < _goingToCheckTargetDistanceThreshold)
        {
            ReachedGoingToCheckPosition();
            return;
        }

        SetMovementTowards(_goingToCheckPosition);

        if (_pathToFollow == null)
        {
            Debug.Log($"GoingToCheck() - error - either path is null or goingToCheckPoint is (0, 0) for {gameObject.name}\n " +
                      $"GoingToCheckPoint = {_goingToCheckPosition}. Path is null");

            if (!didSeePlayerAsEnemy && !didHearGunshots && !didSeeDeathsOfTeammates)
            {
                ReturnToBaseAction();
            }
            else
            {
                StartPostPatroling(position, false, 10f);
            }

            return;
        }

        if (Movement.Contains(MovementDirection.None) && minDistance >= _goingToCheckTargetDistanceThreshold)
        {
            Debug.LogWarning($"PerformGoingToCheck() - cannot approach goingToCheckPoint. Going to check position: {_goingToCheckPosition}");

            if (minDistance < 1f)
            {
                ReachedGoingToCheckPosition();
            }
            else
            {
                Debug.LogError($"PerformGoingToCheck() - cannot move - the goingToCheckPoint might be out of reach! Going to check position: {_goingToCheckPosition}");
                ReturnToBaseAction();
            }
        }
    }

    private void ReachedGoingToCheckPosition()
    {
        if (IsHostileTargetNull() == false)
        {
            if (_hostileTarget.IsSeen() && _hostileTarget.GetViewTowards() == ViewTowards.AttackOnSight && _hostileTarget.IsActive() == false)
            {
                ReturnToBaseAction();
                return;
            }
        }

        // Works when EnemyAI reached goingToCheckPoint and has to choose next behaviour

        if (didSeePlayerAsEnemy == false && didHearGunshots == false && didSeeDeathsOfTeammates == false)
        {
            if (_disturbanceReason == DisturbanceReason.EnemyInSight)
            {
                StartPost(Position(), 10f);
            }
            else
            {
                WipeTemporaryActions();

                if (_disturbanceReason == DisturbanceReason.BrokenObject)
                {
                    AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(), timeForExecution: 3f,
                        actionName: "Broken_object_check", isProtected: false));
                }
                else if (_disturbanceReason == DisturbanceReason.Runman)
                {
                    AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(), timeForExecution: 3f,
                        actionName: "Runman_ignore_check", isProtected: false));
                }
                else
                {
                    ReturnToBaseAction();
                }
            }
        }
        else if ((didSeePlayerAsEnemy && didHearGunshots == false && didSeeDeathsOfTeammates == false) ||
                 (didSeePlayerAsEnemy == false && didHearGunshots && didSeeDeathsOfTeammates == false))
        {
            StartPost(Position(), 15f);
        }
        else if (didSeeDeathsOfTeammates == false)
        {
            StartPost(Position(), 20f);

            if (_doesBelongToGroup)
            {
                AlarmResult alarmResult = _group.TryAlarm(this, _goingToCheckPosition);
                OnAlarmTriedEvent?.Invoke(alarmResult);
            }
        }
        else
        {
            StartPost(Position(), 30f);

            if (_doesBelongToGroup)
            {
                AlarmResult alarmResult = _group.TryAlarm(this, _goingToCheckPosition);
                OnAlarmTriedEvent?.Invoke(alarmResult);
            }
        }
    }

    protected void StartFleeing(Vector2 pointToRunAwayFrom, HumanoidScript attackerScript = null)
    {
        SetState(State.Fleeing);
        WipeAllTemporaryActions();

        // Find positions away from the point to run away from

        Vector2 position = Position();
        List<Vector2> positionsAway = new List<Vector2>();

        for (float i = 20f; i >= 10f; i -= 5f)
        {
            positionsAway = PathFinding.Instance.GetPositionsAway(position, i, i - 5f);

            string output = "";
            foreach (Vector2 pos in positionsAway)
            {
                output += pos + ", ";
            }
            Debug.Log("StartFleeing() - positionsAway for distance " + i + ": " + output);

            if (positionsAway.Count > 0)
            {
                _targetPosition = positionsAway[0];
                break;
            }
        }

        if (positionsAway.Count == 0)
        {
            Debug.LogError("StartFleeing() - no positions away from the point to run away from found!");
            return;
        }

        // Prefer those positions that are further away from the point

        if (attackerScript != null)
        {
            positionsAway.Sort((a, b) => Vector2.Distance(a, pointToRunAwayFrom).CompareTo(Vector2.Distance(b, pointToRunAwayFrom)));
        }

        _targetPosition = positionsAway[0];

        // If in conversation, exit it

        TryBreakConversation();

        // Register the attacker as the hostile target

        foreach (EntityRelationship entityRelationship in Relationships)
        {
            if (entityRelationship.HumanoidScript == attackerScript)
            {
                entityRelationship.SetViewTowards(ViewTowards.AttackOnSight, ViewTowardsUpdateRule.ActiveOnly);
            }
        }
    }

    private void PerformFleeing()
    {
        if (Vector2.Distance(Position(), _targetPosition) < 0.2f)
        {
            WipeAllTemporaryActions();
            AddTemporaryActionLast(new Action(ActionState.Standing, _targetPosition, timeForExecution: 30f));
            return;
        }

        SetMovementTowards(_targetPosition);
        SetMovementType(MovementType.Running);
    }

    public void StartPost(Vector2 botPosition, float time)
    {
        bool shouldCreateGroup = false;
        bool shouldTryEnlistToGroup = false;
        int alreadyExistingPostGroupInt = 0;

        // Determine if should create or enlist to a group

        if (_doesBelongToGroup)
        {
            if (_group.PostGroups.Count == 0)
            {
                shouldCreateGroup = true;
            }
            else
            {
                for (int i = 0; i < _group.PostGroups.Count; i++)
                {
                    float xDistance = Mathf.Abs(botPosition.x - _group.PostGroups[i].OriginPosition.x);
                    float yDistance = Mathf.Abs(botPosition.y - _group.PostGroups[i].OriginPosition.y);

                    if (xDistance < 10f && yDistance < 5f)
                    {
                        alreadyExistingPostGroupInt = i;
                        shouldTryEnlistToGroup = true;
                    }
                }

                if (shouldTryEnlistToGroup == false)
                {
                    shouldCreateGroup = true;
                }
            }
        }

        // Execute

        if (shouldCreateGroup)
        {
            PostGroup newPostGroup = new PostGroup(this, botPosition);
            StartPostPatroling(botPosition, true, time);
            _group.PostGroups.Add(newPostGroup);
        }
        else if (shouldTryEnlistToGroup)
        {
            if (_group.PostGroups[alreadyExistingPostGroupInt].StandingBotScript == null)
            {
                _group.PostGroups[alreadyExistingPostGroupInt].RegisterStandingBot(this);
                StartPostWatch(botPosition, time);
            }
            else
            {
                List<Vector2> seedPositions = MainScript.Instance.PathFinding.GetPositionsAway(botPosition,
                    maxDistance: Random.Range(12f, 15f), minDistance: 8f);

                if (seedPositions.Count == 0)
                {
                    Debug.LogWarning("StartPost() - no seed positions found for post patrolling");
                    StartPostPatroling(botPosition, false, time);
                    return;
                }

                if (_group.PostGroups[alreadyExistingPostGroupInt].PatrolSeedPositions.Count > 0) // Try to go away from other existing patrol seed positions
                {
                    List<Vector2> existingPatrolSeedPositions = _group.PostGroups[alreadyExistingPostGroupInt].
                        PatrolSeedPositions.Values.ToList();

                    Vector2 seedPositionFurthestToOtherExistingOnes = seedPositions[0];
                    float furthestDistanceToClosestExistingPatrolSeedPosition = 0f;

                    foreach (Vector2 possibleSeedPosition in seedPositions)
                    {
                        // Find the closest existing patrol seed position to the possible seed position
                        float distanceToClosestExistingPatrolSeedPosition = PathFinding.DistanceOnPointsBetween(
                            possibleSeedPosition, existingPatrolSeedPositions[0]);

                        for (int i = 1; i < existingPatrolSeedPositions.Count; i++)
                        {
                            Vector2 existingPatrolSeedPosition = existingPatrolSeedPositions[i];

                            float distanceToExistingPatrolSeedPosition = PathFinding.DistanceOnPointsBetween(
                                possibleSeedPosition, existingPatrolSeedPosition);

                            if (distanceToExistingPatrolSeedPosition < distanceToClosestExistingPatrolSeedPosition)
                            {
                                distanceToClosestExistingPatrolSeedPosition = distanceToExistingPatrolSeedPosition;
                            }
                        }

                        // Update the furthest seed position if this one is further away from the closest existing patrol seed position
                        if (distanceToClosestExistingPatrolSeedPosition > furthestDistanceToClosestExistingPatrolSeedPosition)
                        {
                            seedPositionFurthestToOtherExistingOnes = possibleSeedPosition;
                            furthestDistanceToClosestExistingPatrolSeedPosition = distanceToClosestExistingPatrolSeedPosition;
                        }
                    }

                    StartPostPatroling(seedPositionFurthestToOtherExistingOnes, false, time);
                }
                else
                {
                    Vector2 randomSeedPosition = seedPositions[Random.Range(0, seedPositions.Count)];
                    StartPostPatroling(randomSeedPosition, false, time);
                }
            }
        }
        else
        {
            StartPostPatroling(botPosition, true, time);
        }
    }

    //TODO two funcs
    public void StartPostWatch(Vector2 positionOfTheAreaToPatrol, float time)
    {
        _targetPosition = Position(); //TODO //Should I change this to smth circle points * radius and then sticking them to lines?
        SetState(State.PostWatch);
        timeToPost = time;
        timeSinceStartedPost = 0f;
    }

    public void StartPostPatroling(Vector2 patrolSeedPosition, bool shouldCheckHidingPlaces, float time)
    {
        List<Vector2> positions = MainScript.Instance.PathFinding.GetPositionsAway(patrolSeedPosition,
            maxDistance: Random.Range(6f, 8f), minDistance: 4f);

        Vector2 routeStart;
        Vector2 routeFinish;

        bool foundGoodRoute = TryGetGoodPatrolRoute(positions, transform.position, minimumPathLength: 5f,
            out routeStart, out routeFinish);

        if (foundGoodRoute)
        {
            _targetPosition = routeStart;
            SetState(State.PostPatroling);
            timeToPost = time;
            timeSinceStartedPost = 0f;

            if (shouldCheckHidingPlaces)
            {
                AllowCheckingHidingPlaces();
            }

            postPatrolingPosition1 = routeStart;
            postPatrolingPosition2 = routeFinish;
        }
        else // Fallback if all routes are degenerate.
        {
            StartPostWatch(patrolSeedPosition, time);
        }

        bool TryGetGoodPatrolRoute(List<Vector2> positions, Vector2 currentPosition, float minimumPathLength,
            out Vector2 pointA, out Vector2 pointB)
        {
            pointA = currentPosition;
            pointB = currentPosition;

            if (positions == null || positions.Count == 0)
            {
                return false;
            }

            // If there is only one candidate, test route from current position to it.
            if (positions.Count == 1)
            {
                Vector2 onlyPoint = positions[0];

                float distance = PathFinding.DistanceOnPointsBetween(currentPosition, onlyPoint);

                if (distance >= minimumPathLength)
                {
                    pointA = currentPosition;
                    pointB = onlyPoint;
                    return true;
                }

                return false;
            }

            // Build all possible pairs.
            List<(Vector2 a, Vector2 b)> pairs = new List<(Vector2 a, Vector2 b)>();

            for (int i = 0; i < positions.Count; i++)
            {
                for (int j = i + 1; j < positions.Count; j++)
                {
                    pairs.Add((positions[i], positions[j]));
                }
            }

            // Shuffle pairs so we are checking "random pairs".
            ShufflePairs(pairs);

            // Pick the first pair with good actual path distance.
            for (int i = 0; i < pairs.Count; i++)
            {
                Vector2 a = pairs[i].a;
                Vector2 b = pairs[i].b;

                float distance = PathFinding.DistanceOnPointsBetween(a, b);

                if (distance >= minimumPathLength)
                {
                    pointA = a;
                    pointB = b;
                    return true;
                }
            }

            return false;
        }

        void ShufflePairs(List<(Vector2 a, Vector2 b)> pairs)
        {
            for (int i = pairs.Count - 1; i > 0; i--)
            {
                int randomIndex = Random.Range(0, i + 1);
                (pairs[i], pairs[randomIndex]) = (pairs[randomIndex], pairs[i]);
            }
        }
    }











    //

    public override void Die(bool lethal = false, HumanoidScript attackerScript = null)
    {
        if (_disappearsAfterDeath)
        {
            SetState(State.Inactive);
            ForceChangeAnimationName("Bot_Disappears", 0.6f);
            StartCoroutine(DisappearCoroutine());
            return;
        }

        SetState(lethal ? State.Dead : State.Unconscious);

        foreach (EntityRelationship entityRelationship in Relationships)
        {
            entityRelationship.SetVisibility(Visibility.False);
        }

        // MainScript.Instance.BotHasDied(this);

        ForceChangeAnimationName("Bot_Dies", 0.6f);
    }

    private IEnumerator DisappearCoroutine()
    {
        yield return new WaitForSeconds(0.6f);

        Despawn(DespawnSystem.Instance.DefaultDespawnPosition);
        OnDidDisappearAfterDeathEvent?.Invoke(this);
    }

    protected override void OnGetHit(float damage, HumanoidScript attackerScript, bool lethal = false)
    {
        base.OnGetHit(damage, attackerScript, lethal: lethal);

        TryBreakConversation();
    }

    //

    public void ForceReturnToBaseAction()
    {
        if (_state is State.Dead or State.Unconscious)
        {
            return;
        }

        if (_botAttachmentScript != null && _botAttachmentScript.IsAttached == false &&
            _botAttachmentScript.ShouldBeAttached)
        {
            WipeAllTemporaryActions();
            AddTemporaryActionFirst(new Action(ActionState.Walking, 
                _botAttachmentScript.transform.position - new Vector3(_botAttachmentScript.XOffset, 0f),
                timeForExecution: 0f));
            UseAction(TemporaryActions[0], 0);
            return;
        }

        if (_actions.Count == 0)
        {
            SetState(State.Standing);
            _targetPosition = _basePosition;
        }
        else
        {
            UseAction(_actions[0], 0);
        }
    }

    public override void ReturnToBaseAction()
    {
        if (_state is State.Combat or State.Dead or State.Unconscious or State.Inactive)
        {
            return;
        }

        if (_botAttachmentScript != null && _botAttachmentScript.IsAttached == false &&
            _botAttachmentScript.ShouldBeAttached)
        {
            WipeAllTemporaryActions();
            AddTemporaryActionFirst(new Action(ActionState.Walking, 
                _botAttachmentScript.transform.position - new Vector3(_botAttachmentScript.XOffset, 0f),
                timeForExecution: 0f));
            UseAction(TemporaryActions[0], 0);
            return;
        }

        if (_actions.Count == 0)
        {
            SetState(State.Standing);
            _targetPosition = _basePosition;
        }
        else
        {
            UseAction(_actions[0], 0);
        }
    }

    public bool IsExecutingBaseAction(bool inConversationAsBase = true) // TODO: This has to be tested thoroughly
    {
        if (IsSmoked)
        {
            return false;
        }

        if (TemporaryActions.Count > 0)
        {
            return false;
        }

        Action currentAction = GetCurrentAction();

        if (currentAction == null)
        {
            return false;
        }

        if (DialogueableNpcScript.InConversation && inConversationAsBase)
        {
            return true;
        }

        if (currentAction.ActionState.ToState() != _state)
        {
            return false;
        }

        return true;
    }

    public void Despawn(Vector2 vector2)
    {
        Despawn(vector2, false);
    }

    public void Despawn(Vector2 vector2, bool shouldOpenAndCloseOriginTeleporter)
    {
        Teleport(vector2, shouldOpenAndCloseOriginTeleporter, false);
        SetState(State.Inactive);
        RigidBody.velocity = new Vector2();
    }

    public void Spawn(Vector2 vector2, bool shouldOpenAndCloseTargetTeleporter = false, State withState = State.Standing)
    {
        gameObject.SetActive(true);
        GetComponent<Collider2D>().enabled = true;

        if (withState is not State.Unconscious and not State.Dead)
        {
            GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
        }

        Teleport(vector2, false, shouldOpenAndCloseTargetTeleporter);
        SetState(withState);
    }

    // Update functions

    private void InactiveUpdate()
    {
        SetAwarenessPoints(0f);
        Movement = new Movement(MovementDirection.None);
        RigidBody.bodyType = RigidbodyType2D.Static;
    }

    private void DeadUpdate()
    {
        if (_blockAnimationChangeTime <= 0f)
        {
            _blockAnimationChangeTime = 0f;
        }
        else
        {
            _blockAnimationChangeTime -= UnbiasedDeltaTime;
        }

        SetAwarenessPoints(0f);
        Movement = new Movement(MovementDirection.None);
        RigidBody.bodyType = RigidbodyType2D.Static;
        GetComponent<Collider2D>().enabled = false;

        Animator.enabled = true;

        if (IsFlipped == false)
        {
            transform.localScale = new Vector3(1f, 1f, 1f);
        }
        else
        {
            transform.localScale = new Vector3(-1f, 1f, 1f);
        }

        UpdateAnimations();
    }

    private void UnconsciousUpdate()
    {
        float multiplier = 1;

        if (IsBeingTransported)
        {
            multiplier = 0.5f;
        }

        if (_inHideout)
        {
            return;
        }

        _timeSinceBecameUnconscious += UnbiasedDeltaTime * multiplier;

        if (_unconsciousTimerPresenterScript != null)
        {
            _unconsciousTimerPresenterScript.SetPercentage(_timeSinceBecameUnconscious / TimeToStayUnconscious);
        }
        else
        {
            Debug.LogError("BotState is Unconscious, but no timer found for " + _botTag);
        }

        if (_frozenUnconsciusTimerPresenterEffect != null)
        {
            _frozenUnconsciusTimerPresenterEffect.SetActive(multiplier < 1f);
        }
        else
        {
            Debug.LogWarning("BotState is Unconscious, but no frozen effect found for " + _botTag);
        }

        if (_timeSinceBecameUnconscious > TimeToStayUnconscious - 1.5f)
        {
            if (IsBeingTransported)
            {
                SetIsBeingTransported(false);
            }

            if (_currentAnimationName != "Bot_GetsUp")
            {
                ForceChangeAnimationName("Bot_GetsUp", 1.5f);
            }
        }

        if (_timeSinceBecameUnconscious > TimeToStayUnconscious)
        {
            SetState(State.Standing);

            _health = _maxHealth * 0.1f;
            
            ReturnToBaseAction();
        }
    }

    private void SleepingUpdate()
    {
        UpdateActions();

        if (Vector2.Distance(Position(), _targetPosition) > 0.2f && _targetPosition != new Vector2())
        {
            string actionName = "walking_to_sleeping_point";

            if (IsExecutingBaseAction())
            {
                actionName += "_base_action";
            }

            AddTemporaryActionFirst(new Action(ActionState.Walking, _targetPosition, 0f, Direction.DontCare, actionName, false));

            if (_currentAnimationName is "Bot_GoesToSleep" or "Bot_GetsUpFromSleep")
            {
                ResetAnimationName();
            }

            return;
        }
        else if (_targetPosition != new Vector2())
        {
            SetPosition(_targetPosition);
        }

        UpdateAwareness();
        UpdateAnimations();

        Movement = new Movement(MovementDirection.None);
        SetIsFlippedAccordingToCurrentAction();

        // RigidBody.bodyType = RigidbodyType2D.Static;
        // GetComponent<Collider2D>().enabled = false;

        Animator.enabled = true;
        _sleepingZSign.SetActive(true);

        if (IsFlipped == false)
        {
            transform.localScale = new Vector3(1f, 1f, 1f);

            if (_sleepingZSign != null)
            {
                _sleepingZSign.transform.localScale = new Vector3(1f, 1f, 1f);
            }
        }
        else
        {
            transform.localScale = new Vector3(-1f, 1f, 1f);

            if (_sleepingZSign != null)
            {
                _sleepingZSign.transform.localScale = new Vector3(-1f, 1f, 1f);
            }
        }
    }

    protected override void Update()
    {
        UpdateUnbiasedDeltaTime();

        if (ShouldExitUpdate())
        {
            return;
        }

        if (_state is State.Inactive)
        {
            InactiveUpdate();
            return;
        }

        if (_state is State.Dead or State.Unconscious)
        {
            DeadUpdate();

            if (_state is State.Unconscious)
            {
                UnconsciousUpdate();
            }

            return;
        }

        if (_state is State.Sleeping)
        {
            SleepingUpdate();
            return;
        }

        base.Update();

        UpdateEntityRelationshipsVisibility();

        if (_isConversationStart)
        {
            ConversationAI();
        }
        else
        {
            BotAI();
            UpdateDoorInteraction();
        }

        UpdateDebug();

        if ((TimeSinceStateEnded(State.Combat) > 5f))
        {
            if (_health < _maxHealth)
            {
                _health += 0.5f * UnbiasedDeltaTime;
            }
            else
            {
                _health = _maxHealth;
            }
        }

        if (IsFlipped == false)
        {
            transform.localScale = new Vector3(1f, 1f, 1f);
        }
        else
        {
            transform.localScale = new Vector3(-1f, 1f, 1f);
        }

        UpdateAwareness();
        UpdateState();
        UpdateAnimations();

        timeSinceLastSpokeLine += UnbiasedDeltaTime;
        timeSinceLastVariableChange += UnbiasedDeltaTime;

        if (timeSinceLastBehaviourChange > 30f)
        {
            didHearGunshots = false;
            didSeePlayerAsEnemy = false;
            gotReallyAlertedByNoises = false;
            timeSinceLastVariableChange = 0f;
        }

        if (timesHeardBlowedDoor > 1)
        {
            timesHeardBlowedDoor = 0;
            gotReallyAlertedByNoises = true;
            timeSinceLastVariableChange = 0f;
        }

        if (timeToWaitToSayLine <= 0f)
        {
            timeToWaitToSayLine = 0f;
        }
        else
        {
            timeToWaitToSayLine -= UnbiasedDeltaTime;
        }

        // Checking hiding place

        if (willGetAbilityToCheckHidingPlaces && (_state == State.PostPatroling))
        {
            if (IsFlipped != wasFlippedWhenWasGonnaGetAbilityToCheckHidingPlaces)
            {
                shouldCheckHidingPlaces = true;
                willGetAbilityToCheckHidingPlaces = false;
            }
        }
        else
        {
            willGetAbilityToCheckHidingPlaces = false;
        }

        if ((timeToCheckHidingPlaces > 0f) && isCheckingHidingPlaces && shouldCheckHidingPlaces)
        {
            timeToCheckHidingPlaces -= UnbiasedDeltaTime;
            isCheckingHidingPlaces = true;
        }
        else if (timeToCheckHidingPlaces < 0f)
        {
            timeToCheckHidingPlaces = 0f;
            isCheckingHidingPlaces = false;
            shouldCheckHidingPlaces = false;
        }
        
        //

        if (IsHostileTargetNull())
        {
            return;
        }

        if ((_hostileTarget.ReturnHumanoidType() == HumanoidType.Player) && _hostileTarget.IsSeen() && ((_state == State.Combat)))
        {
            didSeePlayerAsEnemy = true;
            timeSinceLastVariableChange = 0f;
        }
    }

    protected override void FixedUpdate()
    {
        if (MainScript.Instance.firstFrame)
        {
            return;
        }

        UpdateFixedUnbiasedDeltaTime();

        if (ShouldExitFixedUpdate())
        {
            return;
        }

        base.FixedUpdate();

        PerformMovement();
    }

    protected override void LateUpdate()
    {
        base.LateUpdate();

        UpdateAttachment();
        UpdateIsExecutingBaseAction();
    }

    public delegate void OnBaseActionSwitched(BotScript botScript, Action currentAction, Action previousAction);
    public static OnBaseActionSwitched OnBaseActionSwitchedEvent;

    public delegate void OnStartedExecutingBaseActionDelegate();
    public event OnStartedExecutingBaseActionDelegate OnStartedExecutingBaseActionEvent;

    public delegate void OnStartedExecutingBaseActionStaticDelegate(BotScript botScript);
    public static event OnStartedExecutingBaseActionStaticDelegate OnStartedExecutingBaseActionStaticEvent;

    public delegate void OnEndedExecutingBaseActionDelegate();
    public event OnEndedExecutingBaseActionDelegate OnEndedExecutingBaseActionEvent;

    public delegate void OnEndedExecutingBaseActionStaticDelegate(BotScript botScript);
    public static event OnEndedExecutingBaseActionStaticDelegate OnEndedExecutingBaseActionStaticEvent;

    private bool _previousIsExecutingBaseAction;

    private void UpdateAttachment()
    {
        if (State is State.Dead or State.Unconscious or State.Inactive)
        {
            return;
        }

        if (_botAttachmentScript != null)
        {
            if (_botAttachmentScript.IsAttached == false)
            {
                return;
            }

            if (IsFlipped == false)
            {
                _botAttachmentScript.transform.position = new Vector3(Transform.position.x + _botAttachmentScript.XOffset,
                    Transform.position.y, Transform.position.z + _botAttachmentScript.ZOffset);
                _botAttachmentScript.transform.localScale = new Vector3(1f, 1f, 1f);
            }
            else
            {
                _botAttachmentScript.transform.position = new Vector3(Transform.position.x - _botAttachmentScript.XOffset,
                    Transform.position.y, Transform.position.z + _botAttachmentScript.ZOffset);
                _botAttachmentScript.transform.localScale = new Vector3(-1f, 1f, 1f);
            }
        }
    }

    private void UpdateIsExecutingBaseAction(bool isStart = false)
    {
        if (_isConversationStart)
        {
            return;
        }

        bool isExecutingBaseAction = IsExecutingBaseAction();

        if (isExecutingBaseAction && (_previousIsExecutingBaseAction == false || isStart))
        {
            OnStartedExecutingBaseActionEvent?.Invoke();
            OnStartedExecutingBaseActionStaticEvent?.Invoke(this);
        }
        else if (isExecutingBaseAction == false && (_previousIsExecutingBaseAction || isStart))
        {
            OnEndedExecutingBaseActionEvent?.Invoke();
            OnEndedExecutingBaseActionStaticEvent?.Invoke(this);
        }

        _previousIsExecutingBaseAction = isExecutingBaseAction;
    }

    protected override void UpdateDepth()
    {
        if (IsBeingTransported)
        {
            Transform.position = new Vector3(Transform.position.x, Transform.position.y, PlayerScript.Instance.transform.position.z + 0.001f);
            return;
        }

        if (_state == State.BeingStealthAttacked)
        {
            Transform.position = new Vector3(Transform.position.x, Transform.position.y, PlayerScript.Instance.transform.position.z - 0.001f);
            return;
        }

        base.UpdateDepth();
    }

    private void UpdateActions()
    {
        if (_isSmoked)
        {
            return;
        }

        if (_state is State.Combat or State.GoingToCheck or State.PostPatroling or State.PostWatch)
        {
            WipeTemporaryActions();
            return;
        }

        if (TemporaryActions.Count > 0)
        {
            // Updating temporary actions

            if (TimeLeftToExecuteCurrentTemporaryAction <= 0f && TemporaryActions[0].TimeForExecution > 0f)
            {
                NextTemporaryAction();
            }
            else
            {
                _timeLeftToExecuteCurrentTemporaryAction -= UnbiasedDeltaTime;
            }
        }
        else
        {
            // Working with actions

            if (_actions.Count == 0)
            {
                if (_state != State.InCar && _state != State.Inactive)
                {
                    Debug.Log("FATAL ERROR - bot with tag " + _botTag + " has no action. His position: " + Position());
                }

                return;
            }

            if (_currentActionNumber == -1)
            {
                UseAction(_actions[0], 0);
            }
            else
            {
                _timeLeftToExecuteCurrentAction -= UnbiasedDeltaTime;
            }

            // Updating actions if possible

            if (_currentActionNumber != -1)
            {
                if ((_timeLeftToExecuteCurrentAction < 0f) && (_actions[_currentActionNumber].TimeForExecution > 0f) && (_actions.Count > 1))
                {
                    NextAction();
                }
            }
        }
    }

    private void UpdateAwareness()
    {
        timeSinceLastAwarenessRise += UnbiasedDeltaTime;

        if (_awarenessPoints > 0f && timeSinceLastAwarenessRise > 2f)
        {
            SetAwarenessPoints(_awarenessPoints - UnbiasedDeltaTime * 30f);
        }

        timeSinceLastCCTVAwarenessRise += UnbiasedDeltaTime;

        if (cctvAwareness > 0f && timeSinceLastCCTVAwarenessRise > 2f)
        {
            cctvAwareness -= UnbiasedDeltaTime;
        }
    }

    private void UpdateSpriteRenderer()
    {
        if (isActive == false || _inHideout || (_state is State.InCar && CarIsIn != null &&
                                                CarIsIn.GetHumanoidInCarState(this) == HumanoidInCarState.Hidden))
        {
            SpriteRenderer.enabled = false;
            blackMaskedRenderer.enabled = false;
            return;
        }

        SpriteRenderer.enabled = true;
        blackMaskedRenderer.enabled = true;
    }

    // Animations

    protected override string MapAnimationName(string animationName)
    {
        if (_botAttachmentScript != null)
        {
            if (_botAttachmentScript.IsAttached)
            {
                return _botAttachmentScript.GetNewAnimationName(animationName);
            }
        }

        return animationName;
    }

    protected override string ChooseAnimationName()
    {
        float modulusX = Mathf.Abs(RigidBody.velocity.x);
        float modulusY = Mathf.Abs(RigidBody.velocity.y);

        string animationName = "Bot";

        if (_state is State.Dead or State.Unconscious)
        {
            if (IsBeingTransported == false)
            {
                animationName += "_Dead";
            }
            else
            {
                animationName += "_Transported";
            }
        }
        else if (_state is State.InCar)
        {
            if (CarIsIn != null)
            {
                HumanoidInCarState humanoidInCarState = CarIsIn.GetHumanoidInCarState(this);

                if (humanoidInCarState == HumanoidInCarState.Driver)
                {
                    animationName += "_SittingInCarAsDriver";
                }
                else
                {
                    animationName += "_SittingInCar";
                }

                // NOTE: hidden state is just disabling sprite renderer
            }
            else
            {
                Debug.LogError("BotScript.ChooseAnimationName() - CarIsIn is null for bot with tag: " + _botTag +
                    ". Returning simple _SittingInCar animation.");
                animationName += "_SittingInCar";
            }
        }
        else if (IsStunned)
        {
            animationName += "_Stunned";
        }
        else if (_isSmoked)
        {
            animationName += "_Smoked";
        }
        else if (_state == State.BeingStealthAttacked)
        {
            animationName += "_StealthAttacked";
        }
        else if (_state == State.Sleeping)
        {
            animationName += "_Sleeping";
        }
        else if (_alreadyToVerticalLadder)
        {
            if (PossibleVerticalLadderScript == null)
            {
                Debug.Log("Error - no currentPossibleVerticalLadderScript for bot: " + _botTag + " at position: " + Position());
                animationName += "_Idle";
                return animationName;
            }

            if (PossibleVerticalLadderScript is PipeScript)
            {
                //animationName += "_Pipe";
            }
            else
            {
                animationName += "_VerLadder";
            }

            if (modulusY > 0.5f)
            {
                if (RigidBody.velocity.y > 0f)
                {
                    animationName += "_Climbing";
                }
                else
                {
                    animationName += "_ClimbingBackwards";
                }
            }
            else
            {
                animationName += "_Idle";
            }
        }
        else if (modulusX > 0.5f)
        {
            switch (MovementType)
            {
                case MovementType.Crouching:
                    animationName += "_Crouching";
                    break;

                case MovementType.Medium:
                    animationName += "_WalkingOrMedium";
                    break;

                case MovementType.Running:
                    animationName += "_Running";
                    break;
            }
        }
        else
        {
            animationName += "_Idle";

            switch (MovementType)
            {
                case MovementType.Crouching:
                    animationName += "_Crouching";
                    break;

                default:
                    break;
            }
        }

        return animationName;
    }

    //

    private void UpdateState()
    {
        timeSinceLastStateChange += UnbiasedDeltaTime;
        timeSinceLastBehaviourChange += UnbiasedDeltaTime;
        timeSinceCouldNotThrowGrenadeAt += UnbiasedDeltaTime;
    }

    // Useful Functions

    public Vector3 LocalPositionForNewKeyToHang()
    {
        Vector3 defaultPosition = new Vector3(-0.21666f, -0.4f, 0.1f);
        Vector3 shiftPerKey = new Vector3(-0.06666f, -0.06666f);

        List<DoorKeyScript> hangingDoorKeyScripts = DoorKeySystem.Instance.ReturnKeysHangingOnBot(this);

        // Find the first free position

        for (int i = 0; i <= hangingDoorKeyScripts.Count; i++)
        {
            Vector3 supposedPosition = defaultPosition + shiftPerKey * i;
            bool positionIsTaken = false;

            for (int j = 0; j < hangingDoorKeyScripts.Count; j++)
            {
                Vector2 keyLocalPosition = hangingDoorKeyScripts[j].Transform.localPosition;

                if (Vector2.Distance(supposedPosition, keyLocalPosition) < 0.01f)
                {
                    positionIsTaken = true;
                    break;
                }
            }

            if (positionIsTaken == false)
            {
                return supposedPosition;
            }
        }

        return defaultPosition;
    }

    public bool IsHostileTargetNull()
    {
        if (_hostileTarget == null)
        {
            return true;
        }

        return (_hostileTarget.HumanoidScript is null);
    }

    public bool IsLeaderOfGroup()
    {
        if (_doesBelongToGroup == false)
        {
            return false;
        }

        if (_group.LeaderScript is null)
        {
            return false;
        }

        return (_group.LeaderScript._botTag == _botTag);
    }

    public void Save()
    {
        string botPath = "Bot" + _botTag;

        SaveSystem.SavePrefs.SetVector3(botPath + "Position", transform.position, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool(botPath + "IsFlipped", IsFlipped, sceneSensitive: true);

        SaveSystem.SavePrefs.SetInt(botPath + "BotState", (int)_state, sceneSensitive: true);

        SaveSystem.SavePrefs.SetBool(botPath + "IsReinforcement", isReinforcement, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool(botPath + "IsConversationStart", _isConversationStart, sceneSensitive: true);

        if (_conversationScriptToStart != null)
        {
            SaveSystem.SavePrefs.SetString(botPath + "ConversationScriptToStartName",
                _conversationScriptToStart.ConversationName, sceneSensitive: true);
        }

        // Player relationship

        SaveSystem.SavePrefs.SetVector2(botPath + "PlayerRelationshipSupposedPoint", PlayerRelationship.SupposedPosition, sceneSensitive: true);
        SaveSystem.SavePrefs.SetInt(botPath + "PlayerRelationshipViewTowards", (int)PlayerRelationship.ViewTowards, sceneSensitive: true);

        SaveSystem.SavePrefs.SetInt(botPath + "BotRelationshipExceptionsCount", PlayerRelationship.Exceptions.Count, sceneSensitive: true);

        for (int i = 0; i < PlayerRelationship.Exceptions.Count; i++)
        {
            OutfitException outfitException = PlayerRelationship.Exceptions[i];

            if (outfitException.Outfit == null)
            {
                Debug.LogError("BotScript.Save() - outfitException.Outfit is null for bot with tag: " + _botTag + ", exception index: " + i);
                continue;
            }

            SaveSystem.SavePrefs.SetString(botPath + "BotRelationshipException" + i + "OutfitName", outfitException.Outfit.OutfitName, sceneSensitive: true);
            SaveSystem.SavePrefs.SetInt(botPath + "BotRelationshipException" + i + "ViewTowards", (int)outfitException.ViewTowards, sceneSensitive: true);
        }

        // Other relationships

        SaveSystem.SavePrefs.SetInt(botPath + "BotRelationshipsCount", _botRelationships.Count, sceneSensitive: true);

        for (int j = 0; j < _botRelationships.Count; j++)
        {
            SaveSystem.SavePrefs.SetVector2(botPath + "BotRelationship" + j + "SupposedPoint", _botRelationships[j].SupposedPosition, sceneSensitive: true);
            SaveSystem.SavePrefs.SetInt(botPath + "BotRelationship" + j + "ViewTowards", (int)_botRelationships[j].ViewTowards, sceneSensitive: true);
        }

        // Actions

        SaveSystem.SavePrefs.SetInt(botPath + "CurrentActionNumber", _currentActionNumber, sceneSensitive: true);

        if (_saveActions)
        {
            SaveSystem.SavePrefs.SetInt(botPath + "ActionsCount", _actions.Count, sceneSensitive: true);

            for (int i = 0; i < _actions.Count; i++)
            {
                SaveSystem.SavePrefs.SetInt(botPath + "Action" + i + "ActionState", (int)_actions[i].ActionState, sceneSensitive: true);
                SaveSystem.SavePrefs.SetVector2(botPath + "Action" + i + "TargetPosition", _actions[i].TargetPosition, sceneSensitive: true);
                SaveSystem.SavePrefs.SetFloat(botPath + "Action" + i + "TimeForExecution", _actions[i].TimeForExecution, sceneSensitive: true);
                SaveSystem.SavePrefs.SetInt(botPath + "Action" + i + "IsFlipped", (int)_actions[i].Direction, sceneSensitive: true);
                SaveSystem.SavePrefs.SetString(botPath + "Action" + i + "ActionName", _actions[i].ActionName, sceneSensitive: true);
                SaveSystem.SavePrefs.SetBool(botPath + "Action" + i + "IsProtected", _actions[i].IsProtected, sceneSensitive: true);
            }
        }

        // Temporary actions

        SaveSystem.SavePrefs.SetInt(botPath + "TemporaryActionsCount", TemporaryActions.Count, sceneSensitive: true);

        for (int j = 0; j < TemporaryActions.Count; j++)
        {
            SaveSystem.SavePrefs.SetInt(botPath + "TemporaryAction" + j + "ActionState", (int)TemporaryActions[j].ActionState, sceneSensitive: true);
            SaveSystem.SavePrefs.SetVector2(botPath + "TemporaryAction" + j + "TargetPosition", TemporaryActions[j].TargetPosition, sceneSensitive: true);
            SaveSystem.SavePrefs.SetFloat(botPath + "TemporaryAction" + j + "TimeForExecution", TemporaryActions[j].TimeForExecution, sceneSensitive: true);
            SaveSystem.SavePrefs.SetInt(botPath + "TemporaryAction" + j + "IsFlipped", (int)TemporaryActions[j].Direction, sceneSensitive: true);
            SaveSystem.SavePrefs.SetString(botPath + "TemporaryAction" + j + "ActionName", TemporaryActions[j].ActionName, sceneSensitive: true);
            SaveSystem.SavePrefs.SetBool(botPath + "TemporaryAction" + j + "IsProtected", TemporaryActions[j].IsProtected, sceneSensitive: true);
        }

        //

        SaveSystem.SavePrefs.SetVector2(botPath + "PostPatrolingPoint1", postPatrolingPosition1, sceneSensitive: true);
        SaveSystem.SavePrefs.SetVector2(botPath + "PostPatrolingPoint2", postPatrolingPosition2, sceneSensitive: true);
        SaveSystem.SavePrefs.SetVector2(botPath + "TargetPoint", _targetPosition, sceneSensitive: true);
        SaveSystem.SavePrefs.SetVector2(botPath + "GoingToCheckPoint", _goingToCheckPosition, sceneSensitive: true);

        SaveSystem.SavePrefs.SetBool(botPath + "DidHearGunshots", didHearGunshots, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool(botPath + "DidSeeDeaths", didSeeDeathsOfTeammates, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool(botPath + "DidSeePlayer", didSeePlayerAsEnemy, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool(botPath + "HasBeenSeenDeadByTeammates", hasBeenSeenDeadByTeammates, sceneSensitive: true);

        // State history

        SaveSystem.SavePrefs.SetInt(botPath + "StateHistoryCount", StateHistory.Count, sceneSensitive: true);

        for (int i = 0; i < StateHistory.Count; i++)
        {
            SaveSystem.SavePrefs.SetInt(botPath + "StateHistory" + i, (int)StateHistory[i].State, sceneSensitive: true);
            SaveSystem.SavePrefs.SetFloat(botPath + "StateHistory" + i + "TimeLasted", StateHistory[i].TimeLasted, sceneSensitive: true);
            SaveSystem.SavePrefs.SetFloat(botPath + "StateHistory" + i + "TimeSinceEnded", StateHistory[i].TimeSinceEnded, sceneSensitive: true);
        }
    }

    public void Load()
    {
        string botPath = "Bot" + _botTag;

        if (SaveSystem.SavePrefs.GetVector3(botPath + "Position", sceneSensitive: true) != new Vector3())
        {
            SetPosition(SaveSystem.SavePrefs.GetVector3(botPath + "Position", sceneSensitive: true));
        }

        SetIsFlipped(SaveSystem.SavePrefs.GetBool(botPath + "IsFlipped", sceneSensitive: true), ignoreProtection: true);

        _state = (State)SaveSystem.SavePrefs.GetInt(botPath + "BotState", sceneSensitive: true, defaultValue: (int)_state);

        isReinforcement = SaveSystem.SavePrefs.GetBool(botPath + "IsReinforcement", sceneSensitive: true);
        _isConversationStart = SaveSystem.SavePrefs.GetBool(botPath + "IsConversationStart", sceneSensitive: true);
        string conversationScriptToStartName = SaveSystem.SavePrefs.GetString(botPath + "ConversationScriptToStartName", sceneSensitive: true);

        if (_conversationScriptToStart != null)
        {
            if (conversationScriptToStartName != _conversationScriptToStart.ConversationName)
            {
                foreach (ConversationScript conversationScript in _otherConversationsScriptsToStart)
                {
                    if (conversationScript.ConversationName == conversationScriptToStartName)
                    {
                        _conversationScriptToStart = conversationScript;
                        break;
                    }
                }
            }
        }

        // Player relationship

        PlayerRelationship.SetSupposedPosition(SaveSystem.SavePrefs.GetVector2(botPath + "PlayerRelationshipSupposedPoint", sceneSensitive: true));
        PlayerRelationship.SetViewTowards((ViewTowards)SaveSystem.SavePrefs.GetInt(botPath + "PlayerRelationshipViewTowards", sceneSensitive: true));

        int botRelationshipExceptionsCount = SaveSystem.SavePrefs.GetInt(botPath + "BotRelationshipExceptionsCount", sceneSensitive: true);

        PlayerRelationship.Exceptions.Clear(); // TODO: Exceptions work on a "remember removals" basis. Should I keep it?

        for (int i = 0; i < botRelationshipExceptionsCount; i++)
        {
            string outfitName = SaveSystem.SavePrefs.GetString(botPath + "BotRelationshipException" + i + "OutfitName", sceneSensitive: true);
            Outfit outfit = OutfitSystem.Instance.GetOutfitByName(outfitName);

            if (outfit == null)
            {
                Debug.LogError("BotScript.Load() - outfit is null for bot with tag: " + _botTag + ", exception index: " + i);
                continue;
            }

            ViewTowards viewTowards = (ViewTowards)SaveSystem.SavePrefs.GetInt(botPath + "BotRelationshipException" + i + "ViewTowards", sceneSensitive: true);

            PlayerRelationship.Exceptions.Add(new OutfitException(outfit, viewTowards));
        }

        // Other relationships

        int botRelationshipsCount = SaveSystem.SavePrefs.GetInt(botPath + "BotRelationshipsCount", sceneSensitive: true);

        for (int i = 0; i < botRelationshipsCount; i++)
        {
            _botRelationships[i].SetSupposedPosition(SaveSystem.SavePrefs.GetVector2(botPath + "BotRelationship" + i + "SupposedPoint", sceneSensitive: true));
            _botRelationships[i].SetViewTowards((ViewTowards)SaveSystem.SavePrefs.GetInt(botPath + "BotRelationship" + i + "ViewTowards", sceneSensitive: true));
        }

        // Actions

        _currentActionNumber = SaveSystem.SavePrefs.GetInt(botPath + "CurrentActionNumber", sceneSensitive: true);

        if (_saveActions)
        {
            int actionsCount = SaveSystem.SavePrefs.GetInt(botPath + "ActionsCount", sceneSensitive: true);

            _actions.Clear();

            for (int i = 0; i < actionsCount; i++)
            {
                ActionState actionState = (ActionState)SaveSystem.SavePrefs.GetInt(botPath + "Action" + i + "ActionState", sceneSensitive: true);
                Vector2 targetPosition = SaveSystem.SavePrefs.GetVector2(botPath + "Action" + i + "TargetPosition", sceneSensitive: true);
                float timeForExecution = SaveSystem.SavePrefs.GetFloat(botPath + "Action" + i + "TimeForExecution", sceneSensitive: true);
                Direction isFlipped = (Direction)SaveSystem.SavePrefs.GetInt(botPath + "Action" + i + "IsFlipped", sceneSensitive: true);
                string actionName = SaveSystem.SavePrefs.GetString(botPath + "Action" + i + "ActionName", sceneSensitive: true);
                bool isProtected = SaveSystem.SavePrefs.GetBool(botPath + "Action" + i + "IsProtected", sceneSensitive: true);

                _actions.Add(new Action(actionState, targetPosition, timeForExecution, isFlipped, actionName, isProtected));
            }
        }

        // Temporary actions

        int temporaryActionsCount = SaveSystem.SavePrefs.GetInt(botPath + "TemporaryActionsCount", sceneSensitive: true);

        for (int j = 0; j < temporaryActionsCount; j++)
        {
            ActionState actionState = (ActionState)SaveSystem.SavePrefs.GetInt(botPath + "TemporaryAction" + j + "ActionState", sceneSensitive: true);
            Vector2 targetPosition = SaveSystem.SavePrefs.GetVector2(botPath + "TemporaryAction" + j + "TargetPosition", sceneSensitive: true);
            float timeForExecution = SaveSystem.SavePrefs.GetFloat(botPath + "TemporaryAction" + j + "TimeForExecution", sceneSensitive: true);
            Direction isFlipped = (Direction)SaveSystem.SavePrefs.GetInt(botPath + "TemporaryAction" + j + "IsFlipped", sceneSensitive: true);
            string actionName = SaveSystem.SavePrefs.GetString(botPath + "TemporaryAction" + j + "ActionName", sceneSensitive: true);
            bool isProtected = SaveSystem.SavePrefs.GetBool(botPath + "TemporaryAction" + j + "IsProtected", sceneSensitive: true);

            string animationName = SaveSystem.SavePrefs.GetString(botPath + "TemporaryAction" + j + "AnimationName", sceneSensitive: true);
            ActionState actsAsActionState = (ActionState)SaveSystem.SavePrefs.GetInt(botPath + "TemporaryAction" + j + "ActsAsActionState", sceneSensitive: true);

            AddTemporaryActionLast(new Action(actionState, targetPosition, timeForExecution, isFlipped, actionName, isProtected, animationName, actsAsActionState));
        }

        //

        postPatrolingPosition1 = SaveSystem.SavePrefs.GetVector2(botPath + "PostPatrolingPoint1", sceneSensitive: true);
        postPatrolingPosition2 = SaveSystem.SavePrefs.GetVector2(botPath + "PostPatrolingPoint2", sceneSensitive: true);
        _targetPosition = SaveSystem.SavePrefs.GetVector2(botPath + "TargetPoint", sceneSensitive: true);
        SetGoingToCheckPosition(SaveSystem.SavePrefs.GetVector2(botPath + "GoingToCheckPoint", sceneSensitive: true));

        didHearGunshots = SaveSystem.SavePrefs.GetBool(botPath + "DidHearGunshots", sceneSensitive: true);
        LoadDidSeeDeathsOfTeammates(SaveSystem.SavePrefs.GetBool(botPath + "DidSeeDeaths", sceneSensitive: true));
        didSeePlayerAsEnemy = SaveSystem.SavePrefs.GetBool(botPath + "DidSeePlayer", sceneSensitive: true);
        SetHasBeenSeenDeadByTeammates(SaveSystem.SavePrefs.GetBool(botPath + "HasBeenSeenDeadByTeammates", sceneSensitive: true));

        // State history

        int stateHistoryCount = SaveSystem.SavePrefs.GetInt(botPath + "StateHistoryCount", sceneSensitive: true);

        for (int i = 0; i < stateHistoryCount; i++)
        {
            StateHistory.Add(new StateInfo((State)SaveSystem.SavePrefs.GetInt(botPath + "StateHistory" + i, sceneSensitive: true),
                SaveSystem.SavePrefs.GetFloat(botPath + "StateHistory" + i + "TimeSinceEnded", sceneSensitive: true),
                SaveSystem.SavePrefs.GetFloat(botPath + "StateHistory" + i + "TimeLasted", sceneSensitive: true)));
        }
    }

    // Debug

    private void UpdateDebug()
    {
        if (VisualDebugActive)
        {
            if (IsFlipped == false)
            {
                _debugTextMesh.transform.localScale = new Vector3(1f, 1f, 1f);
            }
            else
            {
                _debugTextMesh.transform.localScale = new Vector3(-1f, 1f, 1f);
            }

            string viewTowardsTarget = "";

            if (IsHostileTargetNull() == false)
            {
                viewTowardsTarget = _hostileTarget.GetViewTowards().ToString();
            }

            _debugTextMesh.gameObject.SetActive(true);

            Vector2 position = Transform.position;
            _debugTextMesh.text = "BotTag = " + _botTag + "\n"
                                 + "EnemyState = " + _state + "\n"
                                 + "ViewTowardsTarget = " + viewTowardsTarget + "\n"
                                 + "Movement = " + Movement + "\n"
                                 + "Position = " + position.x + " " + position.y + "\n"
                                 + "Health = " + _health;

            if (this is CombatBotScript)
            {
                _debugTextMesh.text += "CloseCombatState = " + ((CombatBotScript)this).CloseCombatState;
            }
        }
        else
        {
            _debugTextMesh.gameObject.SetActive(false);
            _debugTextMesh.text = "";
        }
    }
}

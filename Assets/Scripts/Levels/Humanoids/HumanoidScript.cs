using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Kit.Camera;
using UnityEngine;
using Kit.Controls;
using Kit.Effects;
using UnityEngine.Serialization;
using Kit.UI;
using RBush;
using Debug = UnityEngine.Debug;

public enum HumanoidType
{
    Bot,
    Player
}

public enum MovementDirection
{
    None,
    Up,
    Down,
    Left,
    Right
}

public enum MovementType
{
    Crouching,
    Medium,
    Running
}

public enum CloseCombatState
{
    None,
    Block,
    Attack,
    PrepareAttack,
    BlocksThePath
}

public enum AttackType
{
    None,
    Quick,
    Double,
    Heavy,
    HeavyFromUp,
    HeavyFromDown
}

public enum ViewTowards
{
    AttackOnSight = 0,
    NeutralButOnWatch = 1,
    TotallyNeutral = 2,
    Friendly = 3
}

public enum Visibility
{
    AbsoluteTrue,
    True,
    BorderTrue,
    Hidden,
    False
}

public enum VisibleThrough
{
    Default,
    Window
}

[System.Serializable]
public class Movement
{
    private bool _up;
    public bool Up => _up;

    private bool _down;
    public bool Down => _down;

    private bool _right;
    public bool Right => _right;

    private bool _left;
    public bool Left => _left;

    public bool Contains(MovementDirection direction)
    {
        return direction switch
        {
            MovementDirection.Up => _up,
            MovementDirection.Down => _down,
            MovementDirection.Left => _left,
            MovementDirection.Right => _right,
            MovementDirection.None => ((_left == false) && (_right == false) && (_up == false) && (_down == false)),
            _ => false
        };
    }

    public bool IsNone()
    {
        return ((_left == false) && (_right == false) && (_up == false) && (_down == false));
    }

    public override string ToString()
    {
        return $"Movement (Up: {_up}, Down: {_down}, Left: {_left}, Right: {_right})";
    }

    public Movement(bool up, bool down, bool right, bool left)
    {
        _up = up;
        _down = down;
        _right = right;
        _left = left;
    }

    public Movement(Stick stick)
    {
        _up = stick.North.Hold;
        _down = stick.South.Hold;
        _right = stick.East.Hold;
        _left = stick.West.Hold;
    }

    public Movement(MovementDirection direction)
    {
        switch (direction)
        {
            case MovementDirection.Up:
                _up = true;
                break;
            case MovementDirection.Down:
                _down = true;
                break;
            case MovementDirection.Right:
                _right = true;
                break;
            case MovementDirection.Left:
                _left = true;
                break;
            case MovementDirection.None:
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(direction), direction, null);
        }
    }

    public Movement()
    {

    }

    public bool IsTheSameAs(Movement other)
    {
        return _up == other._up && _down == other._down && _right == other._right && _left == other._left;
    }
}

[System.Serializable]
public class StateInfo
{
    private State _state;
    public State State => _state;

    private float _timeSinceEnded;
    public float TimeSinceEnded => _timeSinceEnded;

    private float _timeLasted;
    public float TimeLasted => _timeLasted;

    public void AddTimeSince(float deltaTime)
    {
        _timeSinceEnded += deltaTime;
    }

    public void AddTimeLasted(float deltaTime)
    {
        _timeLasted += deltaTime;
    }

    public StateInfo(State state)
    {
        _state = state;
    }

    public StateInfo(State state, float timeSinceEnded, float timeLasted)
    {
        _state = state;
        _timeSinceEnded = timeSinceEnded;
        _timeLasted = timeLasted;
    }
}

public abstract class HumanoidScript : MonoBehaviour, IDamageable
{
    // STATIC

    public static List<HumanoidScript> ActiveHumanoidScripts = new();

    // Movement

    [Header("Main variables")]
    [FormerlySerializedAs("isFlipped")]
    [SerializeField]
    private bool _isFlipped;
    public bool IsFlipped => _isFlipped;

    private float _isFlippedProtectionTime;

    public virtual void SetIsFlipped(bool isFlipped, float protectionTime = 0.0f, bool ignoreProtection = false)
    {
        if (_isFlippedProtectionTime > 0.0f && ignoreProtection == false)
        {
            return;
        }

        _isFlipped = isFlipped;
        _isFlippedProtectionTime = protectionTime;
    }

    public HumanoidType humanoidType = HumanoidType.Bot;
    private Movement _movement = new Movement();
    public Movement Movement { get => _movement; set => _movement = value; }

    [SerializeField]
    private bool _canRun = true;

    [SerializeField]
    private LayerMask _groundLayerMask;

    private CarScript _carIsIn;
    public CarScript CarIsIn => _carIsIn;

    private HumanoidInCar _humanoidInCar;
    public HumanoidInCar HumanoidInCar => _humanoidInCar;

    public void SetCarIsIn(CarScript carScript, HumanoidInCar humanoidInCar)
    {
        if (carScript != null && _state != State.InCar)
        {
            SetState(State.InCar);
        }
        else if (carScript == null && _state == State.InCar)
        {
            SetState(State.Standing);
        }

        _carIsIn = carScript;
        _humanoidInCar = humanoidInCar;
    }

    // Combat

    [SerializeField]
    protected float _maxHealth = 3f;
    public float MaxHealth => _maxHealth;

    [UnityEngine.Serialization.FormerlySerializedAs("_allowToBeAttackedByPlayer")]
    [SerializeField]
    private bool _attackable = true;
    public bool Attackable
    {
        get => _attackable;
        set { OnSetAttackable(value); _attackable = value; }
    }

    protected virtual void OnSetAttackable(bool value)
    {

    }

    // Animation

    [SerializeField]
    private string _rootClipName;
    protected string RootClipName => _rootClipName;
    [Header("Links")]
    [FormerlySerializedAs("fireOrThrowPoint")] 
    [SerializeField]
    private GameObject _fireOrThrowPoint;
    public GameObject FireOrThrowPoint => _fireOrThrowPoint;

    // Other

    public SpriteRenderer blackMaskedRenderer;

    [Header("Debug")]

    // Combat

    protected float _health = 3f;
    public float Health => _health;

    public void ForceSetHealth(float health)
    {
        _health = health;
    }

    protected bool _isSmoked;
    public bool IsSmoked => _isSmoked;

    protected bool _isSlowedDown;
    public bool IsSlowedDown => _isSlowedDown;

    [SerializeField]
    protected State _state = State.Standing;
    public State State => _state;

    private List<StateInfo> _stateHistory = new();
    public List<StateInfo> StateHistory => _stateHistory;

    public delegate void OnStateSet(State state, State oldState);
    public event OnStateSet OnStateSetEvent;

    public float TimeSinceStateEnded(State state)
    {
        if (state == _state)
        {
            return 0f;
        }

        for (int i = _stateHistory.Count - 1; i >= 0; i--)
        {
            if (_stateHistory[i].State == state)
            {
                return _stateHistory[i].TimeSinceEnded;
            }
        }

        return 1000000f;
    }

    public float TimeCurrentStateLasted()
    {
        if (_stateHistory.Count == 0)
        {
            return 100f;
        }

        return _stateHistory[^1].TimeLasted;
    }

    //

    protected bool _isTransportingHumanoid;
    public bool IsTransportingHumanoid => _isTransportingHumanoid;
    protected HumanoidScript _humanoidScriptBeingTransported;
    public HumanoidScript HumanoidScriptBeingTransported => _humanoidScriptBeingTransported;
    private bool _isBeingTransported;
    public bool IsBeingTransported => _isBeingTransported;

    protected virtual void SetIsBeingTransported(bool isBeingTransported)
    {
        _isBeingTransported = isBeingTransported;
    }

    public void TransportHumanoid(HumanoidScript humanoidScript)
    {
        _humanoidScriptBeingTransported = humanoidScript;
        _isTransportingHumanoid = true;
        humanoidScript.SetIsBeingTransported(true);
    }

    public void DropHumanoid()
    {
        _humanoidScriptBeingTransported.SetIsFlipped(!_isFlipped);

        if (_humanoidScriptBeingTransported.humanoidType == HumanoidType.Bot)
        {
            _humanoidScriptBeingTransported.ForceChangeAnimationName("Bot_FromTransportedToDead", 0.6f);
        }

        _humanoidScriptBeingTransported.SetIsBeingTransported(false);
        _humanoidScriptBeingTransported = null;
        _isTransportingHumanoid = false;
    }

    // Actions

    private List<Action> _temporaryActions = new();
    protected List<Action> TemporaryActions => _temporaryActions;
    protected float _timeLeftToExecuteCurrentTemporaryAction;
    protected float TimeLeftToExecuteCurrentTemporaryAction => _timeLeftToExecuteCurrentTemporaryAction;

    public delegate void OnTemporaryActionAddedDelegate(Action action, bool first);
    public event OnTemporaryActionAddedDelegate OnTemporaryActionAddedEvent;

    public delegate void OnTemporaryActionEnded(Action action);
    public event OnTemporaryActionEnded OnTemporaryActionEndedEvent;
    public delegate void OnTemporaryActionEndedStatic(Action action, HumanoidScript humanoidScript);
    public static event OnTemporaryActionEndedStatic OnTemporaryActionEndedStaticEvent;

    // Animations

    protected float _blockAnimationChangeTime;
    protected string _currentAnimationName;

    //

    protected float _extraDepth;

    // Movement

    protected bool _readyToStairs;
    public bool ReadyToStairs => _readyToStairs;
    protected bool _alreadyToStairs;
    public bool AlreadyToStairs => _alreadyToStairs;
    protected bool _alreadyToVerticalLadder;
    public bool AlreadyToVerticalLadder => _alreadyToVerticalLadder;

    private LadderScript _currentLadderScript;
    public LadderScript CurrentLadderScript => _currentLadderScript;
    private Transform _possibleLadderUpperTransform;
    private Transform _possibleLadderLowerTransform;
    private bool _startedMovementOnLadder;

    private VerticalLadderScript _possibleVerticalLadderScript;
    public VerticalLadderScript PossibleVerticalLadderScript => _possibleVerticalLadderScript;
    protected bool _verLadderPossible;
    protected bool _wasKickedFromVerLadder;
    public bool WasKickedFromVerLadder { get => _wasKickedFromVerLadder; set => _wasKickedFromVerLadder = value; }

    public delegate void OnSnappedToVerticalLadder();
    public event OnSnappedToVerticalLadder OnSnappedToVerticalLadderEvent;

    public delegate void OnUnlinkedFromVerticalLadder();
    public event OnUnlinkedFromVerticalLadder OnUnlinkedFromVerticalLadderEvent;

    private MovementType _movementType = MovementType.Medium;
    public MovementType MovementType => _movementType;
    protected float _speed = 5f;
    public float Speed => _speed;

    [SerializeField]
    private float _speedMultiplier = 1f;
    protected float SpeedMultiplier => _speedMultiplier;

    private bool _customCutsceneSpeedEnabled;
    public bool CustomCutsceneSpeedEnabled => _customCutsceneSpeedEnabled;
    private float _customCutsceneSpeed;
    public float CustomCutsceneSpeed => _customCutsceneSpeed;

    public void SetCustomCutsceneSpeed(bool customCutsceneSpeedEnabled, float customCutsceneSpeed = 1f)
    {
        _customCutsceneSpeedEnabled = customCutsceneSpeedEnabled;
        _customCutsceneSpeed = customCutsceneSpeed;
    }

    public delegate void OnMovementTypeChanged(MovementType movementType, MovementType previousMovementType);
    public event OnMovementTypeChanged OnMovementTypeChangedEvent;

    public delegate void OnGetDamage(HumanoidScript humanoidScript, float damage, HumanoidScript attackerScript, bool lethal);
    public event OnGetDamage OnGetDamageEvent;

    public delegate void OnGetDamageStatic(HumanoidScript humanoidScript, float damage, HumanoidScript attackerScript, bool lethal);
    public static event OnGetDamageStatic OnGetDamageStaticEvent;

    public delegate void OnGotPunched(AttackObjectScript attackObjectScript, HumanoidScript attackerScript, AttackResult attackResult);
    public event OnGotPunched OnGotPunchedEvent;
    public delegate void OnGotPunchedStatic(HumanoidScript humanoidScript, AttackObjectScript attackObjectScript, HumanoidScript attackerScript, AttackResult attackResult);
    public static OnGotPunchedStatic OnGotPunchedStaticEvent;

    public delegate void OnGotShot(ShotScript shotScript, HumanoidScript attackerScript, bool lethal);
    public event OnGotShot OnGotShotEvent;
    public delegate void OnGotShotStatic(HumanoidScript humanoidScript, ShotScript shotScript, HumanoidScript attackerScript, bool lethal);
    public static event OnGotShotStatic OnGotShotStaticEvent;

    private bool _shouldIgnoreCollisionWithFloorObjects = false; // TODO: It was true previously. False allows to correctly set initial _isGrounded value, but maybe this broke something else?

    protected CoverScript _takenCoverScript;
    public CoverScript TakenCoverScript { get => _takenCoverScript; set => _takenCoverScript = value; }

    private TwoDMovementZoneScript _twoDMovementZoneScript;
    public TwoDMovementZoneScript TwoDMovementZoneScript => _twoDMovementZoneScript;

    [SerializeField]
    private CapsuleCollider2D _movingGroundCollider;
    public CapsuleCollider2D MovingGroundCollider => _movingGroundCollider;

    public void SetTwoDMovementZoneScript(TwoDMovementZoneScript twoDMovementZoneScript)
    {
        _twoDMovementZoneScript = twoDMovementZoneScript;

        if (_movingGroundCollider != null)
        {
            if (_twoDMovementZoneScript != null)
            {
                _movingGroundCollider.gameObject.SetActive(true);
            }
            else
            {
                _movingGroundCollider.gameObject.SetActive(false);
            }
        }
    }

    private bool _isGrounded;
    public bool IsGrounded => _isGrounded;

    private void SetIsGrounded(bool isGrounded)
    {
        if (isGrounded != _isGrounded)
        {
            OnIsGroundedSetEvent?.Invoke(isGrounded);
            _isGrounded = isGrounded;
            UpdateCollisionWithFloorObjects();
        }
    }

    private IsInsideLight _isInsideLight = IsInsideLight.No;
    public IsInsideLight IsInsideLight => _isInsideLight;

    public delegate void OnIsGroundedSet(bool isGrounded);
    public event OnIsGroundedSet OnIsGroundedSetEvent;

    protected Vector2 _targetPosition;
    public Vector2 TargetPosition => _targetPosition;
    protected Path _pathToFollow;

    protected float _timeLeftGettingKicked;
    public float TimeLeftGettingKicked { get => _timeLeftGettingKicked; set => _timeLeftGettingKicked = value; }
    protected float _timeSinceStoppedGettingKicked;

    public int HumanoidTag => this is PlayerScript ? 1 : ((BotScript)this).BotTag;

    // Unserialized links

    private Transform _transform;
    public Transform Transform => _transform;

    private SpriteRenderer _spriteRenderer;
    protected SpriteRenderer SpriteRenderer => _spriteRenderer;
    private Rigidbody2D _rigidBody;
    public Rigidbody2D RigidBody => _rigidBody;

    private Animator _animator;
    public Animator Animator => _animator;
    private Collider2D _collider;
    public Collider2D Collider => _collider;
    private CapsuleCollider2D _capsuleCollider;
    public CapsuleCollider2D CapsuleCollider => _capsuleCollider;

    // Optimization

    private int _updateRate = 1;
    public int UpdateRate => _updateRate;
    private int _fixedUpdateRate = 1;
    public int FixedUpdateRate => _fixedUpdateRate;

    public void SetUpdateRate(int updateRate, int fixedUpdateRate)
    {
        if (updateRate == _updateRate && fixedUpdateRate == _fixedUpdateRate)
        {
            return;
        }

        _updateRate = updateRate;
        _fixedUpdateRate = fixedUpdateRate;

        InitializeUpdatePhase();
    }

    private float _unbiasedDeltaTime;
    public float UnbiasedDeltaTime => _unbiasedDeltaTime;
    private float _unbiasedFixedDeltaTime;
    public float UnbiasedFixedDeltaTime => _unbiasedFixedDeltaTime;

    private int _lastUpdatedFrame;
    public int LastUpdatedFrame => _lastUpdatedFrame;
    private int _lastFixedUpdatedFrame;
    public int LastFixedUpdatedFrame => _lastFixedUpdatedFrame;

    private int _updatePhase;
    public int UpdatePhase => _updatePhase;
    private int _fixedUpdatePhase;
    public int FixedUpdatePhase => _fixedUpdatePhase;

    // Zones

    private HostilityZoneGroup _currentHostilityZoneGroup;
    public HostilityZoneGroup CurrentHostilityZoneGroup => _currentHostilityZoneGroup;

    public void SetCurrentHostilityZoneGroup(HostilityZoneGroup hostilityZoneGroup)
    {
        _currentHostilityZoneGroup = hostilityZoneGroup;
    }

    private float _startingHalfHeight = 0.666667f;
    public float StartingHalfHeight => _startingHalfHeight;

    protected virtual void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _rigidBody = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _collider = GetComponent<Collider2D>();
        _capsuleCollider = GetComponent<CapsuleCollider2D>();

        if (_capsuleCollider == null)
        {
            Debug.LogWarning("CapsuleCollider2D is missing on " + gameObject.name);
            _startingHalfHeight = 0.5f;
        }
        else
        {
            _startingHalfHeight = _capsuleCollider.size.y * 0.5f;
        }

        _transform = GetComponent<Transform>();

        _health = _maxHealth;

        _unbiasedDeltaTime = Time.deltaTime;
        _unbiasedFixedDeltaTime = Time.fixedDeltaTime;

        InitializeUpdatePhase();
    }

    private void InitializeUpdatePhase()
    {
        int effectiveUpdateRate = Math.Max(_updateRate, 1); // Avoid division by zero
        int effectiveFixedUpdateRate = Math.Max(_fixedUpdateRate, 1); // Avoid division by zero

        // Compute a hash based on HumanoidTag
        int hash = HumanoidTag.GetHashCode();

        // Ensure the hash is non-negative
        hash = hash & 0x7FFFFFFF;

        // Calculate the update phase using the hash
        _updatePhase = hash % effectiveUpdateRate;
        _fixedUpdatePhase = hash % effectiveFixedUpdateRate;
    }

    private bool _started;

    protected virtual void Start()
    {
        IgnoreLadders();

        _started = true;
    }

    // On Methods

    protected virtual void OnEnable()
    {
        HumanoidScript.ActiveHumanoidScripts.Add(this);

        _animator.Play(_currentAnimationName); // This is needed because the animation is not played when the object is disabled

        if (_started)
        {
            IgnoreLadders(); // Ignoring ladders is reset when the object is disabled, so it needs to be set again
        }
    }

    protected virtual void OnDisable()
    {
        HumanoidScript.ActiveHumanoidScripts.Remove(this);
    }

    protected void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Moving Ground"))
        {
            UpdateIsGrounded(force: true); // Since Moving Ground is a separate layer, it is not checked via rays. Check it manually.
        }
    }

    // Combat

    // protected ObjectAdderScript CurrentObjectAdderScript;
    //
    // public void SetCurrentObjectScript(ObjectAdderScript objectAdderScript)
    // {
    //     CurrentObjectAdderScript = objectAdderScript;
    // }

    protected float _timeSinceLastGotHit;

    public virtual void GetHit(float damage, HumanoidScript attackerScript, bool lethal = false)
    {
        OnGetHit(damage, attackerScript, lethal: lethal);
        GetDamage(damage, attackerScript, lethal: lethal);
        _timeSinceLastGotHit = 0f;
    }

    protected virtual void OnGetHit(float damage, HumanoidScript attackerScript, bool lethal = false)
    {

    }

    private float _timeSinceGotDamage;

    protected virtual void GetDamage(float damage, HumanoidScript attackerScript, bool lethal = false)
    {
        if (_health - damage <= 0f)
        {
            _health = 0f;

            Die(attackerScript: attackerScript, lethal: lethal);
        }
        else
        {
            _health -= damage;
        }

        OnGetDamageEvent?.Invoke(this, damage, attackerScript, lethal);
        OnGetDamageStaticEvent?.Invoke(this, damage, attackerScript, lethal);
        _timeSinceGotDamage = 0f;
    }

    public virtual void GetShot(ShotScript shotScript, HumanoidScript attackerScript, bool lethal = false)
    {
        throw new NotImplementedException();
    }

    protected virtual void OnGetShot(ShotScript shotScript, HumanoidScript attackerScript, bool lethal)
    {
        OnGotShotEvent?.Invoke(shotScript, attackerScript, lethal);
        OnGotShotStaticEvent?.Invoke(this, shotScript, attackerScript, lethal);
    }

    public virtual void GetPunched(AttackObjectScript attackObjectScript, HumanoidScript attackerScript, out AttackResult attackResult)
    {
        throw new NotImplementedException();
    }

    protected virtual void OnGetPunched(AttackObjectScript attackObjectScript, HumanoidScript attackerScript, AttackResult attackResult)
    {
        OnGotPunchedEvent?.Invoke(attackObjectScript, attackerScript, attackResult);
        OnGotPunchedStaticEvent?.Invoke(this, attackObjectScript, attackerScript, attackResult);
    }

    public float ReturnHealthRatio()
    {
        return _health / _maxHealth;
    }

    // States & Actions

    // IsSmoked

    private bool _isSmokedBuffer;

    public void SetIsSmoked(bool isSmoked)
    {
        _isSmokedBuffer = isSmoked;
    }

    private void UpdateIsSmokedLoop()
    {
        if (_isSmokedBuffer)
        {
            _isSmoked = true;
        }
        else
        {
            _isSmoked = false;
        }

        _isSmokedBuffer = false;
    }

    // IsSlowedDown

    public void SetIsSlowedDown(bool isSlowedDown)
    {
        if (isSlowedDown == _isSlowedDown && isSlowedDown == false)
        {
            return;
        }

        bool oldIsSlowedDown = _isSlowedDown;

        _isSlowedDown = isSlowedDown;
        OnSetIsSlowedDown(isSlowedDown, oldIsSlowedDown);
    }

    protected virtual void OnSetIsSlowedDown(bool isSlowedDown, bool oldIsSlowedDown)
    {

    }

    // IsStunned

    private bool _isStunned;
    public bool IsStunned => _isStunned;

    private float _stunnedDurationLeft;

    private float _timeSinceLastStunned;
    public float TimeSinceLastStunned => _timeSinceLastStunned;

    public virtual void SetIsStunned(bool isStunned, float stunnedDuration)
    {
        if (isStunned == _isStunned && isStunned == false)
        {
            return;
        }

        bool oldIsStunned = _isStunned;

        _isStunned = isStunned;

        if (isStunned)
        {
            _stunnedDurationLeft = Mathf.Max(_stunnedDurationLeft, stunnedDuration);
        }

        OnSetStunned(isStunned, oldIsStunned);
    }

    protected virtual void OnSetStunned(bool isStunned, bool oldIsStunned)
    {
        if (isStunned)
        {
            _timeSinceLastStunned = 0f;
        }
    }

    //

    public virtual void Die(bool lethal = false, HumanoidScript attackerScript = null)
    {

    }
    
    private float _stateProtectionTime;

    public virtual void SetState(State state, float protectionTime = 0.0f, bool ignoreProtection = false)
    {
        if ((_stateProtectionTime > 0f) &&
            (IsStateProtected(state) == false) && 
            (ignoreProtection == false))
        {
            return;
        }

        State oldState = _state;

        _state = state;
        _stateProtectionTime = protectionTime;

        if (oldState != state) // TODO: Check if putting it after setting _state breaks anything
        {
            OnSetState(state, oldState);
        }
    }

    protected virtual void OnSetState(State state, State oldState)
    {
        OnStateSetEvent?.Invoke(state, oldState);
        _stateHistory.Add(new StateInfo(state));
    }

    private static bool IsStateProtected(State state)
    {
        return state is State.Dead or State.BeingStealthAttacked or State.Unconscious;
    }

    public virtual bool TryGetCurrentAction(out Action currentAction)
    {
        currentAction = null;

        return false;
    }

    public virtual Action GetCurrentAction()
    {
        return null;
    }

    public string GetCurrentAnyActionName()
    {
        if (_temporaryActions.Count > 0)
        {
            return GetCurrentTemporaryActionName();
        }
        else
        {
            return GetCurrentBaseActionName();
        }
    }

    public string GetCurrentTemporaryActionName()
    {
        if (_temporaryActions.Count == 0)
        {
            return "";
        }
        
        return _temporaryActions[0].ActionName;
    }

    public virtual string GetCurrentBaseActionName()
    {
        return "";
    }

    protected void NextTemporaryAction()
    {
        Action endingAction = _temporaryActions[0];

        _temporaryActions.RemoveAt(0);

        OnTemporaryActionHasEnded(endingAction);
        OnTemporaryActionEndedEvent?.Invoke(endingAction);
        OnTemporaryActionEndedStaticEvent?.Invoke(endingAction, this);

        if (HasNewBehaviourAfterTemporaryActionsHaveEnded(endingAction)) // if (_temporaryActions.Count == 1  ???
        {
            _temporaryActions = new List<Action>();
            return;
        }

        if (_temporaryActions.Count > 0)
        {
            Action temporaryAction = _temporaryActions[0];
            UseTemporaryAction(temporaryAction);
        }
        else
        {
            ReturnToBaseAction();
        }
    }

    protected void UseTemporaryAction(Action temporaryAction)
    {
        if (_state == State.Combat)
        {
            return;
        }

        _timeLeftToExecuteCurrentTemporaryAction = temporaryAction.TimeForExecution;
        SetState(temporaryAction.ActionState.ToState());
        _targetPosition = temporaryAction.TargetPosition;
    }

    public void WipeTemporaryActions()
    {
        List<Action> newList = new List<Action>();

        for (int i = 0; i < _temporaryActions.Count; i++)
        {
            if (_temporaryActions[i].IsProtected)
            {
                newList.Add(_temporaryActions[i]);
            }
        }

        _temporaryActions = newList;
    }

    public void WipeAllTemporaryActions()
    {
        _temporaryActions = new List<Action>();
    }

    public virtual void AddTemporaryActionLast(Action temporaryAction)
    {
        if (_state is State.Dead or State.Unconscious)
        {
            return;
        }

        _temporaryActions.Add(temporaryAction);
        OnTemporaryActionAddedEvent?.Invoke(temporaryAction, false);

        if (_temporaryActions.Count == 1)
        {
            UseTemporaryAction(temporaryAction);
        }
    }

    public virtual void AddTemporaryActionFirst(Action temporaryAction)
    {
        if (_state is State.Dead or State.Unconscious)
        {
            return;
        }

        _temporaryActions.Insert(0, temporaryAction);
        _timeLeftToExecuteCurrentTemporaryAction = temporaryAction.TimeForExecution;
        OnTemporaryActionAddedEvent?.Invoke(temporaryAction, true);

        UseTemporaryAction(temporaryAction);
    }

    public bool HasTemporaryActionWithName(string actionName)
    {
        for (int i = 0; i < _temporaryActions.Count; i++)
        {
            if (_temporaryActions[i].ActionName == actionName)
            {
                return true;
            }
        }

        return false;
    }

    protected virtual void OnTemporaryActionHasEnded(Action temporaryAction)
    {

    }

    public virtual void ReturnToBaseAction()
    {

    }

    public virtual bool HasNewBehaviourAfterTemporaryActionsHaveEnded(Action temporaryAction)
    {
        return false;
    }

    // Movement

    public void SetMovementType(MovementType movementType)
    {
        if (_movementType != movementType)
        {
            OnMovementTypeChangedEvent?.Invoke(movementType, _movementType);
        }

        if (_canRun == false && movementType == MovementType.Running)
        {
            _movementType = MovementType.Medium;
            return;
        }

        _movementType = movementType;
    }

    private (bool, MovementDirection) AvoidObstaclesInTwoDZone(MovementDirection movementDirection)
    {
        if (_twoDMovementZoneScript == null)
        {
            return (false, movementDirection);
        }

        switch (movementDirection)
        {
            case MovementDirection.Left:
                return AvoidObstaclesHorizontally(movementDirection);
            case MovementDirection.Right:
                return AvoidObstaclesHorizontally(movementDirection);

            case MovementDirection.Up:
                return AvoidObstaclesVertically(movementDirection);
            case MovementDirection.Down:
                return AvoidObstaclesVertically(movementDirection);

            default:
                return (false, movementDirection);
        }
    }

    private (bool, MovementDirection) AvoidObstaclesHorizontally(MovementDirection movementDirection)
    {
        LayerMask obstaclesMask = LayerMask.GetMask("MovingGroundColliders");
        Vector2 directionVector = movementDirection == MovementDirection.Left ? Vector2.left : Vector2.right;

        Vector2 position = Position();
        Vector2 feetPosition = new Vector2(position.x, position.y - _startingHalfHeight);

        RaycastHit2D hit = Physics2D.Raycast(feetPosition, directionVector, 3f, obstaclesMask);
        if (hit.collider == null)
        {
            return (false, movementDirection);
        }

        float raycastOffsetY = 0.0f;
        float maxY = _twoDMovementZoneScript.GetMaxYPosition();
        float minY = _twoDMovementZoneScript.GetMinYPosition();

        while (true)
        {
            raycastOffsetY += 1/30f;

            // Upwards adjustment.
            if (Position().y + raycastOffsetY <= maxY)
            {
                Vector2 adjustedOrigin = new Vector2(feetPosition.x, feetPosition.y + raycastOffsetY);
                RaycastHit2D upHit = Physics2D.Raycast(adjustedOrigin, directionVector, 3f, obstaclesMask);
                if (upHit.collider == null)
                {
                    SetIsFlipped(movementDirection == MovementDirection.Left);
                    return (true, MovementDirection.Up);
                }
            }

            // Downwards adjustment.
            if (position.y - raycastOffsetY >= minY)
            {
                Vector2 adjustedOrigin = new Vector2(feetPosition.x, feetPosition.y - raycastOffsetY);
                RaycastHit2D downHit = Physics2D.Raycast(adjustedOrigin, directionVector, 3f, obstaclesMask);
                if (downHit.collider == null)
                {
                    SetIsFlipped(movementDirection == MovementDirection.Left);
                    return (true, MovementDirection.Down);
                }
            }

            // If both upward and downward offsets have exceeded the boundaries, break out.
            if (feetPosition.y + raycastOffsetY > maxY && feetPosition.y - raycastOffsetY < minY)
            {
                break;
            }
        }

        Debug.LogError("AvoidObstaclesHorizontally() - couldn't avoid obstacle in 2D zone for " + gameObject.name);
        return (true, MovementDirection.None);
    }

    private (bool, MovementDirection) AvoidObstaclesVertically(MovementDirection movementDirection)
    {
        LayerMask obstaclesMask = LayerMask.GetMask("MovingGroundColliders");
        Vector2 directionVector = movementDirection == MovementDirection.Up ? Vector2.up : Vector2.down;

        Vector2 position = Position();
        Vector2 feetPosition = new Vector2(position.x, position.y - _startingHalfHeight);

        RaycastHit2D hit = Physics2D.Raycast(feetPosition, directionVector, 3f, obstaclesMask);
        if (hit.collider == null)
        {
            return (false, movementDirection);
        }

        float raycastOffsetX = 0.0f;

        float maxX = feetPosition.x + 3f;
        float minX = feetPosition.x - 3f;

        while (true)
        {
            raycastOffsetX += 0.2f;

            // Leftwards adjustment.
            if (Position().x - raycastOffsetX >= minX)
            {
                Vector2 adjustedOrigin = new Vector2(feetPosition.x - raycastOffsetX, feetPosition.y);
                RaycastHit2D leftHit = Physics2D.Raycast(adjustedOrigin, directionVector, 3f, obstaclesMask);
                if (leftHit.collider == null)
                {
                    return (true, MovementDirection.Left);
                }
            }

            // Rightwards adjustment.
            if (position.x + raycastOffsetX <= maxX)
            {
                Vector2 adjustedOrigin = new Vector2(feetPosition.x + raycastOffsetX, feetPosition.y);
                RaycastHit2D rightHit = Physics2D.Raycast(adjustedOrigin, directionVector, 3f, obstaclesMask);
                if (rightHit.collider == null)
                {
                    return (true, MovementDirection.Right);
                }
            }

            // If both left and right offsets have exceeded the boundaries, break out.
            if (feetPosition.x - raycastOffsetX < minX && feetPosition.x + raycastOffsetX > maxX)
            {
                break;
            }
        }

        Debug.LogError("AvoidObstaclesVertically() - couldn't avoid obstacle in 2D zone for " + gameObject.name);
        return (true, MovementDirection.None);
    }

    private bool CanMoveInTwoDZone(MovementDirection movementDirection)
    {
        if (_twoDMovementZoneScript == null)
        {
            return true;
        }

        Vector2 feetPosition = new Vector2(Position().x, Position().y - _startingHalfHeight);

        float movingGroundColliderHeight = _movingGroundCollider.size.y;
        float movingGroundColliderWidth = _movingGroundCollider.size.x;

        float extraRayOffset = 1 / 60f;

        LayerMask obstaclesMask = LayerMask.GetMask("MovingGroundColliders");

        if (movementDirection == MovementDirection.Up)
        {
            if (_twoDMovementZoneScript.GetMaxYPosition() < feetPosition.y)
            {
                return false;
            }

            Vector2 rayOriginLeft = new Vector2(feetPosition.x - movingGroundColliderWidth / 2f + extraRayOffset,
                feetPosition.y + movingGroundColliderHeight / 2f + extraRayOffset);
            Vector2 rayOriginRight = new Vector2(feetPosition.x + movingGroundColliderWidth / 2f - extraRayOffset,
                feetPosition.y + movingGroundColliderHeight / 2f + extraRayOffset);
            if (IsFlipped == false)
            {
                rayOriginRight.x += 3f;
            }
            else
            {
                rayOriginLeft.x -= 3f;
            }
            RaycastHit2D hit = Physics2D.Linecast(rayOriginLeft, rayOriginRight, obstaclesMask);
            if (hit.collider != null)
            {
                return false;
            }
        }
        else if (movementDirection == MovementDirection.Down)
        {
            if (_twoDMovementZoneScript.GetMinYPosition() > feetPosition.y)
            {
                return false;
            }

            Vector2 rayOriginLeft = new Vector2(feetPosition.x - movingGroundColliderWidth / 2f + extraRayOffset,
                feetPosition.y - movingGroundColliderHeight / 2f - extraRayOffset);
            Vector2 rayOriginRight = new Vector2(feetPosition.x + movingGroundColliderWidth / 2f - extraRayOffset,
                feetPosition.y - movingGroundColliderHeight / 2f - extraRayOffset);
            if (IsFlipped == false)
            {
                rayOriginRight.x += 3f;
            }
            else
            {
                rayOriginLeft.x -= 3f;
            }
            RaycastHit2D hit = Physics2D.Linecast(rayOriginLeft, rayOriginRight, obstaclesMask);
            if (hit.collider != null)
            {
                return false;
            }
        }
        else if (movementDirection == MovementDirection.Left)
        {
            Vector2 rayOriginTop = new Vector2(feetPosition.x - movingGroundColliderWidth / 2f,
                feetPosition.y + movingGroundColliderHeight / 2f - extraRayOffset);
            Vector2 rayOriginBottom = new Vector2(feetPosition.x - movingGroundColliderWidth / 2f,
                feetPosition.y - movingGroundColliderHeight / 2f + extraRayOffset);
            RaycastHit2D hit = Physics2D.Linecast(rayOriginTop, rayOriginBottom, obstaclesMask);
            if (hit.collider != null)
            {
                return false;
            }
        }
        else if (movementDirection == MovementDirection.Right)
        {
            Vector2 rayOriginTop = new Vector2(feetPosition.x + movingGroundColliderWidth / 2f,
                feetPosition.y + movingGroundColliderHeight / 2f - extraRayOffset);
            Vector2 rayOriginBottom = new Vector2(feetPosition.x + movingGroundColliderWidth / 2f,
                feetPosition.y - movingGroundColliderHeight / 2f + extraRayOffset);
            RaycastHit2D hit = Physics2D.Linecast(rayOriginTop, rayOriginBottom, obstaclesMask);
            if (hit.collider != null)
            {
                return false;
            }
        }

        return true;
    }

    private MovementDirection CorrectMovementInTwoDZone(MovementDirection movementDirection,
        PointScript nextPointScript, Vector2 targetPosition)
    {
        // If higher or lower than the point we are going to, move up or down to reach its level

        if (_twoDMovementZoneScript != null)
        {
            Vector2 positionToMoveTo = nextPointScript.gameObject.transform.position;
            Vector2 position = Position();

            if (_twoDMovementZoneScript.IsPositionInsideZone(targetPosition - new Vector2(0f, _startingHalfHeight)))
            {
                positionToMoveTo = targetPosition;
            }

            if (positionToMoveTo.y - position.y > 0.1f)
            {
                if (CanMoveInTwoDZone(MovementDirection.Up) == false)
                {
                    Debug.Log("CorrectMovementInTwoDZone() - cannot move UP for " + gameObject.name);
                    return movementDirection;
                }

                SetIsFlipped(movementDirection == MovementDirection.Left);
                return MovementDirection.Up;
            }
            else if (positionToMoveTo.y - position.y < -0.1f)
            {
                if (CanMoveInTwoDZone(MovementDirection.Down) == false)
                {
                    return movementDirection;
                }

                SetIsFlipped(movementDirection == MovementDirection.Left);
                return MovementDirection.Down;
            }
        }

        return movementDirection;
    }

    private MovementDirection CorrectTwoDMovement(MovementDirection movementDirection,
        PointScript nextPointScript, Vector2 targetPosition)
    {
        if (_twoDMovementZoneScript == null)
        {
            return movementDirection;
        }

        var (didAvoidObstacle, alteredMovementDirection) = AvoidObstaclesInTwoDZone(movementDirection);

        if (didAvoidObstacle)
        {
            movementDirection = alteredMovementDirection;
        }
        else
        {
            movementDirection = CorrectMovementInTwoDZone(movementDirection, nextPointScript, targetPosition);
        }

        return movementDirection;
    }

    public virtual void SetMovementTowards(Vector2 targetPosition)
    {
        Vector2 position = Position();
        Vector2? targetPositionOnLines = PathFinding.PositionOnLines(targetPosition);

        // If targetPositionOnLines is less than distance away scaled by updateRate, then just teleport there
        // This is to fix overshooting when the update rate is very low

        if (Time.timeScale > 0.01f && targetPositionOnLines.HasValue &&
            Vector2.Distance(targetPositionOnLines.Value, position) < _unbiasedDeltaTime * _speed * _speedMultiplier / Time.timeScale &&
            _updateRate > 1f)
        {
            _movement = new Movement(MovementDirection.None);
            SetPosition(targetPositionOnLines.Value);
            _rigidBody.velocity = Vector2.zero;
            return;
        }

        //

        if (targetPositionOnLines.HasValue == false || PathFinding.OutOfAreas(position))
        {
            Debug.Log("SetMovementTowards() - error - path is null becuase some point is out of areas - should either patrol or return to base if that is what intended" +
                      "for " + gameObject.name + " targetPosition = " + targetPosition);
            ReturnToBaseAction();
            return;
        }

        Vector2 positionOnLines = PathFinding.PositionOnLines(position).GetValueOrDefault(position);

        _pathToFollow = MainScript.Instance.PathFinding.FindPath(position, targetPositionOnLines.Value);

        Path path = _pathToFollow;

        if (path is null)
        {
            PointScript startingPoint = PathFinding.Instance.PointScriptFor(position);
            PointScript finishingPoint = PathFinding.Instance.PointScriptFor(targetPositionOnLines.Value);

            Debug.Log("WRONG " + gameObject.name + " Position() = " + position + " Point = " + startingPoint + " targetPositionOnLines = " + targetPositionOnLines + " Point = " + finishingPoint);
            return;
        }

        if (path.Points is null)
        {
            Debug.Log("WRONG " + gameObject.name + " point = " + position + " PS: path.points is null");
            return;
        }

        if (path.Points.Count < 2)
        {
            MovementDirection movementDirection = PathFinding.ReturnMovementInsideOnePointArea(
                path.Points[0], targetPositionOnLines.Value, positionOnLines);
            _movement = new Movement(CorrectTwoDMovement(movementDirection, path.Points[0], targetPosition));
            return;
        }

        if (!(path.Points[0].rightPoint is null))
        {
            if (path.Points[1].pointTag == path.Points[0].rightPoint.pointTag)
            {
                _movement = new Movement(CorrectTwoDMovement(MovementDirection.Right, path.Points[0], targetPosition));
                return;
            }
        }

        if (!(path.Points[0].leftPoint is null))
        {
            if (path.Points[1].pointTag == path.Points[0].leftPoint.pointTag)
            {
                _movement = new Movement(CorrectTwoDMovement(MovementDirection.Left, path.Points[0], targetPosition));
                return;
            }
        }

        if (!(path.Points[0].upPoint is null))
        {
            if (path.Points[1].pointTag == path.Points[0].upPoint.pointTag)
            {
                _movement = new Movement(CorrectTwoDMovement(MovementDirection.Up, path.Points[0], targetPosition));
                return;
            }
        }

        if (!(path.Points[0].downPoint is null))
        {
            if (path.Points[1].pointTag == path.Points[0].downPoint.pointTag)
            {
                _movement = new Movement(CorrectTwoDMovement(MovementDirection.Down, path.Points[0], targetPosition));
                return;
            }
        }

        if (!(path.Points[0].inwardsOrOutwardsPoint is null))
        {
            if (path.Points[1].pointTag == path.Points[0].inwardsOrOutwardsPoint.pointTag)
            {
                if (path.Points[0].WayOfMoving == WayOfMoving.Both)
                {
                    if (path.Points[0].gameObject.transform.position.y - position.y < -0.2f)
                    {
                        _movement = new Movement(CorrectTwoDMovement(MovementDirection.Down, path.Points[0],
                            targetPosition));
                    }
                    else if (path.Points[0].gameObject.transform.position.y - position.y > 0.2f)
                    {
                        _movement = new Movement(CorrectTwoDMovement(MovementDirection.Up, path.Points[0],
                            targetPosition));
                    }
                    else if ((path.Points[0].gameObject.transform.position.x - position.x) > 0.05f)
                    {
                        _movement = new Movement(CorrectTwoDMovement(MovementDirection.Right, path.Points[0],
                            targetPosition));
                    }
                    else if ((path.Points[0].gameObject.transform.position.x - position.x) < -0.05f)
                    {
                        _movement = new Movement(CorrectTwoDMovement(MovementDirection.Left, path.Points[0],
                            targetPosition));
                    }
                    else
                    {
                        TeleportByTeleporter(path.Points[1].Position);
                    }
                }
                else if (path.Points[0].WayOfMoving == WayOfMoving.Horizontal)
                {
                    if ((path.Points[0].gameObject.transform.position.x - position.x) > 0.05f)
                    {
                        _movement = new Movement(CorrectTwoDMovement(MovementDirection.Right, path.Points[0],
                            targetPosition));
                    }
                    else if ((path.Points[0].gameObject.transform.position.x - position.x) < -0.05f)
                    {
                        _movement = new Movement(CorrectTwoDMovement(MovementDirection.Left, path.Points[0],
                            targetPosition));
                    }
                    else
                    {
                        TeleportByTeleporter(path.Points[1].Position);
                    }
                }
                else if (path.Points[0].WayOfMoving == WayOfMoving.Vertical)
                {
                    if (path.Points[0].gameObject.transform.position.y - position.y < -0.2f)
                    {
                        _movement = new Movement(MovementDirection.Down);
                    }
                    else if (path.Points[0].gameObject.transform.position.y - position.y > 0.2f)
                    {
                        _movement = new Movement(MovementDirection.Up);
                    }
                    else
                    {
                        TeleportByTeleporter(path.Points[1].Position);
                    }
                }

                return;
            }
        }

        _movement = new Movement(MovementDirection.None);

        void TeleportByTeleporter(Vector2 nextPointPosition)
        {
            TeleporterScript currentTeleporterScript = UsefulFunctions.TeleporterScriptFor(transform.position);
            TeleporterScript targetTeleporterScript = UsefulFunctions.TeleporterScriptFor(nextPointPosition);

            if (currentTeleporterScript == null)
            {
                Debug.Log("TeleportByTeleporter() - error - teleporter is null. Will teleport without animation.");
                Teleport(nextPointPosition);
                return;
            }

            if (currentTeleporterScript.TeleporterState is TeleporterState.Blocked or TeleporterState.Locked ||
                currentTeleporterScript.IsBlockedByObject || targetTeleporterScript.IsBlockedByObject)
            {
                OnEncounteredBlockedOrLockedTeleporter(currentTeleporterScript);
                return;
            }

            if (currentTeleporterScript.TeleporterState is TeleporterState.ProhibitedToInteractWith)
            {
                Debug.Log("TeleportByTeleporter() - error - teleporter is prohibited to interact with. Doing nothing... This is temporary and should be fixed in the future.");
                return;
            }

            Teleport(nextPointPosition);
        }
    }

    protected virtual void OnEncounteredBlockedOrLockedTeleporter(TeleporterScript teleporterScript)
    {
        
    }

    private void IgnoreLadders() // Call this each OnEnable because IgnoreCollision is reset when gameObject is disabled
    {
        FloorObjectScript.SetIgnoreCollisionForHumanoids(this, _shouldIgnoreCollisionWithFloorObjects);

        foreach (LadderScript ladderScript in MainScript.Instance.LadderScripts)
        {
            Physics2D.IgnoreCollision(_collider, ladderScript.Collider, ladderScript.IgnoreCollisionByDefault());
        }
    }

    private void SnapToLadder(LadderScript ladderScript)
    {
        if (_currentLadderScript == ladderScript)
        {
            return;
        }

        if (_currentLadderScript)
        {
            UnlinkLadder();
        }

        _currentLadderScript = ladderScript;

        Physics2D.IgnoreCollision(_collider, ladderScript.Collider, false);
        UpdateCollisionWithFloorObjects();
    }

    private void TryUnlinkLadder()
    {
        if (_currentLadderScript is null)
        {
            return;
        }

        UnlinkLadder();
    }

    private void UnlinkLadder()
    {
        Physics2D.IgnoreCollision(_collider, _currentLadderScript.Collider, _currentLadderScript.IgnoreCollisionByDefault());

        _currentLadderScript = null;

        UpdateCollisionWithFloorObjects();
    }

    public void TryUnlinkVerticalLadder()
    {
        if (_possibleVerticalLadderScript is null)
        {
            return;
        }

        UnlinkVerticalLadder();
    }

    private void UnlinkVerticalLadder()
    {
        if (_possibleVerticalLadderScript == null &&
            _alreadyToVerticalLadder == false)
        {
            return;
        }

        _alreadyToVerticalLadder = false;
        _possibleVerticalLadderScript = null;

        OnUnlinkedFromVerticalLadderEvent?.Invoke();
    }

    private void SnapToVerticalLadder(VerticalLadderScript verticalLadderScript)
    {
        if (_possibleVerticalLadderScript == verticalLadderScript &&
            _alreadyToVerticalLadder)
        {
            return;
        }

        _possibleVerticalLadderScript = verticalLadderScript;
        _alreadyToVerticalLadder = true;

        OnSnappedToVerticalLadderEvent?.Invoke();
    }

    public void StepOffPipe(Vector2 stepOffPosition)
    {
        if (AlreadyToVerticalLadder == false)
        {
            Debug.LogError("PlayerScript.StepOff() - AlreadyToVerticalLadder is false");
            return;
        }

        UnlinkVerticalLadder();
        SetPosition(GetOnGroundRaycastPosition(stepOffPosition));
    }

    public void StepOnPipe(PipeScript pipeScript)
    {
        if (pipeScript == null)
        {
            Debug.LogError("PlayerScript.StepOnPipe() - pipeScript is null");
            return;
        }

        if (pipeScript.ShouldHumanoidBeFlipped)
        {
            SetIsFlipped(true);
        }
        else
        {
            SetIsFlipped(false);
        }

        SnapToVerticalLadder(pipeScript);
        _verLadderPossible = true;
        _rigidBody.velocity = new Vector2();
        _rigidBody.gravityScale = GetGravityScale();
        SetPosition(pipeScript.UpperTransform.position - new Vector3(0f, pipeScript.UpperStayMargin, 0f));
    }

    private List<LadderScript> _ladderScriptsNearby = new(); // O(logN) – using a tree
    private List<VerticalLadderScript> _verticalLadderScriptsNearby = new(); // O(N) – by iterating over all

    private const float _maxHorizontalVerticalLadderDistance = 0.5f;
    private const float _maxPipeStepoffHorizontalDistance = 1f;
    private const float _maxPipeStepoffVerticalDistance = 0.25f;

    protected void UpdateLadderMovementVariables()
    {
        if (_rigidBody.velocity.y > -0.5f)
        {
            _wasKickedFromVerLadder = false; //TODO: WTF?
        }

        _readyToStairs = false;
        _alreadyToStairs = false;
        _verLadderPossible = false;

        _possibleLadderLowerTransform = null;
        _possibleLadderUpperTransform = null;

        Vector2 position = Position();

        foreach (LadderScript ladderScript in _ladderScriptsNearby)
        {
            if (ladderScript.gameObject.activeInHierarchy == false)
            {
                continue;
            }

            Vector2 lowerPosition = ladderScript.LowerTransform.position;
            Vector2 upperPosition = ladderScript.UpperTransform.position;

            float xDistance1 = Mathf.Abs(lowerPosition.x - position.x);
            float yDistance1 = Mathf.Abs(lowerPosition.y - position.y);
            float xDistance2 = Mathf.Abs(upperPosition.x - position.x);
            float yDistance2 = Mathf.Abs(upperPosition.y - position.y);

            if (xDistance1 < ladderScript.LowerTransformAreaXDistance && yDistance1 < 0.08f)
            {
                _readyToStairs = true;
                _possibleLadderLowerTransform = ladderScript.LowerTransform;
            }
            else if (xDistance2 < ladderScript.UpperTransformAreaXDistance && yDistance2 < 0.08f)
            {
                _readyToStairs = true;
                _possibleLadderUpperTransform = ladderScript.UpperTransform;
            }
            else if (ladderScript.DistanceToSurface(position) < 0.08f)
            {
                _alreadyToStairs = true;
                SnapToLadder(ladderScript);
            }
        }

        if (_readyToStairs == false && _alreadyToStairs == false)
        {
            TryUnlinkLadder();
        }

        // Vertical ladders

        _possibleVerticalLadderScript = null;

        if (_wasKickedFromVerLadder)
        {
            UpdateStartedMovementOnLadder();
            UpdateCollisionWithFloorObjects();
            return;
        }

        foreach (VerticalLadderScript verticalLadderScript in _verticalLadderScriptsNearby)
        {
            if (verticalLadderScript.gameObject.activeInHierarchy == false)
            {
                continue;
            }

            float differenceHorizontal = position.x - verticalLadderScript.UpperTransform.position.x;

            if (differenceHorizontal is < _maxHorizontalVerticalLadderDistance and > -_maxHorizontalVerticalLadderDistance &&
                position.y > verticalLadderScript.LowerTransform.position.y - verticalLadderScript.MaxLowerJump &&
                position.y < verticalLadderScript.UpperTransform.position.y + verticalLadderScript.MaxUpperJump)
            {
                _verLadderPossible = true;
                _possibleVerticalLadderScript = verticalLadderScript;
                break;
            }

            if (this is PlayerScript && verticalLadderScript is PipeScript pipeScript) // Really just for the player now
            {
                if (pipeScript.PipeUpperHookScript == null || pipeScript.PipeUpperHookScript.StepOffPoint == null)
                {
                    continue;
                }

                if (Mathf.Abs(pipeScript.PipeUpperHookScript.StepOffPoint.position.x - position.x) < _maxPipeStepoffHorizontalDistance &&
                    Mathf.Abs(pipeScript.PipeUpperHookScript.StepOffPoint.position.y - position.y) < _maxPipeStepoffVerticalDistance)
                {
                    _verLadderPossible = true;
                    _possibleVerticalLadderScript = verticalLadderScript;
                    break;
                }
            }
        }

        // Extra methods

        UpdateStartedMovementOnLadder();
        UpdateCollisionWithFloorObjects();
    }

    private void UpdateStartedMovementOnLadder()
    {
        if (_alreadyToStairs && _movement.IsNone() == false)
        {
            _startedMovementOnLadder = true;
        }

        if (_alreadyToStairs == false && _movement.IsNone())
        {
            _startedMovementOnLadder = false;
        }
    }

    protected virtual void TryUpdateMovementType()
    {
        if (_state is State.Walking or State.PostPatroling or State.Standing)
        {
            SetMovementType(MovementType.Medium);
        }
        else if (_state == State.Running)
        {
            SetMovementType(MovementType.Running);
        }
        else if (_state != State.MovingBasedOnPlayer)
        {
            SetMovementType(MovementType.Running);
        }
    }

    protected virtual void TryUpdateSpeed()
    {
        if (_state == State.MovingBasedOnPlayer)
        {
            return;
        }

        if (_movementType == MovementType.Medium)
        {
            _speed = 3f;
        }
        else
        {
            _speed = 4.5f;
        }
    }

    private List<LightScript> _currentNeighboringLightScripts = new();
    public List<LightScript> CurrentNeighboringLightScripts => _currentNeighboringLightScripts;

    private IsInsideLight ReturnIsInsideLight()
    {
        if (_currentNeighboringLightScripts.Count == 0)
        {
            return IsInsideLight.No;
        }

        IsInsideLight isInsideLight = IsInsideLight.No;

        foreach (LightScript lightScript in _currentNeighboringLightScripts)
        {
            IsInsideLight isInsideCloseLight = lightScript.IsHumanoidScriptInsideLight(this);

            if (isInsideCloseLight == IsInsideLight.Close &&
                isInsideLight == IsInsideLight.No)
            {
                isInsideLight = IsInsideLight.Close;
            }
            else if (isInsideCloseLight == IsInsideLight.Yes)
            {
                isInsideLight = IsInsideLight.Yes;
                break;
            }
        }

        return isInsideLight;
    }

    protected virtual void UpdateIsInsideLight()
    {
        IsInsideLight isInsideLight = IsInsideLight.No;

        foreach (IsInsideLightVolumeScript isInsideLightVolumeScript in IsInsideLightVolumeScript.Active)
        {
            IsInsideLight isInsideLightVolume = isInsideLightVolumeScript.IsInsideLightVolume(this);

            if (isInsideLightVolume == IsInsideLight.Yes)
            {
                isInsideLight = IsInsideLight.Yes;
            }
            else if (isInsideLightVolume == IsInsideLight.Close &&
                     isInsideLight == IsInsideLight.No)
            {
                isInsideLight = IsInsideLight.Close;
            }
        }

        Vector2 position = Position();

        _currentNeighboringLightScripts.Clear();
        LightSystem.Instance.AllLightsRTree.SearchNonAlloc(new Envelope(position.x, position.y),
            _currentNeighboringLightScripts);

        IsInsideLight isInsideNeighboringLights = ReturnIsInsideLight();

        if (isInsideNeighboringLights == IsInsideLight.Yes)
        {
            isInsideLight = IsInsideLight.Yes;
        }
        else if (isInsideNeighboringLights == IsInsideLight.Close &&
                 isInsideLight == IsInsideLight.No)
        {
            isInsideLight = IsInsideLight.Close;
        }

        _isInsideLight = isInsideLight;
    }

    private void MovementInCar()
    {
        if (CarIsIn == null)
        {
            Debug.LogError("PerformInCar() - CarIsIn is null for " + gameObject.name);
            return;
        }

        if (CarIsIn.OnTransmission == null)
        {
            Debug.LogError("PerformInCar() - CarBody is null for " + gameObject.name);
            return;
        }

        transform.position = new Vector3(CarIsIn.OnTransmission.transform.position.x + HumanoidInCar.RelativePosition.x,
            CarIsIn.OnTransmission.transform.position.y + HumanoidInCar.RelativePosition.y, transform.position.z);
        _rigidBody.velocity = new Vector2();
    }

    public virtual void PerformMovement()
    {
        // Update alredyToStairs, readyToStairs & verLadders

        UpdateLadderMovementVariables();

        // Setting main movement variables

        _rigidBody.gravityScale = GetGravityScale();
        TryUpdateMovementType();
        UpdateIsFlipped();
        TryUpdateSpeed();

        if (_state is State.InCar)
        {
            MovementInCar();
            return;
        }

        // Humanoid's movement

        if (State is State.Dead or State.Inactive or State.Sleeping or State.Unconscious)
        {
            return;
        }

        Move(_movement);
    }

    public void Move(MovementDirection movementDirection)
    {
        Move(new Movement(movementDirection == MovementDirection.Up, movementDirection == MovementDirection.Down, movementDirection == MovementDirection.Right, movementDirection == MovementDirection.Left));
    }

    public void Move(Stick stick)
    {
        Move(new Movement(stick.North.Hold, stick.South.Hold, stick.East.Hold, stick.West.Hold));
    }

    public void Move(Movement movement)
    {
        if (IsGrounded == false && _twoDMovementZoneScript == null)
        {
            _rigidBody.velocity = new Vector2(_rigidBody.velocity.x - _rigidBody.velocity.x * _unbiasedDeltaTime, _rigidBody.velocity.y);
            _rigidBody.gravityScale = GetGravityScale();
            _rigidBody.bodyType = RigidbodyType2D.Dynamic;
            return;
        }

        if (_timeLeftGettingKicked > 0f)
        {
            return;
        }

        if ((humanoidType == HumanoidType.Player) && (_timeSinceStoppedGettingKicked < 0.5f))
        {
            movement = new Movement();
        }

        if (_alreadyToStairs || _readyToStairs)
        {
            if ((movement.Up) || (movement.Down))
            {
                movement = new Movement(movement.Up, movement.Down, false, false);
            }
        }

        if (_readyToStairs == false && _alreadyToStairs == false)
        {
            SimpleMovement(movement);
        }
        else if (_alreadyToStairs)
        {
            StairsMovement(movement);
        }
        else if (_readyToStairs)
        {
            ReadyToStairsMovement(movement);
        }
    }

    private void SimpleMovement(Movement movement)
    {
        _rigidBody.constraints = RigidbodyConstraints2D.FreezeRotation;

        if (movement.Left)
        {
            TryUnlinkVerticalLadder();
            _rigidBody.velocity = new Vector2(_speed * -1f, _rigidBody.velocity.y);
            _rigidBody.bodyType = RigidbodyType2D.Dynamic;

            if (_twoDMovementZoneScript != null)
            {
                _rigidBody.gravityScale = GetGravityScale();

                if (movement.Up && _twoDMovementZoneScript.GetMaxYPosition() + StartingHalfHeight > Position().y)
                {
                    _rigidBody.velocity = new Vector2(_speed * -1f, _speed * 0.15f);
                    _twoDMovementZoneScript.UpdateFakeGroundPosition(this);
                }
                else if (movement.Down && _twoDMovementZoneScript.GetMinYPosition() + StartingHalfHeight < Position().y)
                {
                    _rigidBody.velocity = new Vector2(_speed * -1f, -0.15f * _speed);
                    _twoDMovementZoneScript.UpdateFakeGroundPosition(this);
                }
                else
                {
                    _rigidBody.velocity = new Vector2(_speed * -1f, 0f);
                }
            }
        }
        else if (movement.Right)
        {
            TryUnlinkVerticalLadder();
            _rigidBody.velocity = new Vector2(_speed * 1f, _rigidBody.velocity.y);
            _rigidBody.bodyType = RigidbodyType2D.Dynamic;

            if (_twoDMovementZoneScript != null)
            {
                _rigidBody.gravityScale = GetGravityScale();

                if (movement.Up && _twoDMovementZoneScript.GetMaxYPosition() + StartingHalfHeight > Position().y)
                {
                    _rigidBody.velocity = new Vector2(_speed * 1f, _speed * 0.15f);
                    _twoDMovementZoneScript.UpdateFakeGroundPosition(this);
                }
                else if (movement.Down && _twoDMovementZoneScript.GetMinYPosition() + StartingHalfHeight < Position().y)
                {
                    _rigidBody.velocity = new Vector2(_speed * 1f, -0.15f * _speed);
                    _twoDMovementZoneScript.UpdateFakeGroundPosition(this);
                }
                else
                {
                    _rigidBody.velocity = new Vector2(_speed * 1f, 0f);
                }
            }
        }
        else if (_verLadderPossible == false)
        {
            TryUnlinkVerticalLadder();

            if (_twoDMovementZoneScript != null)
            {
                _rigidBody.gravityScale = GetGravityScale();
                _rigidBody.bodyType = RigidbodyType2D.Dynamic;

                if (IsFlipped == false)
                {
                    if (movement.Up && _twoDMovementZoneScript.GetMaxYPosition() + StartingHalfHeight > Position().y)
                    {
                        _rigidBody.velocity = new Vector2(_speed * 0.2f, _speed * 0.25f);
                        _twoDMovementZoneScript.UpdateFakeGroundPosition(this);
                    }
                    else if (movement.Down && _twoDMovementZoneScript.GetMinYPosition() + StartingHalfHeight < Position().y)
                    {
                        _rigidBody.velocity = new Vector2(_speed * 0.2f, _speed * -0.25f);
                        _twoDMovementZoneScript.UpdateFakeGroundPosition(this);
                    }
                    else
                    {
                        _rigidBody.velocity = new Vector2(_rigidBody.velocity.x * 0.5f, 0f);
                    }
                }
                else
                {
                    if (movement.Up && _twoDMovementZoneScript.GetMaxYPosition() + StartingHalfHeight > Position().y)
                    {
                        _rigidBody.velocity = new Vector2(-_speed * 0.2f, _speed * 0.25f);
                        _twoDMovementZoneScript.UpdateFakeGroundPosition(this);
                    }
                    else if (movement.Down && _twoDMovementZoneScript.GetMinYPosition() + StartingHalfHeight < Position().y)
                    {
                        _rigidBody.velocity = new Vector2(-_speed * 0.2f, -0.25f * _speed);
                        _twoDMovementZoneScript.UpdateFakeGroundPosition(this);
                    }
                    else
                    {
                        _rigidBody.velocity = new Vector2(_rigidBody.velocity.x * 0.5f, 0f);
                    }
                }

                return;
            }

            _rigidBody.velocity = this is PlayerScript ? new Vector2(_rigidBody.velocity.x * 0.5f, _rigidBody.velocity.y) : new Vector2(0f, _rigidBody.velocity.y);
        }
        else
        {
            if (_possibleVerticalLadderScript)
            {
                float downwardsSpeed = 1f;

                if (_possibleVerticalLadderScript is PipeScript)
                {
                    downwardsSpeed = 2f;
                }

                if (_alreadyToVerticalLadder == false)
                {
                    if (Movement.Down && _possibleVerticalLadderScript is PipeScript pipeScript) // Step on pipe in a directed manner
                    {
                        if (pipeScript.PipeUpperHookScript == null ||
                            pipeScript.PipeUpperHookScript.StepOffPoint == null)
                        {
                            Debug.LogError("HumanoidScript.Move() - pipeScript.PipeUpperHookScript is null for " + gameObject.name);
                        }
                        else if (Mathf.Abs(pipeScript.PipeUpperHookScript.StepOffPoint.position.x - Position().x) < 1f &&
                            Mathf.Abs(pipeScript.PipeUpperHookScript.StepOffPoint.position.y - Position().y) < 0.25f)
                        {
                            pipeScript.PipeUpperHookScript.StepOn();
                            return;
                        }
                    }

                    if (Position().y < _possibleVerticalLadderScript.LowerTransform.position.y)
                    {
                        if (movement.Up)
                        {
                            SetPosition(_possibleVerticalLadderScript.LowerTransform.position);
                            SnapToVerticalLadder(_possibleVerticalLadderScript);
                            _rigidBody.velocity = new Vector2();
                            _rigidBody.gravityScale = GetGravityScale();
                        }
                        else
                        {
                            _rigidBody.velocity = new Vector2(_rigidBody.velocity.x * 0.5f, _rigidBody.velocity.y);
                        }
                    }
                    else if (Position().y > _possibleVerticalLadderScript.UpperTransform.position.y -
                             _possibleVerticalLadderScript.ExtraBlockUpperPositionUpMovementBy)
                    {
                        if (movement.Down)
                        {
                            SetPosition(_possibleVerticalLadderScript.UpperTransform.position);
                            SnapToVerticalLadder(_possibleVerticalLadderScript);
                            _rigidBody.velocity = new Vector2();
                            _rigidBody.gravityScale = GetGravityScale();
                        }
                        else
                        {
                            _rigidBody.velocity = new Vector2(_rigidBody.velocity.x * 0.5f, _rigidBody.velocity.y);
                        }
                    }
                    else if ((movement.Up) || (movement.Down))
                    {
                        SetPosition(_possibleVerticalLadderScript.UpperTransform.position.x, transform.position.y);
                        SnapToVerticalLadder(_possibleVerticalLadderScript);
                        _rigidBody.velocity = new Vector2();
                        _rigidBody.gravityScale = GetGravityScale();
                    }
                    else
                    {
                        _rigidBody.velocity = new Vector2(_rigidBody.velocity.x * 0.5f, _rigidBody.velocity.y);
                    }
                }
                else // Vertical ladder movement
                {
                    SetPosition(_possibleVerticalLadderScript.UpperTransform.position.x, transform.position.y);

                    if (Position().y > _possibleVerticalLadderScript.UpperTransform.position.y +
                        _possibleVerticalLadderScript.UpperLeaveMargin)
                    {
                        TryUnlinkVerticalLadder();
                    }
                    else if (Position().y < _possibleVerticalLadderScript.LowerTransform.position.y -
                             _possibleVerticalLadderScript.LowerLeaveMargin)
                    {
                        TryUnlinkVerticalLadder();
                    }

                    if (_possibleVerticalLadderScript is PipeScript)
                    {
                        SetIsFlipped(((PipeScript)_possibleVerticalLadderScript).ShouldHumanoidBeFlipped);
                    }

                    _rigidBody.gravityScale = GetGravityScale();
                    _rigidBody.velocity = new Vector2(0, 0);

                    if (movement.Down)
                    {
                        _rigidBody.velocity = new Vector2(0, -1 * downwardsSpeed);
                    }
                    else if (movement.Up)
                    {
                        if (Position().y > _possibleVerticalLadderScript.UpperTransform.position.y - _possibleVerticalLadderScript.UpperStayMargin)
                        {
                            if (_possibleVerticalLadderScript is PipeScript pipeScript) // Step off pipe in a directed manner
                            {
                                if (pipeScript.PipeUpperHookScript != null)
                                {
                                    // EffectsScript.Instance.BlackScreenTransition.Play();
                                    pipeScript.PipeUpperHookScript.StepOff();
                                }
                                else
                                {
                                    Debug.LogError("HumanoidScript.Move() - pipeScript.PipeUpperHookScript is null for " + gameObject.name);
                                    TryUnlinkVerticalLadder();
                                }
                            }

                            _rigidBody.velocity = new Vector2(0, 0f);
                        }
                        else
                        {
                            _rigidBody.velocity = new Vector2(0, 1f);
                        }
                    }
                    else
                    {
                        _rigidBody.velocity = new Vector2(_rigidBody.velocity.x * 0.5f, _rigidBody.velocity.y);
                    }
                }
            }
        }
    }

    private void StairsMovement(Movement movement)
    {
        TryUnlinkVerticalLadder();

        if ((_isGrounded) && (movement.IsNone()))
        {
            _rigidBody.constraints = RigidbodyConstraints2D.FreezeRotation | RigidbodyConstraints2D.FreezePositionX;
            _rigidBody.velocity = new Vector2(0, 0);
            return;
        }

        _rigidBody.constraints = RigidbodyConstraints2D.FreezeRotation;

        if (_currentLadderScript.IsFlipped == false)
        {
            if ((movement.Up) || (movement.Right))
            {
                _rigidBody.velocity = _currentLadderScript.SnapToNormal(LadderMovementDirection.Right) * _speed;
            }
            else if ((movement.Down) || ((movement.Left)))
            {
                _rigidBody.velocity = _currentLadderScript.SnapToNormal(LadderMovementDirection.Left) * _speed;
            }
        }
        else
        {
            if ((movement.Up) || (movement.Left))
            {
                _rigidBody.velocity = _currentLadderScript.SnapToNormal(LadderMovementDirection.Left) * _speed;
            }
            else if ((movement.Down) || ((movement.Right)))
            {
                _rigidBody.velocity = _currentLadderScript.SnapToNormal(LadderMovementDirection.Right) * _speed;
            }
        }
    }

    private void ReadyToStairsMovement(Movement movement)
    {
        _rigidBody.constraints = RigidbodyConstraints2D.FreezeRotation;

        // If in the anchor range and has the needed input, then snap to the ladder.

        if (_possibleLadderLowerTransform)
        {
            LadderScript ladderScript = _possibleLadderLowerTransform.parent.GetComponent<LadderScript>();

            if (ladderScript.IsMovementForSnappingToLowerTransform(movement))
            {
                if (ladderScript.DistanceToSurface(Position()) < 0.08f)
                {
                    SnapToLadder(ladderScript);
                    StairsMovement(movement);
                    return;
                }

                TryUnlinkLadder();
                
                if (Position().x < _possibleLadderLowerTransform.position.x)
                {
                    SimpleMovement(new Movement(MovementDirection.Right));
                }
                else
                {
                    SimpleMovement(new Movement(MovementDirection.Left));
                }

                if (Position().y > _possibleLadderLowerTransform.position.y &&
                    _rigidBody.velocity.y > 0f)
                {
                    _rigidBody.velocity *= new Vector2(1f, 0f);
                }

                return;
            }
        }

        if (_possibleLadderUpperTransform)
        {
            LadderScript ladderScript = _possibleLadderUpperTransform.parent.GetComponent<LadderScript>();

            if (ladderScript.IsMovementForSnappingToUpperTransform(movement))
            {
                if (ladderScript.DistanceToSurface(Position()) < 0.08f)
                {
                    SnapToLadder(ladderScript);
                    StairsMovement(movement);
                    return;
                }

                TryUnlinkLadder();

                if (Position().x < _possibleLadderUpperTransform.position.x)
                {
                    SimpleMovement(new Movement(MovementDirection.Right));
                    return;
                }

                SimpleMovement(new Movement(MovementDirection.Left));
                return;
            }
        }
        
        // If in the anchor range and leaving the ladder, continue to leave ladder, then use outward movement.

        if (_possibleLadderLowerTransform)
        {
            LadderScript ladderScript = _possibleLadderLowerTransform.parent.GetComponent<LadderScript>();
            
            if (ladderScript.IsMovementForLeavingLowerTransform(movement))
            {
                if (ladderScript.IsInsideTheLadderArea(Position()) && 
                    _currentLadderScript == ladderScript)
                {
                    StairsMovement(movement);
                    return;
                }
                
                if (movement.Contains(MovementDirection.Down) && _startedMovementOnLadder)
                {
                    SimpleMovement(new Movement(ladderScript.IsFlipped == false ? MovementDirection.Left : MovementDirection.Right));
                    TryUnlinkLadder();
                    return;
                }
            }
        }

        if (_possibleLadderUpperTransform)
        {
            LadderScript ladderScript = _possibleLadderUpperTransform.parent.GetComponent<LadderScript>();
            
            if (ladderScript.IsMovementForLeavingUpperTransform(movement))
            {
                if (ladderScript.IsInsideTheLadderArea(Position()) && 
                    _currentLadderScript == ladderScript)
                {
                    StairsMovement(movement);
                    return;
                }
                
                if (movement.Contains(MovementDirection.Up))
                {
                    SimpleMovement(new Movement(ladderScript.IsFlipped == false ? MovementDirection.Right : MovementDirection.Left));
                }
                else
                {
                    SimpleMovement(movement);
                }
                
                if (Position().y > _possibleLadderUpperTransform.position.y &&
                    _rigidBody.velocity.y > 0f)
                {
                    _rigidBody.velocity *= new Vector2(1f, 0f);
                }
                
                TryUnlinkLadder();
                return;
            }
        }

        // If in the anchor range and has other input, use normal movement.

        TryUnlinkLadder();
        SimpleMovement(movement);
    }

    private RaycastHit2D[] _groundRaycastHits = new RaycastHit2D[10];
    private Vector2 _previousPositionIsGroundedCache;

    private void UpdateIsGrounded(bool force = false)
    {
        Vector2 currentPosition = Position();

        if (_twoDMovementZoneScript != null)
        {
            SetIsGrounded(true);
            return;
        }

        if ((_previousPositionIsGroundedCache - currentPosition).sqrMagnitude > 0.005f ||
            currentPosition == Vector2.zero || force)
        {
            _previousPositionIsGroundedCache = currentPosition;
        }
        else
        {
            return;
        }

        int size = Physics2D.CapsuleCastNonAlloc(currentPosition + _capsuleCollider.offset, 
            _capsuleCollider.size * new Vector2(Mathf.Abs(transform.localScale.x),
                Mathf.Abs(transform.localScale.y)) + new Vector2(-0.1f, 0.2f),
            CapsuleDirection2D.Vertical, 0f, Vector2.down,
            _groundRaycastHits, 0f, _groundLayerMask);

        for (int i = 0; i < size; i++)
        {
            RaycastHit2D hitInfo = _groundRaycastHits[i];

            if (hitInfo.point.y > currentPosition.y ||
                Physics2D.GetIgnoreCollision(hitInfo.collider, _collider))
            {
                continue;
            }

            SetIsGrounded(true);
            return;
        }

        if (_alreadyToVerticalLadder || _verLadderPossible)
        {
            SetIsGrounded(true); //Probably will need this for movement // TODO: remove
        }
        else
        {
            SetIsGrounded(false);
        }
    }

    public virtual void Teleport(Vector2 targetPosition, bool shouldOpenAndCloseOriginTeleporter = true, bool shouldOpenAndCloseTargetTeleporter = true)
    {
        // Open & Close Teleport if fount near by

        if (shouldOpenAndCloseOriginTeleporter)
        {
            TeleporterScript originTeleporterScript = UsefulFunctions.TeleporterScriptFor(Position());

            if (originTeleporterScript)
            {
                originTeleporterScript.StartOpenAndCloseCycle();
            }
        }

        if (shouldOpenAndCloseTargetTeleporter)
        {
            TeleporterScript targetTeleporterScript = UsefulFunctions.TeleporterScriptFor(targetPosition);

            if (targetTeleporterScript)
            {
                targetTeleporterScript.StartOpenAndCloseCycle();
            }
        }

        // Set position

        SetPosition(targetPosition);
    }

    // Animations

    protected virtual void UpdateAnimations()
    {
        if (_blockAnimationChangeTime <= 0f)
        {
            _blockAnimationChangeTime = 0f;
        }
        else
        {
            _blockAnimationChangeTime -= _unbiasedDeltaTime;
        }

        if (_state == State.Custom)
        {
            if (TryGetCurrentAction(out var currentAction))
            {
                if (currentAction.ActionState.ToState() == State.Custom)
                {
                    string customAnimationName = currentAction.GetCustomActionAnimationName();

                    if (customAnimationName != "")
                    {
                        TryChangeAnimationName(customAnimationName);
                        return;
                    }
                }
            }
        }

        UpdateIsFlipped();

        if (_blockAnimationChangeTime > 0f)
        {
            return;
        }

        string animationName = MapAnimationName(ChooseAnimationName());
        TryChangeAnimationName(animationName);
    }

    protected virtual string ChooseAnimationName()
    {
        throw new System.NotImplementedException();
    }

    protected virtual string MapAnimationName(string animationName)
    {
        return animationName;
    }

    public void ForceChangeAnimationName(string nextAnimationName, float blockOtherAnimationsTime, bool forceFromStart = false)
    {
        if ((nextAnimationName == _currentAnimationName && forceFromStart == false) || _animator is null)
        {
            return;
        }

        _blockAnimationChangeTime = blockOtherAnimationsTime;
        _currentAnimationName = nextAnimationName;

        if (forceFromStart)
        {
            _animator.Play(_currentAnimationName, -1, 0f);
            return;
        }

        _animator.Play(_currentAnimationName);
    }

    public void TryChangeAnimationName(string nextAnimationName, float blockOtherAnimationsTime = 0f)
    {
        if (nextAnimationName == _currentAnimationName)
        {
            return;
        }

        if (_blockAnimationChangeTime > 0f)
        {
            return;
        }

        _blockAnimationChangeTime = blockOtherAnimationsTime;
        _currentAnimationName = nextAnimationName;
        _animator.Play(_currentAnimationName);
    }

    public void ResetAnimationName()
    {
        _blockAnimationChangeTime = 0f;
        UpdateAnimations();
    }

    public float GetAnimationDuration(string animationName)
    {
        AnimationClip[] clips = _animator.runtimeAnimatorController.animationClips;

        for (int i = 0; i < clips.Length; i++)
        {
            if (clips[i].name == animationName)
            {
                return clips[i].length;
            }
        }

        Debug.LogError("No animation found for animationName: " + animationName);
        return 0f;
    }

    //

    protected void UpdateUnbiasedDeltaTime()
    {
        if (_lastUpdatedFrame == BotActivityManagerScript.Instance.UpdatesSinceStart) // Means this has already been called
        {
            return;
        }

        _unbiasedDeltaTime = BotActivityManagerScript.Instance.GetUnbiasedDeltaTimeFor(BotActivityManagerScript.Instance.UpdatesSinceStart - _lastUpdatedFrame);
    }

    protected void UpdateFixedUnbiasedDeltaTime()
    {
        if (_lastFixedUpdatedFrame == BotActivityManagerScript.Instance.FixedUpdatesSinceStart) // Means this has already been called
        {
            return;
        }

        _unbiasedFixedDeltaTime = BotActivityManagerScript.Instance.GetUnbiasedFixedDeltaTimeFor(BotActivityManagerScript.Instance.FixedUpdatesSinceStart - _lastFixedUpdatedFrame);
    }

    private bool ShouldPerformUpdate()
    {
        if (_lastUpdatedFrame == BotActivityManagerScript.Instance.UpdatesSinceStart) // Already running
        {
            return true;
        }

        int framesWithoutUpdate = BotActivityManagerScript.Instance.UpdatesSinceStart - _lastUpdatedFrame;
        return framesWithoutUpdate >= _updateRate && (_updatePhase == (BotActivityManagerScript.Instance.UpdatesSinceStart % _updateRate));
    }

    private bool ShouldPerformFixedUpdate()
    {
        if (_lastFixedUpdatedFrame == BotActivityManagerScript.Instance.FixedUpdatesSinceStart) // Already running
        {
            return true;
        }

        int framesWithoutUpdate = BotActivityManagerScript.Instance.FixedUpdatesSinceStart - _lastFixedUpdatedFrame;
        return framesWithoutUpdate >= _fixedUpdateRate && (_fixedUpdatePhase == (BotActivityManagerScript.Instance.FixedUpdatesSinceStart % _fixedUpdateRate));
    }

    protected bool ShouldExitUpdate()
    {
        if (ShouldPerformUpdate())
        {
            _lastUpdatedFrame = BotActivityManagerScript.Instance.UpdatesSinceStart;
            return false;
        }

        return true;
    }

    protected bool ShouldExitFixedUpdate()
    {
        if (ShouldPerformFixedUpdate())
        {
            _lastFixedUpdatedFrame = BotActivityManagerScript.Instance.FixedUpdatesSinceStart;
            return false;
        }

        return true;
    }

    protected virtual void Update()
    {
        UpdateUnbiasedDeltaTime();

        if (ShouldExitUpdate())
        {
            return;
        }

        UpdateIsInsideLight();
        UpdateTransportingBody();
        UpdateHeathVariables();

        if (_timeLeftGettingKicked <= 0f)
        {
            _timeLeftGettingKicked = 0f;
            _timeSinceStoppedGettingKicked += _unbiasedDeltaTime;
        }
        else if (_timeLeftGettingKicked > 0f)
        {
            _timeLeftGettingKicked -= _unbiasedDeltaTime;
            _timeSinceStoppedGettingKicked = 0f;
        }

        UpdateStunned();
        UpdateStateParameters();
        UpdateIsFlippedProtection();
    }

    private void UpdateHeathVariables()
    {
        _timeSinceGotDamage += _unbiasedDeltaTime;
        _timeSinceLastGotHit += _unbiasedDeltaTime;
    }

    private bool _previousIsGrounded;

    protected virtual void UpdateCollisionWithFloorObjects()
    {
        bool shouldIgnoreCollisionWithFloorObjects = (_rigidBody.velocity.y > 0.01f && _isGrounded == false) ||
                                             _currentLadderScript is not null ||
                                             _alreadyToVerticalLadder ||
                                             _twoDMovementZoneScript != null;

        if (_shouldIgnoreCollisionWithFloorObjects != shouldIgnoreCollisionWithFloorObjects ||
            _previousIsGrounded != _isGrounded)
        {
            _previousIsGrounded = _isGrounded;
            _shouldIgnoreCollisionWithFloorObjects = shouldIgnoreCollisionWithFloorObjects;
            FloorObjectScript.SetIgnoreCollisionForHumanoids(this, shouldIgnoreCollisionWithFloorObjects);
        }
    }

    private void UpdateStunned()
    {
        if (_stunnedDurationLeft > 0f)
        {
            _stunnedDurationLeft -= _unbiasedDeltaTime;
        }
        else
        {
            SetIsStunned(false, 0f);
        }

        _timeSinceLastStunned += _unbiasedDeltaTime;
    }

    private void UpdateTransportingBody()
    {
        if (_isTransportingHumanoid == false)
        {
            return;
        }

        if (_humanoidScriptBeingTransported == null)
        {
            Debug.Log("Error - No humanoidScriptBeingTransported");
        }

        _humanoidScriptBeingTransported.SetIsFlipped(_isFlipped);
        _humanoidScriptBeingTransported.SetPosition(Position());
    }

    private void UpdateStateParameters()
    {
        if (_stateProtectionTime > 0f)
        {
            _stateProtectionTime -= _unbiasedDeltaTime;
        }
        else
        {
            _stateProtectionTime = 0f;
        }

        for (int i = _stateHistory.Count - 1; i >= 0; i--)
        {
            if (i == _stateHistory.Count - 1 && _stateHistory[i].State == _state)
            {
                _stateHistory[i].AddTimeLasted(_unbiasedDeltaTime);
                continue;
            }

            _stateHistory[i].AddTimeSince(_unbiasedDeltaTime);

            if (_stateHistory[i].TimeSinceEnded > 100f)
            {
                _stateHistory.RemoveAt(i);
            }
        }
    }

    protected virtual void UpdateIsFlipped()
    {
        if (_timeLeftGettingKicked <= 0f && _timeSinceStoppedGettingKicked > 0.1f)
        {
            if (_rigidBody.velocity.x > 0.1f)
            {
                SetIsFlipped(false);
            }
            else if (_rigidBody.velocity.x < -0.1f)
            {
                SetIsFlipped(true);
            }
        }
    }

    private void UpdateIsFlippedProtection()
    {
        if (_isFlippedProtectionTime > 0f)
        {
            _isFlippedProtectionTime -= _unbiasedDeltaTime;
        }
        else
        {
            _isFlippedProtectionTime = 0f;
        }
    }

    private Vector2 _previousPositionCache;

    private void UpdatePreviousPositionCache()
    {
        Vector2 position = Position();

        if ((_previousPositionCache - position).sqrMagnitude > 0.005f ||
            position == Vector2.zero)
        {
            OnHumanoidMoved();
            _previousPositionCache = position;
        }
    }

    protected virtual void OnHumanoidMoved()
    {
        // Update ladders
        Vector2 position = Position();
        _ladderScriptsNearby.Clear();
        MainScript.Instance.LadderRTree.SearchNonAlloc(new Envelope(position.x, position.y), _ladderScriptsNearby);

        // Update vertical ladders
        _verticalLadderScriptsNearby.Clear();

        foreach (VerticalLadderScript verticalLadderScript in MainScript.Instance.VerticalLadderScripts)
        {
            float differenceHorizontal = position.x - verticalLadderScript.UpperTransform.position.x;

            if (differenceHorizontal is < _maxHorizontalVerticalLadderDistance and > -_maxHorizontalVerticalLadderDistance &&
                position.y > verticalLadderScript.LowerTransform.position.y - verticalLadderScript.MaxLowerJump &&
                position.y < verticalLadderScript.UpperTransform.position.y + verticalLadderScript.MaxUpperJump)
            {
                _verticalLadderScriptsNearby.Add(verticalLadderScript);
                continue;
            }

            if (this is PlayerScript && verticalLadderScript is PipeScript pipeScript) // Really just for the player now
            {
                if (pipeScript.PipeUpperHookScript == null || pipeScript.PipeUpperHookScript.StepOffPoint == null)
                {
                    continue;
                }

                if (Mathf.Abs(pipeScript.PipeUpperHookScript.StepOffPoint.position.x - position.x) < _maxPipeStepoffHorizontalDistance &&
                    Mathf.Abs(pipeScript.PipeUpperHookScript.StepOffPoint.position.y - position.y) < _maxPipeStepoffVerticalDistance)
                {
                    _verticalLadderScriptsNearby.Add(verticalLadderScript);
                }
            }
        }
    }

    private void UpdateRealAnimatorState() // TODO: Experimental: to update state when it gets unculled
    {
        if (_animator == null || _animator.runtimeAnimatorController == null)
        {
            return;
        }

        AnimatorStateInfo stateInfo = _animator.GetCurrentAnimatorStateInfo(0);

        if (stateInfo.IsName(_currentAnimationName) == false)
        {
            bool stateExists = _animator.HasState(0, Animator.StringToHash(_currentAnimationName));

            if (stateExists == false)
            {
                Debug.LogWarning($"State '{_currentAnimationName}' does NOT exist in animator controller!");
                return;
            }

            _animator.Play(_currentAnimationName);
        }
    }

    protected virtual void LateUpdate()
    {
        UpdateDepth();
        blackMaskedRenderer.sprite = _spriteRenderer.sprite;
        UpdatePreviousPositionCache();
        UpdateRealAnimatorState();
    }

    protected virtual void FixedUpdate()
    {
        UpdateFixedUnbiasedDeltaTime();

        if (ShouldExitFixedUpdate())
        {
            return;
        }

        UpdateIsSmokedLoop();
        UpdateIsGrounded();
    }

    public virtual bool IsInHalfCover()
    {
        return false;
    }

    public virtual bool IsActive()
    {
        return State is not State.Dead and not State.Unconscious and not State.Inactive;
    }

    public virtual bool IsInFullCoverOrHideout()
    {
        return false;
    }

    public void SetPosition(float x, float y)
    {
        SetPosition(new Vector3(x, y, transform.position.z));
    }

    public void SetPosition(Vector2 vector2)
    {
        transform.position = new Vector3(vector2.x, vector2.y, transform.position.z);
    }

    public void OnEnterDepthModifier(float extraDepth)
    {
        _extraDepth = extraDepth;
    }

    public void OnExitDepthModifier()
    {
        _extraDepth = 0f;
    }

    protected virtual float GetGravityScale()
    {
        if (_twoDMovementZoneScript != null)
        {
            return 0f; // No gravity while in 2D movement zone
        }

        if (_alreadyToVerticalLadder)
        {
            return 0f;
        }

        if (_state is State.InCar) // Moves with the car
        {
            return 0f;
        }

        return 1f;
    }

    protected virtual void UpdateDepth()
    {
        Vector2 position = transform.position;

        if (_state is State.InCar)
        {
            if (CarIsIn == null)
            {
                Debug.LogError("UpdateDepth() - CarIsIn is null for " + gameObject.name);
                return;
            }

            _transform.position = new Vector3(position.x, position.y, CarIsIn.gameObject.transform.position.z + 0.001f);
            return;
        }

        // float depth = (_transform.position.y - CameraScript.Main.transform.position.y) * 0.1f + _extraDepth - 0.001f; // ATTEMPT AT NEW LOGIC
        float depth = (position.y * 0.02f) + _extraDepth + 0.001f; // Was _transform.position.y * 0.01f + _extraDepth - 0.001f

        if (_currentAnimationName.Contains("itting")) // Sitting, sitting
        {
            depth += 0.001f;
        }

        if (TakenCoverScript != null)
        {
            depth += 0.5f;
        }

        _transform.position = new Vector3(position.x, position.y, depth);
    }

    private bool IsPositionOnTheStairWay(Vector2 position)
    {
        return MainScript.Instance.IsPositionOnTheStairWay(position);
    }

    public Vector2 GetOnGroundRaycastPosition(Vector2 position, bool includeStairs = false)
    {
        int layerMask = LayerMask.GetMask("Ground", "Walls");

        if (includeStairs)
        {
            layerMask = LayerMask.GetMask("Ground", "Walls", "Stairs");
        }

        RaycastHit2D raycastHit = Physics2D.Raycast(position, Vector2.down, 2f, layerMask);

        if (raycastHit)
        {
            if (raycastHit.point.y < position.y - _startingHalfHeight)
            {
                foreach (TwoDMovementZoneScript twoDMovementZoneScript in TwoDMovementZoneScript.Active)
                {
                    if (twoDMovementZoneScript.IsPositionInsideZone(raycastHit.point))
                    {
                        return new Vector2(raycastHit.point.x, twoDMovementZoneScript.GetMaxYPosition() + _startingHalfHeight);
                    }
                }

                return raycastHit.point + new Vector2(0f, _startingHalfHeight);
            }

            return raycastHit.point + new Vector2(0f, _startingHalfHeight);
        }

        return position;
    }

    public Vector2 Position(bool scaleAdjusted = true)
    {
        if (scaleAdjusted == false || Math.Abs(transform.localScale.y - 1f) < 0.001f || _capsuleCollider == null)
        {
            return transform.position;
        }

        float correction = (_capsuleCollider.size.y * transform.localScale.y - _capsuleCollider.size.y) * 0.5f;

        return new Vector2(transform.position.x, transform.position.y - correction);
    }

    public Direction ReturnDirection()
    {
        if (_isFlipped)
        {
            return global::Direction.Left;
        }
        else
        {
            return global::Direction.Right;
        }
    }
}

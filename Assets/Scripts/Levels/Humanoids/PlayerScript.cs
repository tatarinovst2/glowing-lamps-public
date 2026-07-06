using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Kit.Controls;
using Kit.Saving;
using Kit.Camera;
using Kit.Dialogue;
using Kit.Effects;
using Kit.Items;
using Kit.UI;
using RBush;
using UnityEngine.SceneManagement;

public enum PlayerActionState
{
    Normal,
    Combat,
    ActiveCombat
}

public enum PlayerPositionState
{
    Normal,
    InVentilation,
    InCover,
    InHideout,
    InArea,
    InGarbageDisposal,
    OnWire,
    SpyingThroughKeyhole,
    Unrendered
}

public class PlayerScript : HumanoidScript, ISaveable
{
    // MAIN VARIABLES

    private static PlayerScript _instance;
    public static PlayerScript Instance => _instance;

    [Header("Links")]
    [SerializeField]
    private WalkieTalkieScript _walkieTalkieScript;
    public WalkieTalkieScript WalkieTalkieScript => _walkieTalkieScript;

    [Header("Debug")]
    private bool _isDead = false;
    public bool IsDead => _isDead;

    private CoverType _partiallyHiddenType = CoverType.None;
    public CoverType PartiallyHiddenType { get => _partiallyHiddenType;
        set => _partiallyHiddenType = value;
    }

    private PlayerActionState _playerActionState;
    public PlayerActionState PlayerActionState => _playerActionState;
    private PlayerPositionState _playerPositionState;
    public PlayerPositionState PlayerPositionState => _playerPositionState;
    private PlayerPositionState _prePlayerPositionStateForAI;
    public PlayerPositionState PrePlayerPositionStateForAI => _prePlayerPositionStateForAI;

    public delegate void OnPlayerPositionStateChanged(PlayerPositionState playerPositionState, PlayerPositionState previousPlayerPositionState);
    public event OnPlayerPositionStateChanged OnPlayerPositionStateChangedEvent;

    public delegate void OnPlayerDidRespawn();
    public event OnPlayerDidRespawn OnPlayerDidRespawnEvent;

    private float _darkenedAmount = 0f;

    private bool _willRespawn = false;
    public bool WillRespawn => _willRespawn;

    // Movement

    // Jump

    [Header("Main variables")]
    [SerializeField]
    private float _jumpSpeed = 5.5f;

    private bool AllowDoubleJump()
    {
        if (ArtifactSystem.Instance.IsArtifactEquipped(ArtifactNames.SpringFromZhiguli))
        {
            return true;
        }

        return false;
    }

    [SerializeField]
    private float _stoppedJumpingVerticalMultiplier = 0f;
    [SerializeField]
    private float _minimalJumpingTime = 0.2f;
    [SerializeField]
    private float _coyoteTime = 0.2f;

    private float _coyoteTimeLeft = 0f;
    private float _timeWhenMustJump = 0f;
    private bool _hasUsedDoubleJump = false;
    private bool _isJumping = false;
    public bool IsJumping => _isJumping;
    private bool _hasJumped = false;
    private bool _isDoubleJumping = false;

    private void SetHasJumped(bool hasJumped)
    {
        if (hasJumped == _hasJumped)
        {
            return;
        }

        _hasJumped = hasJumped;
        OnHasJumpedChangedEvent?.Invoke(hasJumped);
    }

    public delegate void OnHasJumpedChanged(bool hasJumped);
    public event OnHasJumpedChanged OnHasJumpedChangedEvent;

    // Backwards Dash

    [SerializeField]
    private float _backwardsDashSpeed = 10.0f;
    [SerializeField]
    private float _backwardsDashDistance = 1f;
    [SerializeField]
    private float _waitTimeBetweenBackwardsDashes = 1.5f;

    private bool _canBackwardsDash = true;
    private float _timeSinceBackwardsDash = 0.0f;
    private bool _isBackwardsDashing = false;

    private VentilationPath _currentVentilationPath = null;
    public VentilationPath CurrentVentilationPath { get => _currentVentilationPath;
        set => _currentVentilationPath = value;
    }

    private WireStationScript _currentWireStationScript = null;
    public WireStationScript CurrentWireStationScript { get => _currentWireStationScript;
        set => _currentWireStationScript = value;
    }

    // Combat

    private bool _isStealthAttacking;
    public bool IsStealthAttacking => _isStealthAttacking;

    public void SetStealthAttacking(bool isStealthAttacking)
    {
        _isStealthAttacking = isStealthAttacking;
    }

    private NoWeaponCombatPlayerScript _noWeaponCombatPlayerScript;

    // Frozen state

    private FrozenState _frozenState = FrozenState.None;
    public FrozenState FrozenState => _frozenState;

    public delegate void OnFrozenStateChangedDelegate(FrozenState frozenState, FrozenState previousFrozenState);
    public static event OnFrozenStateChangedDelegate OnFrozenStateChangedEvent;

    public void SetFrozenState(FrozenState frozenState)
    {
        FrozenState oldFrozenState = _frozenState;

        _frozenState = frozenState;

        if (oldFrozenState != frozenState)
        {
            OnFrozenStateChanged(frozenState, oldFrozenState);
            OnFrozenStateChangedEvent?.Invoke(frozenState, oldFrozenState);
        }
    }

    // Firing cursor

    [SerializeField]
    private FiringCursorScript _firingCursorScript;
    public FiringCursorScript FiringCursorScript => _firingCursorScript;

    //

    [SerializeField]
    private GameObject _sleepingZSign;
    [SerializeField]
    private GameObject _resistanceBand;

    [SerializeField]
    private AudioSource _respawnAudioSource;
    [SerializeField]
    private AudioSource _heartbeatAudioSource;

    public void SetPlayerPositionState(PlayerPositionState playerPositionState)
    {
        if (_playerPositionState != playerPositionState)
        {
            OnPlayerPositionStateChangedEvent?.Invoke(playerPositionState, _playerPositionState);
        }

        _playerPositionState = playerPositionState;
    }

    private void UpdatePlayerActionState()
    {
        _playerActionState = PlayerActionState.Normal;
        Vector2 playerPosition = Position();

        foreach (BotScript botScript in BotScript.ActiveBotScripts)
        {
            if (botScript.State is State.Dead or State.Unconscious or State.Inactive or State.Sleeping)
            {
                continue;
            }

            if (botScript.IsHostileTargetNull())
            {
                continue;
            }

            if (botScript.HostileTarget.ReturnHumanoidType() != HumanoidType.Player)
            {
                continue;
            }

            Vector2 botPosition = botScript.Transform.position;

            if (((IsFlipped == false) && (botPosition.x + 0.2f > playerPosition.x)) ||
                (IsFlipped && (botPosition.x - 0.2f < playerPosition.x)))
            {
                if ((botScript.HostileTarget.IsSeen() && 
                     (botScript.HostileTarget.GetViewTowards() == ViewTowards.AttackOnSight)) &&
                     (botScript.State == State.Combat))
                {
                    _playerActionState = PlayerActionState.Combat;
                }
            }

            if (botScript is not CombatBotScript combatBotScript)
            {
                continue;
            }

            if (combatBotScript.CombatMode is CombatMode.CloseCombat or CombatMode.RangedCombat)
            {
                _playerActionState = PlayerActionState.Combat;
            }

            if (combatBotScript.CombatMode == CombatMode.CloseCombat)
            {
                _playerActionState = PlayerActionState.ActiveCombat;
                break;
            }
        }
    }

    public override void Die(bool lethal = false, HumanoidScript attackerScript = null)
    {
        if (MainScript.Instance.GodMode)
        {
            return;
        }

        if (_willRespawn)
        {
            return;
        }

        foreach (LevelAreaScript levelAreaScript in LevelAreaScript.Actives)
        {
            if (levelAreaScript.PlayerWillDie(attackerScript) == false)
            {
                return;
            }
        }

        if (ItemSystem.Instance.TryUseItem(ItemType.Goo, 1))
        {
            StartCoroutine(RespawnCoroutine());
        }
        else
        {
            StartCoroutine(DieCoroutine());
        }
    }

    private IEnumerator RespawnCoroutine()
    {
        _willRespawn = true;
        _health = _maxHealth;

        EffectsScript.Instance.BlackScreenTransition.Play();
        _respawnAudioSource.Play();

        if (RespawnPointSystem.Instance.CurrentRespawnPointScript)
        {
            SetPosition(RespawnPointSystem.Instance.CurrentRespawnPointScript.SpawnPosition);
        }
        else if (RespawnPointSystem.Instance.DefaultRespawnPointScript)
        {
            SetPosition(RespawnPointSystem.Instance.DefaultRespawnPointScript.SpawnPosition);
        }
        else
        {
            SetPosition(new Vector2(0f, 0f));
        }

        CameraScript.Main.ForceSetCameraPosition(Position() + new Vector2(0f, 1f));

        yield return new WaitForSeconds(0.5f);

        try
        {
            OnPlayerDidRespawnEvent?.Invoke();
        }
        catch (Exception e)
        {
            Debug.LogError("OnPlayerDidRespawnEvent: " + e.Message + "\n" + e.StackTrace);
        }

        _willRespawn = false;
    }

    private IEnumerator DieCoroutine()
    {
        _isDead = true;
        SetState(State.Dead);
        ForceChangeAnimationName("Player_Falls", float.PositiveInfinity);

        yield return new WaitForSeconds(0.5f);

        UIScript.Instance.ActivateUIMode(UIScript.Instance.GetModeScript<UIGameOverModeScript>());
    }

    protected override void Awake()
    {
        base.Awake();

        _instance = this;

        EnhancerSystem.OnEnhancerActivatedEvent += OnEnhancerActivated;
        EnhancerSystem.OnEnhancerDeactivatedEvent += OnEnhancerDeactivated;
        UIScript.OnCurrentModesChangedEvent += OnCurrentModesChanged;
        SpyingHoleScript.OnSpyingStartEvent += OnSpyingStarted;
        SpyingHoleScript.OnSpyingExitEvent += OnSpyingExited;
    }

    protected override void Start()
    {
        base.Start();

        if (_state is State.Sleeping)
        {
            _sleepingZSign.SetActive(true);
        }

        _noWeaponCombatPlayerScript =
            (NoWeaponCombatPlayerScript)Kit.Weapons.WeaponsSystem.Instance.GetWeaponScriptWithName("No Weapon");
    }

    public void ResetTargetPosition()
    {
        _targetPosition = new Vector2();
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

        return false;
    }

    public override Action GetCurrentAction()
    {
        if (TemporaryActions.Count > 0)
        {
            return TemporaryActions[0];
        }

        return null;
    }

    //

    public override void ReturnToBaseAction() // In case of player – just stand and do nothing
    {
        SetState(State.Standing);
        _targetPosition = new Vector2();
    }

    public void PlayerAI()
    {
        // Update

        if (TemporaryActions.Count > 0)
        {
            // Updating temporary actions

            if (TimeLeftToExecuteCurrentTemporaryAction <= 0f && TemporaryActions[0].TimeForExecution > 0f)
            {
                NextTemporaryAction();
            }
            else
            {
                _timeLeftToExecuteCurrentTemporaryAction -= Time.deltaTime;
            }
        }

        if (_state is State.Standing or State.Sleeping)
        {
            PerformStanding();
        }
        else if (_state is State.Walking or State.Running)
        {
            PerformBasicMovingStates();
        }
        else if (_state == State.Custom)
        {
            PerformCustom();
        }
    }

    private void PerformStanding()
    {
        if (_targetPosition == new Vector2())
        {
            if (TemporaryActions.Count > 0)
            {
                _targetPosition = Position();
            }
            else
            {
                return;
            }
        }
        else if (Vector2.Distance(Position(), _targetPosition) < 0.2f)
        {
            Movement = new Movement(MovementDirection.None);

            if (TemporaryActions.Count > 0)
            {
                if (TemporaryActions[0].Direction != Direction.DontCare &&
                    (TemporaryActions[0].ActionState.ToState() == State.Standing ||
                     TemporaryActions[0].GetActsAsCustomActionState().ToState() == State.Standing))
                {
                    if (TemporaryActions[0].Direction == Direction.Left)
                    {
                        SetIsFlipped(true);
                    }
                    else
                    {
                        SetIsFlipped(false);
                    }
                }
            }
        }
        else
        {
            AddTemporaryActionLast(new Action(ActionState.Walking, _targetPosition, 0f, Direction.DontCare, "", false));
        }
    }

    private void PerformBasicMovingStates()
    {
        if (_targetPosition == new Vector2())
        {
            Movement = new Movement(MovementDirection.None);
            return;
        }

        // isCrouching = false;

        Vector2? positionOnLines = PathFinding.PositionOnLines(Position());
        Vector2? targetPositionOnLines = PathFinding.PositionOnLines(_targetPosition);

        if (positionOnLines.HasValue == false || targetPositionOnLines.HasValue == false)
        {
            Debug.LogWarning("PerformBasicMovingStates() - positionOnLines or targetPositionOnLines is null for " + name +
                             " - " + positionOnLines.HasValue + " - " + targetPositionOnLines.HasValue);
            return;
        }

        float distanceToTargetPositionOnLines = Vector2.Distance(positionOnLines.Value, targetPositionOnLines.Value);

        if (TemporaryActions.Count > 0)
        {
            if ((TemporaryActions[0].TimeForExecution == 0f) && (TemporaryActions[0].ActionState.IsBasicMovingState()))
            {
                if (distanceToTargetPositionOnLines < 0.1f)
                {
                    NextTemporaryAction();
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

    protected virtual void PerformCustom()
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

        if (TemporaryActions.Count > 0)
        {
            MainScript.Instance.CustomActionIsBeingPerformedByPlayer(TemporaryActions[0].ActionName);
        }
    }

    //

    public override void GetShot(ShotScript shotScript, HumanoidScript attackerScript, bool lethal = false)
    {
        float damageMultiplier = 1f;

        if (EnhancerSystem.Instance != null)
        {
            if (EnhancerSystem.Instance.ActiveEnhancer != null && EnhancerSystem.Instance.ActiveEnhancer is Jupiter)
            {
                damageMultiplier *= 0.667f;
            }
        }

        Vector2 position = Position();

        if (shotScript.transform.position.y - position.y > 0.2f)
        {
            GetHit(999f * damageMultiplier, attackerScript, lethal: lethal); // Headshot
        }
        else
        {
            if (shotScript.transform.position.y - position.y > 0f)
            {
                GetHit(2f * damageMultiplier, attackerScript, lethal: lethal);
                SetIsSlowedDown(true);
            }
            else
            {
                GetHit(1f * damageMultiplier, attackerScript, lethal: lethal);
                SetIsSlowedDown(true);
            }
        }

        OnGetShot(shotScript, attackerScript, lethal);
    }

    public override void GetPunched(AttackObjectScript attackObjectScript, HumanoidScript attackerScript, out AttackResult attackResult)
    {
        CloseCombatState closeCombatState = _noWeaponCombatPlayerScript.CloseCombatState;

        CameraScript.Main.TriggerScreenShake(0.15f, 0.2f);

        if (closeCombatState == CloseCombatState.Block)
        {
            if (EnhancerSystem.Instance != null)
            {
                if (EnhancerSystem.Instance.ActiveEnhancer != null && EnhancerSystem.Instance.ActiveEnhancer is Krickers)
                {
                    attackResult = AttackResult.Blocked;
                    OnGetPunched(attackObjectScript, attackerScript, attackResult);
                    return;
                }
            }

            if (attackObjectScript.AttackProfile.BlockDamage > 0f)
            {
                DamageBlock(attackObjectScript.AttackProfile.BlockDamage);
            }

            attackResult = AttackResult.Blocked;
        }
        else
        {
            GetDamage(attackObjectScript.AttackProfile.Damage, attackerScript: attackerScript);
            _timeSinceLastGotHit = 0f;

            attackResult = AttackResult.Successful;
        }

        OnGetPunched(attackObjectScript, attackerScript, attackResult);
    }

    public void DamageBlock(float damage)
    {
        if (_noWeaponCombatPlayerScript.MaxBlockTime <= 0f)
        {
            return;
        }
        
        _noWeaponCombatPlayerScript.DamageBlock(damage);

        if (_noWeaponCombatPlayerScript.MaxBlockTime == 0f)
        {
            _noWeaponCombatPlayerScript.SetCloseCombatState(CloseCombatState.None);
        }
    }

    // Manual movement. Executes when the player controls the main character

    private float _timeSinceNoMovementStick = 0f;

    private void PrepareMovement()
    {
        Vector2 position = Position();

        // Update alredyToStairs, readyToStairs & verLadders

        UpdateLadderMovementVariables();

        //

        for (int i = 0; i < MainScript.Instance.ShelfScripts.Count; i++)
        {
            ShelfScript shelfScript = MainScript.Instance.ShelfScripts[i].GetComponent<ShelfScript>();

            if (shelfScript.isInsideArea(position) && MainScript.Instance.ShelfScripts[i].gameObject.activeInHierarchy)
            {
                SetMovementType(MovementType.Crouching);
            }
        }

        // If is transporting body

        if (_isTransportingHumanoid)
        {
            SetMovementType(MovementType.Medium); // TODO: Check
            TryUpdateSpeed();

            RigidBody.gravityScale = GetGravityScale();
            Collider.enabled = true;
            CapsuleCollider.offset = new Vector2(0f, 0f);
            CapsuleCollider.size = new Vector2(0.569f, 1.328f);

            _alreadyToVerticalLadder = false;
            _verLadderPossible = false;

            return;
        }

        // If in ventilation

        if (PlayerPositionState == PlayerPositionState.InVentilation)
        {
            RigidBody.gravityScale = 0f;
            RigidBody.velocity = new Vector2(); // TODO // ???
            Collider.enabled = false;

            return;
        }

        // If in garbage disposal

        if (PlayerPositionState == PlayerPositionState.InGarbageDisposal)
        {
            return;
        }

        // Other

        if (MovementType == MovementType.Crouching)
        {
            RigidBody.gravityScale = GetGravityScale();
            Collider.enabled = true;
            CapsuleCollider.offset = new Vector2(0f, -0.31f);
            CapsuleCollider.size = new Vector2(0.569f, 0.7f);
        }
        else
        {
            RigidBody.gravityScale = GetGravityScale();
            Collider.enabled = true;
            CapsuleCollider.offset = new Vector2(0f, 0f);
            CapsuleCollider.size = new Vector2(0.569f, 1.328f);
        }

        bool allowBlockageOfHorLS = true;

        for (int i = 0; i < MainScript.Instance.BalconyScripts.Count; i++)
        {
            BalconyScript balconyScript = MainScript.Instance.BalconyScripts[i].GetComponent<BalconyScript>();

            if ((position.y < balconyScript.maxY) &&
                (position.y > balconyScript.minY) &&
                (position.x < balconyScript.maxX) &&
                (position.x > balconyScript.minX))
            {
                allowBlockageOfHorLS = false;
            }
        }

        for (int i = 0; i < MainScript.Instance.VerticalLadderScripts.Count; i++)
        {
            VerticalLadderScript verticalLadderScript = MainScript.Instance.VerticalLadderScripts[i].GetComponent<VerticalLadderScript>();

            if (PossibleVerticalLadderScript)
            {
                if ((verticalLadderScript == PossibleVerticalLadderScript) && (verticalLadderScript is PipeScript) && _alreadyToVerticalLadder && allowBlockageOfHorLS)
                {
                    //Controls.Main.movementStick.west = false;  // TODO: What was this used for?
                    //Controls.Main.movementStick.east = false;
                }
            }
        }

        //if (((Controls.Main.movementStick.west) || (Controls.Main.movementStick.east)) || (((Controls.Main.movementStick.north) || (Controls.Main.movementStick.south)) && (currentPossibleVerticalLadderScript == null))) // TODO: This is weird
        if (PossibleVerticalLadderScript == null)
        {
            _alreadyToVerticalLadder = false;
        }

        // Setting movementType

        Stick movementStick = ControlsScript.InGameControls.StickWithName("Movement");

        if (Mathf.Abs(movementStick.Vector2.x) < 0.6f && Mathf.Abs(movementStick.Vector2.y) < 0.6f)
        {
            _timeSinceNoMovementStick += Time.deltaTime;
        }
        else
        {
            _timeSinceNoMovementStick = 0f;
        }

        if (ControlsScript.InGameControls.BindWithName("Crouch").Down)
        {
            if (MovementType == MovementType.Crouching)
            {
                SetMovementType(MovementType.Medium);
            }
            else
            {
                SetMovementType(MovementType.Crouching);
            }
        }
        else if ((ControllerLayoutScript.ControllerLayout == ControllerLayout.KeyboardAndMouse) && (ControlsScript.InGameControls.BindWithName("Run").Hold))
        {
            SetMovementType(MovementType.Running);
        }
        else if ((ControllerLayoutScript.ControllerLayout != ControllerLayout.KeyboardAndMouse)
            && ((ControlsScript.InGameControls.BindWithName("Run").Down) || ((MovementType == MovementType.Running) && (_timeSinceNoMovementStick < 0.25f))))
        {
            SetMovementType(MovementType.Running);
        }
        else if (MovementType == MovementType.Running)
        {
            SetMovementType(MovementType.Medium);
        }
        else if (MovementType == MovementType.Medium)
        {
            SetMovementType(MovementType.Medium);
        }

        // Setting speed

        TryUpdateSpeed();

        // if (UIScript.Instance.UIStaminaScript)
        // {
        //     UIScript.Instance.UIStaminaScript.SetStaminaUse(false);
        // }
    }

    private void UpdateBackwardsDash()
    {
        _timeSinceBackwardsDash += Time.deltaTime;
        
        if (_timeSinceBackwardsDash > _waitTimeBetweenBackwardsDashes)
        {
            _canBackwardsDash = true;
        }
        
        if ((ControlsScript.InGameControls.BindWithName("Run").Down) && 
            (ControlsScript.InGameControls.BindWithName("Block").Hold))
        {
            if (_canBackwardsDash == false)
            {
                return;
            }

            if (_alreadyToVerticalLadder)
            {
                return;
            }

            if (_isBackwardsDashing == false)
            {
                SetIsFlipped(IsFlipped, (_backwardsDashDistance / _backwardsDashSpeed) + 0.5f);
            }
            
            _canBackwardsDash = false;
            _timeSinceBackwardsDash = 0.0f;
            _isBackwardsDashing = true;

            if (IsFlipped)
            {
                Movement = new Movement(MovementDirection.Right);
            }
            else
            {
                Movement = new Movement(MovementDirection.Left);
            }
        }
        else if (_isBackwardsDashing)
        {
            if (_timeSinceBackwardsDash > (_backwardsDashDistance / _backwardsDashSpeed))
            {
                _isBackwardsDashing = false;
            }
        }
    }

    private void UpdateJump()
    {
        // Prerequisites

        if (_playerPositionState is PlayerPositionState.InGarbageDisposal or PlayerPositionState.SpyingThroughKeyhole ||
            _alreadyToVerticalLadder)
        {
            _isJumping = false;
            SetHasJumped(false);
            _hasUsedDoubleJump = false;
            _timeWhenMustJump = 0f;
            _coyoteTimeLeft = 0f;
            return;
        }

        //

        if (IsGrounded && _isJumping == false)
        {
            _hasUsedDoubleJump = false;
            SetHasJumped(false);
        }

        // Coyote time

        if (IsGrounded)
        {
            _coyoteTimeLeft = _coyoteTime;
        }
        else if (_coyoteTimeLeft > 0f)
        {
            _coyoteTimeLeft -= Time.fixedDeltaTime;
        }
        else
        {
            _coyoteTimeLeft = 0f;
        }

        // Mandatory jump time

        if (_isJumping)
        {
            if (_timeWhenMustJump > 0f)
            {
                _timeWhenMustJump -= Time.fixedDeltaTime;
            }
            else
            {
                _timeWhenMustJump = 0f;
            }
        }
        else
        {
            _timeWhenMustJump = 0f;
        }

        // Normal jump

        Bind jumpBind = ControlsScript.InGameControls.BindWithName("Jump");

        if (jumpBind.Hold || jumpBind.Down || _timeWhenMustJump > 0f)
        {
            if (IsGrounded || (_coyoteTimeLeft > 0f && _hasJumped == false))
            {
                if (_isJumping == false)
                {
                    float jumpSpeed = _jumpSpeed;

                    if (EnhancerSystem.Instance != null && EnhancerSystem.Instance.ActiveEnhancer != null &&
                        EnhancerSystem.Instance.ActiveEnhancer is Krickers krickers)
                    {
                        jumpSpeed /= krickers.GameTimeScale;
                    }

                    RigidBody.velocity = new Vector2(RigidBody.velocity.x, jumpSpeed);
                    _isJumping = true;
                    SetHasJumped(true);
                    _timeWhenMustJump = _minimalJumpingTime;
                    return;
                }
            }
        }
        else
        {
            if (_isJumping && RigidBody.velocity.y > 0f)
            {
                RigidBody.velocity *= new Vector2(1f, _stoppedJumpingVerticalMultiplier);
            }

            _isJumping = false;
        }

        // Double jump

        if (AllowDoubleJump() && (_hasUsedDoubleJump == false) && _hasJumped)
        {
            if (jumpBind.Hold || jumpBind.Down)
            {
                if (_isJumping == false)
                {
                    float jumpSpeed = _jumpSpeed;

                    if (EnhancerSystem.Instance != null && EnhancerSystem.Instance.ActiveEnhancer != null &&
                        EnhancerSystem.Instance.ActiveEnhancer is Krickers krickers)
                    {
                        jumpSpeed /= krickers.GameTimeScale;
                    }
                    
                    RigidBody.velocity = new Vector2(RigidBody.velocity.x, jumpSpeed);
                    _isJumping = true;
                    _timeWhenMustJump = _minimalJumpingTime;
                    _hasUsedDoubleJump = true;
                }
            }
            else
            {
                if (_isJumping && (RigidBody.velocity.y > 0f))
                {
                    RigidBody.velocity *= new Vector2(1f, _stoppedJumpingVerticalMultiplier);
                }

                _isJumping = false;
            }
        }
    }

    private void MovementInVentilation(Movement movement)
    {
        RigidBody.constraints = RigidbodyConstraints2D.FreezeRotation;

        // Updating ventilation paths

        for (int i = 0; i < MainScript.Instance.VentilationScripts.Count; i++)
        {
            if (Vector2.Distance(MainScript.Instance.VentilationScripts[i].transform.position, Position()) < 0.1f)
            {
                VentilationScript ventilationScript = MainScript.Instance.VentilationScripts[i].GetComponent<VentilationScript>();

                for (int j = 0; j < ventilationScript.otherVTags.Count; j++)
                {
                    VTag vTag = ventilationScript.otherVTags[j];

                    if (((vTag._ventilationDirection == VentilationDirection.Up) && (movement.Up)) ||
                        ((vTag._ventilationDirection == VentilationDirection.Left) && (movement.Left)) ||
                        ((vTag._ventilationDirection == VentilationDirection.Down) && (movement.Down)) ||
                        ((vTag._ventilationDirection == VentilationDirection.Right) && (movement.Right)))
                    {
                        _currentVentilationPath = ventilationScript.ventilationPaths[j];
                    }
                }
            }
        }

        if (_currentVentilationPath == null) // Jumped into ventilation, but didn't move
        {
            return;
        }

        // Triggers

        InVentilationTriggerScript inVentilationTriggerScript = InVentilationTriggerScript.Active.FirstOrDefault(x => x.IsInside() && x.BlockPath);

        if (inVentilationTriggerScript != null)
        {
            if (movement.Up && inVentilationTriggerScript.transform.position.y > Position().y)
            {
                movement = new Movement(MovementDirection.None);
            }
            else if (movement.Down && inVentilationTriggerScript.transform.position.y < Position().y)
            {
                movement = new Movement(MovementDirection.None);
            }
            else if (movement.Left && inVentilationTriggerScript.transform.position.x < Position().x)
            {
                movement = new Movement(MovementDirection.None);
            }
            else if (movement.Right && inVentilationTriggerScript.transform.position.x > Position().x)
            {
                movement = new Movement(MovementDirection.None);
            }
        }

        // Choose target to move to

        Vector2 targetPosition = Position();
        float speedInVentilation = 1.5f;

        if (_currentVentilationPath.ventilationPathType == VentilationPathType.Vertical)
        {
            speedInVentilation = 1f;

            VentilationScript upperVentilationScript;
            VentilationScript lowerVentilationScript;

            if (_currentVentilationPath.ventilationScripts[0].transform.position.y > _currentVentilationPath.ventilationScripts[1].transform.position.y)
            {
                upperVentilationScript = _currentVentilationPath.ventilationScripts[0];
                lowerVentilationScript = _currentVentilationPath.ventilationScripts[1];
            }
            else
            {
                upperVentilationScript = _currentVentilationPath.ventilationScripts[1];
                lowerVentilationScript = _currentVentilationPath.ventilationScripts[0];
            }

            if (movement.Up)
            {
                targetPosition = upperVentilationScript.transform.position;

                foreach (VentilationPortalScript ventilationPortalScript in lowerVentilationScript.VentilationPortals)
                {
                    if (ventilationPortalScript.IsPlayerInside())
                    {
                        ventilationPortalScript.TeleportPlayer();
                    }
                }
            }
            else if (movement.Down)
            {
                targetPosition = lowerVentilationScript.transform.position;

                foreach (VentilationPortalScript ventilationPortalScript in upperVentilationScript.VentilationPortals)
                {
                    if (ventilationPortalScript.IsPlayerInside())
                    {
                        ventilationPortalScript.TeleportPlayer();
                    }
                }
            }
        }
        else
        {
            VentilationScript leftVentilationScript;
            VentilationScript rightVentilationScript;

            if (_currentVentilationPath.ventilationScripts[0].transform.position.x > _currentVentilationPath.ventilationScripts[1].transform.position.x)
            {
                rightVentilationScript = _currentVentilationPath.ventilationScripts[0];
                leftVentilationScript = _currentVentilationPath.ventilationScripts[1];
            }
            else
            {
                rightVentilationScript = _currentVentilationPath.ventilationScripts[1];
                leftVentilationScript = _currentVentilationPath.ventilationScripts[0];
            }

            if (movement.Left)
            {
                targetPosition = leftVentilationScript.transform.position;

                foreach (VentilationPortalScript ventilationPortalScript in rightVentilationScript.VentilationPortals)
                {
                    if (ventilationPortalScript.IsPlayerInside())
                    {
                        ventilationPortalScript.TeleportPlayer();
                    }
                }
            }
            else if (movement.Right)
            {
                targetPosition = rightVentilationScript.transform.position;

                foreach (VentilationPortalScript ventilationPortalScript in leftVentilationScript.VentilationPortals)
                {
                    if (ventilationPortalScript.IsPlayerInside())
                    {
                        ventilationPortalScript.TeleportPlayer();
                    }
                }
            }
        }

        // Move

        SetPosition(Vector2.MoveTowards(Position(), targetPosition, speedInVentilation * Time.fixedDeltaTime));
    }

    private void MovementInGarbageDisposal(Movement movement)
    {
        if (GarbageDisposalScript.Current == null)
        {
            Debug.LogError("GarbageDisposalScript.Current is null!");

            return;
        }
        
        RigidBody.constraints = RigidbodyConstraints2D.FreezeRotation;

        SetPosition(GarbageDisposalScript.Current.UpperTransform.position.x, Transform.position.y);

        if (GarbageDisposalScript.Current.GarbageTeleportation.ShouldTeleportPlayer)
        {
            if (Transform.position.y < GarbageDisposalScript.Current.LowerTransform.position.y + 0.05f)
            {
                Teleport(GarbageDisposalScript.Current.GarbageTeleportation.TeleportTransform.position, false, false);
                GarbageDisposalScript.Current.Leave();
                return;
            }
        }

        if (movement.Down)
        {
            if (Position().y < GarbageDisposalScript.Current.LowerTransform.position.y)
            {
                RigidBody.velocity = new Vector2(0f, 0f);
                return;
            }

            RigidBody.velocity = new Vector2(0, -2f);
        }
        else if (movement.Up)
        {
            if (Position().y > GarbageDisposalScript.Current.UpperTransform.position.y)
            {
                RigidBody.velocity = new Vector2(0f, 0f);
                return;
            }

            RigidBody.velocity = new Vector2(0, 1f);
        }
        else
        {
            RigidBody.velocity = new Vector2(0f, 0f);
        }
    }

    private void MovementOnWire()
    {
        RigidBody.gravityScale = GetGravityScale();

        // If should jump

        if (Mathf.Abs(Position().x - _currentWireStationScript.EndPoint.position.x) < 0.5f)
        {
            SetPlayerPositionState(PlayerPositionState.Normal);
            _currentWireStationScript = null;
            RigidBody.velocity = new Vector2();

            return;
        }

        //

        RigidBody.velocity = ((Vector2)_currentWireStationScript.EndPoint.position - new Vector2(0f, WireStationScript.PlayerHalfHeight) - (Vector2)transform.position).normalized * 5f;
    }

    private void MovementInAir(Movement movement)
    {
        RigidBody.constraints = RigidbodyConstraints2D.FreezeRotation;
        
        if (movement.Left)
        {
            RigidBody.velocity = new Vector2(_speed * -1f, RigidBody.velocity.y);
        }
        else if (movement.Right)
        {
            RigidBody.velocity = new Vector2(_speed * 1f, RigidBody.velocity.y);
        }
        else
        {
            Vector2 velocity = RigidBody.velocity;
            velocity = new Vector2(velocity.x - velocity.x * Time.deltaTime, velocity.y);
            RigidBody.velocity = velocity;
        }
    }

    // Auto movement (during cutscenes and so on) - public virtual void PerformMovement() in HumanoidScript

    protected override void TryUpdateMovementType()
    {
        MovementType movementType = _state switch
        {
            State.Walking or State.PostPatroling or State.Standing => MovementType.Medium,
            State.Running => MovementType.Running,
            _ => MovementType
        };

        SetMovementType(movementType);
    }

    protected override void UpdateIsFlipped()
    {
        if (_isBackwardsDashing)
        {
            return;
        }

        base.UpdateIsFlipped();
    }

    protected override void TryUpdateSpeed()
    {
        if ((_frozenState == FrozenState.Cutscene ||
            (_frozenState == FrozenState.InDialogue && DialogueSystem.Instance.CustomScriptingEnabled)) &&
            CustomCutsceneSpeedEnabled)
        {
            _speed = CustomCutsceneSpeed;
        }
        else if (_isBackwardsDashing)
        {
            _speed = _backwardsDashSpeed;
        }
        else if (_isTransportingHumanoid)
        {
            _speed = 2f;
        }
        else if (MovementType == MovementType.Medium)
        {
            _speed = 3f;
        }
        else if (MovementType == MovementType.Crouching)
        {
            if (ArtifactSystem.Instance.IsArtifactEquipped(ArtifactNames.OintmentForJoints))
            {
                _speed = 3f;
            }
            else
            {
                _speed = 2f;
            }
        }
        else
        {
            _speed = 4.5f;
        }

        // SlowedDown

        if (IsSlowedDown)
        {
            _speed *= 0.5f;
        }

        // If Enhancer is activated

        if (EnhancerSystem.Instance != null)
        {
            if (EnhancerSystem.Instance.ActiveEnhancer != null && EnhancerSystem.Instance.ActiveEnhancer is Krickers)
            {
                _speed /= ((Krickers)EnhancerSystem.Instance.ActiveEnhancer).GameTimeScale;
            }
            else if (EnhancerSystem.Instance.ActiveEnhancer != null &&
                     EnhancerSystem.Instance.ActiveEnhancer is Jupiter)
            {
                _speed *= ((Jupiter)EnhancerSystem.Instance.ActiveEnhancer).PlayerSpeedMultiplier;
            }
        }
    }

    private List<TeleporterScript> _teleporterScriptsNearby = new();

    public override void Teleport(Vector2 targetPosition, bool shouldOpenAndCloseOriginTeleporter = true, bool shouldOpenAndCloseTargetTeleporter = true)
    {
        // Set cameraPosition

        Vector2 position = Position();
        Vector2 movementVector = targetPosition - position;

        CameraScript.Main.Camera.transform.position += (Vector3)movementVector;

        // Update hostiles supposed position if visible and teleporters are around // TODO: Very inefficient, optimize later

        _teleporterScriptsNearby.Clear();
        MainScript.Instance.TeleportersRTree.SearchNonAlloc(new Envelope(position.x, position.y), _teleporterScriptsNearby);

        if (_teleporterScriptsNearby.Count > 0)
        {
            foreach (BotScript botScript in BotScript.ActiveBotScripts)
            {
                if (botScript.PlayerRelationship.Visibility is Visibility.True or Visibility.AbsoluteTrue
                    or Visibility.BorderTrue)
                {
                    botScript.PlayerRelationship.SetSupposedPosition(targetPosition);
                }
            }
        }

        // 

        base.Teleport(targetPosition, shouldOpenAndCloseOriginTeleporter, shouldOpenAndCloseTargetTeleporter);
    }

    private void PlayerSound()
    {
        if (_playerPositionState == PlayerPositionState.InVentilation)
        {
            return;
        }

        float velocity = Mathf.Sqrt(RigidBody.velocity.x * RigidBody.velocity.x + RigidBody.velocity.y * RigidBody.velocity.y);

        float result = 0f;
        float ellipseSizeMofifier = 1f;

        if (velocity > 0.5f && IsGrounded)
        {
            if (MovementType == MovementType.Running)
            {
                result = VariablesSystem.Instance.Variables.playerRunningSoundPerUnit.ReturnValue() * Speed;
                ellipseSizeMofifier = 1.25f;
            }
            else if (MovementType == MovementType.Medium)
            {
                result = VariablesSystem.Instance.Variables.playerMediumSoundPerUnit.ReturnValue() * Speed;
            }
            else
            {
                result = VariablesSystem.Instance.Variables.playerCrouchingAndSlowlyWalkingSoundPerUnit.ReturnValue() * Speed;
            }

            if (ArtifactSystem.Instance.IsArtifactEquipped(ArtifactNames.FeltSlippers))
            {
                result *= 0.7f;
                ellipseSizeMofifier *= 0.8f;
            }

            MainScript.Instance.MakeSound(Position(), new Vector2(5f, 3f) * ellipseSizeMofifier, 
                result * Time.deltaTime, perpetratorScript: this, disturbanceReason: DisturbanceReason.Noise);
        }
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

        foreach (DoorScript doorScript in _doorScriptsNearby)
        {
            if (PlayerPositionState is PlayerPositionState.InHideout or PlayerPositionState.InVentilation)
            {
                return;
            }

            Vector2 doorPosition = doorScript.gameObject.transform.position;
            float xDistance = Mathf.Abs(doorPosition.x - currentPosition.x);
            float yDistance = Mathf.Abs(doorPosition.y - currentPosition.y);

            if (xDistance < doorScript.XDistanceForOpenness * 1.5f && yDistance < 0.5f)
            {
                doorScript.PlayerMoveThrough();
            }
        }
    }

    private List<CoverScript> _coverScriptsNearby = new();
    private Vector2 _lastPositionForCoversCache;

    private void UpdateCoverInteraction()
    {
        Vector2 currentPosition = Position();
        
        if ((_lastPositionForCoversCache - currentPosition).sqrMagnitude > 0.005f ||
            _lastPositionForCoversCache == Vector2.zero)
        {
            _lastPositionForCoversCache = currentPosition;
            _coverScriptsNearby.Clear();

            float minX = currentPosition.x - 1f;
            float maxX = currentPosition.x + 1f;
            float minY = currentPosition.y - 1f;
            float maxY = currentPosition.y + 1f;

            MainScript.Instance.CoversRTree.SearchNonAlloc(new Envelope(minX, minY, maxX, maxY), _coverScriptsNearby);
        }

        bool enteredCover = false;

        foreach (CoverScript coverScript in _coverScriptsNearby)
        {
            Vector2 coverPosition = coverScript.gameObject.transform.position;

            if (coverScript.CoverType == CoverType.LeftFromObject && IsFlipped == false)
            {
                coverPosition -= new Vector2(0.1f, 0f);
            }
            else if (coverScript.CoverType == CoverType.RightFromObject && IsFlipped)
            {
                coverPosition += new Vector2(0.1f, 0f);
            }

            float minX = coverPosition.x;
            float maxX = coverPosition.x;
            float minY = coverPosition.y - 1f;
            float maxY = coverPosition.y + 1f;

            if (coverScript.CoverType == CoverType.LeftFromObject)
            {
                minX -= coverScript.ZoneLength;
            }
            else if (coverScript.CoverType == CoverType.RightFromObject)
            {
                maxX += coverScript.ZoneLength;
            }
            else
            {
                Debug.LogError($"This cover's ({coverScript.name}) type is not implemented!");
                continue;
            }

            if (currentPosition.x >= minX && currentPosition.x <= maxX &&
                currentPosition.y >= minY && currentPosition.y <= maxY)
            {
                if (MovementType == MovementType.Crouching && Movement.IsNone() &&
                    (coverScript.HumanoidScript == null || coverScript.HumanoidScript == this))
                {
                    coverScript.Use(this);
                    SetPlayerPositionState(PlayerPositionState.InCover);
                    PartiallyHiddenType = coverScript.CoverType;
                    enteredCover = true;
                }
                else
                {
                    if (enteredCover == false)
                    {
                        if (PlayerPositionState == PlayerPositionState.InCover)
                        {
                            SetPlayerPositionState(PlayerPositionState.Normal);
                        }

                        PartiallyHiddenType = CoverType.None;
                    }

                    if (coverScript.HumanoidScript == null || coverScript.HumanoidScript == this)
                    {
                        coverScript.Clear(this);
                    }
                }
            }
            else
            {
                if (enteredCover == false)
                {
                    if (PlayerPositionState == PlayerPositionState.InCover)
                    {
                        SetPlayerPositionState(PlayerPositionState.Normal);
                    }

                    PartiallyHiddenType = CoverType.None;
                }

                if (coverScript.HumanoidScript == null || coverScript.HumanoidScript == this)
                {
                    coverScript.Clear(this);
                }
            }
        }
    }

    protected override void OnSetStunned(bool isStunned, bool oldIsStunned)
    {
        base.OnSetStunned(isStunned, oldIsStunned);

        UpdateInGameControlsActivity();
    }

    private void OnEnhancerActivated(Enhancer enhancer)
    {
        if (enhancer is Jupiter)
        {
            _health = _maxHealth * ((Jupiter)enhancer).PlayerHealthMultiplier;
        }
    }

    private void OnEnhancerDeactivated(Enhancer enhancer)
    {
        if (enhancer is Jupiter)
        {
            if (_health > _maxHealth)
            {
                _health = _maxHealth;
            }
        }
    }

    protected virtual void OnDestroy()
    {
        _instance = null;

        EnhancerSystem.OnEnhancerActivatedEvent -= OnEnhancerActivated;
        EnhancerSystem.OnEnhancerDeactivatedEvent -= OnEnhancerDeactivated;
        UIScript.OnCurrentModesChangedEvent -= OnCurrentModesChanged;
        SpyingHoleScript.OnSpyingStartEvent -= OnSpyingStarted;
        SpyingHoleScript.OnSpyingExitEvent -= OnSpyingExited;
    }

    protected override void OnSetState(State state, State oldState)
    {
        base.OnSetState(state, oldState);

        if (oldState != State.Sleeping && state == State.Sleeping)
        {
            ForceChangeAnimationName("Player_GoesToSleep", GetAnimationDuration("Player_GoesToSleep"));
            _sleepingZSign.SetActive(true);
        }
        else if (oldState == State.Sleeping && state is not State.Sleeping)
        {
            if (state is State.Walking or State.Standing or State.Running or State.Fleeing or State.PostPatroling
                or State.PostWatch or State.GoingToCheck)
            {
                ForceChangeAnimationName("Player_GetsUpFromSleep", GetAnimationDuration("Player_GetsUpFromSleep"));
            }

            _sleepingZSign.SetActive(false);
        }
    }

    private float _slowedDownDuration = 1f;
    private Coroutine _slowedDownCoroutine;

    protected override void OnSetIsSlowedDown(bool isSlowedDown, bool oldIsSlowedDown)
    {
        if (isSlowedDown && oldIsSlowedDown == false)
        {
            _slowedDownCoroutine = StartCoroutine(GetSlowedDownCoroutine());
        }
        else if (isSlowedDown && oldIsSlowedDown)
        {
            if (_slowedDownCoroutine != null)
            {
                StopCoroutine(_slowedDownCoroutine);
            }

            _slowedDownCoroutine = StartCoroutine(GetSlowedDownCoroutine());
        }
    }

    private IEnumerator GetSlowedDownCoroutine()
    {
        yield return new WaitForSeconds(_slowedDownDuration);

        SetIsSlowedDown(false);
    }

    private void OnCurrentModesChanged()
    {
        UpdateInGameControlsActivity();
    }

    private void OnFrozenStateChanged(FrozenState frozenState, FrozenState oldFrozenState)
    {
        UpdateInGameControlsActivity();

        if (frozenState == FrozenState.None)
        {
            WipeAllTemporaryActions();
            _targetPosition = new Vector2();
        }
    }

    private void OnSpyingStarted(Vector2 targetPosition, SpyingHoleScript spyingHoleScript)
    {
        SetPlayerPositionState(PlayerPositionState.SpyingThroughKeyhole);
    }

    private void OnSpyingExited(SpyingHoleScript spyingHoleScript)
    {
        SetPlayerPositionState(PlayerPositionState.Normal);
    }

    private void UpdateInGameControlsActivity()
    {
        if (IsStunned)
        {
            ControlsScript.InGameControls.enabled = false;
            Movement = new Movement(MovementDirection.None);
            return;
        }

        if (_frozenState != FrozenState.None)
        {
            ControlsScript.InGameControls.enabled = false;
            Movement = new Movement(MovementDirection.None);
            return;
        }

        foreach (UIModeScript uiModeScript in UIScript.Instance.CurrentUIModeScripts)
        {
            if (uiModeScript.FreezeInGameControls)
            {
                ControlsScript.InGameControls.enabled = false;
                Movement = new Movement(MovementDirection.None);
                return;
            }
        }

        ControlsScript.InGameControls.enabled = true;
    }

    protected override void Update()
    {
        base.Update();
        
        if (_frozenState != FrozenState.Cutscene) // The main character is controlled by the player
        {
            PlayerSound();
        }

        UpdateDoorInteraction();
        UpdateCoverInteraction();

        // UpdateFiringCursor(); // TODO: Should it be moved?

        if (_frozenState == FrozenState.Cutscene ||
            (_frozenState == FrozenState.InDialogue && DialogueSystem.Instance.CustomScriptingEnabled)) // Experimental
        {
            PlayerAI();
        }
        else
        {
            PrepareMovement();
            UpdatePlayerActionState();
            // ShouldToss();
            // PlayerCombatInteraction();
            // ControlObjects();

            UpdateJump();
            UpdateBackwardsDash();
        }

        UpdateHealthRegeneration();

        if (_isDead)
        {
            return;
        }

        UpdateLocalScale();
        UpdateAnimations();
    }

    protected override void LateUpdate()
    {
        base.LateUpdate();

        UpdateSpriteRenderer();
        UpdateHeartbeat();
    }

    protected override void FixedUpdate()
    {
        if (MainScript.Instance.firstFrame)
        {
            return;
        }

        base.FixedUpdate();

        if (_frozenState == FrozenState.Cutscene ||
            (_frozenState == FrozenState.InDialogue && DialogueSystem.Instance.CustomScriptingEnabled)) // The main character control is taken from player
        {
            PerformMovement();
        }
        else // The main character is controlled by the player
        {
            if (_isBackwardsDashing == false)
            {
                Movement = new Movement(ControlsScript.InGameControls.StickWithName("Movement"));
            }

            if (_isStealthAttacking || _playerPositionState is PlayerPositionState.SpyingThroughKeyhole)
            {
                Move(MovementDirection.None);
                return;
            }

            if (PlayerPositionState == PlayerPositionState.InVentilation)
            {
                MovementInVentilation(Movement);
            }
            else if (PlayerPositionState == PlayerPositionState.InGarbageDisposal)
            {
                MovementInGarbageDisposal(Movement);
            }
            else if (PlayerPositionState == PlayerPositionState.OnWire)
            {
                MovementOnWire();
            }
            else
            {
                if (IsGrounded == false)
                {
                    MovementInAir(Movement);
                    return;
                }

                if (_isJumping)
                {
                    return;
                }

                // Humanoid's movement

                if ((_noWeaponCombatPlayerScript.CloseCombatState is CloseCombatState.Attack or CloseCombatState.Block or CloseCombatState.PrepareAttack)
                    && IsGrounded && (_isBackwardsDashing == false))
                {
                    RigidBody.velocity *= new Vector2(0.5f, 1f);
                    return;
                }

                Move(Movement);
            }
        }
    }

    // private void UpdateFiringCursor()
    // {
    //     if (UIScript.Instance.CurrentUIModeScript == null && MainScript.Instance.FrozenState == FrozenState.None)
    //     {
    //         if (WeaponsSystem.Instance.CurrentWeapon.IsFiringWeapon)
    //         {
    //             _firingCursorScript.SetActive(true);
    //         }
    //         else
    //         {
    //             _firingCursorScript.SetActive(false);
    //         }
    //     }
    //     else
    //     {
    //         _firingCursorScript.SetActive(false);
    //     }
    // }

    protected override void UpdateDepth()
    {
        if (_hasJumped)
        {
            // If the player is jumping, we don't want to change the depth
            return;
        }

        _extraDepth = TwoDMovementZoneScript == null ? -0.001f : 0f;

        if (_alreadyToVerticalLadder && PossibleVerticalLadderScript != null &&
            PossibleVerticalLadderScript.AdjustZPosition)
        {
            _extraDepth = PossibleVerticalLadderScript.ExtraDepth;
        }

        foreach (HideoutScript hideoutScript in MainScript.Instance.HideoutScripts)
        {
            if (hideoutScript.isBeingUsed && (PlayerPositionState == PlayerPositionState.InHideout))
            {
                _extraDepth = 1f;
            }
        }

        foreach (AreaCoverScript areaCoverScript in MainScript.Instance.AreaCoverScripts)
        {
            if ((PlayerPositionState == PlayerPositionState.InArea) && (areaCoverScript.IsBeingUsed))
            {
                _extraDepth = areaCoverScript.PlayerExtraDepth;
            }
        }

        if (PlayerDepthModifierScript.Current != null)
        {
            _extraDepth = PlayerDepthModifierScript.Current.Depth;
        }

        base.UpdateDepth();
    }

    private void UpdateLocalScale()
    {
        float absoluteValue = 1f;

        if (EnhancerSystem.Instance != null)
        {
            if (EnhancerSystem.Instance.ActiveEnhancer != null && EnhancerSystem.Instance.ActiveEnhancer is Jupiter)
            {
                absoluteValue = ((Jupiter)EnhancerSystem.Instance.ActiveEnhancer).PlayerSize;
            }
        }

        if (IsFlipped)
        {
            Transform.localScale = new Vector3(-absoluteValue, absoluteValue, 1f);
        }
        else
        {
            Transform.localScale = new Vector3(absoluteValue, absoluteValue, 1f);
        }
    }

    protected override void UpdateAnimations()
    {
        base.UpdateAnimations();

        //

        float animatorSpeed = 1f;

        if (EnhancerSystem.Instance != null)
        {
            if (EnhancerSystem.Instance.ActiveEnhancer != null && EnhancerSystem.Instance.ActiveEnhancer is Krickers)
            {
                animatorSpeed = 1f / ((Krickers)EnhancerSystem.Instance.ActiveEnhancer).GameTimeScale;
            }
        }

        Animator.speed = animatorSpeed;
    }

    private void UpdateHealthRegeneration()
    {
        float maxHealth = _maxHealth;
        
        if (EnhancerSystem.Instance != null)
        {
            if (EnhancerSystem.Instance.ActiveEnhancer != null && EnhancerSystem.Instance.ActiveEnhancer is Jupiter)
            {
                maxHealth *= ((Jupiter)EnhancerSystem.Instance.ActiveEnhancer).PlayerHealthMultiplier;
            }
        }
        
        if (_health > maxHealth)
        {
            _health = maxHealth;
        }

        if (_timeSinceLastGotHit > VariablesSystem.Instance.Variables.timeWhenHealthRegenerationStarts.ReturnValue() && _health < _maxHealth)
        {
            _health += Time.deltaTime;
        }
    }

    public void SetOutfit(Outfit outfit)
    {
        Animator.runtimeAnimatorController = outfit.AnimatorController;
    }

    protected override string ChooseAnimationName()
    {
        float modulusX = Mathf.Abs(RigidBody.velocity.x);
        float modulusY = Mathf.Abs(RigidBody.velocity.y);

        string animationName = "Player";

        // Combat

        CloseCombatState closeCombatState = CloseCombatState.None;
        AttackType attackType = AttackType.None;

        if (_noWeaponCombatPlayerScript != null)
        {
            closeCombatState = _noWeaponCombatPlayerScript.CloseCombatState;
            attackType = _noWeaponCombatPlayerScript.CurrentAttackType;
        }

        //

        if (_playerPositionState == PlayerPositionState.OnWire)
        {
            _resistanceBand.SetActive(true);
            return animationName + "_Sliding";
        }
        else
        {
            _resistanceBand.SetActive(false);
        }

        if (_state is State.InCar)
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

                // NOTE: hidden state is just disabling the sprite renderer
            }
            else
            {
                Debug.LogError("BotScript.ChooseAnimationName() - CarIsIn is null for player" +
                               ". Returning simple _SittingInCar animation.");
                animationName += "_SittingInCar";
            }

            return animationName;
        }

        if (IsGrounded == false)
        {
            if ((_isJumping == false) || (RigidBody.velocity.y < 0f))
            {
                return animationName + "_Jumping_Down";
            }

            return animationName + "_Jumping";
        }

        if (_isBackwardsDashing)
        {
            return animationName + "_BackwardsDashing";
        }

        if (IsStunned)
        {
            animationName += "_Stunned";
        }
        else if (_willRespawn)
        {
            animationName += "_Dies";
        }
        else if (_state == State.Sleeping)
        {
            animationName += "_Sleeping";
        }
        else if (CallerNpcScript.Instance && CallerNpcScript.Instance.InDialogue &&
                 DialogueSystem.Instance.CustomScriptingEnabled == false)
        {
            animationName += "_Calling";
        }
        else if (_isTransportingHumanoid)
        {
            animationName += "_Transporting";

            if (modulusX < 0.25f)
            {
                animationName += "_Idle";
            }
        }
        else if (closeCombatState == CloseCombatState.Block && _isStealthAttacking == false)
        {
            animationName += "_Block";
        }
        else if (closeCombatState == CloseCombatState.PrepareAttack)
        {
            if (attackType == AttackType.Heavy)
            {
                animationName += "_PrepareToHeavyAttack";
            }
            else
            {
                animationName += "_PrepareToQuickAttack";
            }
        }
        else if (closeCombatState == CloseCombatState.Attack)
        {
            if (attackType == AttackType.Quick)
            {
                animationName += "_QuickAttack";
            }
            else if (attackType == AttackType.Double)
            {
                animationName += "_DoubleAttack";
            }
            else
            {
                animationName += "_Punch";
            }
        }
        else if (_isStealthAttacking)
        {
            animationName += "_StealthAttacking";
        }
        else if (PlayerPositionState == PlayerPositionState.InCover)
        {
            //playerScript.TryChangeAnimationState(PlayerAnimationState.InCover);
            animationName += "_Crouching_Idle";
        }
        else if (_alreadyToVerticalLadder)
        {
            if (PossibleVerticalLadderScript == null)
            {
                Debug.Log("Error - no currentPossibleVerticalLadderScript");
                return animationName;
            }

            if (PossibleVerticalLadderScript is PipeScript)
            {
                animationName += "_Pipe";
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
        else if (modulusX > 0.25f)
        {
            switch (MovementType)
            {
                case MovementType.Crouching:
                    animationName += "_Crouching";
                    break;

                case MovementType.Medium:
                    animationName += "_WalkingOrMedium";
                    Animator.SetFloat("speed", 1f);
                    break;

                case MovementType.Running:
                    animationName += "_Running";
                    break;
            }
        }
        else
        {
            if (MovementType is MovementType.Crouching)
            {
                animationName += "_Crouching";
            }

            animationName += "_Idle";
        }

        return animationName;
    }

    private void UpdateSpriteRenderer()
    {
        // if (PlayerPositionState is PlayerPositionState.Unrendered or PlayerPositionState.InVentilation)
        // {
        //     blackMaskedRenderer.enabled = false;
        //     SpriteRenderer.enabled = false;
        //
        //     return;
        // }
        // else
        // {
        //     blackMaskedRenderer.enabled = true;
        // }

        if (PlayerPositionState is PlayerPositionState.Unrendered or PlayerPositionState.InVentilation or
            PlayerPositionState.InHideout or PlayerPositionState.InGarbageDisposal ||
            (_state is State.InCar && CarIsIn != null && CarIsIn.GetHumanoidInCarState(this) == HumanoidInCarState.Hidden))
        {
            blackMaskedRenderer.enabled = false;
            SpriteRenderer.enabled = false;

            return;
        }

        blackMaskedRenderer.enabled = true;
        SpriteRenderer.enabled = true;

        if (IsInHalfCover())
        {
            SpriteRenderer.color = new Color(0.5f, 0.5f, 0.5f);
        }
        else
        {
            SpriteRenderer.color = new Color(1f, 1f, 1f);
        }

        return;

        // SO FAR I HAVE DISABLED THIS FUNCTIONALITY

        // Update darkened amount

        if (PlayerPositionState is PlayerPositionState.InHideout or PlayerPositionState.InGarbageDisposal && (_darkenedAmount > 0.9f))
        {
            _darkenedAmount = 1f;
        }
        else if (PlayerPositionState is PlayerPositionState.InHideout or PlayerPositionState.InGarbageDisposal)
        {
            _darkenedAmount += (Time.deltaTime * 5f);
        }
        else if (_darkenedAmount < 0.1f)
        {
            _darkenedAmount = 0f;
        }
        else
        {
            _darkenedAmount -= (Time.deltaTime * 5f);
        }

        SpriteRenderer.color = new Color(1f - _darkenedAmount, 1f - _darkenedAmount, 1f - _darkenedAmount);

        if (_darkenedAmount == 1f)
        {
            SpriteRenderer.enabled = false;
        }
        else
        {
            SpriteRenderer.enabled = true;
        }
    }

    private void UpdateHeartbeat()
    {
        if (_heartbeatAudioSource == null)
        {
            return;
        }

        float heartbeatActivationLevel = 0.5f;

        if (_health < _maxHealth * heartbeatActivationLevel)
        {
            if (_heartbeatAudioSource.isPlaying == false)
            {
                _heartbeatAudioSource.Play();
            }

            _heartbeatAudioSource.volume = Mathf.Sqrt(1f - (_health / (_maxHealth * heartbeatActivationLevel)));
        }
        else
        {
            if (_heartbeatAudioSource.isPlaying)
            {
                _heartbeatAudioSource.Stop();
            }
        }
    }

    public float DeltaTime()
    {
        if (EnhancerSystem.Instance != null)
        {
            if (EnhancerSystem.Instance.ActiveEnhancer != null && EnhancerSystem.Instance.ActiveEnhancer is Krickers)
            {
                return Time.deltaTime / ((Krickers)EnhancerSystem.Instance.ActiveEnhancer).GameTimeScale;
            }
        }

        return Time.deltaTime;
    }

    protected override float GetGravityScale()
    {
        if (_playerPositionState == PlayerPositionState.OnWire)
        {
            return 0f;
        }

        float baseGravityScale = base.GetGravityScale();

        if (baseGravityScale > 0f)
        {
            if (EnhancerSystem.Instance != null)
            {
                if (EnhancerSystem.Instance.ActiveEnhancer != null && EnhancerSystem.Instance.ActiveEnhancer is Krickers)
                {
                    return Mathf.Pow(1f / ((Krickers)EnhancerSystem.Instance.ActiveEnhancer).GameTimeScale, 2);
                }
            }
        }

        return baseGravityScale;
    }

    public override bool IsInHalfCover()
    {
        if (PlayerPositionState == PlayerPositionState.InCover)
        {
            return true;
        }

        return false;
    }

    public override bool IsActive()
    {
        return _isDead == false;
    }

    public override bool IsInFullCoverOrHideout()
    {
        if (PlayerPositionState == PlayerPositionState.InHideout)
        {
            return true;
        }

        return false;
    }

    public void Load()
    {
        SetIsFlipped(SaveSystem.SavePrefs.GetBool("Player" + "IsFlipped", sceneSensitive: true), ignoreProtection: true);
        SetPosition(SaveSystem.SavePrefs.GetVector3("Player" + "Position", sceneSensitive: true));
        _playerActionState = (PlayerActionState)SaveSystem.SavePrefs.GetInt("Player" + "ActionState", sceneSensitive: true);
        SetPlayerPositionState((PlayerPositionState)SaveSystem.SavePrefs.GetInt("Player" + "PositionState", sceneSensitive: true));
        _partiallyHiddenType = (CoverType)SaveSystem.SavePrefs.GetInt("Player" + "PartiallyHiddenType", sceneSensitive: true);
        SetMovementType((MovementType)SaveSystem.SavePrefs.GetInt("Player" + "MovementType", sceneSensitive: true));

        // Ventilation

        if (PlayerPositionState == PlayerPositionState.InVentilation)
        {
            SpriteRenderer.enabled = false;
        }

        bool hasCurrentVentilationPath = SaveSystem.SavePrefs.GetBool("Player" + "HasCurrentVentilationPath", sceneSensitive: true);

        if (hasCurrentVentilationPath)
        {
            _currentVentilationPath = new VentilationPath();
            _currentVentilationPath.ventilationPathType = (VentilationPathType)SaveSystem.SavePrefs.GetInt("Player" + "CurrentVentilationPath" + "Type", sceneSensitive: true);

            foreach (VentilationScript ventilationScript in MainScript.Instance.VentilationScripts)
            {
                if (ventilationScript.ventilationTag == SaveSystem.SavePrefs.GetInt("Player" + "CurrentVentilationPath" + "Ventilation0", sceneSensitive: true))
                {
                    _currentVentilationPath.ventilationScripts.Add(ventilationScript);
                }
            }

            foreach (VentilationScript ventilationScript in MainScript.Instance.VentilationScripts)
            {
                if (ventilationScript.ventilationTag == SaveSystem.SavePrefs.GetInt("Player" + "CurrentVentilationPath" + "Ventilation1", sceneSensitive: true))
                {
                    _currentVentilationPath.ventilationScripts.Add(ventilationScript);
                }
            }
        }

        // Combat

        // SetCurrentObjectScript(UsefulFunctions.ObjectScriptWithTag(SaveSystem.SavePrefs.GetInt("CurrentObjectTag", sceneSensitive: true), true));
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetVector3("Player" + "Position", Transform.position, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool("Player" + "IsFlipped", IsFlipped, sceneSensitive: true);
        SaveSystem.SavePrefs.SetInt("Player" + "ActionState", (int)_playerActionState, sceneSensitive: true);
        SaveSystem.SavePrefs.SetInt("Player" + "PositionState", (int)_playerPositionState, sceneSensitive: true);
        SaveSystem.SavePrefs.SetInt("Player" + "PartiallyHiddenType", (int)_partiallyHiddenType, sceneSensitive: true);
        if (MovementType == MovementType.Crouching)
        {
            SaveSystem.SavePrefs.SetInt("Player" + "MovementType", (int)MovementType.Crouching, sceneSensitive: true);
        }
        else
        {
            SaveSystem.SavePrefs.SetInt("Player" + "MovementType", (int)MovementType.Medium, sceneSensitive: true);
        }

        // Ventilation

        if (_currentVentilationPath == null)
        {
            SaveSystem.SavePrefs.SetBool("Player" + "HasCurrentVentilationPath", false, sceneSensitive: true);
        }
        else
        {
            SaveSystem.SavePrefs.SetBool("Player" + "HasCurrentVentilationPath", true, sceneSensitive: true);

            SaveSystem.SavePrefs.SetInt("Player" + "CurrentVentilationPath" + "Ventilation0", _currentVentilationPath.ventilationScripts[0].ventilationTag, sceneSensitive: true);
            SaveSystem.SavePrefs.SetInt("Player" + "CurrentVentilationPath" + "Ventilation1", _currentVentilationPath.ventilationScripts[1].ventilationTag, sceneSensitive: true);
            SaveSystem.SavePrefs.SetInt("Player" + "CurrentVentilationPath" + "Type", (int)_currentVentilationPath.ventilationPathType, sceneSensitive: true);
        }

        // Combat

        // if (CurrentObjectAdderScript != null)
        // {
        //     SaveSystem.SavePrefs.SetInt("CurrentObjectTag", CurrentObjectAdderScript.objectTag, sceneSensitive: true);
        // }
    }
}

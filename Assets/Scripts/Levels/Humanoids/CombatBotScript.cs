using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.Camera;

public enum CombatMode
{
    NotFighting,
    Cover,
    CloseCombat,
    RangedCombat,
    GoingForCover,
    MovingCloser,
    ThrowingGrenade,
    WalkingAndShooting
}

public abstract class CombatBotScript : BotScript
{
    // Combat

    [SerializeField]
    private CombatProfile _combatProfile;

    [SerializeField]
    private GameObject[] _blockBrokenSignPrefabs;

    private AttackProfile _chosenAttackProfile;

    private float _timeSinceAttackState = 0f;
    public float TimeSinceAttackState => _timeSinceAttackState;

    // CombatMode

    private CombatMode _combatMode;
    public CombatMode CombatMode => _combatMode;

    private List<(CombatMode, float)> _combatModeHistory = new();
    public List<(CombatMode, float)> CombatModeHistory => _combatModeHistory;

    private float _timeLastCombatModeSet = 0f;

    private float _combatModeProtectionTime;

    public delegate void OnCombatInitiated(CombatBotScript combatBotScript);
    public static event OnCombatInitiated OnCombatInitiatedEvent;

    public delegate void OnCombatFinished(CombatBotScript combatBotScript);
    public static event OnCombatFinished OnCombatFinishedEvent;

    public delegate void OnFoundBlockingTeleporterObject(TeleporterScript teleporterScript);
    public event OnFoundBlockingTeleporterObject OnFoundBlockingTeleporterObjectEvent;

    protected override void OnEnable()
    {
        base.OnEnable();

        BotStealthAttackKeyInteractableScript.OnPlayerStealthAttackingEvent += OnPlayerUseStealthAttack;
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        BotStealthAttackKeyInteractableScript.OnPlayerStealthAttackingEvent -= OnPlayerUseStealthAttack;
    }

    protected void SetCombatMode(CombatMode combatMode, float protectionTime = 0f, bool ignoreProtection = false)
    {
        if ((_combatModeProtectionTime > 0f) && 
            (ignoreProtection == false))
        {
            return;
        }

        if (_combatMode != combatMode)
        {
            _timeLastCombatModeSet = Time.time;
            _combatModeHistory.Add((combatMode, Time.time));

            if (_combatModeHistory.Count > 20)
            {
                _combatModeHistory.RemoveAt(0);
            }

            OnSetCombatMode(combatMode);
        }

        _combatMode = combatMode;
        _combatModeProtectionTime = protectionTime;
    }

    protected virtual void OnSetCombatMode(CombatMode combatMode)
    {
        timeSinceLastBehaviourChange = 0f;
    }

    public float TimeSinceCombatMode(CombatMode combatMode)
    {
        if (_combatMode == combatMode)
        {
            return 0f;
        }

        // We want the time since last time we were in this combat mode

        bool found = false;
        int index = -1;

        for (int i = _combatModeHistory.Count - 1; i >= 0; i--)
        {
            if (_combatModeHistory[i].Item1 == combatMode)
            {
                found = true;
                index = i;
            }
        }

        if (found && index + 1 < _combatModeHistory.Count)
        {
            return Time.time - _combatModeHistory[index + 1].Item2;
        }

        return 9999f;
    }

    private bool IsHostilePreparingToAttack()
    {
        CloseCombatState closeCombatState = CloseCombatState.None;

        if (HostileTarget != null)
        {
            if (Vector2.Distance(HostileTarget.Position(), Position()) > 1.5f)
            {
                return false;
            }

            if (HostileTarget.HumanoidScript is PlayerScript)
            {
                NoWeaponCombatPlayerScript noWeaponCombatPlayerScript =
                    (NoWeaponCombatPlayerScript)Kit.Weapons.WeaponsSystem.Instance.DefaultWeaponScript;
                closeCombatState = noWeaponCombatPlayerScript.CloseCombatState;
            }
            else if (HostileTarget.HumanoidScript is CombatBotScript combatBotScript)
            {
                closeCombatState = combatBotScript.CloseCombatState;
            }
        }

        if (closeCombatState is CloseCombatState.PrepareAttack or CloseCombatState.Attack)
        {
            return true;
        }

        return false;
    }

    // CloseCombat state

    private CloseCombatState _closeCombatState = CloseCombatState.None;
    public CloseCombatState CloseCombatState => _closeCombatState;

    private float _timeLeftForCloseCombatState = 0f;
    private float _timeSinceLastCloseCombatStateChange = 0f;
    private float _closeCombatStateProtectionTime = 0f;

    private Vector2 _targetCoverPosition;
    protected Vector2 TargetCoverPosition { get => _targetCoverPosition; set => _targetCoverPosition = value; }

    private float _closeCombatTimer = 0f;

    // Block

    private bool _ableToBlock = true;
    [SerializeField]
    private float _blockMaxHealth = 2f;
    private float _blockHealth = 2f;
    [SerializeField]
    private float _blockHealthUsagePerSecond = 0.4f;

    protected abstract void ChooseCombatMode();

    private void CheckIfHostileLostFromSight()
    {
        if (_state == State.Combat && HostileTarget.Visibility == Visibility.False && _combatMode != CombatMode.GoingForCover)
        {
            SetBotState(State.GoingToCheck, HostileTarget.SupposedPosition);
        }
    }

    protected override void UpdateHostileDecisions()
    {
        if (IsHostileTargetNull())
        {
            return;
        }

        if (State is State.Inactive or State.Sleeping or State.Unconscious or State.BeingStealthAttacked)
        {
            return;
        }

        base.UpdateHostileDecisions();

        CheckIfHostileLostFromSight();
    }

    private TeleporterScript _blockedTeleporterScript;

    private void ObjectsBlockingDoorVisibility()
    {
        if (State is not State.Walking and not State.Standing and not State.PostPatroling and not State.PostWatch)
        {
            return;
        }

        // Check for current Action
        Action currentAction = GetCurrentAction();

        if (TemporaryActions.Count > 0 && currentAction.IsProtected)
        {
            return;
        }

        if (currentAction != null && currentAction.ActionName.Contains("blocking_teleporter_object")) // Already going to move the object
        {
            return;
        }

        // Means now we are not protected by any action, probably just walking around or standing

        Vector2 position = Position();

        foreach (TeleporterScript teleporterScript in TeleporterScript.BlockedByObjectTeleporterScripts)
        {
            if (Vector2.Distance(teleporterScript.transform.position, position) > 2f)
            {
                continue;
            }

            if (IsWithinVision(teleporterScript.transform.position, out _, out _) == false)
            {
                continue;
            }

            AddTemporaryActionFirst(new Action(ActionState.Standing, teleporterScript.transform.position, 
                1f, Direction.DontCare, isProtected: false,
                actionName: "moved_blocking_teleporter_object"));
            AddTemporaryActionFirst(new Action(ActionState.Walking, teleporterScript.transform.position, 
                0f, Direction.DontCare, isProtected: false,
                actionName: "going_to_blocking_teleporter_object"));
            _blockedTeleporterScript = teleporterScript;
            OnFoundBlockingTeleporterObjectEvent?.Invoke(teleporterScript);
        }
    }

    protected override void UpdateEntityRelationshipsVisibility()
    {
        base.UpdateEntityRelationshipsVisibility();

        if (DoesBelongToGroup)
        {
            if (Group.IsPositionInGroupAreas(Position()))
            {
                ObjectsBlockingDoorVisibility();
            }
        }
    }

    public override bool HasNewBehaviourAfterTemporaryActionsHaveEnded(Action temporaryAction)
    {
        if (_state == State.Combat)
        {
            return true;
        }

        if (temporaryAction.ActionName == "going_to_blocking_teleporter_object")
        {
            if (_blockedTeleporterScript == null)
            {
                Debug.LogError("Blocked teleporter script is null, but going to block teleporter object action is performed: " + BotTag);
            }
            else
            {
                if (_blockedTeleporterScript.IsBlockedByObject)
                {
                    if (_blockedTeleporterScript.TeleporterAndDoorBlocking == null)
                    {
                        Debug.LogError("TeleporterAndDoorBlocking is null, but going to block teleporter object action is performed: " + BotTag);
                    }
                    else
                    {
                        _blockedTeleporterScript.TeleporterAndDoorBlocking.GetMovedAway(this);
                    }
                }
            }
        }

        if (base.HasNewBehaviourAfterTemporaryActionsHaveEnded(temporaryAction))
        {
            return true;
        }

        return false;
    }

    private void UpdateCombatVariables()
    {
        _timeSinceLastCloseCombatStateChange += UnbiasedDeltaTime;
        _timeSinceAttackState += UnbiasedDeltaTime;

        if (_closeCombatStateProtectionTime > 0f)
        {
            _closeCombatStateProtectionTime -= UnbiasedDeltaTime;
        }
        else
        {
            _closeCombatStateProtectionTime = 0f;
        }

        if (_combatModeProtectionTime > 0f)
        {
            _combatModeProtectionTime -= UnbiasedDeltaTime;
        }
        else
        {
            _combatModeProtectionTime = 0f;
        }

        if (_timeLeftForCloseCombatState > 0f)
        {
            _timeLeftForCloseCombatState -= UnbiasedDeltaTime;
        }

        if ((_timeLeftForCloseCombatState <= 0f) && (_closeCombatState != CloseCombatState.None))
        {
            if (_closeCombatStateProtectionTime <= 0f)
            {
                SetCloseCombatState(CloseCombatState.None);
                _timeLeftForCloseCombatState = 0f;
            }
        }
    }

    private void SetCloseCombatState(CloseCombatState closeCombatState, float protectionTime = 0.0f, bool ignoreProtection = false)
    {
        if ((_closeCombatStateProtectionTime > 0f) && (!ignoreProtection))
        {
            return;
        }
        if (_closeCombatState != closeCombatState)
        {
            _timeSinceLastCloseCombatStateChange = 0f;
        }

        _closeCombatState = closeCombatState;

        switch (closeCombatState)
        {
            case CloseCombatState.Block:
                _timeLeftForCloseCombatState = GetAnimationDuration(RootClipName + "_Block");
                break;
            case CloseCombatState.Attack:
                _timeSinceAttackState = 0f;
                break;
            default:
                break;
        }

        _closeCombatStateProtectionTime = protectionTime;
    }

    protected override void OnSetState(State state, State oldState)
    {
        base.OnSetState(state, oldState);

        if (oldState == State.Combat && state is not State.Combat and not State.GoingToCheck)
        {
            SetCloseCombatState(CloseCombatState.None);
            _closeCombatTimer = 0f;
            _combatMode = CombatMode.NotFighting;
        }
        else
        {
            if (state is State.Combat or State.GoingToCheck && oldState is not State.Combat and not State.GoingToCheck)
            {
                OnCombatInitiatedEvent?.Invoke(this);
            }
        }

        if (oldState is State.Combat or State.GoingToCheck && state is not State.Combat and not State.GoingToCheck)
        {
            OnCombatFinishedEvent?.Invoke(this);
        }

        _combatMode = CombatMode.NotFighting;
    }

    public override void GetShot(ShotScript shotScript, HumanoidScript attackerScript, bool lethal = false)
    {
        Vector2 position = Position();

        if (shotScript.transform.position.y - position.y > 0.2f)
        {
            GetHit(999f, attackerScript, lethal: lethal); // Headshot
        }
        else
        {
            if (shotScript.transform.position.y - position.y > 0f)
            {
                GetHit(2f, attackerScript, lethal: lethal);
            }
            else
            {
                GetHit(1f, attackerScript, lethal: lethal);
            }
        }

        OnGetShot(shotScript, attackerScript, lethal);
    }

    public override void GetPunched(AttackObjectScript attackObjectScript, HumanoidScript attackerScript, out AttackResult attackResult)
    {
        // Not sure about this logic. What if is not able to block, but is in block combat state? Therefore initializing like this. TODO: Check this
        attackResult = AttackResult.Blocked;

        // If attacker not visible

        if (IsHostileTargetNull() == false)
        {
            if (State != State.Combat && State != State.Dead)
            {
                if (HostileTarget.Visibility == Visibility.False)
                {
                    _ableToBlock = false;
                    GetDamage(attackObjectScript.AttackProfile.Damage, attackerScript: attackerScript);

                    WipeTemporaryActions();
                    AddTemporaryActionLast(new Action(ActionState.Standing, Position(), 0.5f, ReturnDirection(), isProtected:false));
                    AddTemporaryActionLast(new Action(ActionState.Standing, Position(), 0.5f, UsefulFunctions.ReverseIsFlipped(ReturnDirection()), isProtected:false));
                    attackResult = AttackResult.Successful;
                    OnGetPunched(attackObjectScript, attackerScript, attackResult);
                    return;
                }
            }
        }

        //

        float damageMultiplier = 1f;

        if (attackerScript is PlayerScript && ArtifactSystem.Instance.IsArtifactEquipped(ArtifactNames.BrassKnuckles) &&
            attackObjectScript.AttackProfile.AttackType is AttackType.Heavy)
        {
            damageMultiplier = 1.5f;
        }

        if (_closeCombatState == CloseCombatState.Block)
        {
            if (attackObjectScript.AttackProfile.BlockDamage > 0f)
            {
                DamageBlock(attackObjectScript.AttackProfile.BlockDamage * damageMultiplier);
            }

            attackResult = AttackResult.Blocked;
            OnGetPunched(attackObjectScript, attackerScript, attackResult);
        }

        if (_closeCombatState != CloseCombatState.Block)
        {
            GetDamage(attackObjectScript.AttackProfile.Damage * damageMultiplier, attackerScript: attackerScript);
            attackResult = AttackResult.Successful;
            _timeSinceLastGotHit = 0f;
            OnGetPunched(attackObjectScript, attackerScript, attackResult);
        }
    }

    private void DamageBlock(float damage)
    {
        if (_blockHealth <= 0f)
        {
            return;
        }

        if (_blockHealth - damage < 0f)
        {
            _blockHealth = 0f;
        }
        else
        {
            _blockHealth -= damage;
        }

        if (_blockHealth == 0f)
        {
            _ableToBlock = false;
        }
    }

    private void UpdateBlockHealth()
    {
        if (_blockHealth > 0f && _closeCombatState is CloseCombatState.Block)
        {
            _blockHealth -= _blockHealthUsagePerSecond * UnbiasedDeltaTime;
        }

        if (_blockHealth < 0f)
        {
            _blockHealth = 0f;
        }
    }

    // Reactions to actions of the player or other bots
    private void OnPlayerUseStealthAttack(BotScript botUnderStealthAttack)
    {
        if (State is State.Unconscious or State.Dead or State.Inactive or State.BeingStealthAttacked)
        {
            return;
        }

        // Check if attackPosition is visible to the bot

        Vector2 attackPosition = botUnderStealthAttack.Position();

        if (DoesBelongToGroup == false)
        {
            return;
        }

        foreach (BotScript teammateScript in Group.EnumerateAllBotScripts())
        {
            if (teammateScript == botUnderStealthAttack)
            {
                if (IsWithinVision(attackPosition, out _, out _) == false)
                {
                    return;
                }

                PlayerRelationship.SetViewTowards(ViewTowards.AttackOnSight, ViewTowardsUpdateRule.ActiveOnly);
                SetBotState(State.GoingToCheck, attackPosition);
            }
        }
    }
    //

    protected void CheckIfShouldContinueToPursue()
    {
        if (DoesBelongToGroup == false)
        {
            Debug.LogWarning("Bot " + BotTag + " does not belong to a group, but is trying to check if should continue to pursue. " +
                           "This is not catastrophic, but adding the NPC to a group is recommended.");
            return;
        }

        if (_combatMode is CombatMode.MovingCloser && Time.time - _timeLastCombatModeSet > 5f)
        {
            if (Group.IsPositionInGroupAreas(Position()) == false)
            {
                // Means we are outside the group area running towards the target => let's go back
                ForceReturnToBaseAction();
            }
        }
    }

    protected void PerformCloseCombat() // TODO: Combat
    {
        if (IsHostileTargetNull())
        {
            Debug.LogError("Hostile is null, but close combat is performed: " + BotTag);
            return;
        }

        if (IsTargetOnVerticalLadderTooClose())
        {
            ThrowTargetOffVerticalLadder();
        }

        if (IsTargetTooClose())
        {
            BlockTargetPath();
            SetCloseCombatState(CloseCombatState.BlocksThePath, 0.5f);
        }

        if ((CloseCombatState == CloseCombatState.BlocksThePath) && (_timeSinceLastCloseCombatStateChange > 0.5f))
        {
            SetCloseCombatState(CloseCombatState.None);
        }

        if (IsHostilePreparingToAttack() && _ableToBlock)
        {
            SetCloseCombatState(CloseCombatState.Block);
        }
        UpdateBlockHealth();

        SetIsFlipped(HostileTarget.HumanoidScript.Position().x < transform.position.x);

        //If is blocked by another bot

        if (ReturnDistanceToTeammateInFront(HostileTarget.SupposedPosition) > 0.01f)
        {
            return;
        }

        //

        float lastCloseCombatTimer = _closeCombatTimer;
        _closeCombatTimer += UnbiasedDeltaTime;

        if (HostileTarget.ReturnHumanoidType() == HumanoidType.Player) // TODO: Do I even need this?
        {
            // PlayerScript.Instance.DropObject();
        }

        // Choose attack & Prepare

        if ((_closeCombatTimer > 0f) && (lastCloseCombatTimer == 0f))
        {
            _chosenAttackProfile = _combatProfile.AttackProfiles[Random.Range(0, _combatProfile.AttackProfiles.Count)];
            SetState(State.Combat, 1f);
            SetCombatMode(CombatMode.CloseCombat, 1f);
            SetCloseCombatState(CloseCombatState.PrepareAttack, 1f);
            _timeLeftForCloseCombatState = 1f;
        }

        // Attack

        if ((_closeCombatTimer > 1f) && (lastCloseCombatTimer <= 1f))
        {
            PerformAttack();
        }

        if (_closeCombatTimer > _combatProfile.GetAttackCycle())
        {
            _closeCombatTimer = 0f;
        }
    }

    private void PerformAttack()
    {
        SetState(State.Combat, 0.25f, true);
        SetCombatMode(CombatMode.CloseCombat, 0.25f, true);
        SetCloseCombatState(CloseCombatState.Attack, 0.25f, true);

        switch (_chosenAttackProfile.AttackType)
        {
            case AttackType.Quick:
                _timeLeftForCloseCombatState = GetAnimationDuration(RootClipName + "_QuickAttack");
                break;

            case AttackType.Double:
                _timeLeftForCloseCombatState = GetAnimationDuration(RootClipName + "_DoubleAttack");
                break;

            case AttackType.Heavy:
                _timeLeftForCloseCombatState = GetAnimationDuration(RootClipName + "_HeavyAttack");
                break;

            case AttackType.HeavyFromUp:
                _timeLeftForCloseCombatState = GetAnimationDuration(RootClipName + "_HeavyFromUpAttack");
                break;

            case AttackType.HeavyFromDown:
                _timeLeftForCloseCombatState = GetAnimationDuration(RootClipName + "_HeavyFromDownAttack");
                break;

            default:
                break;
        }

        GameObject attackPrefab = CombatSystem.Instance.ReturnAttackPrefab(_chosenAttackProfile.AttackType);

        GameObject attackObject = Instantiate<GameObject>(attackPrefab);
        AttackObjectScript attackObjectScript = attackObject.GetComponent<AttackObjectScript>();

        attackObject.transform.position = Position() + attackObjectScript.GetOffset(IsFlipped);

        Vector2 direction = Vector2.right;

        if (IsFlipped)
        {
            direction = Vector2.left;
        }

        attackObjectScript.Configure(_chosenAttackProfile, this, direction, IsFlipped);
    }

    private void PerformPostPatroling()
    {
        if (_targetPosition == new Vector2())
        {
            Movement = new Movement(MovementDirection.None);
            return;
        }

        Vector2 position = Position();

        //Checking hiding places

        if (shouldCheckHidingPlaces && (isCheckingHidingPlaces == false))
        {
            for (int i = 0; i < MainScript.Instance.HideoutScripts.Count; i++)
            {
                HideoutScript hideoutScript = MainScript.Instance.HideoutScripts[i].GetComponent<HideoutScript>();

                if ((Vector2.Distance(hideoutScript.Position(), position) < 1.2f) &&
                    (Mathf.Abs(Transform.position.x - MainScript.Instance.HideoutScripts[i].transform.position.x) < 0.75f))
                {
                    MainScript.Instance.HidingPlaceGetsChecked(MainScript.Instance.HideoutScripts[i], PlayerPositionState.InHideout);
                    timeToCheckHidingPlaces = 1f;
                    isCheckingHidingPlaces = true;
                    return;
                }
            }
        }
        else if (isCheckingHidingPlaces)
        {
            Movement = new Movement(MovementDirection.None);
            return;
        }

        // Working with target positions and movement

        isCrouching = false;

        Vector2? targetPositionOnLines = PathFinding.PositionOnLines(_targetPosition);

        if (targetPositionOnLines.HasValue == false)
        {
            Debug.Log("Target position is null");
            return;
        }

        float distanceToTargetPosition = Vector2.Distance(position, targetPositionOnLines.Value);

        if (distanceToTargetPosition < 0.2f)
        {
            _targetPosition = new Vector2();
            Movement = new Movement(MovementDirection.None);
        }

        if (postPatrolingPosition1 == new Vector2())
        {
            Debug.Log("WEIRD BEHAVIOUR! No postPatrolingPoints");
        }

        float distance1 = Vector2.Distance(position, postPatrolingPosition1);
        float distance2 = Vector2.Distance(position, postPatrolingPosition2);

        if ((Vector2.Distance(postPatrolingPosition1, postPatrolingPosition2) < 0.5f) &&
            (postPatrolingPosition1 != new Vector2()) && (postPatrolingPosition2 != new Vector2()))
        {
            Debug.Log("PostPatrolingPoints are too close to each other");
        }

        if (distance1 < 0.5f)
        {
            _targetPosition = postPatrolingPosition2;
        }
        else if (distance2 < 0.5f)
        {
            _targetPosition = postPatrolingPosition1;
        }

        SetMovementTowards(_targetPosition);
    }

    private void PerformPostWatch()
    {
        if (_targetPosition == new Vector2())
        {
            Debug.Log("fatalError - EnemyAIPostWatch() - bot with tag " + BotTag + " has no target but is in PostWatch");
            return;
        }

        if (Vector2.Distance(Position(), _targetPosition) < 0.2f)
        {
            Movement = new Movement(MovementDirection.None);

            if (GoingToCheckPosition == new Vector2())
            {
                return;
            }

            if (Vector2.Distance(Transform.position, GoingToCheckPosition) > 0.2f)
            {
                SetIsFlipped(GoingToCheckPosition.x < Transform.position.x);
            }
        }
        else
        {
            SetMovementTowards(_targetPosition);
        }
    }

    protected override void OnSetStunned(bool isStunned, bool oldIsStunned)
    {
        base.OnSetStunned(isStunned, oldIsStunned);

        if (isStunned)
        {
            _closeCombatTimer = _combatProfile.GetAttackCycle() - _combatProfile.GetAttackCycle() * 0.2f;
        }
    }

    protected override void PerformCurrentState()
    {
        base.PerformCurrentState();

        if (_state == State.PostWatch)
        {
            PerformPostWatch();
        }
        else if (_state == State.PostPatroling)
        {
            PerformPostPatroling();
        }
    }

    private bool IsTargetTooClose()
    {
        if (IsHostileTargetNull())
        {
            return false;
        }

        if (_state != State.Combat)
        {
            return false;
        }

        HumanoidScript hostileScript = HostileTarget.HumanoidScript;

        if (hostileScript.humanoidType == HumanoidType.Player)
        {
            if (MainScript.Instance.GodMode)
            {
                return false;
            }

            if (EnhancerSystem.Instance != null && EnhancerSystem.Instance.ActiveEnhancer != null &&
                EnhancerSystem.Instance.ActiveEnhancer is Jupiter)
            {
                return false;
            }
        }

        if (HostileTarget.IsSeen() == false)
        {
            return false;
        }

        float distanceToTarget = Vector2.Distance(Transform.position, HostileTarget.Position());

        if ((distanceToTarget < 0.5f) &&
            (hostileScript.TimeLeftGettingKicked <= 0f) &&
            (IsFlipped == (Transform.position.x > hostileScript.gameObject.transform.position.x)))
        {
            return true;
        }

        return false;
    }

    private void BlockTargetPath()
    {
        if (IsHostileTargetNull())
        {
            return;
        }

        HumanoidScript hostileScript = HostileTarget.HumanoidScript;
        Rigidbody2D targetRigidbody2D = HostileTarget.HumanoidScript.RigidBody;

        if (hostileScript.AlreadyToStairs)
        {
            hostileScript.TimeLeftGettingKicked = 0.25f;
            TryTriggerScreenshake(0.1f, 0.15f);

            if (Transform.position.x < HostileTarget.Position().x)
            {
                if (hostileScript.CurrentLadderScript is null)
                {
                    targetRigidbody2D.velocity = new Vector2(3f, targetRigidbody2D.velocity.y);
                }
                else
                {
                    if (hostileScript.CurrentLadderScript.IsFlipped == false)
                    {
                        targetRigidbody2D.velocity = new Vector2(2.5f, 1.5f);
                    }
                    else
                    {
                        targetRigidbody2D.velocity = new Vector2(2.5f, -1.5f);
                    }
                }
            }
            else
            {
                if (hostileScript.CurrentLadderScript is null)
                {
                    targetRigidbody2D.velocity = new Vector2(-3f, targetRigidbody2D.velocity.y);
                }
                else
                {
                    if (hostileScript.CurrentLadderScript.IsFlipped == false)
                    {
                        targetRigidbody2D.velocity = new Vector2(-2.5f, -1.5f);
                    }
                    else
                    {
                        targetRigidbody2D.velocity = new Vector2(-2.5f, 1.5f);
                    }
                }
            }
        }
        else
        {
            hostileScript.TimeLeftGettingKicked = 0.25f;
            TryTriggerScreenshake(0.1f, 0.15f);

            if (Transform.position.x < HostileTarget.Position().x)
            {
                targetRigidbody2D.velocity = new Vector2(3f, targetRigidbody2D.velocity.y);
            }
            else
            {
                targetRigidbody2D.velocity = new Vector2(-3f, targetRigidbody2D.velocity.y);
            }

            if (hostileScript is PlayerScript playerScript)
            {
                if (playerScript.IsStealthAttacking)
                {
                    // TODO: Find the bot being stealth attacked and move him also? Maybe no longer needed?
                }
            }
        }
    }

    private bool IsTargetOnVerticalLadderTooClose()
    {
        if (IsHostileTargetNull())
        {
            return false;
        }

        if (_state != State.Combat)
        {
            return false;
        }

        HumanoidScript hostileScript = HostileTarget.HumanoidScript;

        if (MainScript.Instance.GodMode && (hostileScript.humanoidType == HumanoidType.Player))
        {
            return false;
        }

        //Throw if too close

        float distanceToTarget = Vector2.Distance(Transform.position, HostileTarget.Position());

        // Kicks from vertical ladder

        if (hostileScript.AlreadyToVerticalLadder && _alreadyToVerticalLadder && (HostileTarget.GetViewTowards() == ViewTowards.AttackOnSight))
        {
            if ((distanceToTarget <= 1.3f) && (hostileScript.TimeLeftGettingKicked <= 0f) && (hostileScript.WasKickedFromVerLadder == false))
            {
                return true;
            }
        }

        return false;
    }

    private void ThrowTargetOffVerticalLadder()
    {
        //TODO
        // Different anims based on who's above

        if (IsHostileTargetNull())
        {
            return;
        }

        HumanoidScript hostileScript = HostileTarget.HumanoidScript;

        hostileScript.TimeLeftGettingKicked = 0.25f;
        hostileScript.GetHit(0.5f, this);
        TryTriggerScreenshake(0.1f, 0.15f);
        hostileScript.RigidBody.velocity = new Vector2(0f, -1.5f);
        hostileScript.WasKickedFromVerLadder = true;
    }

    public Vector2? GetThrowVelocityFor(HumanoidScript targetScript, bool aimAtHead = false, float projectTargetPositionForSeconds = 1f)
    {
        Vector2 parabolaTarget2 = targetScript.Position();

        if (aimAtHead)
        {
            parabolaTarget2 = targetScript.Position() + new Vector2(0f, 0.2f);
        }

        parabolaTarget2 += targetScript.RigidBody.velocity * projectTargetPositionForSeconds;

        return GetThrowVelocityFor(parabolaTarget2);
    }

    public Vector2? GetThrowVelocityFor(Vector2 targetPosition)
    {
        Vector2 parabolaTarget2 = targetPosition;

        Vector2 parabolaStart = new Vector2(Position().x + 0.2f, Position().y - 0.2f);

        if (IsFlipped)
        {
            parabolaStart = new Vector2(Position().x - 0.2f, Position().y - 0.2f);
        }

        Vector2 savedStart = parabolaStart;
        Vector2 parabolaOther3;

        if (targetPosition.y > Position().y - 1f)
        {
            parabolaOther3 = CustomPhysics.ReturnOtherUp(this, targetPosition);
        }
        else
        {
            parabolaOther3 = CustomPhysics.ReturnOtherDown(this, targetPosition);
        }

        if (parabolaOther3 == new Vector2(0f, 0f))
        {
            Debug.Log("The throw is impossible");
            return null;
        }

        parabolaTarget2 = parabolaTarget2 - savedStart;

        float a = (parabolaTarget2.y - ((parabolaOther3.y * parabolaTarget2.x) / parabolaOther3.x)) / ((parabolaTarget2.x * parabolaTarget2.x) - (parabolaOther3.x * parabolaTarget2.x));
        float b = (parabolaOther3.y / parabolaOther3.x) - (a * parabolaOther3.x);

        float yMax = (a * (-b / (2f * a)) * (-b / (2f * a))) + (b * (-b / (2f * a)));

        float deltaFromMaxY = yMax - parabolaTarget2.y;

        float timeOfFlight = 0f;
        float yVelocity = 0f;
        float xVelocity = 0f;

        float timeToYMax = Mathf.Sqrt(Mathf.Abs(yMax) / 5f);
        float timeFromYMax = Mathf.Sqrt(Mathf.Abs(deltaFromMaxY) / 5f);

        if (targetPosition.y > Position().y - 1f)
        {
            timeOfFlight = timeToYMax + timeFromYMax;
            yVelocity = 10f * timeToYMax;
        }
        else
        {
            timeOfFlight = timeFromYMax - timeToYMax;
            yVelocity = -(10f * timeToYMax);
        }

        xVelocity = parabolaTarget2.x / timeOfFlight;

        return new Vector2(xVelocity, yVelocity);
    }

    protected override void Update()
    {
        base.Update();

        UpdateCombatVariables();
    }

    protected void TryTriggerScreenshake(float duration, float maxDistance)
    {
        if (IsHostileTargetNull())
        {
            return;
        }

        if (HostileTarget.ReturnHumanoidType() == HumanoidType.Player)
        {
            CameraScript.Main.TriggerScreenShake(duration, maxDistance);
        }
    }

    protected override string ChooseAnimationName()
    {
        if (_state == State.Combat)
        {
            if (_closeCombatState == CloseCombatState.BlocksThePath)
            {
                return "Bot_Throwing";
            }

            if (_combatMode is CombatMode.ThrowingGrenade)
            {
                return "Bot_ThrowingGrenade";
            }

            if (_closeCombatState == CloseCombatState.Block)
            {
                return "Bot_Block";
            }

            if (_closeCombatState == CloseCombatState.PrepareAttack)
            {
                switch (_chosenAttackProfile.AttackType)
                {
                    case AttackType.Quick:
                        return "Bot_PrepareToQuickAttack";

                    case AttackType.Double:
                        return "Bot_PrepareToDoubleAttack";

                    case AttackType.Heavy:
                        return "Bot_PrepareToHeavyAttack";

                    case AttackType.HeavyFromUp:
                        return "Bot_PrepareToHeavyFromUpAttack";

                    case AttackType.HeavyFromDown:
                        return "Bot_PrepareToHeavyFromDownAttack";

                    default:
                        break;
                }
            }
            else if (_closeCombatState == CloseCombatState.Attack)
            {
                switch (_chosenAttackProfile.AttackType)
                {
                    case AttackType.Quick:
                        return "Bot_QuickAttack";

                    case AttackType.Double:
                        return "Bot_DoubleAttack";

                    case AttackType.Heavy:
                        return "Bot_HeavyAttack";

                    case AttackType.HeavyFromUp:
                        return "Bot_HeavyFromUpAttack";

                    case AttackType.HeavyFromDown:
                        return "Bot_HeavyFromDownAttack";

                    default:
                        break;
                }
            }
        }

        return base.ChooseAnimationName();
    }

    public override bool IsInHalfCover()
    {
        if ((_combatMode == CombatMode.Cover) && (_state == State.Combat) && isCrouching)
        {
            return true;
        }

        return base.IsInHalfCover();
    }
}

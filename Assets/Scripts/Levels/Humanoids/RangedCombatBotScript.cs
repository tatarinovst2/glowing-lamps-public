using System;
using System.Collections;
using System.Collections.Generic;
using Kit.Dialogue;
using UnityEngine;
using Kit.Mathk;

public enum ShootStage
{
    Reloading,
    Aiming
}

public class RangedCombatBotScript : CombatBotScript
{
    [Header("Ranged combat")]
    [SerializeField]
    private float _reloadingTimeConst = 1f;
    [SerializeField]
    private float _aimingTimeConst = 1f;
    [SerializeField]
    private float _walkAndShootRangeAhead = 0.25f;

    [SerializeField]
    private GameObject _blastPrefab;
    [SerializeField]
    private GameObject _grenadePrefab;

    [SerializeField]
    private AudioSource _gunCockSource;
    [SerializeField]
    private bool _showGunByDefault = true;

    public void SetShowGunByDefault(bool showGun)
    {
        _showGunByDefault = showGun;
    }

    private float _reloadingTime = 1f;
    private float _timeToAim = 1f;

    private bool _isShooting;
    private ShootStage _shootStage = ShootStage.Reloading;

    private bool _producedGunCockSound;

    public void ProduceGunCockSound()
    {
        _gunCockSource.Play();
        _producedGunCockSound = true;
    }

    private bool CanThrowGrenade()
    {
        if (TimeSinceCombatMode(CombatMode.ThrowingGrenade) < 15f)
        {
            return false;
        }

        if (BotInventoryScript == null)
        {
            return false;
        }

        if (BotInventoryScript.ContainsWeaponCell("Grenade", out WeaponCell weaponCell))
        {
            if (weaponCell.CurrentAmount > 0)
            {
                return true;
            }

            return false;
        }

        return false;
    }

    protected override void ChooseCombatMode()
    {
        if (HostileTarget == null)
        {
            Debug.LogError("Hostile target is null for " + gameObject.name + " . Can't choose combat mode.");
            return;
        }

        Vector2 hostilePosition = HostileTarget.SupposedPosition;
        Vector2 botPosition = Transform.position;

        float distanceOnPoints = Vector2.Distance(hostilePosition, botPosition);

        float distance = Vector2.Distance(hostilePosition, botPosition);
        float yDistance = Mathf.Abs(botPosition.y - hostilePosition.y);

        float targetDistance = 4.5f;
        float distanceAtWhichToMoveCloser = 5f;
        float targetDistanceToOtherBot = 1f;

        if ((HostileTarget.HumanoidScript.AlreadyToStairs && _alreadyToStairs) ||
            (HostileTarget.HumanoidScript.ReadyToStairs && _alreadyToStairs) ||
            (HostileTarget.HumanoidScript.AlreadyToStairs && _readyToStairs))
        {
            targetDistance = 1f;
            targetDistanceToOtherBot = 0.5f;
        }

        if (CombatMode == CombatMode.MovingCloser)
        {
            if (HostileTarget.HumanoidScript.IsFlipped == IsFlipped)
            {
                targetDistance *= 0.5f;
            }
            else
            {
                targetDistance *= 0.7f;
            }
        }

        if ((HostileTarget.ReturnHumanoidType() == HumanoidType.Player) &&
            PlayerScript.Instance.PlayerPositionState is PlayerPositionState.InVentilation or PlayerPositionState.InArea)
        {
            SetCombatMode(CombatMode.RangedCombat);
        }
        else if (distance < 1.25f && yDistance < 0.5f)
        {
            SetCombatMode(CombatMode.CloseCombat);
        }
        else if (CombatMode == CombatMode.WalkingAndShooting)
        {
            float walkAndShootMinDistance = distanceAtWhichToMoveCloser - _walkAndShootRangeAhead;

            if (distanceOnPoints > distanceAtWhichToMoveCloser)
            {
                SetCombatMode(CombatMode.MovingCloser);
                return;
            }

            if (distanceOnPoints < walkAndShootMinDistance)
            {
                SetCombatMode(CombatMode.RangedCombat);
                return;
            }

            return;
        }
        else if (CombatMode != CombatMode.Cover)
        {
            CoverScript possibleCoverScript = ReturnFoundCover();

            if (possibleCoverScript == null && CombatMode != CombatMode.GoingForCover)
            {
                if (CombatMode is CombatMode.RangedCombat or CombatMode.CloseCombat)
                {
                    if (distanceOnPoints > distanceAtWhichToMoveCloser)
                    {
                        float distanceToOtherBotInSight = ReturnDistanceToTeammateInFront(HostileTarget.SupposedPosition);

                        if (distanceToOtherBotInSight == 0f || distanceToOtherBotInSight > targetDistanceToOtherBot)
                        {
                            SetCombatMode(CombatMode.MovingCloser);
                        }
                        else
                        {
                            if (CanThrowGrenade())
                            {
                                SetCombatMode(CombatMode.ThrowingGrenade);
                                return;
                            }

                            SetCombatMode(CombatMode.RangedCombat);
                        }
                    }
                    else
                    {
                        if (CanThrowGrenade() && TimeCurrentStateLasted() > 5f)
                        {
                            SetCombatMode(CombatMode.ThrowingGrenade);
                            return;
                        }

                        float walkAndShootMinDistance = distanceAtWhichToMoveCloser - _walkAndShootRangeAhead;

                        if (distanceOnPoints >= walkAndShootMinDistance && distanceOnPoints <= distanceAtWhichToMoveCloser && yDistance < 1.5f)
                        {
                            SetCombatMode(CombatMode.WalkingAndShooting);
                            return;
                        }

                        SetCombatMode(CombatMode.RangedCombat);
                    }
                }
                else if (CombatMode is CombatMode.MovingCloser)
                {
                    if (distanceOnPoints < targetDistance)
                    {
                        if (CanThrowGrenade() && TimeCurrentStateLasted() > 5f)
                        {
                            SetCombatMode(CombatMode.ThrowingGrenade);
                            return;
                        }

                        float walkAndShootMinDistance = distanceAtWhichToMoveCloser - _walkAndShootRangeAhead;

                        if (distanceOnPoints >= walkAndShootMinDistance && distanceOnPoints <= distanceAtWhichToMoveCloser && yDistance < 1.5f)
                        {
                            SetCombatMode(CombatMode.WalkingAndShooting);
                            return;
                        }

                        SetCombatMode(CombatMode.RangedCombat);
                    }
                    else
                    {
                        float distanceToOtherBotInSight = ReturnDistanceToTeammateInFront(HostileTarget.SupposedPosition);

                        if (distanceToOtherBotInSight == 0f || distanceToOtherBotInSight > targetDistanceToOtherBot)
                        {
                            SetCombatMode(CombatMode.MovingCloser);
                        }
                        else
                        {
                            if (CanThrowGrenade())
                            {
                                SetCombatMode(CombatMode.ThrowingGrenade);
                                return;
                            }

                            SetCombatMode(CombatMode.RangedCombat);
                        }
                    }
                }
                else if (CombatMode == CombatMode.NotFighting)
                {
                    SetCombatMode(CombatMode.RangedCombat);
                }
            }
            else
            {
                if (CombatMode is not (CombatMode.Cover or CombatMode.GoingForCover))
                {
                    SetCombatMode(CombatMode.GoingForCover);

                    possibleCoverScript.Use(this);
                    TargetCoverPosition = possibleCoverScript.transform.position;
                }
            }
        }
    }

    private bool UpdateShootingCycle()
    {
        if (_isShooting == false)
        {
            _isShooting = true;
            _reloadingTime = _reloadingTimeConst;
            _timeToAim = _aimingTimeConst;
            return false;
        }

        if (_reloadingTime > 0f)
        {
            _reloadingTime -= UnbiasedDeltaTime;
        }

        if ((_shootStage == ShootStage.Aiming) && (_timeToAim > 0f))
        {
            _timeToAim -= UnbiasedDeltaTime;
        }

        if ((_reloadingTime > 0f) || shotBlockedByAnotherBot)
        {
            return false;
        }

        _shootStage = ShootStage.Aiming;

        if (_timeToAim > 0f)
        {
            return false;
        }

        if (IsHostileTargetNull())
        {
            Debug.Log("Hostile target is null for " + gameObject.name + " . Can't shoot.");
            return false;
        }

        float offsetY = UnityEngine.Random.Range(-0.05f, 0.3f);

        Shoot(HostileTarget.HumanoidScript.transform.position + new Vector3(0f, offsetY));

        _shootStage = ShootStage.Reloading;
        _reloadingTime = _reloadingTimeConst;
        _timeToAim = _aimingTimeConst;
        return true;
    }

    private void PerformRangedCombat()
    {
        SetIsFlipped(HostileTarget.SupposedPosition.x < transform.position.x);

        UpdateShootingCycle();
    }

    private void PerformWalkingAndShooting()
    {
        SetIsFlipped(HostileTarget.SupposedPosition.x < transform.position.x);

        SetMovementTowards(HostileTarget.SupposedPosition);

        UpdateShootingCycle();
    }

    private float _timeSinceStartedThrowingGrenade = 0f;

    private void PerformThrowingGrenade()
    {
        _timeSinceStartedThrowingGrenade += UnbiasedDeltaTime;

        SetIsFlipped(HostileTarget.SupposedPosition.x < transform.position.x);

        float timeToThrowGrenade = 0.5f;

        if (_timeSinceStartedThrowingGrenade < timeToThrowGrenade)
        {
            Movement = new Movement(MovementDirection.None);
            return;
        }

        Vector2? projectileVelocity = GetThrowVelocityFor(HostileTarget.HumanoidScript, projectTargetPositionForSeconds: 1.5f);

        if (projectileVelocity == null)
        {
            Debug.LogError("RangedCombatBotScript.PerformThrowingGrenade() - error - projectileVelocity is null");
            SetCombatMode(CombatMode.RangedCombat);
            return;
        }

        ThrowGrenade(projectileVelocity.Value);

        BotInventoryScript.TryUseWeapon("Grenade", 1);

        SetCombatMode(CombatMode.RangedCombat);
    }

    public void ForceThrowGrenade(Vector2 projectileVelocity)
    {
        ThrowGrenade(projectileVelocity);
    }

    private void ThrowGrenade(Vector2 projectileVelocity)
    {
        GameObject grenadeObject = Instantiate(_grenadePrefab) as GameObject;

        Vector2 startPosition = new Vector2(Position().x + 0.2f, Position().y - 0.2f);

        if (IsFlipped)
        {
            startPosition = new Vector2(Position().x - 0.2f, Position().y - 0.2f);
        }

        grenadeObject.transform.position = startPosition;
        grenadeObject.GetComponent<Rigidbody2D>().velocity = projectileVelocity;
        grenadeObject.GetComponent<Rigidbody2D>().AddTorque(1f);

        GrenadeScript grenadeScript = grenadeObject.GetComponent<GrenadeScript>();
        grenadeScript.SetAttackerScript(this);
    }

    protected override void OnSetCombatMode(CombatMode combatMode)
    {
        base.OnSetCombatMode(combatMode);

        if (combatMode == CombatMode.ThrowingGrenade)
        {
            _timeSinceStartedThrowingGrenade = 0f;
        }
        else if (combatMode is CombatMode.RangedCombat or CombatMode.WalkingAndShooting)
        {
            if (_producedGunCockSound == false)
            {
                ProduceGunCockSound();
            }
        }
    }

    protected override void TryUpdateSpeed()
    {
        if (_state is State.Combat && CombatMode is CombatMode.WalkingAndShooting)
        {
            if (HostileTarget == null || HostileTarget.HumanoidScript == null)
            {
                Debug.LogWarning("Hostile target or its humanoid script is null for " + gameObject.name + " . " +
                                 "Setting speed to default values.");
                _speed = 3f;
                return;
            }

            _speed = Mathf.Min(HostileTarget.HumanoidScript.Speed + 0.01f, 3f);
            return;
        }

        base.TryUpdateSpeed();
    }

    private void UpdateIsShooting()
    {
        if ((_state != State.Combat) || (CombatMode is not CombatMode.RangedCombat and not CombatMode.Cover and not CombatMode.WalkingAndShooting))
        {
            _isShooting = false;
        }
    }

    public void SetShootStage(ShootStage shootStage)
    {
        _shootStage = shootStage;
    }

    public ShotScript ForceShoot(Vector2 targetPosition, bool removeWhenReachedTarget = false)
    {
        return Shoot(targetPosition, removeWhenReachedTarget);
    }

    private ShotScript Shoot(Vector2 targetPosition, bool removeWhenReachedTarget = false)
    {
        GameObject shot = MainScript.Instance.InstaniatePrefab(_blastPrefab);
        Rigidbody2D shotBody = shot.GetComponent<Rigidbody2D>();

        if (IsFlipped == false)
        {
            shot.transform.position = Transform.position + new Vector3(0.7f, 0f);
        }
        else
        {
            shot.transform.position = Transform.position + new Vector3(-0.7f, 0f);
            SpriteRenderer shotRenderer = shot.GetComponent<SpriteRenderer>();
            shotRenderer.flipX = true;
        }

        float velocity = 10f;
        float distance = Vector2.Distance(targetPosition, shot.transform.position);
        float multiplier = velocity / distance;
        shotBody.velocity = new Vector2((targetPosition.x - shot.transform.position.x) * multiplier, (targetPosition.y - shot.transform.position.y) * multiplier);

        ShotScript shotScript = shot.GetComponent<ShotScript>();
        shotScript.SetAttackerScript(this);
        UsefulFunctions.UpdateCollisionsForProjectile(shot, this);

        if (removeWhenReachedTarget)
        {
            float timeToReachTarget = distance / velocity;
            shotScript.SetDestroyAfterSeconds(timeToReachTarget);
        }

        hasFired = true;
        return shotScript;
    }

    private DoorScript _doorScriptToShoot;

    protected override void OnEncounteredBlockedDoor(DoorScript doorScript)
    {
        bool doorIsToTheRight = doorScript.transform.position.x > Transform.position.x;

        Vector2 positionToFireFrom = transform.position;

        if (doorIsToTheRight)
        {
            positionToFireFrom.x -= 0.7f;
        }
        else
        {
            positionToFireFrom.x += 0.7f;
        }

        Vector2? positionOnLines = PathFinding.PositionOnLines(positionToFireFrom);

        if (positionOnLines.HasValue)
        {
            positionToFireFrom = positionOnLines.Value;
        }

        _doorScriptToShoot = doorScript;
        Direction direction = doorIsToTheRight ? Direction.Right : Direction.Left;
        AddTemporaryActionFirst(new Action(ActionState.Standing, positionToFireFrom, 1f, direction,
            actionName: "shot_the_door"));
        AddTemporaryActionFirst(new Action(ActionState.Walking, positionToFireFrom));
    }

    private TeleporterScript _teleporterScriptToShoot;

    protected override void OnEncounteredBlockedOrLockedTeleporter(TeleporterScript teleporterScript)
    {
        if (BotInventoryScript == null)
        {
            Debug.LogError("BotScript.OnMovementThroughTeleporterBlocked() - error - botInventoryScript is null");
            return;
        }

        if (teleporterScript.TeleporterState is TeleporterState.Locked &&
            BotInventoryScript.HasDoorKey(teleporterScript.DoorKeyToOpen) == false)
        {
            bool teleporterIsToTheRight = teleporterScript.transform.position.x > Transform.position.x;
            
            Vector2 positionToFireFrom = transform.position;

            if (teleporterIsToTheRight)
            {
                positionToFireFrom.x -= 1f;
            }
            else
            {
                positionToFireFrom.x += 1f;
            }

            Vector2? positionOnLines = PathFinding.PositionOnLines(positionToFireFrom);

            if (positionOnLines.HasValue)
            {
                positionToFireFrom = positionOnLines.Value;
            }

            _teleporterScriptToShoot = teleporterScript;
            Direction direction = teleporterIsToTheRight ? Direction.Right : Direction.Left;
            AddTemporaryActionFirst(new Action(ActionState.Standing, positionToFireFrom, 1f, direction,
                actionName: "shot_the_teleporter"));
            AddTemporaryActionFirst(new Action(ActionState.Walking, positionToFireFrom));
            return;
        }

        base.OnEncounteredBlockedOrLockedTeleporter(teleporterScript);
    }

    protected override void OnTemporaryActionHasEnded(Action temporaryAction)
    {
        if (temporaryAction.ActionName == "shot_the_door")
        {
            if (_doorScriptToShoot == null)
            {
                Debug.LogError("Door script to shoot is null. Can't shoot for " + gameObject.name);
                return;
            }

            Shoot(_doorScriptToShoot.transform.position);
            _doorScriptToShoot.SetDoorState(DoorState.Closed, playSound: false);
        }
        else if (temporaryAction.ActionName == "shot_the_teleporter")
        {
            if (_teleporterScriptToShoot == null)
            {
                Debug.LogError("Teleporter script to shoot is null. Can't shoot for " + gameObject.name);
                return;
            }

            Shoot(_teleporterScriptToShoot.transform.position, removeWhenReachedTarget: true);
            _teleporterScriptToShoot.SetTeleporterState(TeleporterState.Unlocked, playSound: false);
        }

        base.OnTemporaryActionHasEnded(temporaryAction);
    }

    public override void SetMovementTowards(Vector2 targetPosition)
    {
        if ((_state == State.Combat) && (CombatMode == CombatMode.GoingForCover))
        {
            if ((Position().x - TargetCoverPosition.x < 0.1f) && (Position().x - TargetCoverPosition.x > -0.1f) &&
                (Position().y - TargetCoverPosition.y < 0.9f) && (Position().y - TargetCoverPosition.y > -0.9f))
            {
                SetCombatMode(CombatMode.Cover);
                SetPosition(new Vector2(TargetCoverPosition.x, Position().y));
                RigidBody.velocity = new Vector2();
                Movement = new Movement(MovementDirection.None);
                SetIsFlipped(HostileTarget.SupposedPosition.x < transform.position.x);
                return;
            }
        }

        base.SetMovementTowards(targetPosition);
    }

    protected override void TryUpdateMovementType()
    {
        base.TryUpdateMovementType();

        if (_state == State.Combat)
        {
            if (CombatMode == CombatMode.WalkingAndShooting)
            {
                SetMovementType(MovementType.Medium);
            }
            else
            {
                SetMovementType(MovementType.Running);
            }
        }
    }

    protected override void CombatAI()
    {
        // If killed his target previously

        if (IsHostileTargetNull() == false)
        {
            if (HostileTarget.IsActive() == false)
            {
                ForceReturnToBaseAction();
                return;
            }
        }

        // If is in dialogue, don't do anything

        if (IsHostileTargetNull() == false)
        {
            if (HostileTarget.HumanoidScript is PlayerScript)
            {
                if (DialogueSystem.Instance.InDialogue)
                {
                    Movement = new Movement(MovementDirection.None);
                    SetCombatMode(CombatMode.NotFighting);
                    return;
                }
            }
        }

        //

        CheckIfShouldContinueToPursue();
        ChooseCombatMode();

        Movement = new Movement(MovementDirection.None);

        switch (CombatMode)
        {
            case CombatMode.RangedCombat:
                PerformRangedCombat();
                break;
            case CombatMode.GoingForCover:
                SetMovementTowards(TargetCoverPosition);
                break;
            case CombatMode.Cover:
                PerformRangedCombat();
                break;
            case CombatMode.CloseCombat:
                PerformCloseCombat();
                break;
            case CombatMode.ThrowingGrenade:
                PerformThrowingGrenade();
                break;
            case CombatMode.MovingCloser:
                SetMovementTowards(HostileTarget.SupposedPosition);
                break;
            case CombatMode.WalkingAndShooting:
                PerformWalkingAndShooting();
                break;
            default:
                break;
        }
    }

    protected override void Update()
    {
        base.Update();

        UpdateIsShooting();
    }

    protected override string ChooseAnimationName()
    {
        if (HostileTarget != null && _state == State.Combat && CombatMode is CombatMode.RangedCombat or CombatMode.Cover or CombatMode.WalkingAndShooting)
        {
            if (_shootStage == ShootStage.Aiming)
            {
                float angleToHostile = Mathk.AngleToHorizont(HostileTarget.HumanoidScript.transform.position - Transform.transform.position);

                string prefix;

                if (CombatMode == CombatMode.WalkingAndShooting)
                {
                    prefix = "Bot_Walking_Aiming_WithGun";
                }
                else
                {
                    prefix = "Bot_Aiming_WithGun";
                }

                if (angleToHostile < 10f)
                {
                    return prefix + "_Straight";
                }

                if (angleToHostile < 20f)
                {
                    if (HostileTarget.HumanoidScript.transform.position.y > Transform.transform.position.y)
                    {
                        return prefix + "_Up";
                    }

                    return prefix + "_Down";
                }

                if (HostileTarget.HumanoidScript.transform.position.y > Transform.transform.position.y)
                {
                    return prefix + "_Up_High";
                }

                return prefix + "_Down_Low";
            }

            if (CombatMode == CombatMode.Cover)
            {
                return "Bot_InCover_WithGun";
            }
        }

        string animationName = base.ChooseAnimationName();

        if (Animator.HasState(animationName + "_WithGun") && (_showGunByDefault || CombatMode != CombatMode.NotFighting))
        {
            return animationName + "_WithGun";
        }

        return animationName;
    }
}

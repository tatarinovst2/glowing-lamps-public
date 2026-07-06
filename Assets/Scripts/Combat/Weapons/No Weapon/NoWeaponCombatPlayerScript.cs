using System;
using System.Collections;
using System.Collections.Generic;
using Kit.Camera;
using Kit.Controls;
using Kit.UI;
using UnityEngine;
using Kit.Weapons;

public class NoWeaponCombatPlayerScript : WeaponScript
{
    [Header("Player combat")]
    [SerializeField]
    private CombatProfile _combatProfile;
    public CombatProfile CombatProfile => _combatProfile;

    [SerializeField]
    [Range(0.5f, 2f)]
    private float _minimalSecondsPerAttack = 1f;

    private float _availableBlockTime = 0f;
    private float _maxBlockTime = 3f;
    public float MaxBlockTime => _maxBlockTime;
    private float _timeUntilRestoringBlock = 3f;
    public float TimeUntilRestoringBlock => _timeUntilRestoringBlock;
    private float _timeToRestoreBlock = 3f;
    public float TimeToRestoreBlock => _timeToRestoreBlock;

    private float _timeLastBlockUsed = 0f;
    private bool _isRestoringBlock = false;

    public delegate void OnBlockTimeChanged(float blockTime, float percentage);
    public static event OnBlockTimeChanged OnBlockTimeChangedEvent;

    public void DamageBlock(float damage)
    {
        if (_maxBlockTime - damage <= 0f)
        {
            _availableBlockTime = 0f;
        }
        else
        {
            _availableBlockTime -= damage;
        }

        OnBlockTimeChangedEvent?.Invoke(_availableBlockTime, _availableBlockTime / _maxBlockTime);
    }

    private AttackHistory _lastAttackHistory = null;
    private AttackType _attackTypeBuffer = AttackType.None;

    private float _timeSinceLastAttack = 0f;
    private AttackType _currentAttackType;
    public AttackType CurrentAttackType => _currentAttackType;

    private void SetCurrentAttackType(AttackType attackType)
    {
        _currentAttackType = attackType;
    }

    private CloseCombatState _closeCombatState = CloseCombatState.None;
    public CloseCombatState CloseCombatState => _closeCombatState;

    private float _timeSinceLastCloseCombatStateChange = 0f;
    public float TimeSinceLastCloseCombatStateChange => _timeSinceLastCloseCombatStateChange;

    private float _timeForCloseCombatStateToBeNeverOverwritten = 0f;

    public void SetCloseCombatState(CloseCombatState closeCombatState)
    {
        if (_timeForCloseCombatStateToBeNeverOverwritten > 0f)
        {
            return;
        }

        if (_closeCombatState != closeCombatState)
        {
            _timeSinceLastCloseCombatStateChange = 0f;
        }

        _closeCombatState = closeCombatState;
    }

    public void SetCloseCombatState(CloseCombatState closeCombatState, float timeToBeNeverOverwritten)
    {
        SetCloseCombatState(closeCombatState);

        _timeForCloseCombatStateToBeNeverOverwritten = timeToBeNeverOverwritten;
    }

    private void Start()
    {
        _availableBlockTime = _maxBlockTime;
    }

    private void UpdateCombatVariables()
    {
        _timeSinceLastCloseCombatStateChange += PlayerScript.Instance.DeltaTime();

        if (_timeLeftForAttackCloseCombatState > 0f)
        {
            _timeLeftForAttackCloseCombatState -= PlayerScript.Instance.DeltaTime();
        }

        if (_timeForCloseCombatStateToBeNeverOverwritten > 0f)
        {
            _timeForCloseCombatStateToBeNeverOverwritten -= PlayerScript.Instance.DeltaTime();
        }
        else
        {
            _timeForCloseCombatStateToBeNeverOverwritten = 0f;
        }

        if ((_timeLeftForAttackCloseCombatState <= 0f) && (_closeCombatState == CloseCombatState.Attack))
        {
            SetCloseCombatState(CloseCombatState.None);
            _timeLeftForAttackCloseCombatState = 0f;
        }
    }

    private float _timeLeftForAttackCloseCombatState = 0f;

    private void UpdateAttackHistory()
    {
        if (_lastAttackHistory == null)
        {
            return;
        }

        _lastAttackHistory.AddDeltaTime(PlayerScript.Instance.DeltaTime());

        if (_lastAttackHistory.TimeSince > 2f)
        {
            _lastAttackHistory = null;
        }
    }

    private void UpdatePlayerBlock()
    {
        if (ControlsScript.InGameControls.BindWithName("Block").Hold)
        {
            if (_closeCombatState == CloseCombatState.None)
            {
                //_availableBlockTime = _blockTime;
            }

            if (PlayerScript.Instance.IsStealthAttacking == false) // Stealth attacking should not use block
            {
                _availableBlockTime -= PlayerScript.Instance.DeltaTime();
                OnBlockTimeChangedEvent?.Invoke(_availableBlockTime, _availableBlockTime / _maxBlockTime);
            }

            if (_availableBlockTime <= 0f)
            {
                if (_closeCombatState == CloseCombatState.Block)
                {
                    SetCloseCombatState(CloseCombatState.None);
                }

                return;
            }

            if (_closeCombatState is CloseCombatState.Block or CloseCombatState.None)
            {
                SetCloseCombatState(CloseCombatState.Block);
                _timeLastBlockUsed = Time.time;
            }
            //else if (_closeCombatState != CloseCombatState.Stunned)
            //{
            //if (_timeSinceLastCloseCombatStateChange > 0.5f)
            //{
            //    SetCloseCombatState(CloseCombatState.Block);
            //}
            //}
        }

        if (ControlsScript.InGameControls.BindWithName("Block").Up)
        {
            SetCloseCombatState(CloseCombatState.None);
        }

        if (Time.time - _timeLastBlockUsed > _timeUntilRestoringBlock)
        {
            if (_isRestoringBlock == false)
            {
                _isRestoringBlock = true;
            }
        }

        if (_isRestoringBlock)
        {
            if (_availableBlockTime < _maxBlockTime)
            {
                _availableBlockTime += PlayerScript.Instance.DeltaTime() / _timeToRestoreBlock;
            }
            else
            {
                _availableBlockTime = _maxBlockTime;
                _isRestoringBlock = false;
            }

            OnBlockTimeChangedEvent?.Invoke(_availableBlockTime, _availableBlockTime / _maxBlockTime);
        }
    }

    private void UpdatePlayerPunch()
    {
        // Update buffer

        if (ControlsScript.InGameControls.BindWithName("Punch").TimeSinceDown < 0.5f &&
            ControlsScript.InGameControls.BindWithName("Punch").Hold)
        {
            SetCloseCombatState(CloseCombatState.PrepareAttack);
            SetCurrentAttackType(AttackType.Quick);
        }

        if (ControlsScript.InGameControls.BindWithName("Punch").IsTriggered(BinderTrigger.DoubleUpQuick, 0.5f))
        {
            _attackTypeBuffer = AttackType.Double;
        }
        else if (ControlsScript.InGameControls.BindWithName("Punch").IsTriggered(BinderTrigger.UpQuick, 0.5f))
        {
            _attackTypeBuffer = AttackType.Quick;
        }

        if (ControlsScript.InGameControls.BindWithName("Punch").IsTriggered(BinderTrigger.HoldLong, 0.5f))
        {
            SetCloseCombatState(CloseCombatState.PrepareAttack);
            SetCurrentAttackType(AttackType.Heavy);
        }

        if (ControlsScript.InGameControls.BindWithName("Punch").IsTriggered(BinderTrigger.UpLong, 0.5f))
        {
            _attackTypeBuffer = AttackType.Heavy;
        }

        // Perform

        if (_attackTypeBuffer == AttackType.None)
        {
            return;
        }

        if (_lastAttackHistory == null)
        {
            PerformCloseAttack();
        }
        else
        {
            if ((_lastAttackHistory.AttackType == AttackType.Quick) && (_attackTypeBuffer == AttackType.Double))
            {
                PerformCloseAttack();
            }
            else if (_lastAttackHistory.TimeSince > _minimalSecondsPerAttack)
            {
                PerformCloseAttack();
            }
        }

        void PerformCloseAttack()
        {
            if (_attackTypeBuffer == AttackType.Double)
            {
                SetCurrentAttackType(AttackType.Double);
                SetCloseCombatState(CloseCombatState.Attack);
                CloseAttack(_combatProfile.GetAttackProfile(AttackType.Double));

                _timeLeftForAttackCloseCombatState = 0.6f;
            }
            else if (_attackTypeBuffer == AttackType.Quick)
            {
                SetCurrentAttackType(AttackType.Quick);
                SetCloseCombatState(CloseCombatState.Attack);
                CloseAttack(_combatProfile.GetAttackProfile(AttackType.Quick));

                _timeLeftForAttackCloseCombatState = 0.33f;
            }
            else if (_attackTypeBuffer == AttackType.Heavy)
            {
                SetCloseCombatState(CloseCombatState.Attack);
                SetCurrentAttackType(AttackType.Heavy);
                CloseAttack(_combatProfile.GetAttackProfile(AttackType.Heavy));

                _timeLeftForAttackCloseCombatState = 0.5f;
            }
        }
    }

    private void CloseAttack(AttackProfile attackProfile)
    {
        if (attackProfile == null)
        {
            Debug.LogError("Attack profile is null!");
            return;
        }

        // If Enhancer is activated

        if (EnhancerSystem.Instance != null)
        {
            if (EnhancerSystem.Instance.ActiveEnhancer != null && EnhancerSystem.Instance.ActiveEnhancer is Jupiter)
            {
                float multiplier = ((Jupiter)EnhancerSystem.Instance.ActiveEnhancer).PlayerDamageMultiplier;

                attackProfile = new AttackProfile(attackProfile.AttackType, attackProfile.BlockDamage * multiplier,
                    attackProfile.Damage * multiplier);
            }
        }

        // Add to history

        _lastAttackHistory = new AttackHistory(attackProfile.AttackType);
        _attackTypeBuffer = AttackType.None;

        //

        GameObject attackPrefab = CombatSystem.Instance.ReturnAttackPrefab(attackProfile.AttackType);

        GameObject attackObject = Instantiate<GameObject>(attackPrefab);
        AttackObjectScript attackObjectScript = attackObject.GetComponent<AttackObjectScript>();

        attackObject.transform.position = PlayerScript.Instance.Position() + attackObjectScript.GetOffset(
            PlayerScript.Instance.IsFlipped);

        Vector2 direction = Vector2.right;

        if (PlayerScript.Instance.IsFlipped)
        {
            direction = Vector2.left;
        }

        attackObjectScript.Configure(attackProfile, PlayerScript.Instance, direction, PlayerScript.Instance.IsFlipped);

        return;
        
        // Set which bots can be attacked (by allowToBeAttackedByPlayer and position)

        // List<BotScript> availableToCloseCombatBots = new List<BotScript>();
        // Vector2 playerPosition = Position();
        //
        // foreach (BotScript botScript in BotScript.ActiveBotScripts)
        // {
        //     if ((botScript.Attackable == false) || (botScript.State is State.Dead or State.Unconscious))
        //     {
        //         continue;
        //     }
        //
        //     Vector2 botPosition = botScript.Transform.position;
        //
        //     float yModulusDistance = Mathf.Abs(botPosition.y - playerPosition.y);
        //     float xDistance = botPosition.x - playerPosition.x;
        //
        //     float xMaxDistance = 1.5f;
        //     float xMinDistance = 0.5f;
        //
        //     if (yModulusDistance < MainScript.Instance.Variables.visionDistanceY.ReturnValue())
        //     {
        //         if (((IsFlipped == false) && (xDistance < xMaxDistance) && (xDistance > xMinDistance)) ||
        //             (IsFlipped && (xDistance > -xMaxDistance) && (xDistance < -xMinDistance)))
        //         {
        //             availableToCloseCombatBots.Add(botScript);
        //         }
        //     }
        // }
        //
        // // Stop if no bots found
        //
        // if (availableToCloseCombatBots.Count == 0)
        // {
        //     return;
        // }
        //
        // // Choose the closest of the available
        //
        // BotScript botScriptToAttack = availableToCloseCombatBots[0];
        // float minDistance = Vector2.Distance(playerPosition, botScriptToAttack.Transform.position);
        //
        // for (int i = 1; i < availableToCloseCombatBots.Count; i++)
        // {
        //     float distance = Vector2.Distance(playerPosition, availableToCloseCombatBots[i].Transform.position);
        //
        //     if (distance < minDistance)
        //     {
        //         minDistance = distance;
        //         botScriptToAttack = availableToCloseCombatBots[i];
        //     }
        // }
        //
        // // If bot to attack itself is close to attacking
        //
        // if (botScriptToAttack is CombatBotScript)
        // {
        //     CombatBotScript combatBotScriptToAttack = (CombatBotScript)botScriptToAttack;
        //
        //     if ((combatBotScriptToAttack.State == State.Combat) &&
        //         (combatBotScriptToAttack.CloseCombatState == CloseCombatState.PrepareAttack))
        //     {
        //         if (TimeSinceLastStunned > 5f)
        //         {
        //             combatBotScriptToAttack.SetIsStunned(true, 1f);
        //         }
        //
        //         SetIsStunned(true, 1f);
        //         return;
        //     }
        // }
        //
        // // Damage
        //
        // botScriptToAttack.GetPunched(attackProfile, PlayerScript.Instance, out var _);
        // CameraScript.Main.TriggerScreenShake(0.2f, 0.25f);
    }

    private void Update()
    {
        UpdateAttackHistory();
        UpdateCombatVariables();

        if (UIScript.Instance.CurrentUIModeScript != null || PlayerScript.Instance.FrozenState != FrozenState.None)
        {
            return;
        }

        if (PlayerScript.Instance.PlayerPositionState is PlayerPositionState.InVentilation or PlayerPositionState.InHideout)
        {
            return;
        }

        UpdatePlayerPunch();
        UpdatePlayerBlock();
    }
}

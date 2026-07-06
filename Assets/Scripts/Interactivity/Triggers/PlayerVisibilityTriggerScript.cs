using System.Collections.Generic;
using Kit.Dialogue;
using Kit.Saving;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Serialization;

internal enum PlayerVisibilityTriggerMode
{
    Cumulative,
    Absolute
}

internal enum TriggerLimiterMode
{
    AllowFiring,
    ProhibitFiring
}

[System.Serializable]
internal class ActionLimiter
{
    [SerializeField]
    private string _actionName;
    public string ActionName => _actionName;

    [SerializeField]
    private TriggerLimiterMode _triggerLimiterMode;
    public TriggerLimiterMode TriggerLimiterMode => _triggerLimiterMode;
}

[System.Serializable]
internal class PositionLimiter
{
    [SerializeField]
    private Vector2 _leftLowerCorner;
    [SerializeField]
    private Vector2 _rightUpperCorner;

    [SerializeField]
    private TriggerLimiterMode _triggerLimiterMode;
    public TriggerLimiterMode TriggerLimiterMode => _triggerLimiterMode;

    public bool IsPositionWithinLimits(Vector2 position)
    {
        return position.x >= _leftLowerCorner.x && position.x <= _rightUpperCorner.x &&
               position.y >= _leftLowerCorner.y && position.y <= _rightUpperCorner.y;
    }
}

public class PlayerVisibilityTriggerScript : MonoBehaviour, ISaveable
{
    [SerializeField]
    private PlayerVisibilityTriggerMode _mode = PlayerVisibilityTriggerMode.Cumulative;
    [ShowIf("_mode", PlayerVisibilityTriggerMode.Cumulative)]
    [SerializeField]
    private float _pointsOfVisibilityGainScale = 1f;
    [ShowIf("_mode", PlayerVisibilityTriggerMode.Cumulative)]
    [SerializeField]
    private float _pointsToTrigger = 3f;
    [ShowIf("_mode", PlayerVisibilityTriggerMode.Cumulative)]
    [SerializeField]
    private float _timeUntilPointsReset = 3f;
    [ShowIf("_mode", PlayerVisibilityTriggerMode.Cumulative)]
    [SerializeField]
    private float _pointsResetPerSecond = 1f;
    [ShowIf("_mode", PlayerVisibilityTriggerMode.Cumulative)]
    [SerializeField]
    private bool _immediateTriggerIfCaughtInAbsoluteTrue;
    [ShowIf("_mode", PlayerVisibilityTriggerMode.Cumulative)]
    [SerializeField]
    private bool _hideSprite;
    [ShowIf("_mode", PlayerVisibilityTriggerMode.Absolute)]
    [SerializeField]
    private float _maxDistanceToTrigger = 2f;

    [SerializeField]
    private bool _repeatable;
    public bool Repeatable => _repeatable;
    [SerializeField]
    private bool _isAbleToFire = true;
    public bool IsAbleToFire => _isAbleToFire;
    [FormerlySerializedAs("_fireOnlyIfBotHasBaseAction")]
    [SerializeField]
    private bool _fireOnlyOnBaseAction = true;
    [SerializeField]
    private bool _fireEverywhere = true;
    [SerializeField]
    private List<ActionLimiter> _actionLimiters = new();
    [SerializeField]
    private List<PositionLimiter> _positionLimiters = new();

    [SerializeField]
    private string _playerVisibilityTriggerName;
    public string PlayerVisibilityTriggerName => _playerVisibilityTriggerName;

    [SerializeField]
    private List<Sprite> _visibilitySprites;

    private bool _hasFired;
    public bool HasFired => _hasFired;

    private SpriteRenderer _visibilitySpriteRenderer;
    private BotScript _botScript;
    public BotScript BotScript => _botScript;
    private float _points;
    private bool _isCurrentlyVisible;
    private float _timeSinceLastRaise;
    private bool _isTriggering;

    public delegate void OnPlayerVisibilityTriggerFiredDelegate(
        PlayerVisibilityTriggerScript playerVisibilityTriggerScript);
    public static event OnPlayerVisibilityTriggerFiredDelegate OnPlayerVisibilityTriggerFiredEvent;

    public void SetIsAbleToFire(bool isAbleToFire)
    {
        _isAbleToFire = isAbleToFire;
    }

    private void Awake()
    {
        if (transform.parent == null)
        {
            Debug.LogError("PlayerVisibilityTriggerScript - Awake() - no parent found for " + name);
            return;
        }

        _botScript = transform.parent.GetComponent<BotScript>();

        if (_botScript == null)
        {
            Debug.LogError("PlayerVisibilityTriggerScript - Awake() - no bot script in parent found for " + transform.parent.name);
            return;
        }

        _botScript.OnHostileVisibilityChangedEvent += OnHostileVisibilityChangedEvent;

        if (_visibilitySprites.Count == 0)
        {
            Debug.LogError("PlayerVisibilityTriggerScript - Awake() - no visibility sprites found for " + transform.parent.name);
        }

        _visibilitySpriteRenderer = GetComponent<SpriteRenderer>();

        if (_visibilitySpriteRenderer == null)
        {
            Debug.LogError("PlayerVisibilityTriggerScript - Awake() - no visibility sprite renderer found for " + transform.parent.name);
        }
    }

    private void SetIsTriggering(bool isTriggering)
    {
        bool oldIsTriggering = _isTriggering;

        _isTriggering = isTriggering;

        if (oldIsTriggering != _isTriggering)
        {
            OnIsTriggeringSet(_isTriggering, oldIsTriggering);
        }
    }

    private void OnIsTriggeringSet(bool isTriggering, bool oldIsTriggering)
    {
        if (isTriggering == false)
        {
            return;
        }

        if (_points >= _pointsToTrigger)
        {
            if (_isAbleToFire == false)
            {
                return;
            }

            if (_repeatable == false && _hasFired)
            {
                return;
            }

            _hasFired = true;
            OnPlayerVisibilityTriggerFiredEvent?.Invoke(this);
        }
    }

    private void OnDestroy()
    {
        _botScript.OnHostileVisibilityChangedEvent -= OnHostileVisibilityChangedEvent;
    }

    private void OnHostileVisibilityChangedEvent(EntityRelationship entityRelationship, Visibility visibility,
        Visibility oldVisibility)
    {
        if (entityRelationship.ReturnHumanoidType() != HumanoidType.Player)
        {
            return;
        }

        if (visibility is Visibility.AbsoluteTrue or Visibility.True)
        {
            _isCurrentlyVisible = true;
        }
        else
        {
            _isCurrentlyVisible = false;
        }
    }

    private void UpdatePoints()
    {
        if (DialogueSystem.Instance.InDialogue)
        {
            return;
        }

        _timeSinceLastRaise += Time.deltaTime;

        if (_isCurrentlyVisible == false)
        {
            SetIsTriggering(false);

            if (_points > 0f && _timeSinceLastRaise > _timeUntilPointsReset)
            {
                _points -= _pointsResetPerSecond * Time.deltaTime;
            }

            return;
        }

        if (PlayerScript.Instance.WillRespawn)
        {
            return;
        }

        Vector2 playerPosition = PlayerScript.Instance.Position();
        Vector2 botPosition = _botScript.Position();

        bool inFrontOfTheBot = false;

        if (_botScript.IsFlipped == false && playerPosition.x > botPosition.x)
        {
            inFrontOfTheBot = true;
        }
        else if (_botScript.IsFlipped && playerPosition.x < botPosition.x)
        {
            inFrontOfTheBot = true;
        }

        float distanceToPlayer = Vector2.Distance(botPosition, playerPosition);

        if (_mode is PlayerVisibilityTriggerMode.Absolute)
        {
            if (distanceToPlayer < _maxDistanceToTrigger && inFrontOfTheBot)
            {
                _points = _pointsToTrigger;
                SetIsTriggering(true);
            }
            else
            {
                _points = 0f;
                SetIsTriggering(false);
            }

            return;
        }

        if (_isTriggering)
        {
            return;
        }

        if (distanceToPlayer < 2f)
        {
            _points += _pointsOfVisibilityGainScale * Time.deltaTime * 3f;
        }
        else if (distanceToPlayer < 5f)
        {
            _points += _pointsOfVisibilityGainScale * Time.deltaTime * 2.25f;
        }
        else if (inFrontOfTheBot)
        {
            _points += _pointsOfVisibilityGainScale * Time.deltaTime * 1.5f;
        }
        else
        {
            _points += _pointsOfVisibilityGainScale * Time.deltaTime;
        }

        if (_immediateTriggerIfCaughtInAbsoluteTrue &&
            _botScript.PlayerRelationship.Visibility == Visibility.AbsoluteTrue)
        {
            _points = _pointsToTrigger;
        }

        if (_points >= _pointsToTrigger)
        {
            SetIsTriggering(true);
        }
    }

    private void UpdateVisibilitySprites()
    {
        if (_visibilitySpriteRenderer == null || _visibilitySprites.Count == 0)
        {
            return;
        }

        if (_points <= 0f || _hideSprite)
        {
            _visibilitySpriteRenderer.sprite = null;
            return;
        }

        int spriteIndex = Mathf.FloorToInt((_points / _pointsToTrigger) * (_visibilitySprites.Count - 1));

        if (spriteIndex < 0)
        {
            spriteIndex = 0;
        }
        else if (spriteIndex >= _visibilitySprites.Count)
        {
            spriteIndex = _visibilitySprites.Count - 1;
        }

        _visibilitySpriteRenderer.sprite = _visibilitySprites[spriteIndex];
    }

    private void Update()
    {
        if (_botScript.PlayerRelationship.GetViewTowards() == ViewTowards.AttackOnSight ||
            _botScript.State is State.BeingStealthAttacked or State.Dead or State.Unconscious or State.Inactive ||
            (_hasFired && _repeatable == false) || _isAbleToFire == false || DialogueSystem.Instance.InDialogue)
        {
            _points = 0f;
            UpdateVisibilitySprites();
            return;
        }

        Vector2 botPosition = _botScript.Position();
        string currentActionName = _botScript.GetCurrentAnyActionName();

        bool forbidden = _actionLimiters.Exists(actionLimiter => actionLimiter.TriggerLimiterMode == TriggerLimiterMode.ProhibitFiring &&
                                                                 currentActionName == actionLimiter.ActionName) ||
                         _positionLimiters.Exists(positionLimiter => positionLimiter.TriggerLimiterMode == TriggerLimiterMode.ProhibitFiring &&
                                                                     positionLimiter.IsPositionWithinLimits(botPosition));

        bool allowed = (_fireOnlyOnBaseAction == false || _botScript.IsExecutingBaseAction() ||
                        _actionLimiters.Exists(actionLimiter => actionLimiter.TriggerLimiterMode == TriggerLimiterMode.AllowFiring &&
                                                                currentActionName == actionLimiter.ActionName)) &&
                       (_fireEverywhere || _positionLimiters.Exists(positionLimiter => positionLimiter.TriggerLimiterMode == TriggerLimiterMode.AllowFiring &&
                                                                   positionLimiter.IsPositionWithinLimits(botPosition)));

        if (allowed == false || forbidden)
        {
            _points = 0f;
            UpdateVisibilitySprites();
            return;
        }

        UpdatePoints();
        UpdateVisibilitySprites();
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool("PlayerVisibilityTrigger" + _playerVisibilityTriggerName + 
                                     _botScript.BotTag + "HasFired", _hasFired, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool("PlayerVisibilityTrigger" + _playerVisibilityTriggerName + 
                                     _botScript.BotTag + "IsAbleToFire", _isAbleToFire, sceneSensitive: true);
    }

    public void Load()
    {
        if (_botScript == null)
        {
            Debug.LogError("PlayerVisibilityTriggerScript - Load() - no bot script found for " + name + " at " + transform.position);
        }

        _hasFired = SaveSystem.SavePrefs.GetBool("PlayerVisibilityTrigger" + _playerVisibilityTriggerName + 
                                                 _botScript.BotTag + "HasFired", sceneSensitive: true);
        _isAbleToFire = SaveSystem.SavePrefs.GetBool("PlayerVisibilityTrigger" + _playerVisibilityTriggerName +
                                                     _botScript.BotTag + "IsAbleToFire", sceneSensitive: true,
            defaultValue: true);
    }
}

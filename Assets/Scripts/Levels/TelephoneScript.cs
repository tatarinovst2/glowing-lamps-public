using System;
using System.Collections.Generic;
using Kit.Controls;
using Kit.UI;
using UnityEngine;

public class TelephoneScript : MonoBehaviour
{
    private static List<TelephoneScript> _active;
    public static List<TelephoneScript> Active => _active;

    [SerializeField]
    private int _telephoneTag;
    [SerializeField]
    private List<BotScript> _botScriptsThatCanUseTelephone;
    [SerializeField]
    private Sprite _pickedUpSprite;
    public Sprite PickedUpSprite => _pickedUpSprite;

    [SerializeField]
    private HelperScript _helperScript;
    public HelperScript HelperScript => _helperScript;

    private Animator _animator;

    private bool _isRinging;
    public bool IsRinging => _isRinging;

    private bool _isPickedUp;
    public bool IsPickedUp => _isPickedUp;

    private float _timeSincePickedUp;
    private Vector2 _telephonePositionOnLines;
    private BotScript _linkedBotScript;

    private void Awake()
    {
        BotScript.OnTemporaryActionEndedStaticEvent += OnTemporaryActionEnded;
    }

    private void OnEnable()
    {
        if (_active == null)
        {
            _active = new List<TelephoneScript>();
        }

        _active.Add(this);
    }

    private void Start()
    {
        _animator = GetComponent<Animator>();

        Vector2? positionOnLines = PathFinding.PositionOnLines(transform.position);

        if (positionOnLines.HasValue)
        {
            _telephonePositionOnLines = positionOnLines.Value;
        }
        else
        {
            Debug.LogWarning("Telephone position not on lines: " + name);
            _telephonePositionOnLines = transform.position;
        }

        if (_helperScript == null)
        {
            Debug.LogError("Helper script is null for " + name);
            return;
        }

        _helperScript.SetBind(ControlsScript.InGameControls.BindWithName("Weapon/Device"));
    }

    private void OnDestroy()
    {
        BotScript.OnTemporaryActionEndedStaticEvent -= OnTemporaryActionEnded;
    }

    private void OnDisable()
    {
        _active.Remove(this);

        if (_helperScript != null)
        {
            _helperScript.SetMode(HelperMode.Hidden);
        }
    }

    public void Ring()
    {
        if (_isRinging)
        {
            return;
        }

        _isRinging = true;

        _animator.Play("Ringing", -1, 0f);

        if (_botScriptsThatCanUseTelephone.Count == 0)
        {
            Debug.LogWarning("No bots that can use telephone: " + name);
        }

        BotScript closestBotScript = null;
        float closestDistance = float.MaxValue;

        foreach (BotScript botScript in _botScriptsThatCanUseTelephone)
        {
            float distance = Vector2.Distance(transform.position, botScript.Position());

            if (distance < closestDistance)
            {
                closestBotScript = botScript;
                closestDistance = distance;
            }
        }

        SummonBotScript(closestBotScript);
    }

    private void SummonBotScript(BotScript botScript)
    {
        _linkedBotScript = botScript;
        botScript.WipeTemporaryActions();
        botScript.AddTemporaryActionFirst(new Action(ActionState.Custom, _telephonePositionOnLines, 15f,
            actionName: "standing_at_telephone",
            animationName: "Bot_Calling", actsAsActionState: ActionState.Standing));
        botScript.AddTemporaryActionFirst(new Action(ActionState.Walking, _telephonePositionOnLines,
            actionName: "walking_to_telephone"));
        botScript.AddTemporaryActionFirst(new Action(ActionState.Standing, new Vector2(), 1f,
            transform.position.x < botScript.Position().x ? Direction.Left : Direction.Right));
    }

    private void OnTemporaryActionEnded(Action action, HumanoidScript humanoidScript)
    {
        if (humanoidScript != _linkedBotScript)
        {
            return;
        }

        if (action.ActionName == "walking_to_telephone")
        {
            _isRinging = false;
            _isPickedUp = true;
            _animator.Play("Picked Up", -1, 0f);

            if (_linkedBotScript.CommonLinesConfiguration != null &&
                _linkedBotScript.CommonLinesConfiguration.DistractionCallingLine != null)
            {
                _linkedBotScript.DialogueableNpcScript.SayLinesWrapper(
                    _linkedBotScript.CommonLinesConfiguration.DistractionCallingLine);
            }
        }
        else if (action.ActionName == "standing_at_telephone")
        {
            _isPickedUp = false;
            _linkedBotScript = null;
            _animator.Play("Idle", -1, 0f);
        }
    }

    private int _previousFollowingDistractionCallingLineIndex;

    private void LateUpdate()
    {
        if (_linkedBotScript == null)
        {
            _timeSincePickedUp = 0f;
            return;
        }

        float previousTimeSincePickedUp = _timeSincePickedUp;

        if (_isPickedUp)
        {
            _timeSincePickedUp += Time.deltaTime;
        }
        else
        {
            _timeSincePickedUp = 0f;
        }

        if ((previousTimeSincePickedUp < 5f && _timeSincePickedUp >= 5f) ||
            (previousTimeSincePickedUp < 10f && _timeSincePickedUp >= 10f))
        {
            if (_linkedBotScript.CommonLinesConfiguration != null &&
                _linkedBotScript.CommonLinesConfiguration.FollowingDistractionCallingLines.Count > 0)
            {
                List<int> indicesWithoutPrevious = new();

                for (int i = 0; i < _linkedBotScript.CommonLinesConfiguration.FollowingDistractionCallingLines.Count; i++)
                {
                    if (i != _previousFollowingDistractionCallingLineIndex)
                    {
                        indicesWithoutPrevious.Add(i);
                    }
                }

                int randomIndex = indicesWithoutPrevious[UnityEngine.Random.Range(0, indicesWithoutPrevious.Count)];

                _linkedBotScript.DialogueableNpcScript.SayLinesWrapper(
                    _linkedBotScript.CommonLinesConfiguration.FollowingDistractionCallingLines[randomIndex]);

                _previousFollowingDistractionCallingLineIndex = randomIndex;
            }
        }

        if (_isPickedUp && (_linkedBotScript.GetCurrentAnyActionName() != "standing_at_telephone" ||
                            _linkedBotScript.GetCurrentAction().ActionState.ToState() != _linkedBotScript.State)) // If bot is no longer standing at telephone
        {
            _linkedBotScript = null;
            _isPickedUp = false;
            _animator.Play("Idle", -1, 0f);
        }
    }
}

using System;
using UnityEngine;

public class AwarenessScript : MonoBehaviour
{
    static readonly int H_None                 = Animator.StringToHash("Awareness_None");
    static readonly int H_1                    = Animator.StringToHash("Awareness_1");
    static readonly int H_2                    = Animator.StringToHash("Awareness_2");
    static readonly int H_3                    = Animator.StringToHash("Awareness_3");
    static readonly int H_4                    = Animator.StringToHash("Awareness_4");
    static readonly int H_ToAction             = Animator.StringToHash("Awareness_ToAction");
    static readonly int H_FromInterestToAction = Animator.StringToHash("Awareness_FromInterestToAction");
    static readonly int H_ToInterest           = Animator.StringToHash("Awareness_ToInterest");
    static readonly int H_FromActionToInterest = Animator.StringToHash("Awareness_FromActionToInterest");

    private BotScript _botScript;
    private Animator _animator;

    private State _prevState;
    private State _currentState;

    private int _currentAnimHash = -1;

    private void Awake()
    {
        _animator = GetComponent<Animator>();

        if (transform.parent.gameObject.TryGetComponent<BotScript>(out BotScript botScript))
        {
            _botScript = botScript;
        }
        else
        {
            Debug.Log("AwarenessScript - Awake() - no botScript found");
        }
    }

    private void OnEnable()
    {
        _currentState = _botScript.State;
        _prevState = _currentState;

        UpdateSprite();

        _botScript.OnStateSetEvent += OnStateSet;
        _botScript.OnAwarenessPointsSetEvent += OnAwarenessPointsSet;
    }

    private void OnDisable()
    {
        _botScript.OnStateSetEvent -= OnStateSet;
        _botScript.OnAwarenessPointsSetEvent -= OnAwarenessPointsSet;
    }

    private void OnStateSet(State newState, State previousState)
    {
        _prevState = previousState;
        _currentState = newState;
        UpdateSprite();
    }

    private void OnAwarenessPointsSet(float newPoints, float oldPoints, DisturbanceReason _)
    {
        UpdateSprite();
    }

    private void UpdateSprite()
    {
        int desiredHash = H_None;
        bool isActionState = _currentState == State.Combat;
        bool isInterestState = _currentState is State.GoingToCheck or State.PostPatroling or State.PostWatch;

        if (_currentState is State.Dead or State.Unconscious)
        {
            desiredHash = H_None;
        }
        else if (isActionState == false && isInterestState == false)
        {
            float ap = _botScript.AwarenessPoints;
            if      (ap > 45f) desiredHash = H_4;
            else if (ap > 30f) desiredHash = H_3;
            else if (ap > 15f) desiredHash = H_2;
            else if (ap >  2f) desiredHash = H_1;
            else               desiredHash = H_None;
        }
        else if (isActionState && _prevState != State.Combat)
        {
            if (_prevState is State.GoingToCheck or State.PostPatroling)
            {
                desiredHash = H_FromInterestToAction;
            }
            else
            {
                desiredHash = H_ToAction;
            }
        }
        else if (isInterestState && _prevState != _currentState)
        {
            if (_prevState == State.Combat)
            {
                desiredHash = H_FromActionToInterest;
            }
            else
            {
                desiredHash = H_ToInterest;
            }
        }

        if (desiredHash != _currentAnimHash)
        {
            _animator.Play(desiredHash);
            _currentAnimHash = desiredHash;
        }
    }
}

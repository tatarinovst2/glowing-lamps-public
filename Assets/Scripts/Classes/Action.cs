using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using NaughtyAttributes;
using UnityEngine.Serialization;

public enum Direction
{
    DontCare,
    Right,
    Left
}

[System.Serializable]
public class CustomActionData
{
    [FormerlySerializedAs("animationName")] 
    [SerializeField]
    private string _animationName;
    public string AnimationName => _animationName;
    
    [FormerlySerializedAs("actsAsActionState")] 
    [SerializeField]
    private ActionState _actsAsActionState;
    public ActionState ActsAsActionState => _actsAsActionState;

    public CustomActionData(string animationName, ActionState actsAsActionState)
    {
        _animationName = animationName;
        _actsAsActionState = actsAsActionState;
    }
}

[System.Serializable]
public class Action
{
    [FormerlySerializedAs("actionState")] 
    [SerializeField]
    private ActionState _actionState;
    public ActionState ActionState => _actionState;
    
    [FormerlySerializedAs("targetPosition")] 
    [SerializeField]
    private Vector2 _targetPosition;
    public Vector2 TargetPosition => _targetPosition;
    
    [FormerlySerializedAs("timeForExecution")] 
    [SerializeField]
    private float _timeForExecution = 0f; //Time to execute since the start of the action //Set to 0f to ignore
    public float TimeForExecution => _timeForExecution;
    
    [FormerlySerializedAs("isFlipped")] 
    [SerializeField]
    private Direction _direction;
    public Direction Direction => _direction;
    
    [FormerlySerializedAs("actionName")] 
    [SerializeField]
    private string _actionName;
    public string ActionName => _actionName;

    [FormerlySerializedAs("customActionData")]
    [SerializeField]
    [AllowNesting]
    [ShowIf("_actionState", ActionState.Custom)]
    private CustomActionData _customActionData;

    private bool _isProtected = false;
    public bool IsProtected => _isProtected;

    public string GetCustomActionAnimationName()
    {
        if (_customActionData is null)
        {
            return "";
        }

        return _customActionData.AnimationName;
    }

    public ActionState GetActsAsCustomActionState()
    {
        if (_customActionData is null)
        {
            return ActionState.Custom;
        }

        return _customActionData.ActsAsActionState;
    }
    
    public Action(ActionState actionState, Vector2 targetPosition, float timeForExecution = 0f, 
        Direction direction = Direction.DontCare, string actionName = "", bool isProtected = false, 
        string animationName = "", ActionState actsAsActionState = ActionState.Custom)
    {
        _actionState = actionState;
        _targetPosition = targetPosition;
        _timeForExecution = timeForExecution;
        _direction = direction;
        _actionName = actionName;
        _isProtected = isProtected;
        _customActionData = new CustomActionData(animationName, actsAsActionState);
    }
    
    public override string ToString()
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        
        sb.Append($"ActionState: {_actionState}\n");
        sb.Append($"TargetPosition: {_targetPosition}\n");
        sb.Append($"TimeForExecution: {_timeForExecution}\n");
        sb.Append($"Direction: {_direction}\n");
        sb.Append($"ActionName: {_actionName}\n");
        sb.Append($"IsProtected: {_isProtected}\n");
        
        if (_actionState == ActionState.Custom)
        {
            sb.Append($"CustomActionName: {GetCustomActionAnimationName()}\n");
            sb.Append($"ActsAsActionState: {GetActsAsCustomActionState()}\n");
        }
        
        return sb.ToString();
    }
}

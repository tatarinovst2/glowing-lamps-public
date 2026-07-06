using Kit.Interaction;
using UnityEngine;

public class VerticalInputMoverScript : GLKeyInteractableObjectScript
{
    public delegate void OnVerticalInputMoved();
    public OnVerticalInputMoved OnVerticalInputMovedEvent;

    private float _timeOfLastActionWithSound;

    protected override void Action(InteractorScript interactorScript)
    {
        if (Time.time - _timeOfLastActionWithSound > 0.15f)
        {
            base.Action(interactorScript);
            _timeOfLastActionWithSound = Time.time;
        }

        OnVerticalInputMovedEvent?.Invoke();
    }
}

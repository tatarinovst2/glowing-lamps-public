using Kit.Dialogue;
using UnityEngine;

public class ClosedCombatBotScript : CombatBotScript
{
    [SerializeField]
    private bool _canThrowBottles = true;
    [SerializeField]
    private float _throwBottleTimeout = 10f;

    private float _timeSinceLastBottleThrow = 0f;

    protected virtual void PerformNotFighting()
    {
        if (_canThrowBottles && _timeSinceLastBottleThrow > _throwBottleTimeout)
        {
            ThrowBottle();
        }
    }

    private void ThrowBottle()
    {
        if (IsHostileTargetNull())
        {
            return;
        }

        if (HostileTarget.IsActive() == false)
        {
            return;
        }

        if (HostileTarget.IsSeen() == false)
        {
            return;
        }

        Vector2 hostilePosition = HostileTarget.SupposedPosition;
        Vector2 botPosition = Transform.position;

        // TODO: Not finished?
    }

    protected override void ChooseCombatMode()
    {
        if (HostileTarget == null)
        {
            Debug.LogError("HostileTarget is null in ChooseCombatMode of " + name);
            SetCombatMode(CombatMode.NotFighting);
            return;
        }

        Vector2 hostilePosition = HostileTarget.SupposedPosition;
        Vector2 botPosition = Transform.position;

        float distanceOnPoints = Vector2.Distance(hostilePosition, botPosition);

        float distance = Vector2.Distance(hostilePosition, botPosition);
        float yDistance = Mathf.Abs(botPosition.y - hostilePosition.y);

        float targetDistance = 1.25f; // Custom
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
            if (HostileTarget.HumanoidScript.Movement.IsTheSameAs(Movement) &&
                HostileTarget.HumanoidScript.Movement.IsNone() == false)
            {
                targetDistance = 0.2f;
            }
            else
            {
                targetDistance = targetDistance * 0.8f;
            }
        }

        if (distance < 1.25f && yDistance < 0.5f)
        {
            if (HostileTarget.HumanoidScript.Movement.IsTheSameAs(Movement) &&
                HostileTarget.HumanoidScript.Movement.IsNone() == false &&
                CombatMode == CombatMode.MovingCloser)
            {
                return;
            }

            SetCombatMode(CombatMode.CloseCombat);
        }
        else
        {
            if (distanceOnPoints > targetDistance)
            {
                float distanceToOtherBotInSight = ReturnDistanceToTeammateInFront(HostileTarget.SupposedPosition);

                if ((distanceToOtherBotInSight == 0f) || (distanceToOtherBotInSight > targetDistanceToOtherBot))
                {
                    SetCombatMode(CombatMode.MovingCloser);
                }
                else
                {
                    SetCombatMode(CombatMode.NotFighting);
                }
            }
            else
            {
                SetCombatMode(CombatMode.NotFighting);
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
                SetState(State.Standing);
                SetAwarenessPoints(0f);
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

        if (CombatMode == CombatMode.CloseCombat)
        {
            PerformCloseCombat();
        }
        else if (CombatMode == CombatMode.MovingCloser)
        {
            SetMovementTowards(HostileTarget.SupposedPosition);
        }
        else if (CombatMode == CombatMode.NotFighting)
        {

        }
    }

    protected override void Update()
    {
        base.Update();

        if (_canThrowBottles)
        {
            _timeSinceLastBottleThrow += UnbiasedDeltaTime;
        }
    }
}

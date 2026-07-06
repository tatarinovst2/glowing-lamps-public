using System.Collections;
using System.Collections.Generic;
using Kit.Dialogue;
using UnityEngine;

public class NoCombatBotScript : BotScript
{
    protected override void OnEnable()
    {
        base.OnEnable();

        AttackObjectScript.OnAttackUsedEvent += OnAttackUsed;
        BotStealthAttackKeyInteractableScript.OnPlayerStealthAttackingEvent += OnPlayerUseStealthAttack;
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

        if (State is State.Unconscious or State.Dead or State.Inactive or State.BeingStealthAttacked)
        {
            return;
        }

        StartFleeing(attackerScript.Position(), attackerScript);
    }

    public override void GetPunched(AttackObjectScript attackObjectScript, HumanoidScript attackerScript, out AttackResult attackResult)
    {
        GetHit(attackObjectScript.AttackProfile.Damage, attackerScript: attackerScript);
        attackResult = AttackResult.Successful;

        OnGetPunched(attackObjectScript, attackerScript, attackResult);

        if (State is State.Unconscious or State.Dead or State.Inactive or State.BeingStealthAttacked)
        {
            return;
        }

        StartFleeing(attackerScript.Position(), attackerScript);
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

        if (IsWithinVision(attackPosition, out _, out _) == false)
        {
            return;
        }

        StartFleeing(botUnderStealthAttack.Position());
    }

    private void OnAttackUsed(Vector2 attackPosition, AttackObjectScript attackObjectScript)
    {
        if (State is State.Unconscious or State.Dead or State.Inactive or State.BeingStealthAttacked)
        {
            return;
        }

        // Check if attackPosition is visible to the bot

        if (IsWithinVision(attackPosition, out _, out _) == false)
        {
            return;
        }

        StartFleeing(Position());
    }
    //

    protected override void UpdateHostileDecisions()
    {
        if (IsHostileTargetNull())
        {
            return;
        }

        base.UpdateHostileDecisions();

        if (HostileTarget.ReturnHumanoidType() == HumanoidType.Player &&
            HostileTarget.GetViewTowards() is ViewTowards.TotallyNeutral or ViewTowards.NeutralButOnWatch &&
            HostileTarget.Visibility is Visibility.AbsoluteTrue)
        {
            if (PlayerScript.Instance.IsTransportingHumanoid)
            {
                StartFleeing(PlayerScript.Instance.Position());
            }
        }
    }

    public override void NewBehaviourBasedOnGoingToCheck(Vector2 goingToCheckPosition) //TODO //Add Friendly
    {
        TryBreakConversation();
        StartFleeing(goingToCheckPosition);
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        AttackObjectScript.OnAttackUsedEvent -= OnAttackUsed;
        BotStealthAttackKeyInteractableScript.OnPlayerStealthAttackingEvent -= OnPlayerUseStealthAttack;
    }

    protected override void CombatAI()
    {
        if (IsHostileTargetNull() == false)
        {
            if (HostileTarget.IsActive() == false)
            {
                ForceReturnToBaseAction();
                return;
            }
        }

        StartFleeing(Position());
    }
}

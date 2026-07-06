using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// DEPRECATED
public class DarkOneScript : BotScript
{
    public static List<DarkOneScript> DarkOneScripts = new();
    public static List<EntityRelationship> DarkOneHostiles = new();

    private LivingBotScript _hostBotScript;
    public LivingBotScript HostBotScript
    {
        get => _hostBotScript;
        set => _hostBotScript = value;
    }

    protected override void OnEnable()
    {
        DarkOneScripts.Add(this);
        DarkOneHostiles.Add(new BotRelationship(this, ViewTowards.AttackOnSight));
    }

    protected override void OnDisable()
    {
        DarkOneScripts.Remove(this);

        for (int i = DarkOneHostiles.Count - 1; i >= 0; i--)
        {
            if (DarkOneHostiles[i].HumanoidScript == this)
            {
                DarkOneHostiles.RemoveAt(i);
            }
        }
    }

    //

    public void ConfigureDarkOnesHostiles()
    {
        List<BotRelationship> possibleHostiles = new List<BotRelationship>();

        foreach (BotScript botScript in MainScript.Instance.BotScripts)
        {
            if (botScript is LivingBotScript livingBotScript)
            {
                if (livingBotScript.IsUsingCarbomorphine && (botScript != _hostBotScript))
                {
                    possibleHostiles.Add(new BotRelationship(botScript, ViewTowards.AttackOnSight));
                }
            }
        }

        // PlayerRelationship = new BotRelationship(PlayerScript.Instance, ViewTowards.AttackOnSight);

        this.BotRelationships.Clear();
        this.BotRelationships.AddRange(possibleHostiles);
    }

    protected override void CombatAI()
    {
        SetMovementTowards(HostileTarget.Position());
    }

    protected override void TryUpdateSpeed()
    {
        if (_state == State.MovingBasedOnPlayer)
        {
            return;
        }

        if (MovementType == MovementType.Medium)
        {
            _speed = 2f;
        }
        else
        {
            _speed = 3f;
        }
    }

    public override void Die(bool lethal = false, HumanoidScript attackerScript = null)
    {
        _hostBotScript.LeavePossessed();

        SetState(State.Dead);

        MainScript.Instance.DarkOneDied(this);

        ForceChangeAnimationName("Bot_Dies", 0.6f);
        Destroy(gameObject, 0.5f);
    }

    private void DamageHostileIfTooClose()
    {
        if (IsHostileTargetNull())
        {
            return;
        }

        //Throw if too close
        HumanoidScript hostileScript = HostileTarget.HumanoidScript;

        float distanceToTarget = Vector2.Distance(Transform.position, HostileTarget.Position());

        if (distanceToTarget < 0.5f)
        {
            hostileScript.Die();
        }
    }

    private List<MovementDirection> ReturnProhibitedMovementDirections()
    {
        List<MovementDirection> prohibitedMovementDirections = new List<MovementDirection>();

        foreach (LightScript lightScript in CurrentNeighboringLightScripts)
        {
            if (lightScript.IsWorking)
            {
                if (lightScript.transform.position.x > Position().x)
                {
                    prohibitedMovementDirections.Add(MovementDirection.Right);
                }
                else
                {
                    prohibitedMovementDirections.Add(MovementDirection.Left);
                }
            }
        }

        return prohibitedMovementDirections;
    }

    public override void SetMovementTowards(Vector2 targetPosition)
    {
        base.SetMovementTowards(targetPosition);

        foreach (MovementDirection prohibitedMovementDirection in ReturnProhibitedMovementDirections())
        {
            if (Movement.Contains(prohibitedMovementDirection))
            {
                Movement = new Movement(MovementDirection.None);
                return;
            }
        }
    }

    protected override void UpdateIsInsideLight()
    {
        base.UpdateIsInsideLight();

        if (IsInsideLight == IsInsideLight.Yes)
        {
            Die();
        }
    }

    protected override void Update()
    {
        base.Update();

        DamageHostileIfTooClose();

        HostBotScript.transform.position = Transform.position;
        HostBotScript.SetIsFlipped(IsFlipped);
    }
}

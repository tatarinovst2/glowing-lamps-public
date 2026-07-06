using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class ThrownObjectScript : MonoBehaviour, IHavingAttacker
{
    [SerializeField]
    private bool _shatter = true;
    [SerializeField]
    private List<GameObject> _brokenObjects = new();
    [SerializeField]
    private bool _damageOnImpact = true;
    
    private HumanoidScript _attackerScript;

    private bool _isShattered; // To avoid multiple spawns when colliding with 2+ colliders at once

    private Collider2D _collider2D;
    private Rigidbody2D _rigidbody2D;

    private void Awake()
    {
        _collider2D = GetComponent<Collider2D>();
        _rigidbody2D = GetComponent<Rigidbody2D>();
    }

    public void SetAttackerScript(HumanoidScript attackerScript)
    {
        _attackerScript = attackerScript;
        UsefulFunctions.UpdateCollisionsForProjectile(gameObject, attackerScript, attackerScript);
    }

    private void Shatter()
    {
        if (_isShattered)
        {
            return;
        }

        _isShattered = true;

        if (_hitTarget)
        {
            MainScript.Instance.MakeSound(transform.position,
                new Vector2(5f, 4f), 40f,
                shouldNormalizeToLines: true,
                perpetratorScript: _attackerScript,
                disturbanceReason: DisturbanceReason.BrokenObject,
                alertNeutralBots: true);
        }
        else
        {
            MainScript.Instance.MakeSound(transform.position,
                new Vector2(8f, 5f), 80f,
                shouldNormalizeToLines: true,
                perpetratorScript: _attackerScript,
                disturbanceReason: DisturbanceReason.BrokenObject,
                alertNeutralBots: true);
        }

        GameObject brokenObject = _brokenObjects[Random.Range(0, _brokenObjects.Count)];
        GameObject brokenGameObject = Instantiate(brokenObject);
        brokenGameObject.transform.position = transform.position;

        Destroy(gameObject);
    }

    private bool _collided;
    private bool _hitTarget;

    private void DamageOnImpact(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Player") ||
            collision.gameObject.layer == LayerMask.NameToLayer("Characters"))
        {
            HumanoidScript collisionHumanoidScript = collision.gameObject.GetComponent<HumanoidScript>();

            if (collisionHumanoidScript == _attackerScript)
            {
                return;
            }

            _hitTarget = true;

            if (transform.position.y - collisionHumanoidScript.Position().y > 0.2f)
            {
                collisionHumanoidScript.GetHit(999f, _attackerScript); // Headshot
            }
            else
            {
                if (collisionHumanoidScript.humanoidType == HumanoidType.Bot)
                {
                    BotScript botScript = (BotScript)collisionHumanoidScript;

                    if (botScript.State is State.Standing or State.Walking)
                    {
                        botScript.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(),
                            timeForExecution: 1f, isProtected: false));
                    }
                }

                if (transform.position.y - collisionHumanoidScript.Position().y > 0f)
                {
                    collisionHumanoidScript.GetHit(2f, _attackerScript);
                }
                else
                {
                    collisionHumanoidScript.GetHit(1f, _attackerScript);
                }
            }
        }
        else if (collision.gameObject.layer == LayerMask.NameToLayer("CCTV"))
        {
            ClosedCurcuitCameraScript closedCurcuitCameraScript = collision.gameObject.GetComponent<ClosedCurcuitCameraScript>();

            closedCurcuitCameraScript.Break();
        }

        _collided = true;
    }

    protected virtual void OnCollisionEnter2D(Collision2D collision)
    {
        if (_damageOnImpact)
        {
            DamageOnImpact(collision);
        }

        if (_shatter)
        {
            Shatter();
        }
    }

    protected virtual void Update()
    {
        if (_collided && _rigidbody2D.velocity.magnitude < 0.01f)
        {
            _collider2D.enabled = false;
            _rigidbody2D.simulated = false;
            gameObject.isStatic = true;
        }
    }
}
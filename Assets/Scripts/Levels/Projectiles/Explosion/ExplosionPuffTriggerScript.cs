using System;
using System.Collections;
using Kit.Camera;
using UnityEngine;
using UnityEngine.Serialization;

public class ExplosionPuffTriggerScript : MonoBehaviour
{
    [SerializeField]
    private float _timeUntilColliderActivity = 0.2f;
    [SerializeField]
    private float _timeForColliderToBeActive = 0.5f;

    private Collider2D _collider2D;

    private void Awake()
    {
        _collider2D = GetComponent<Collider2D>();

        if (_collider2D == null)
        {
            Debug.LogError("ExplosionPuffTriggerScript requires a Collider2D component.");
            return;
        }

        _collider2D.enabled = false;

        StartCoroutine(AwakeCoroutine());
    }

    private IEnumerator AwakeCoroutine()
    {
        // yield return new WaitForSeconds(1f / 60f);
        Instantiate(SparkSystem.Instance.BigSparkPrefab, transform.position, Quaternion.identity);

        if (ExplosionPuffScript.ActiveExplosionPuffCount > 5)
        {
            int chance = UnityEngine.Random.Range(0, 100 + ExplosionPuffScript.ActiveExplosionPuffCount * 10);

            if (chance < 33)
            {
                CameraScript.Main.TriggerScreenShake(0.2f, 0.3f);
            }
        }
        else
        {
            CameraScript.Main.TriggerScreenShake(0.2f, 0.3f);
        }

        yield return new WaitForSeconds(_timeUntilColliderActivity);

        _collider2D.enabled = true;
        SmashTeleporters();

        yield return new WaitForSeconds(_timeForColliderToBeActive);

        _collider2D.enabled = false;
    }

    private void SmashTeleporters()
    {
        foreach (TeleporterScript teleporterScript in TeleporterScript.ActiveTeleporterScripts)
        {
            if (Vector2.Distance(teleporterScript.transform.position, transform.position) > 1f) // TODO: Replace with collider?
            {
                continue;
            }

            if (teleporterScript.TeleporterState is TeleporterState.Unlocked or TeleporterState.Locked or TeleporterState.Blocked) // TODO: When prohibited?
            {
                teleporterScript.Smash();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent<HumanoidScript>(out var humanoidScript))
        {
            if (humanoidScript.State is not State.Dead and not State.Inactive and not State.Unconscious)
            {
                if (humanoidScript is PlayerScript && ArtifactSystem.Instance.IsArtifactEquipped(ArtifactNames.AsbestosJacket))
                {
                    return;
                }

                humanoidScript.GetHit(999f, null); // TODO: Think about what to do about attacker
            }
        }
        else if (collision.gameObject.layer == LayerMask.NameToLayer("Explosives"))
        {
            ExplosionScript explosionScript = collision.gameObject.GetComponent<ExplosionScript>();

            explosionScript.Explode();
            Destroy(collision.gameObject);
        }
        else if (collision.gameObject.TryGetComponent<CarScript>(out CarScript carScript))
        {
            carScript.OnHitExplosionPuff();
        }
        else if (collision.gameObject.TryGetComponent<SafeScript>(out SafeScript safeScript))
        {
            safeScript.OnHitExplosionPuff();
        }
        else if (collision.gameObject.TryGetComponent<DoorScript>(out DoorScript doorScript))
        {
            if (collision.gameObject.transform.position.x < transform.position.x)
            {
                doorScript.Smash(DoorState.OpenedLeft);
            }
            else
            {
                doorScript.Smash(DoorState.OpenedRight);
            }
        }
        else if (collision.gameObject.TryGetComponent<StandaloneCodeLockScript>(out StandaloneCodeLockScript standaloneCodeLockScript))
        {
            standaloneCodeLockScript.OnHitExplosionPuff();
        }
        else if (collision.gameObject.TryGetComponent<IDamageable>(out IDamageable damageable)) // Everything other than humanoids
        {
            damageable.GetHit(999f, null); // TODO: Think about what to do about attacker
        }
        else if (collision.gameObject.TryGetComponent<TriggerExplosiveDamageScript>(out TriggerExplosiveDamageScript triggerExplosiveDamageScript))
        {
            triggerExplosiveDamageScript.OnHitExplosionPuff(null); // TODO: Think about what to do about attacker
        }
    }
}

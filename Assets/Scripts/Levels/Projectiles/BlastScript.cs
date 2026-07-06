using UnityEngine;

public class BlastScript : ShotScript
{
    protected override void OnCollision(Collision2D collision)
    {
        base.OnCollision(collision);

        if (collision.gameObject.layer  == LayerMask.NameToLayer("Player"))
        {
            PlayerScript playerScript = collision.gameObject.GetComponent<PlayerScript>();

            if (playerScript == AttackerScript)
            {
                return;
            }

            if (EnhancerSystem.Instance != null)
            {
                if (EnhancerSystem.Instance.ActiveEnhancer != null && EnhancerSystem.Instance.ActiveEnhancer is Jupiter)
                {
                    playerScript.GetHit(5f, AttackerScript);
                    return;
                }
            }

            playerScript.Die(false, attackerScript: AttackerScript);
        }
        else if (collision.gameObject.layer == LayerMask.NameToLayer("Characters") ||
                 collision.gameObject.layer == LayerMask.NameToLayer("DarkOnes"))
        {
            HumanoidScript collisionHumanoidScript = collision.gameObject.GetComponent<HumanoidScript>();

            if (collisionHumanoidScript == AttackerScript)
            {
                return;
            }

            if (collisionHumanoidScript is DarkOneScript)
            {
                ((DarkOneScript)collisionHumanoidScript).Die(true); // TODO: I forgot what should be here - check
            }
            else
            {
                //((BotScript)collisionHumanoidScript).SetState(State.Stunned);
                ((BotScript)collisionHumanoidScript).SetIsStunned(true, 5f);
            }
        }
        else if (collision.gameObject.layer == LayerMask.NameToLayer("Explosives"))
        {
            ExplosionScript explosionScript = collision.gameObject.GetComponent<ExplosionScript>();

            explosionScript.Explode();
            Destroy(collision.gameObject);
        }
        else if (collision.gameObject.TryGetComponent<IDamageable>(out IDamageable damageable)) // Everything other than humanoids
        {
            damageable.GetHit(999f, null); // TODO: Think about what to do about attacker
        }
    }
}

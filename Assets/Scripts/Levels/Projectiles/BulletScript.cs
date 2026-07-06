using UnityEngine;

public class BulletScript : ShotScript
{
    protected override void OnCollision(Collision2D collision)
    {
        base.OnCollision(collision);

        if (collision.gameObject.layer  == LayerMask.NameToLayer("Player") ||
            collision.gameObject.layer == LayerMask.NameToLayer("Characters"))
        {
            HumanoidScript collisionHumanoidScript = collision.gameObject.GetComponent<HumanoidScript>();

            if (collisionHumanoidScript == AttackerScript)
            {
                return;
            }

            collisionHumanoidScript.GetShot(this, AttackerScript, lethal: true);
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

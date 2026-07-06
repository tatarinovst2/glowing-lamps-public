using UnityEngine;

public class SleepDartScript : ShotScript
{
    [SerializeField]
    private GameObject _sleepDartAdder;
    [SerializeField]
    private GameObject _staticSleepDartAdder;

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

            GameObject sleepDartAdder =
                Instantiate(_sleepDartAdder, transform.position, transform.rotation);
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
                // ((DarkOneScript)collisionHumanoidScript).Die(true); // Nothing?
            }
            else
            {
                collisionHumanoidScript.GetHit(999f, AttackerScript);
            }

            GameObject sleepDartAdder =
                Instantiate(_sleepDartAdder, transform.position, transform.rotation);
        }
        else
        {
            GameObject staticSleepDartAdder =
                Instantiate(_staticSleepDartAdder, transform.position, transform.rotation);
        }
    }
}

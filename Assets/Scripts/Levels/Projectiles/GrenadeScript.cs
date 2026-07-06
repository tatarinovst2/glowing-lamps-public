using UnityEngine;

[RequireComponent(typeof(ExplosionScript))]
public class GrenadeScript : MonoBehaviour, IHavingAttacker
{
    [Header("Explosion")]
    [SerializeField]
    private bool _explodeOnImpact;
    [SerializeField]
    private bool _explodeAfterTime;
    [SerializeField]
    private float _explosionDelay = 2f;
    [SerializeField]
    private AudioSource _bounceSound;

    private float _timeSinceSpawn;
    private ExplosionScript _explosionScript;

    private HumanoidScript _attackerScript;
    public HumanoidScript AttackerScript => _attackerScript;

    private void Awake()
    {
        _explosionScript = GetComponent<ExplosionScript>();
    }

    public void SetAttackerScript(HumanoidScript attackerScript)
    {
        _attackerScript = attackerScript;
        UsefulFunctions.UpdateCollisionsForProjectile(gameObject, attackerScript, attackerScript);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (_explodeOnImpact)
        {
            _explosionScript.Explode();
            Destroy(gameObject);
        }

        if (_bounceSound != null)
        {
            _bounceSound.gameObject.SetActive(true);
        }
    }

    private void Update()
    {
        _timeSinceSpawn += Time.deltaTime;

        if (_explodeAfterTime && _timeSinceSpawn > _explosionDelay)
        {
            _explosionScript.Explode();
            Destroy(gameObject);
        }
    }
}

using UnityEngine;

public class FallDamageScript : MonoBehaviour
{
    [SerializeField]
    private float _dangerousFallSpeed = 10f;
    [SerializeField]
    private float _damagePerDangerousSpeed = 1f;

    private float _previousYRigidBodyVelocity;
    private Rigidbody2D _rigidBody2D;

    private IDamageable _damageable;

    private void Awake()
    {
        _rigidBody2D = GetComponent<Rigidbody2D>();
        _damageable = GetComponent<IDamageable>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if we are hitting the ground
        if (collision.contacts.Length > 0 && collision.contacts[0].normal.y > 0.5f)
        {
            // Calculate the fall speed
            float fallSpeed = Mathf.Abs(_previousYRigidBodyVelocity);

            if (fallSpeed > _dangerousFallSpeed)
            {
                float damage = (fallSpeed - _dangerousFallSpeed) * _damagePerDangerousSpeed;
                _damageable.GetHit(damage, null, lethal: true);
            }
        }
    }

    private void FixedUpdate()
    {
        _previousYRigidBodyVelocity = _rigidBody2D.velocity.y;
    }
}

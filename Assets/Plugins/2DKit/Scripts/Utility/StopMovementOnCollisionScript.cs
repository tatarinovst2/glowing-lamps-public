using UnityEngine;

namespace Kit.Utility
{
    [RequireComponent(typeof(Collider2D))]
    [RequireComponent(typeof(Rigidbody2D))]
    public class StopMovementOnCollisionScript : MonoBehaviour
    {
        private Rigidbody2D _rigidbody;
        private Collider2D _collider;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            _collider = GetComponent<Collider2D>();
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            _rigidbody.velocity = new Vector2(0f, _rigidbody.velocity.y);
            _rigidbody.angularVelocity = 0f;
        }
    }
}

using UnityEngine;

namespace Kit.Utility
{
    public class VelocityOnStartScript : MonoBehaviour
    {
        [SerializeField] private float _velocity = 3f;
        [SerializeField] private float _velocityRandomness = 1f;
        [SerializeField] private Vector2 _direction = Vector2.up;
        [SerializeField] private float _directionRandomnessInDegrees = 0f;

        private void Start()
        {
            Vector2 randomDirection = _direction;

            if (_directionRandomnessInDegrees > 0f)
            {
                float angle = Random.Range(-_directionRandomnessInDegrees, _directionRandomnessInDegrees);
                randomDirection = Quaternion.Euler(0, 0, angle) * _direction;
            }

            Rigidbody2D rigidBody = GetComponent<Rigidbody2D>();

            if (rigidBody != null)
            {
                rigidBody.velocity = randomDirection.normalized *
                                     (_velocity + Random.Range(-_velocityRandomness, _velocityRandomness));
            }
        }
    }
}

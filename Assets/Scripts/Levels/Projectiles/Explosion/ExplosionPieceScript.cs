using UnityEngine;

public class ExplosionPieceScript : MonoBehaviour
{
    [SerializeField]
    private Vector2 _initialVelocity;
    [SerializeField]
    private float _rotationSpeed;

    private Rigidbody2D _rigidbody2D;

    private void Start()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();

        _rigidbody2D.velocity = _initialVelocity;
        _rigidbody2D.angularVelocity = _rotationSpeed;
    }
}

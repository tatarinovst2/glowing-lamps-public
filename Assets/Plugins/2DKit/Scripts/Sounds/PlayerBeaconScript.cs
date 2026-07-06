using UnityEngine;

namespace Kit.Sounds
{
    [DefaultExecutionOrder(-500)]
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerBeaconScript : MonoBehaviour
    {
        private static PlayerBeaconScript _instance;
        public static PlayerBeaconScript Instance => _instance;

        private Transform _transform;
        public Transform Transform => _transform;

        private Rigidbody2D _rigidbody2D;
        public Rigidbody2D Rigidbody2D => _rigidbody2D;

        private void Awake()
        {
            _instance = this;
            _transform = transform;
            _rigidbody2D = GetComponent<Rigidbody2D>();
        }

        private void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }
    }
}

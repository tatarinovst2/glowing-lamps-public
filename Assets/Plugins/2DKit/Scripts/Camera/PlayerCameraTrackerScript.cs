using UnityEngine;

namespace Kit.Camera
{
    public class PlayerCameraTrackerScript : MonoBehaviour
    {
        private static PlayerCameraTrackerScript _instance;
        public static PlayerCameraTrackerScript Instance => _instance;

        private Transform _transform;
        public Transform Transform => _transform;

        [SerializeField]
        private Rigidbody2D _rigidbody2D;
        public Rigidbody2D Rigidbody2D => _rigidbody2D;

        private void Awake()
        {
            _transform = transform;
            _instance = this;
        }

        private void OnDestroy()
        {
            _instance = null;
        }
    }
}

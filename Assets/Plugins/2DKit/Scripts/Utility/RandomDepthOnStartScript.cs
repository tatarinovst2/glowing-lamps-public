using UnityEngine;

namespace Kit.Utility
{
    public class RandomDepthOnStartScript : MonoBehaviour
    {
        [SerializeField]
        private Vector2 _depthRange = new(-1f, 1f);

        private void Start()
        {
            float randomDepth = Random.Range(_depthRange.x, _depthRange.y);
            transform.position = new Vector3(transform.position.x, transform.position.y, randomDepth);
        }
    }
}

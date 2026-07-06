using UnityEngine;

namespace Kit.Utility
{
    public class RandomRotationOnStartScript : MonoBehaviour
    {
        [SerializeField]
        private float _angleStep = 90f;
        [SerializeField]
        private float _randomnessInDegrees;
        [SerializeField]
        private Vector2 _angleRange = new Vector2(0f, 360f);

        private void Start()
        {
            float randomAngle = Random.Range(_angleRange.x, _angleRange.y);

            if (_randomnessInDegrees > 0f)
            {
                randomAngle += Random.Range(-_randomnessInDegrees, _randomnessInDegrees);
            }

            float snappedAngle = Mathf.Round(randomAngle / _angleStep) * _angleStep;
            transform.rotation = Quaternion.Euler(0f, 0f, snappedAngle);
        }
    }
}

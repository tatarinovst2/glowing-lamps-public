using UnityEngine;

namespace Kit.Utility
{
    internal enum SpawnType
    {
        Fixed,
        RandomCircle,
        RandomLine
    }

    public class SpawnerScript : MonoBehaviour
    {
        [SerializeField]
        private GameObject[] _spawnPrefabs;
        [SerializeField]
        private float _spawnInterval = 10f;
        [SerializeField]
        private SpawnType _spawnType = SpawnType.Fixed;
        [SerializeField]
        private float _spawnRadius = 1f;
        [SerializeField]
        private bool _snapToGrid;
        [SerializeField]
        private float _gridStep = 1f / 30f;

        private float _timeUntilNextSpawn;

        private float _spawnIntervalMultiplier = 1f;

        public void SetSpawnIntervalMultiplier(float newIntervalMultiplier)
        {
            _spawnIntervalMultiplier = newIntervalMultiplier;
        }

        private void Start()
        {
            _timeUntilNextSpawn = Random.Range(0f, _spawnInterval * _spawnIntervalMultiplier);
        }

        private void Update()
        {
            _timeUntilNextSpawn -= Time.deltaTime;

            if (_timeUntilNextSpawn <= 0f)
            {
                _timeUntilNextSpawn = _spawnInterval * _spawnIntervalMultiplier;
                Spawn();
            }
        }

        private void Spawn()
        {
            int randomIndex = Random.Range(0, _spawnPrefabs.Length);

            Vector3 spawnPosition = transform.position;

            if (_spawnType == SpawnType.RandomCircle)
            {
                spawnPosition += Random.insideUnitSphere * _spawnRadius;
            }
            else if (_spawnType == SpawnType.RandomLine)
            {
                float distance = Random.Range(-_spawnRadius, _spawnRadius);
                spawnPosition += new Vector3(distance, 0f, 0f);
            }

            if (_snapToGrid)
            {
                spawnPosition.x = Mathf.Round(spawnPosition.x / _gridStep) * _gridStep;
                spawnPosition.y = Mathf.Round(spawnPosition.y / _gridStep) * _gridStep;
                spawnPosition.z = Mathf.Round(spawnPosition.z / _gridStep) * _gridStep;
            }

            Instantiate(_spawnPrefabs[randomIndex], spawnPosition, Quaternion.identity);
        }
    }
}

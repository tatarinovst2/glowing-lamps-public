using UnityEngine;

public class UISpawnerScript : MonoBehaviour
{
    [SerializeField] private GameObject[] _spawnPrefabs;
    [SerializeField] private float _spawnInterval = 10f;

    [SerializeField] private bool _spawnLocationIsRandom = false;
    [SerializeField] private RectTransform _spawnArea; // Use a RectTransform as the spawn area within the canvas

    private float _timeUntilNextSpawn;

    private void Start()
    {
        _timeUntilNextSpawn = Random.Range(0f, _spawnInterval);
    }

    private void Update()
    {
        _timeUntilNextSpawn -= Time.deltaTime;

        if (_timeUntilNextSpawn <= 0f)
        {
            _timeUntilNextSpawn = _spawnInterval;
            Spawn();
        }
    }

    private void Spawn()
    {
        int randomIndex = Random.Range(0, _spawnPrefabs.Length);

        Vector2 spawnPosition = Vector2.zero;

        if (_spawnLocationIsRandom && _spawnArea != null)
        {
            spawnPosition.x = Random.Range(-_spawnArea.sizeDelta.x / 2, _spawnArea.sizeDelta.x / 2);
            spawnPosition.y = Random.Range(-_spawnArea.sizeDelta.y / 2, _spawnArea.sizeDelta.y / 2);
        }

        GameObject spawnedObject = Instantiate(_spawnPrefabs[randomIndex], _spawnArea.transform, false);

        spawnedObject.GetComponent<RectTransform>().anchoredPosition = spawnPosition;
    }
}

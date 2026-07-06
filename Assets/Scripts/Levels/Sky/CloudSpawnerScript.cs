using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class CloudSpawnerScript : MonoBehaviour
{
    [Header("Main variables")]
    [SerializeField]
    private float _spawnXPosition = 10f;
    [SerializeField]
    private float _destructionXPosition = -10f;
    
    [Space(10f)]
    [SerializeField]
    private float _minSpeed = -0.25f;
    [SerializeField]
    private float _maxSpeed = -0.1f;
    
    [Space(10f)]
    [SerializeField]
    private float _minTimeout = 1.25f;
    [SerializeField]
    private float _maxTimeout = 3f;
    
    [Space(10f)]
    [SerializeField]
    private float _maxSpawnYPosition = 3f;
    [SerializeField]
    private float _minSpawnYPosition = -1f;
    
    [Space(10f)]
    [SerializeField]
    private bool _useCloudsColor = true;
    [SerializeField]
    private List<Color> _cloudColors = new();

    [Space(10f)]
    [SerializeField]
    private bool _overrideCloudsSpriteMaskInteraction;
    [SerializeField]
    private SpriteMaskInteraction _cloudsSpriteMaskInteraction = SpriteMaskInteraction.None;

    [Header("Links")]
    [SerializeField]
    private List<GameObject> _cloudPrefabs = new();

    private void Start()
    {
        float newXSpawnPosition = _spawnXPosition;

        while (ShouldContinueStartSpawning(newXSpawnPosition))
        {
            float cloudSpeed = Random.Range(_minSpeed, _maxSpeed);
            float timeout = Random.Range(_minTimeout, _maxTimeout);

            float step = timeout * cloudSpeed;

            newXSpawnPosition += step;

            SpawnCloud(newXSpawnPosition);
        }

        StartCoroutine(SpawnClouds());
    }

    private bool ShouldContinueStartSpawning(float newXSpawnPosition)
    {
        if (_destructionXPosition < 0f)
        {
            return newXSpawnPosition > _destructionXPosition;
        }
        
        return newXSpawnPosition < _destructionXPosition;
    }

    private void SpawnCloud(float spawnXPosition)
    {
        GameObject cloud = Instantiate<GameObject>(_cloudPrefabs[Random.Range(0, _cloudPrefabs.Count)], gameObject.transform, true);

        float yPosition = Random.Range(_minSpawnYPosition, _maxSpawnYPosition);
        Vector3 cloudPosition = new Vector3(spawnXPosition, yPosition, -1f - yPosition * 0.01f);

        cloud.transform.localPosition = cloudPosition;

        float cloudSpeed = Random.Range(_minSpeed, _maxSpeed);

        float destructionTimeout = Mathf.Abs((Mathf.Abs(spawnXPosition) + Mathf.Abs(_destructionXPosition)) / cloudSpeed);

        if ((spawnXPosition < 0f) == (_destructionXPosition < 0f))
        {
            destructionTimeout = Mathf.Abs((Mathf.Abs(spawnXPosition) - Mathf.Abs(_destructionXPosition)) / cloudSpeed);
        }

        CloudScript cloudScript = cloud.GetComponent<CloudScript>();

        if (cloudScript == null)
        {
            Debug.LogError("CloudScript not found on " + cloud.name);
            return;
        }

        if (_useCloudsColor)
        {
            cloudScript.Configure(cloudSpeed, destructionTimeout, _cloudColors[Random.Range(0, _cloudColors.Count)]);
        }
        else
        {
            cloudScript.Configure(cloudSpeed, destructionTimeout);
        }

        SpriteRenderer spriteRenderer = cloud.GetComponent<SpriteRenderer>();

        if (spriteRenderer == null)
        {
            Debug.LogError("SpriteRenderer not found on " + cloud.name);
            return;
        }

        if (_overrideCloudsSpriteMaskInteraction)
        {
            spriteRenderer.maskInteraction = _cloudsSpriteMaskInteraction;
        }
    }

    private IEnumerator SpawnClouds()
    {
        while (true)
        {
            SpawnCloud(_spawnXPosition);

            yield return new WaitForSeconds(Random.Range(_minTimeout, _maxTimeout));
        }
    }
}

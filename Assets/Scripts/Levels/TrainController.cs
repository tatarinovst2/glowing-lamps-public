using System;
using System.Collections;
using Kit.Camera;
using UnityEngine;

public class TrainController : MonoBehaviour
{
    private static TrainController _instance;
    public static TrainController Instance => _instance;

    [SerializeField] private GameObject _trainPrefab;
    [SerializeField] private float _spawnIntervalInMinutes = 5f;
    [SerializeField] private AudioClip _decelerateSound;
    [SerializeField] private AudioClip _accelerateSound;
    [SerializeField] private AudioClip _beforeDepartureSound;
    [SerializeField] private AudioClip _stationarySound;
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private Transform _stopPoint;
    [SerializeField] private Transform _endPoint;
    [SerializeField] private float _trainSpeed = 20f;
    [SerializeField] private float _deceleration = 0.5f;
    [SerializeField] private float _acceleration = 0.5f;
    [SerializeField] private float _stopDuration = 5f;

    private float _timeUntilNextSpawn;

    private void Awake()
    {
        _instance = this;
    }

    private void Start()
    {
        _spawnIntervalInMinutes *= 60f;
        _timeUntilNextSpawn = _spawnIntervalInMinutes / 2f;
    }

    private void OnDestroy()
    {
        _instance = null;
    }

    private void Update()
    {
        _timeUntilNextSpawn -= Time.deltaTime;

        if (_timeUntilNextSpawn <= 0f)
        {
            _timeUntilNextSpawn = _spawnIntervalInMinutes;
            StartCoroutine(SpawnAndMoveTrain());
        }

        // MOVE BEHIND BACKGROUND SO IT IS NOT SEEN IN SIDE VIEW

        if (CameraScript.Main.transform.position.x > 200f)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, 60f);
        }
        else
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, 30f);
        }
    }

    private IEnumerator SpawnAndMoveTrain()
    {
        GameObject train = Instantiate(_trainPrefab, _spawnPoint.position, Quaternion.identity);
        train.transform.parent = transform;

        AudioSource audioSource = train.GetComponent<AudioSource>();
        audioSource.clip = _decelerateSound;
        audioSource.Play();

        // Calculate when to start decelerating
        float decelerationDistance = Mathf.Pow(_trainSpeed, 2) / (2 * _deceleration);
        bool isDecelerating = false;

        while (Vector3.Distance(train.transform.localPosition, _stopPoint.localPosition) > 0.1f)
        {
            float distanceToStopPoint = Vector3.Distance(train.transform.localPosition, _stopPoint.localPosition);

            if (!isDecelerating && distanceToStopPoint <= decelerationDistance)
            {
                isDecelerating = true;
            }

            if (isDecelerating)
            {
                _trainSpeed = Mathf.Max(_trainSpeed - _deceleration * Time.deltaTime, 0);
                _trainSpeed = Mathf.Max(_trainSpeed, 0.5f); // Prevent the train from stopping completely before reaching the stop point
            }

            train.transform.localPosition = Vector3.MoveTowards(train.transform.localPosition, _stopPoint.localPosition, _trainSpeed * Time.deltaTime);

            yield return null;
        }

        // Train has reached the stop point
        _trainSpeed = 0;
        audioSource.clip = _stationarySound;
        audioSource.loop = true;
        audioSource.Play();

        // Calculate the moment when _beforeDepartureSound should start playing by removing the time it takes to play it
        float timeToPlayBeforeDepartureSound = _stopDuration - _beforeDepartureSound.length;
        yield return new WaitForSeconds(timeToPlayBeforeDepartureSound);

        audioSource.clip = _beforeDepartureSound;
        audioSource.loop = false;
        audioSource.Play();

        // Train leaves the station
        yield return new WaitForSeconds(_beforeDepartureSound.length - 0.5f);

        audioSource.clip = _accelerateSound;
        audioSource.Play();
        while (Vector3.Distance(train.transform.localPosition, _endPoint.localPosition) > 0.1f)
        {
            // Here you may want to accelerate the train again or keep it at a constant speed
            // For constant speed, just remove the acceleration code
            _trainSpeed = Mathf.Min(_trainSpeed + _acceleration * Time.deltaTime, 20f); // Assuming 20f is the desired speed after leaving
            train.transform.localPosition = Vector3.MoveTowards(train.transform.localPosition, _endPoint.localPosition, _trainSpeed * Time.deltaTime);
            yield return null;
        }

        Destroy(train);
    }
}

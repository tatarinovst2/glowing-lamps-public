using System;
using System.Collections;
using System.Collections.Generic;
using Kit.Saving;
using UnityEngine;
using UnityEngine.Serialization;

public enum HumanoidInCarState
{
    Hidden,
    Driver,
    Passenger
}

[System.Serializable]
public class HumanoidInCar
{
    [SerializeField]
    private HumanoidScript _humanoidScript;
    public HumanoidScript HumanoidScript => _humanoidScript;
    [SerializeField]
    private HumanoidInCarState _humanoidInCarState;
    public HumanoidInCarState HumanoidInCarState => _humanoidInCarState;
    [SerializeField]
    private Vector2 _relativePosition;
    public Vector2 RelativePosition => _relativePosition;

    public void SetState(HumanoidInCarState state)
    {
        _humanoidInCarState = state;
    }

    public HumanoidInCar(HumanoidScript humanoidScript, HumanoidInCarState humanoidInCarState,
        Vector2 relativePosition)
    {
        _humanoidScript = humanoidScript;
        _humanoidInCarState = humanoidInCarState;
        _relativePosition = relativePosition;
    }
}

[Serializable]
internal class CarDoor
{
    [SerializeField]
    private Animator _doorAnimator;
    public Animator DoorAnimator => _doorAnimator;
    [SerializeField]
    private AudioSource _doorAudioSource;
    public AudioSource DoorAudioSource => _doorAudioSource;
}

public class CarScript : MonoBehaviour, ISaveable
{
    [SerializeField]
    private int _carTag = 100;
    public int CarTag => _carTag;
    [SerializeField]
    private List<GameObject> _wheels = new();
    [SerializeField]
    private List<CarDoor> _carDoors = new();
    [SerializeField]
    private GameObject _carBody;
    [SerializeField]
    private GameObject _onTransmission;
    public GameObject OnTransmission => _onTransmission;
    [SerializeField]
    private GameObject _explodedCarBody;
    private Animator _explodedCarBodyAnimator;
    [SerializeField]
    private GameObject _explosionEffects;
    [SerializeField]
    private Sprite _explodedWheelSprite;
    [SerializeField]
    private float _carBodyWobblePer50Kmh = 0.02f;
    [SerializeField]
    private AudioSource _ignitionAudioSource;
    [SerializeField]
    private AudioSource _idleEngineAudioSource;
    [SerializeField]
    private AudioSource _acceleratingEngineAudioSource;
    [SerializeField]
    private AudioSource _tiresOnGravelAudioSource;
    [SerializeField]
    private float _wheelRadius = 0.2f;
    [SerializeField]
    private bool _isEngineOn;
    [SerializeField]
    private GameObject _smokeFromExhaust;
    [SerializeField]
    private float _explosionDelay = 0.5f;
    [SerializeField]
    private CarAlarmScript _carAlarmScript;
    public CarAlarmScript CarAlarmScript => _carAlarmScript;

    private float _currentSpeed;
    private Vector2 _targetPosition;
    private float _maxSpeed;
    private float _speedChangeIntensity;
    private bool _moving;

    private float _clampSpeed = 50f / 3.6f; // 50 km/h in m/s

    private float _carBodyWobbleTimer = 0f;
    private Vector3 _carBodyDefaultLocalPosition;

    private List<HumanoidInCar> _humanoidsInCar = new();

    private bool _willExplode;
    private bool _exploded;
    public bool Exploded => _exploded;

    public delegate void OnCarExplodedDelegate(CarScript carScript);
    public static event OnCarExplodedDelegate OnCarExplodedEvent;

    private void Start()
    {
        if (_explodedCarBody != null)
        {
            _explodedCarBodyAnimator = _explodedCarBody.GetComponent<Animator>();

            if (_explodedCarBodyAnimator == null)
            {
                Debug.LogError("Exploded car body does not have an Animator: " + gameObject.name);
            }
        }

        if (_exploded)
        {
            return;
        }

        if (_onTransmission != null)
        {
            _carBodyDefaultLocalPosition = _onTransmission.transform.localPosition;
        }

        if (_isEngineOn)
        {
            if (_idleEngineAudioSource != null)
            {
                _idleEngineAudioSource.Play();
            }

            if (_smokeFromExhaust != null)
            {
                _smokeFromExhaust.SetActive(true);
            }
        }
    }

    // Engine
    public void StartUp()
    {
        if (_isEngineOn)
        {
            Debug.LogWarning("Car engine is already on: " + gameObject.name);
            return;
        }

        _isEngineOn = true;

        if (_ignitionAudioSource != null)
        {
            _ignitionAudioSource.Play();
        }

        if (_idleEngineAudioSource != null)
        {
            _idleEngineAudioSource.Play();
        }

        if (_smokeFromExhaust != null)
        {
            _smokeFromExhaust.SetActive(true);
        }
    }

    public void ShutDown(bool force = false)
    {
        if (!_isEngineOn)
        {
            Debug.LogWarning("Car engine is already off: " + gameObject.name);
            return;
        }

        _isEngineOn = false;

        if (_idleEngineAudioSource != null)
        {
            _idleEngineAudioSource.Stop();
        }

        if (_acceleratingEngineAudioSource != null)
        {
            _acceleratingEngineAudioSource.Stop();
        }

        if (_ignitionAudioSource != null)
        {
            _ignitionAudioSource.Stop();
        }

        if (_smokeFromExhaust != null)
        {
            _smokeFromExhaust.SetActive(false);
        }

        _moving = false;
    }

    // Humanoids
    public void AddHumanoid(HumanoidScript humanoidScript, HumanoidInCarState state, Vector2 relativePosition)
    {
        if (humanoidScript == null)
        {
            Debug.LogError("Humanoid script is null for car: " + gameObject.name);
            return;
        }

        if (_humanoidsInCar.Exists(h => h.HumanoidScript == humanoidScript))
        {
            Debug.LogWarning("Humanoid already in car: " + humanoidScript.gameObject.name + " for car: " + gameObject.name);
            return;
        }

        HumanoidInCar humanoidInCar = new HumanoidInCar(humanoidScript, state, relativePosition);
        _humanoidsInCar.Add(humanoidInCar);

        humanoidScript.SetCarIsIn(this, humanoidInCar);
    }

    public void ChangeHumanoidState(HumanoidScript humanoidScript, HumanoidInCarState newState)
    {
        if (humanoidScript == null)
        {
            Debug.LogError("Humanoid script is null for car: " + gameObject.name);
            return;
        }

        HumanoidInCar humanoidInCar = _humanoidsInCar.Find(h => h.HumanoidScript == humanoidScript);

        if (humanoidInCar != null)
        {
            humanoidInCar.SetState(newState);
        }
        else
        {
            Debug.LogError("Humanoid not found in car: " + gameObject.name);
        }
    }

    public void RemoveHumanoid(HumanoidScript humanoidScript)
    {
        if (humanoidScript == null)
        {
            Debug.LogError("Humanoid script is null for car: " + gameObject.name);
            return;
        }

        HumanoidInCar humanoidInCar = _humanoidsInCar.Find(h => h.HumanoidScript == humanoidScript);

        if (humanoidInCar != null)
        {
            _humanoidsInCar.Remove(humanoidInCar);
        }
        else
        {
            Debug.LogError("Humanoid not found in car: " + gameObject.name);
        }

        humanoidScript.SetCarIsIn(null, null);
    }

    public HumanoidInCarState GetHumanoidInCarState(HumanoidScript humanoidScript)
    {
        if (humanoidScript == null)
        {
            Debug.LogError("Humanoid script is null for car: " + gameObject.name);
            return HumanoidInCarState.Hidden;
        }

        HumanoidInCar humanoidInCar = _humanoidsInCar.Find(h => h.HumanoidScript == humanoidScript);

        if (humanoidInCar != null)
        {
            return humanoidInCar.HumanoidInCarState;
        }
        else
        {
            Debug.LogError("Humanoid not found in car: " + gameObject.name);
            return HumanoidInCarState.Hidden;
        }
    }

    // Movement
    public void MoveTo(Vector2 targetPosition, float maxSpeed, float speedChangeIntensity)
    {
        if (_isEngineOn == false)
        {
            Debug.LogWarning("Cannot move car: " + gameObject.name + " because the engine is off.");
            return;
        }

        _targetPosition = targetPosition;
        _maxSpeed = maxSpeed;
        _speedChangeIntensity = speedChangeIntensity;
        _moving = true;
    }

    public void ConfigureAsMoving(float speed)
    {
        if (_idleEngineAudioSource != null)
        {
            _idleEngineAudioSource.Play();
        }

        if (_smokeFromExhaust != null)
        {
            _smokeFromExhaust.SetActive(true);
        }

        _isEngineOn = true;
        _currentSpeed = speed;
        _moving = true;
    }

    // Doors
    public void CycleDoors()
    {
        if (_exploded)
        {
            Debug.LogError("Cannot cycle doors on exploded car: " + gameObject.name);
            return;
        }

        foreach (CarDoor carDoor in _carDoors)
        {
            if (carDoor.DoorAnimator != null)
            {
                carDoor.DoorAnimator.Play("Close");
            }
            else
            {
                Debug.LogError("Door animator is null for car: " + gameObject.name);
            }

            if (carDoor.DoorAudioSource != null)
            {
                carDoor.DoorAudioSource.Play();
            }
            else
            {
                Debug.LogError("Door audio source is null for car: " + gameObject.name);
            }
        }
    }

    public void CycleDoor(int doorIndex)
    {
        if (_exploded)
        {
            Debug.LogError("Cannot cycle door on exploded car: " + gameObject.name);
            return;
        }

        if (doorIndex < 0 || doorIndex >= _carDoors.Count)
        {
            Debug.LogError("Door index out of range for car: " + gameObject.name);
            return;
        }

        if (_carDoors[doorIndex].DoorAnimator != null)
        {
            _carDoors[doorIndex].DoorAnimator.Play("Close");
        }
        else
        {
            Debug.LogError("Door animator is null for car: " + gameObject.name);
        }

        if (_carDoors[doorIndex].DoorAudioSource != null)
        {
            _carDoors[doorIndex].DoorAudioSource.Play();
        }
        else
        {
            Debug.LogError("Door audio source is null for car: " + gameObject.name);
        }
    }

    // Event methods
    private void OnDisable()
    {
        if (_onTransmission != null)
        {
            _onTransmission.transform.localPosition = _carBodyDefaultLocalPosition;
        }
    }

    public void OnHitExplosionPuff()
    {
        if (_willExplode)
        {
            return;
        }

        _willExplode = true;
        StartCoroutine(ExplodeCoroutine());
    }

    public void GetHit(float damage, HumanoidScript attackerScript, bool lethal = false)
    {
        if (_willExplode || _exploded)
        {
            return;
        }

        if (_carAlarmScript != null)
        {
            _carAlarmScript.OnGotHit();
        }
    }

    private IEnumerator ExplodeCoroutine()
    {
        yield return new WaitForSeconds(_explosionDelay);

        _exploded = true;
        ShutDown(force: true);

        if (_carBody == null)
        {
            Debug.LogError("Trying to explode car without a car body: " + gameObject.name);
        }

        if (_explodedCarBody == null)
        {
            Debug.LogError("Trying to explode car without an exploded car body: " + gameObject.name);
        }

        if (_explosionEffects == null)
        {
            Debug.LogWarning("Trying to explode car without explosion effects: " + gameObject.name);
        }

        _exploded = true;
        _carBody.SetActive(false);
        _explodedCarBody.SetActive(true);

        if (_moving)
        {
            _targetPosition = new Vector2(transform.position.x + _currentSpeed * 2f, transform.position.y); // TODO: Use a better formula?
        }

        if (_explosionEffects != null)
        {
            _explosionEffects.SetActive(true);
        }

        foreach (GameObject wheel in _wheels)
        {
            if (wheel != null)
            {
                SpriteRenderer wheelRenderer = wheel.GetComponent<SpriteRenderer>();

                if (wheelRenderer != null)
                {
                    wheelRenderer.sprite = _explodedWheelSprite;
                }
                else
                {
                    Debug.LogError("Wheel does not have a SpriteRenderer: " + wheel.name);
                }
            }
            else
            {
                Debug.LogError("Wheel GameObject is null for car: " + gameObject.name);
            }
        }

        OnCarExplodedEvent?.Invoke(this);
        yield return StartCoroutine(MoveWheelsToSides());
    }

    private IEnumerator MoveWheelsToSides()
    {
        float initialLateralSpeed = 3f;
        float friction = 1f;

        Dictionary<GameObject, float> wheelSpeeds = new Dictionary<GameObject, float>();
        foreach (GameObject wheel in _wheels)
        {
            if (wheel != null)
            {
                wheelSpeeds[wheel] = initialLateralSpeed;
            }
        }

        bool anyMoving = true;
        while (anyMoving)
        {
            anyMoving = false;
            foreach (GameObject wheel in _wheels)
            {
                if (wheel == null) continue;

                float currentSpeed = wheelSpeeds[wheel];
                if (currentSpeed > 0f)
                {
                    anyMoving = true;

                    Vector3 localPos = wheel.transform.localPosition;
                    // If the wheel is to the left of center, move further left; if to the right, move right.
                    float lateralDirection = localPos.x < 0 ? -1f : 1f;

                    float delta = currentSpeed * Time.deltaTime;
                    localPos.x += lateralDirection * delta;
                    wheel.transform.localPosition = localPos;

                    currentSpeed = Mathf.Max(0f, currentSpeed - friction * Time.deltaTime);
                    wheelSpeeds[wheel] = currentSpeed;
                }
            }

            yield return null;
        }
    }

    // Movement & Wheel Rotation

    private void Update()
    {
        // Wheel rotation
        UpdateWheelsRotation();

        if (_moving)
        {
            float distance = _targetPosition.x - transform.position.x;
            float direction = Mathf.Sign(distance);

            if (Mathf.Abs(distance) < 0.05f)
            {
                transform.position = new Vector3(_targetPosition.x, transform.position.y, transform.position.z);
                _currentSpeed = 0f;
                _moving = false;
            }
            else
            {
                float distanceAbs = Mathf.Abs(distance);
                float computedSpeed = Mathf.Sqrt(2f * _speedChangeIntensity * distanceAbs);
                float desiredSpeed = Mathf.Min(_maxSpeed, computedSpeed) * direction;

                _currentSpeed = Mathf.MoveTowards(_currentSpeed, desiredSpeed, _speedChangeIntensity * Time.deltaTime);

                float newX = transform.position.x + _currentSpeed * Time.deltaTime;
                transform.position = new Vector3(newX, transform.position.y, transform.position.z);

                if (_exploded)
                {
                    return; // Do not update sounds or wobble if the car is exploded
                }

                float absCurrentSpeed = Mathf.Abs(_currentSpeed);

                // Engine sound
                if (_acceleratingEngineAudioSource != null)
                {
                    if (absCurrentSpeed > 0.01f)
                    {
                        _acceleratingEngineAudioSource.volume = Mathf.Clamp(absCurrentSpeed / _clampSpeed, 0f, 1f);
                        if (!_acceleratingEngineAudioSource.isPlaying)
                        {
                            _acceleratingEngineAudioSource.Play();
                        }
                    }
                    else
                    {
                        _acceleratingEngineAudioSource.Stop();
                    }
                }

                // Tires sound
                if (_tiresOnGravelAudioSource != null)
                {
                    if (absCurrentSpeed > 0.01f)
                    {
                        _tiresOnGravelAudioSource.volume = Mathf.Clamp(absCurrentSpeed / _clampSpeed, 0f, 1f);
                        if (_tiresOnGravelAudioSource != null)
                        {
                            _tiresOnGravelAudioSource.gameObject.SetActive(true);
                        }
                    }
                    else
                    {
                        if (_tiresOnGravelAudioSource != null)
                        {
                            _tiresOnGravelAudioSource.gameObject.SetActive(false);
                        }
                    }
                }
            }
        }

        // Car wobble effect
        if (_onTransmission != null)
        {
            float speedKmh = Mathf.Abs(_currentSpeed) * 3.6f;
            float wobbleAmount = Mathf.Clamp01(speedKmh / 50f) * _carBodyWobblePer50Kmh;

            _carBodyWobbleTimer += Time.deltaTime * Mathf.Lerp(2f, 5f, wobbleAmount * 3f); // Faster wobble at higher speed
            float wobbleY = Mathf.Sin(_carBodyWobbleTimer) * wobbleAmount;

            Vector3 localPos = _carBodyDefaultLocalPosition;
            localPos.y += wobbleY;

            _onTransmission.transform.localPosition = localPos;
        }
    }

    private Dictionary<GameObject, Vector3> _wheelLastPositions = new();
    private Dictionary<GameObject, float> _wheelDistanceAccumulator = new();

    private void UpdateWheelsRotation()
    {
        float distanceThreshold = (2 * Mathf.PI * _wheelRadius) / 4f;

        foreach (GameObject wheel in _wheels)
        {
            if (wheel == null)
            {
                Debug.LogError("Wheel GameObject is null for car: " + gameObject.name);
                continue;
            }

            if (_moving == false)
            {
                _wheelLastPositions[wheel] = wheel.transform.position;
                _wheelDistanceAccumulator[wheel] = 0f;
                continue;
            }

            Vector3 currentWheelPos = wheel.transform.position;

            if (!_wheelLastPositions.ContainsKey(wheel))
            {
                _wheelLastPositions[wheel] = currentWheelPos;
                _wheelDistanceAccumulator[wheel] = 0f;
                continue;
            }

            float deltaX = currentWheelPos.x - _wheelLastPositions[wheel].x;

            _wheelDistanceAccumulator[wheel] += deltaX;

            while (Mathf.Abs(_wheelDistanceAccumulator[wheel]) >= distanceThreshold)
            {
                float sign = Mathf.Sign(_wheelDistanceAccumulator[wheel]);
                wheel.transform.Rotate(0f, 0f, 90f * sign);
                _wheelDistanceAccumulator[wheel] -= distanceThreshold * sign;
            }

            _wheelLastPositions[wheel] = currentWheelPos;
        }
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool("Car" + _carTag + "Exploded", _exploded, sceneSensitive: true);
    }

    public void Load()
    {
        _exploded = SaveSystem.SavePrefs.GetBool("Car" + _carTag + "Exploded", false, sceneSensitive: true);

        if (_exploded)
        {
            LoadExploded();
        }
    }

    private void LoadExploded()
    {
        if (_carBody == null)
        {
            Debug.LogError("Trying to explode car without a car body: " + gameObject.name);
        }

        if (_explodedCarBody == null)
        {
            Debug.LogError("Trying to explode car without an exploded car body: " + gameObject.name);
        }

        if (_explosionEffects == null)
        {
            Debug.LogWarning("Trying to explode car without explosion effects: " + gameObject.name);
        }

        _exploded = true;
        _carBody.SetActive(false);
        _explodedCarBody.SetActive(true);

        if (_explodedCarBodyAnimator != null)
        {
            _explodedCarBodyAnimator.Play("Car Explosion", 0, 1f);
            _explodedCarBodyAnimator.Update(0f);
        }

        foreach (GameObject wheel in _wheels)
        {
            if (wheel != null)
            {
                SpriteRenderer wheelRenderer = wheel.GetComponent<SpriteRenderer>();

                if (wheelRenderer != null)
                {
                    wheelRenderer.sprite = _explodedWheelSprite;
                }
                else
                {
                    Debug.LogError("Wheel does not have a SpriteRenderer: " + wheel.name);
                }
            }
            else
            {
                Debug.LogError("Wheel GameObject is null for car: " + gameObject.name);
            }
        }
    }
}

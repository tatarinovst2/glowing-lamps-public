using System;
using System.Collections.Generic;
using Kit.Controls;
using Kit.Interaction;
using Kit.Saving;
using UnityEngine;
using Random = UnityEngine.Random;

public enum GasStoveState
{
    Off,
    Leaking,
    Lit
}

public enum GasStoveBurner
{
    Left,
    Right
}

public class GasStoveScript : MonoBehaviour, ISaveable, IEasilyInteractable
{
    [SerializeField]
    private int _gasStoveTag;
    [SerializeField]
    private float _timeToStartSpawningGas = 20f;
    [SerializeField]
    private float _extraTimePerDistance = 1f;

    [SerializeField]
    private GasStoveState _leftGasStoveState = GasStoveState.Off;
    [SerializeField]
    private GasStoveState _rightGasStoveState = GasStoveState.Off;

    [SerializeField]
    private KitchenwareScript _leftBurnerKitchenwareScript;
    [SerializeField]
    private KitchenwareScript _rightBurnerKitchenwareScript;

    [SerializeField]
    private AudioSource _gasAudioSource;
    [SerializeField]
    private AudioSource _buttonAudioSource;
    [SerializeField]
    private AudioSource _gasIgnitionAudioSource;

    [SerializeField]
    private AudioClip _gasLeakingSound;
    [SerializeField]
    private AudioClip _gasBurningSound;

    [SerializeField]
    private GameObject _leftBurner;
    [SerializeField]
    private GameObject _rightBurner;
    [SerializeField]
    private GameObject _leftLeak;
    [SerializeField]
    private GameObject _rightLeak;

    [Header("Gas Puff Spawning Area")]
    [SerializeField]
    private float _gridDensity = 1.0f;
    [SerializeField]
    private float _randomness = 0.2f;
    [SerializeField]
    private Transform _bottomLeftCorner;
    [SerializeField]
    private Transform _topRightCorner;

    [Header("Gas Puff Prefab")]
    [SerializeField]
    private GameObject _methaneGasPuffPrefab;

    [Header("Spark")]
    [SerializeField]
    private GameObject _sparkPrefab;

    private List<Vector2> _puffPoints = new();
    private Dictionary<Vector2, float> _puffSpawnTimes = new();
    private Dictionary<Vector2, float> _puffTimeLeftTillSpawn = new();
    private Dictionary<Vector2, GameObject> _spawnedPuffs = new();

    public void SetBurnerState(GasStoveBurner burner, GasStoveState state)
    {
        if (burner == GasStoveBurner.Left)
        {
            _leftGasStoveState = state;
        }
        else
        {
            _rightGasStoveState = state;
        }

        if (state == GasStoveState.Leaking)
        {
            if (_puffPoints.Count == 0)
            {
                InitializeGasPoints();
            }

            _gasAudioSource.clip = _gasLeakingSound;
            _gasAudioSource.Play();
        }
        else if (state == GasStoveState.Lit)
        {
            _gasIgnitionAudioSource.Play();
            _gasAudioSource.Stop();
            _gasAudioSource.clip = _gasBurningSound;
            _gasAudioSource.Play();
        }

        if (_leftGasStoveState == GasStoveState.Off && _rightGasStoveState == GasStoveState.Off)
        {
            _gasAudioSource.Stop();
        }

        UpdateVisuals();
    }

    private void UpdateVisuals()
    {
        _leftBurner.SetActive(_leftGasStoveState == GasStoveState.Lit);
        _rightBurner.SetActive(_rightGasStoveState == GasStoveState.Lit);
        _leftLeak.SetActive(_leftGasStoveState == GasStoveState.Leaking);
        _rightLeak.SetActive(_rightGasStoveState == GasStoveState.Leaking);

        _leftBurnerKitchenwareScript?.SetOnFire(_leftGasStoveState == GasStoveState.Lit);
        _rightBurnerKitchenwareScript?.SetOnFire(_rightGasStoveState == GasStoveState.Lit);
    }

    private void InitializeGasPoints()
    {
        _puffPoints = new List<Vector2>();
        _puffSpawnTimes = new Dictionary<Vector2, float>();

        for (float x = _bottomLeftCorner.position.x; x <= _topRightCorner.position.x; x += 1f / _gridDensity)
        {
            for (float y = _bottomLeftCorner.position.y; y <= _topRightCorner.position.y; y += 1f / _gridDensity)
            {
                Vector2 point = new Vector2(x, y) + new Vector2(Random.Range(-_randomness, _randomness), Random.Range(-_randomness, _randomness));
                _puffPoints.Add(point);

                float distance = Vector2.Distance(point, transform.position);
                float spawnTime = _timeToStartSpawningGas + distance * _extraTimePerDistance;

                _puffSpawnTimes[point] = spawnTime;
                _puffTimeLeftTillSpawn[point] = spawnTime;
            }
        }

        _puffTimeLeftTillSpawn = new Dictionary<Vector2, float>(_puffSpawnTimes);
    }

    private void SpawnGasPuffs()
    {
        for (int i = _puffPoints.Count - 1; i >= 0; i--)
        {
            Vector2 point = _puffPoints[i];

            if (_puffTimeLeftTillSpawn.ContainsKey(point) == false)
            {
                Debug.LogError("GasStoveScript: Puff time left till spawn does not contain point!");
                continue;
            }

            if (_puffSpawnTimes.ContainsKey(point) == false)
            {
                Debug.LogError("GasStoveScript: Puff spawn times does not contain point!");
                continue;
            }

            if (_spawnedPuffs.ContainsKey(point) == false || _spawnedPuffs[point] == null)
            {
                _puffTimeLeftTillSpawn[point] -= Time.deltaTime;

                if (_puffTimeLeftTillSpawn[point] <= 0f)
                {
                    if (CustomPhysics.IsVisibilityBlocked(transform.position, point) == false)
                    {
                        SpawnPuff(point);
                        continue;
                    }

                    if (_spawnedPuffs.Count == 0)
                    {
                        continue;
                    }

                    float closestPuffDistance = Single.PositiveInfinity;
                    Vector2 closestPuffPoint = Vector2.zero;

                    foreach (var spawnedPuff in _spawnedPuffs)
                    {
                        float distance = Vector2.Distance(point, spawnedPuff.Key);

                        if (distance < closestPuffDistance)
                        {
                            closestPuffDistance = distance;
                            closestPuffPoint = spawnedPuff.Key;
                        }
                    }

                    if (CustomPhysics.IsVisibilityBlocked(point, closestPuffPoint) == false)
                    {
                        SpawnPuff(point);
                    }
                }
            }
        }

        void SpawnPuff(Vector2 point)
        {
            GameObject methaneGasPuff = Instantiate(_methaneGasPuffPrefab, point, Quaternion.identity);

            SmokePuffScript smokePuffScript = methaneGasPuff.GetComponent<SmokePuffScript>();

            smokePuffScript.Configure(0f, Single.PositiveInfinity);

            _spawnedPuffs[point] = methaneGasPuff;
            _puffTimeLeftTillSpawn[point] = _puffSpawnTimes[point];
        }
    }

    private void Update()
    {
        if (_leftGasStoveState == GasStoveState.Leaking ||
            _rightGasStoveState == GasStoveState.Leaking)
        {
            SpawnGasPuffs();
        }
    }

    public void Action(InteractorScript interactor, KeyEasilyInteractableScript key)
    {
        GasStoveBurner chosen = interactor.transform.position.x < transform.position.x
                     ? GasStoveBurner.Left
                     : GasStoveBurner.Right;

        if (key.BinderTrigger == BinderTrigger.HoldLong)
        {
            GasStoveState current = (chosen == GasStoveBurner.Left ? _leftGasStoveState : _rightGasStoveState);

            if (current == GasStoveState.Off)
            {
                SetBurnerState(chosen, GasStoveState.Leaking);
            }
            else if (current == GasStoveState.Lit)
            {
                SetBurnerState(chosen, GasStoveState.Off);
            }
        }
        else if (key.BinderTrigger == BinderTrigger.UpQuick)
        {
            _buttonAudioSource.Play();
            Instantiate(_sparkPrefab, transform.position, Quaternion.identity);
            GasStoveState current = (chosen == GasStoveBurner.Left ? _leftGasStoveState : _rightGasStoveState);

            if (current == GasStoveState.Leaking)
            {
                SetBurnerState(chosen, GasStoveState.Lit);
            }
        }
    }

    public void OnInteractableAreaLeave()
    {

    }

    public void OnInteractableAreaEnter()
    {

    }

    public void NoLoad()
    {
        SetBurnerState(GasStoveBurner.Left, _leftGasStoveState);
        SetBurnerState(GasStoveBurner.Right, _rightGasStoveState);
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetInt($"GasStove{_gasStoveTag}LeftState",  (int)_leftGasStoveState,  sceneSensitive: true);
        SaveSystem.SavePrefs.SetInt($"GasStove{_gasStoveTag}RightState", (int)_rightGasStoveState, sceneSensitive: true);
        SaveSystem.SavePrefs.SetInt($"GasStove{_gasStoveTag}PuffPointsCount", _puffPoints.Count, sceneSensitive: true);

        for (int i = 0; i < _puffPoints.Count; i++)
        {
            Vector2 p = _puffPoints[i];
            SaveSystem.SavePrefs.SetVector2($"GasStove{_gasStoveTag}PuffPoint{i}", p, sceneSensitive: true);
            SaveSystem.SavePrefs.SetFloat($"GasStove{_gasStoveTag}PuffSpawnTime{i}", _puffSpawnTimes[p], sceneSensitive: true);
            SaveSystem.SavePrefs.SetFloat($"GasStove{_gasStoveTag}PuffTimeLeftTillSpawn{i}", _puffTimeLeftTillSpawn[p], sceneSensitive: true);
        }
    }

    public void Load()
    {
        _leftGasStoveState  = (GasStoveState)SaveSystem.SavePrefs.GetInt($"GasStove{_gasStoveTag}LeftState", sceneSensitive: true);
        _rightGasStoveState = (GasStoveState)SaveSystem.SavePrefs.GetInt($"GasStove{_gasStoveTag}RightState", sceneSensitive: true);

        int count = SaveSystem.SavePrefs.GetInt($"GasStove{_gasStoveTag}PuffPointsCount", sceneSensitive: true);
        _puffPoints = new List<Vector2>();
        _puffSpawnTimes = new Dictionary<Vector2, float>();
        _puffTimeLeftTillSpawn = new Dictionary<Vector2, float>();

        for (int i = 0; i < count; i++)
        {
            Vector2 puffPoint = SaveSystem.SavePrefs.GetVector2($"GasStove{_gasStoveTag}PuffPoint{i}", sceneSensitive: true);
            float spawn = SaveSystem.SavePrefs.GetFloat($"GasStove{_gasStoveTag}PuffSpawnTime{i}", sceneSensitive: true);
            float left  = SaveSystem.SavePrefs.GetFloat($"GasStove{_gasStoveTag}PuffTimeLeftTillSpawn{i}", sceneSensitive: true);
            _puffPoints.Add(puffPoint);
            _puffSpawnTimes[puffPoint] = spawn;
            _puffTimeLeftTillSpawn[puffPoint] = left;
        }

        UpdateVisuals();
        SpawnGasPuffs();
    }
}

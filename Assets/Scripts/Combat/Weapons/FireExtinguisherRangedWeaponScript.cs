using Kit.Controls;
using UnityEngine;

public class FireExtinguisherRangedWeaponScript : ObjectRangedWeaponScript
{
    [SerializeField]
    private float _smokePuffsPerSecond = 10f;
    [SerializeField]
    private GameObject _smokePuffPrefab;
    [SerializeField]
    private float _maxSpawnDistance = 6f;
    [SerializeField]
    private float _minSpawnDistance = 2f;
    [SerializeField]
    private float _baseRandomness = 0.5f;
    [SerializeField]
    private float _extraRandomnessPerUnitOfDistance = 0.1f;
    [SerializeField]
    private GameObject _progressCirclePrefab;

    [SerializeField]
    private AudioSource _audioSource;

    private static float _durationLeft;
    public static float DurationLeft => _durationLeft;
    private static float _fullDuration;
    private float _timeSinceLastPuffSpawn;

    private TimerPresenterScript _timerPresenterScript;

    public static void SetDurationLeft(float durationLeft, float fullDuration)
    {
        _durationLeft = durationLeft;
        _fullDuration = fullDuration;
    }

    public override void OnSetCurrent(bool isCurrentWeapon)
    {
        base.OnSetCurrent(isCurrentWeapon);

        if (isCurrentWeapon)
        {
            GameObject timer = Instantiate(_progressCirclePrefab);
            _timerPresenterScript = timer.GetComponent<TimerPresenterScript>();
            UpdateTimerPresenter();
        }
        else
        {
            if (_timerPresenterScript != null)
            {
                Destroy(_timerPresenterScript.gameObject);
            }
        }
    }

    private void UpdateTimerPresenter()
    {
        _timerPresenterScript.transform.position =
            PlayerScript.Instance.FireOrThrowPoint.transform.position + new Vector3(0f, 0.25f);
        _timerPresenterScript.SetPercentage(_durationLeft / _fullDuration);

        if (_durationLeft / _fullDuration > 0.3f)
        {
            _timerPresenterScript.SetColor(Color.green);
        }
        else
        {
            _timerPresenterScript.SetColor(Color.yellow);
        }
    }

    protected override void Attack(Vector2 fireDirection)
    {
        if (_durationLeft > 0f)
        {
            if (ControlsScript.InGameControls.BindWithName("Weapon/Device").Hold)
            {
                if (_audioSource != null && _audioSource.isPlaying == false)
                {
                    _audioSource.Play();
                }

                SpawnSmoke(fireDirection);
            }
            else if (_audioSource != null && _audioSource.isPlaying)
            {
                _audioSource.Stop();
            }

            return;
        }

        if (_audioSource != null && _audioSource.isPlaying)
        {
            _audioSource.Stop();
        }

        base.Attack(fireDirection);
    }

    private void SpawnSmoke(Vector2 fireDirection)
    {
        _durationLeft -= Time.deltaTime;
        _timeSinceLastPuffSpawn += Time.deltaTime;

        float puffInterval = 1f / _smokePuffsPerSecond;

        while (_timeSinceLastPuffSpawn >= puffInterval)
        {
            _timeSinceLastPuffSpawn -= puffInterval;
            float distance = Random.Range(_minSpawnDistance, _maxSpawnDistance);
            float randomness = _baseRandomness + (_extraRandomnessPerUnitOfDistance * distance);
            Vector2 randomOffset = Random.insideUnitCircle * randomness;
            Vector2 initialTargetPos = PlayerScript.Instance.Position() + fireDirection.normalized * distance + randomOffset;
            Vector2 finalSpawnPos = initialTargetPos;

            if (CustomPhysics.IsVisibilityBlocked(PlayerScript.Instance.Position(), initialTargetPos, includeSmokeAsMask: false))
            {
                RaycastHit2D hit = Physics2D.Raycast(PlayerScript.Instance.Position(),
                    (initialTargetPos - PlayerScript.Instance.Position()).normalized, distance,
                    layerMask: CustomPhysics.GetVisibilityBlockLayerMask(includeSmokeAsMask: false));

                if (hit.collider != null)
                {
                    finalSpawnPos = hit.point - ((initialTargetPos - PlayerScript.Instance.Position()).normalized * 0.1f);
                }
                else
                {
                    finalSpawnPos = initialTargetPos;
                }
            }

            GameObject smokeObject = Instantiate(_smokePuffPrefab);

            smokeObject.GetComponent<SmokePuffScript>().Configure(0f, 10f);
            smokeObject.transform.position = new Vector3(finalSpawnPos.x, finalSpawnPos.y, 3f + Random.Range(0.1f, 0.9f));
        }
    }

    protected override void UpdateFiringCursor()
    {
        if (_durationLeft <= 0f)
        {
            FiringCursorScript.Instance.gameObject.SetActive(false);
            return;
        }

        base.UpdateFiringCursor();
    }

    protected override void UpdateParabolaActivity()
    {
        if (_durationLeft > 0f)
        {
            ThrowDotsScript.Instance.gameObject.SetActive(false);
            return;
        }

        base.UpdateParabolaActivity();
    }

    protected override void UpdateParabola(Vector2 fireDirection)
    {
        if (_durationLeft > 0f)
        {
            ThrowDotsScript.Instance.gameObject.SetActive(false);
            return;
        }

        base.UpdateParabola(fireDirection);
    }

    public override void CurrentWeaponUpdate()
    {
        if (_timerPresenterScript != null)
        {
            UpdateTimerPresenter();
        }
        
        UpdateParabolaActivity();
        UpdateFiringCursor();
        base.CurrentWeaponUpdate();
    }
}

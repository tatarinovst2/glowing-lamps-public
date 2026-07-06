using UnityEngine;

public class SmokePuffScript : MonoBehaviour
{
    [Header("Main variables")]
    [SerializeField]
    private bool _activateOnAwake;
    [SerializeField]
    private float _awakeActivationDelay;
    [SerializeField]
    private float _awakeActiveTime = 10f;
    [SerializeField]
    private GameObject _colliderObject;

    private bool _isConfigured;
    private bool _isActivated;
    private float _timeLeftBeforeActivation;
    private float _timeToBeActive;

    private SpriteRenderer _spriteRenderer;
    private SpriteMask _spriteMask;
    private Animator _animator;

    private void Awake()
    {
        _spriteMask = GetComponent<SpriteMask>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
        _animator.speed = 1 + Random.Range(-0.25f, 0);

        _spriteRenderer.enabled = false;

        if (_spriteMask != null)
        {
            _spriteMask.enabled = false;
        }

        if (_activateOnAwake)
        {
            Configure(_awakeActivationDelay, _awakeActiveTime);
        }
    }

    public void Configure(float timeLeftBeforeActivation, float timeToBeActive)
    {
        _isConfigured = true;
        _timeLeftBeforeActivation = timeLeftBeforeActivation;
        _timeToBeActive = timeToBeActive;
    }

    private void OnActivated()
    {
        _spriteRenderer.enabled = true;

        if (_spriteMask != null)
        {
            _spriteMask.enabled = true;
        }

        _animator.enabled = true;
        _colliderObject.SetActive(true);

        if (_spriteMask != null)
        {
            _spriteMask.sprite = _spriteRenderer.sprite;
        }
    }

    private void Update()
    {
        if (_isConfigured == false)
        {
            return;
        }

        _timeLeftBeforeActivation -= Time.deltaTime;

        if (_timeLeftBeforeActivation > 0f)
        {
            _spriteRenderer.enabled = false;

            if (_spriteMask != null)
            {
                _spriteMask.enabled = false;
            }

            _animator.enabled = false;
            return;
        }

        if (_isActivated == false)
        {
            OnActivated();
            _isActivated = true;
        }

        if (_timeLeftBeforeActivation <= 0f)
        {
            _timeToBeActive -= Time.deltaTime;
        }

        if (_timeToBeActive <= 0f)
        {
            Destroy(gameObject);
        }
        else if (_timeToBeActive <= (4f/3f))
        {
            _animator.Play("Smoke_Fade_Out");
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.Saving;
using Kit.UI;
using Kit.Interaction;
using UnityEngine.Serialization;

public class TriggerKeyInteractableScript : GLKeyInteractableObjectScript, ISaveable, IStashable, ITriggering
{
    [FormerlySerializedAs("triggerName")]
    [SerializeField]
    private string _triggerName = "";
    public string TriggerName => _triggerName;

    [FormerlySerializedAs("isAbleToFire")]
    [SerializeField]
    private bool _isAbleToFire = true;
    public bool IsAbleToFire { get => _isAbleToFire;
        set => _isAbleToFire = value;
    }

    [SerializeField]
    private bool _repeatable;
    public bool Repeatable => _repeatable;

    [Header("This")]
    [FormerlySerializedAs("shouldFadeOut")]
    [SerializeField]
    private bool _shouldFadeOut = false;

    [Header("Or")]
    [SerializeField]
    private float _timeToFadeOut = 0.5f;

    [Header("Or")]
    [SerializeField]
    private GameObject _objectToBeReplacedWith;

    private bool _hasFired;
    public bool HasFired => _hasFired;

    public bool IsTaken => _hasFired && !_repeatable;
    public GameObject GameObject => gameObject;

    public delegate void OnTriggerKeyFire(TriggerKeyInteractableScript triggerKeyInteractableScript);
    public static event OnTriggerKeyFire OnTriggerKeyFireEvent;

    public event ITriggering.OnTriggerFire OnTriggerFireEvent;

    public void Activate()
    {
        enabled = true;
    }

    public void Deactivate()
    {
        enabled = false;
    }

    private float _opacity = 1f;
    private SpriteRenderer _spriteRenderer;

    public override bool IsInteractivityBlocked()
    {
        if ((PlayerScript.Instance.PlayerActionState == PlayerActionState.ActiveCombat) ||
            PlayerScript.Instance.PlayerPositionState is PlayerPositionState.InHideout or PlayerPositionState.InVentilation ||
            PlayerScript.Instance.IsTransportingHumanoid)
        {
            return true;
        }

        if (_hasFired && !_repeatable)
        {
            return true;
        }

        if (_isAbleToFire == false)
        {
            return true;
        }

        return base.IsInteractivityBlocked();
    }

    protected override void Action(InteractorScript interactorScript)
    {
        base.Action(interactorScript);
        
        if (_isAbleToFire == false)
        {
            return;
        }

        base.Action(interactorScript);

        _hasFired = true;
        OnTriggerKeyFireEvent?.Invoke(this);
        OnTriggerFireEvent?.Invoke(this, interactorScript.gameObject);

        if (_objectToBeReplacedWith != null)
        {
            gameObject.SetActive(false);
            _objectToBeReplacedWith.SetActive(true);
        }
        else if (_shouldFadeOut)
        {
            StartCoroutine(FadeOut());
        }

        // ACTION if inherited
    }

    protected override void Awake()
    {
        base.Awake();

        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    protected override void Start()
    {
        base.Start();

        if (_hasFired && _shouldFadeOut)
        {
            gameObject.SetActive(false);
        }
    }

    private IEnumerator FadeOut()
    {
        while (_opacity > 0f)
        {
            _opacity -= Time.deltaTime / _timeToFadeOut;
            _spriteRenderer.color = new Color(_spriteRenderer.color.r, _spriteRenderer.color.g, _spriteRenderer.color.b, _opacity);

            if (_opacity <= 0f)
            {
                gameObject.SetActive(false);
                _opacity = 0f;

                yield return null;
            }
        }
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool("TriggerInteractable" + _triggerName + "HasFired", _hasFired, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool("TriggerInteractable" + _triggerName + "IsAbleToFire", IsAbleToFire, sceneSensitive: true);
    }

    public void Load()
    {
        _hasFired = SaveSystem.SavePrefs.GetBool("TriggerInteractable" + _triggerName + "HasFired", sceneSensitive: true);

        if (SaveSystem.SavePrefs.HasKey("TriggerInteractable" + _triggerName + "IsAbleToFire"))
        {
            _isAbleToFire = SaveSystem.SavePrefs.GetBool("TriggerInteractable" + _triggerName + "IsAbleToFire",
                sceneSensitive: true);
        }
    }
}

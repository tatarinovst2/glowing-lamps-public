using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using Kit.Settings;
using Kit.Saving;
using Kit.UI;
using Kit.Items;
using Kit.Interaction;
using FunkyCode;
using Kit.Configuration;
using RBush;

public enum IsInsideLight
{
    Yes,
    No,
    Close
}

public class LightScript : GLKeyInteractableObjectScript, ISaveable, ISpatialData, IConfigurable
{
    private Envelope _envelope;
    public Envelope Envelope => _envelope;

    [Header("Main variables")]
    [FormerlySerializedAs("lightTag")]
    [SerializeField]
    private int _lightTag;
    public int LightTag => _lightTag;

    [SerializeField]
    private bool _bulbWasTakenOut;
    public bool BulbWasTakenOut => _bulbWasTakenOut;
    [FormerlySerializedAs("isTurnedOn")] 
    [SerializeField]
    private bool _isTurnedOn = true;
    [SerializeField]
    [FormerlySerializedAs("justScript")] 
    private bool _justScript;
    public bool JustScript => _justScript;

    public bool IsWorking => _isTurnedOn && _bulbWasTakenOut == false;

    [Header("Links")]
    [FormerlySerializedAs("spriteWithoutBulb")]
    [SerializeField]
    private Sprite _spriteWithoutBulb;
    [FormerlySerializedAs("spriteTurnedOff")] 
    [SerializeField]
    private Sprite _spriteTurnedOff;
    private Sprite _defaultSprite;
    [FormerlySerializedAs("spriteRenderer")]
    [SerializeField]
    private SpriteRenderer _spriteRenderer;
    [FormerlySerializedAs("lightSource")]
    [SerializeField]
    private Light2D _lightSource;
    public Light2D LightSource => _lightSource;

    [SerializeField]
    private List<Light2D> _bloomSources = new();
    public List<Light2D> BloomSources => _bloomSources;

    [SerializeField]
    private Vector2 _lightFulfillmentSize = new(0.8f, 0.5f);

    [FormerlySerializedAs("_resourceToAdd")]
    [Header("Optional")]
    [FormerlySerializedAs("resourceToAdd")]
    [SerializeField]
    private Item _itemToAdd;
    [FormerlySerializedAs("resourceAmount")]
    [SerializeField]
    private int _resourceAmount;

    public bool IsShining => _isTurnedOn && _bulbWasTakenOut == false;

    private bool _isBloomActivated = true;
    public bool IsBloomActivated => _isBloomActivated;

    public delegate void OnIsShiningChanged(bool isShining);
    public OnIsShiningChanged OnIsShiningChangedEvent;

    protected override void Awake()
    {
        base.Awake();

        _defaultSprite = _spriteRenderer.sprite;
    }

    protected override void Start()
    {
        base.Start();

        if (_bloomSources.Count > 0)
        {
            SettingsScript.OnSettingsAppliedEvent += SetBloom;
        }

        if (_bulbWasTakenOut)
        {
            TakeOutTheBulb();
        }

        SetIsTurnedOn(_isTurnedOn);
    }

    public override void Configure()
    {
        base.Configure();

        _envelope = new Envelope(minX: transform.position.x - _lightFulfillmentSize.x * _lightSource.size,
            minY: transform.position.y - _lightFulfillmentSize.y * _lightSource.size,
            maxX: transform.position.x + _lightFulfillmentSize.x * _lightSource.size,
            maxY: transform.position.y + _lightFulfillmentSize.y * _lightSource.size);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        if (_bloomSources.Count > 0)
        {
            SettingsScript.OnSettingsAppliedEvent -= SetBloom;
        }
    }

    private void TakeOutTheBulb()
    {
        _spriteRenderer.sprite = _spriteWithoutBulb;
        _bulbWasTakenOut = true;
        _lightSource.gameObject.SetActive(false);

        SetBloom();

        SetHelperMode(HelperMode.Hidden);
        OnIsShiningChangedEvent?.Invoke(false);
    }

    public void SetIsTurnedOn(bool isTurnedOn)
    {
        _isTurnedOn = isTurnedOn;

        if (_bulbWasTakenOut)
        {
            return;
        }

        if (isTurnedOn)
        {
            _lightSource.gameObject.SetActive(true);
            _spriteRenderer.sprite = _defaultSprite;

            OnIsShiningChangedEvent?.Invoke(true);
            SetBloom();
        }
        else
        {
            _lightSource.gameObject.SetActive(false);
            _spriteRenderer.sprite = _spriteTurnedOff;

            OnIsShiningChangedEvent?.Invoke(false);
            SetBloom();
        }

        Instantiate(SparkSystem.Instance.SmallSparkPrefab, transform.position, Quaternion.identity);
    }

    //

    public override bool IsInteractivityBlocked()
    {
        return true; // "Temporary" solution

        if ((PlayerScript.Instance.PlayerActionState == PlayerActionState.ActiveCombat) ||
            PlayerScript.Instance.PlayerPositionState is PlayerPositionState.InHideout or PlayerPositionState.InVentilation ||
            PlayerScript.Instance.IsTransportingHumanoid)
        {
            return true;
        }

        if (_justScript || _bulbWasTakenOut)
        {
            return true;
        }

        if (PlayerScript.Instance.MovementType is MovementType.Running or MovementType.Crouching)
        {
            return true;
        }

        return base.IsInteractivityBlocked();
    }

    protected override void Action(InteractorScript interactorScript)
    {
        base.Action(interactorScript);

        if (_itemToAdd)
        {
            ItemSystem.Instance.TryAddItem(_itemToAdd.Name, _resourceAmount);
        }

        TakeOutTheBulb();
    }

    private void SetBloom()
    {
        if (_bloomSources.Count == 0)
        {
            return;
        }

        if (SettingsScript.Instance.ChoosableSettingWithName("Bloom").GetCurrentBoolValue())
        {
            if (_isTurnedOn && _bulbWasTakenOut == false)
            {
                _isBloomActivated = true;
            }
            else
            {
                _isBloomActivated = false;
            }
        }
        else
        {
            _isBloomActivated = false;
        }

        foreach (Light2D bloomSource in _bloomSources)
        {
            bloomSource.gameObject.SetActive(_isBloomActivated);
        }
    }

    public IsInsideLight IsHumanoidScriptInsideLight(HumanoidScript humanoidScript)
    {
        if (humanoidScript is null || _bulbWasTakenOut || _isTurnedOn == false)
        {
            return IsInsideLight.No;
        }

        if (CustomPhysics.IsVisibilityBlocked(transform.position, humanoidScript.transform.position))
        {
            return IsInsideLight.No;
        }

        Vector2 botScriptPosition = humanoidScript.transform.position;
        Vector2 lightPosition = transform.position;

        Vector2 vector = botScriptPosition - lightPosition;

        float a = _lightFulfillmentSize.x * _lightSource.size;
        float b = _lightFulfillmentSize.y * _lightSource.size;

        float insideEllipseEquationResult = InsideEllipseEquationResult(vector, a, b);

        if (insideEllipseEquationResult < 1f)
        {
            return IsInsideLight.Yes;
        }

        if (insideEllipseEquationResult < 1.1f)
        {
            return IsInsideLight.Close;
        }

        return IsInsideLight.No;

        float InsideEllipseEquationResult(Vector2 vector, float a, float b)
        {
            float x = vector.x;
            float y = vector.y;
            
            return (x * x) / (a * a) + (y * y) / (b * b);
        }
    }

    public void Load()
    {
        _bulbWasTakenOut = SaveSystem.SavePrefs.GetBool("Light" + _lightTag + "IsDisabled", sceneSensitive: true);
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool("Light" + _lightTag + "IsDisabled", _bulbWasTakenOut, sceneSensitive: true);
    }
}

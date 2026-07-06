using System.Collections.Generic;
using Kit.Interaction;
using Kit.Saving;
using Kit.UI;
using UnityEngine;

public class LightSwitchScript : GLKeyInteractableObjectScript, ISaveable
{
    [Header("Main variables")]
    [SerializeField]
    private int _lightSwitchTag;
    [SerializeField]
    private List<LightScript> _lightScripts = new();
    [SerializeField]
    private bool _isTurnedOn = true;

    [SerializeField]
    private Sprite _spriteTurnedOff;
    [SerializeField]
    private Sprite _spriteTurnedOn;

    private SpriteRenderer _spriteRenderer;

    protected override void Awake()
    {
        base.Awake();

        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    protected override void Start()
    {
        base.Start();

        _spriteRenderer.sprite = _isTurnedOn ? _spriteTurnedOn : _spriteTurnedOff;

        if (_lightScripts.Count == 0)
        {
            Debug.LogError("LightSwitchScript: " + gameObject.name + " at " + transform.position + " has no light scripts assigned!");
            return;
        }

        foreach (LightScript lightScript in _lightScripts)
        {
            lightScript.SetIsTurnedOn(_isTurnedOn);
        }
    }

    public override bool IsInteractivityBlocked()
    {
        if (PlayerScript.Instance.PlayerPositionState is PlayerPositionState.InHideout or PlayerPositionState.InVentilation)
        {
            return true;
        }

        return base.IsInteractivityBlocked();
    }

    private void Switch()
    {
        _isTurnedOn = !_isTurnedOn;

        foreach (LightScript lightScript in _lightScripts)
        {
            lightScript.SetIsTurnedOn(_isTurnedOn);
        }

        _spriteRenderer.sprite = _isTurnedOn ? _spriteTurnedOn : _spriteTurnedOff;

        SpawnSpark();
    }

    private void SpawnSpark()
    {
        Instantiate(SparkSystem.Instance.SmallSparkPrefab, transform.position, Quaternion.identity);
    }

    protected override void Action(InteractorScript interactorScript)
    {
        base.Action(interactorScript);

        Switch();
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool("LightSwitch" + _lightSwitchTag + "IsTurnedOn", _isTurnedOn, sceneSensitive: true);
    }

    public void Load()
    {
        _isTurnedOn = SaveSystem.SavePrefs.GetBool("LightSwitch" + _lightSwitchTag + "IsTurnedOn", defaultValue: true, sceneSensitive: true);

        foreach (LightScript lightScript in _lightScripts)
        {
            lightScript.SetIsTurnedOn(_isTurnedOn);
        }

        _spriteRenderer.sprite = _isTurnedOn ? _spriteTurnedOn : _spriteTurnedOff;
    }
}

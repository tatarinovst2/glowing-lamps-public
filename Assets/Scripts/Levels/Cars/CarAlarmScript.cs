using System;
using System.Collections.Generic;
using FunkyCode;
using UnityEngine;

public class CarAlarmScript : MonoBehaviour
{
    [SerializeField]
    private List<BotScript> _botScriptsToAlert;
    public List<BotScript> BotScriptsToAlert => _botScriptsToAlert;
    [SerializeField]
    private AudioSource _alarmAudioSource;
    public AudioSource AlarmAudioSource => _alarmAudioSource;
    [SerializeField]
    private GameObject _light;
    [SerializeField]
    private Color _defaultColor;
    [SerializeField]
    private Color _defaultLightColor;
    [SerializeField]
    private Color _alarmColor;
    [SerializeField]
    private Color _alarmLightColor;

    private Light2D _lightScript;
    private SpriteRenderer _spriteRenderer;

    private float _alarmTimeLeft = 0f;
    public bool IsAlarmActive => _alarmTimeLeft > 0f;

    private void ActivateAlarm()
    {
        _lightScript.color = _alarmLightColor;
        _spriteRenderer.color = _alarmColor;

        _alarmTimeLeft = _alarmAudioSource.clip.length;

        _alarmAudioSource.Play();

        foreach (BotScript botScript in _botScriptsToAlert)
        {
            botScript.WipeTemporaryActions();

            Vector2? possibleDeadTeammatePosition = PathFinding.PositionOnLines(transform.position);

            if (possibleDeadTeammatePosition.HasValue)
            {
                botScript.AddTemporaryActionFirst(new Action(ActionState.Standing, new Vector2(), timeForExecution:2f, actionName: "Car_alarm", isProtected:false));
                botScript.AddTemporaryActionFirst(new Action(ActionState.Running, possibleDeadTeammatePosition.Value));
            }
        }
    }

    public void DeactivateAlarm()
    {
        _lightScript.color = _defaultLightColor;
        _spriteRenderer.color = _defaultColor;

        _alarmTimeLeft = 0f;

        if (_alarmAudioSource.isPlaying)
        {
            _alarmAudioSource.Stop();
        }
    }

    private void Awake()
    {
        _lightScript = _light.GetComponent<Light2D>();
        _spriteRenderer = _light.GetComponent<SpriteRenderer>();

        if (_lightScript == null)
        {
            Debug.LogError($"No Light2D component found on the light GameObject for the car at position {transform.position}.");
        }

        if (_spriteRenderer == null)
        {
            Debug.LogError($"No SpriteRenderer component found on the car GameObject at position {transform.position}.");
        }
    }

    public void OnGotHit()
    {
        ActivateAlarm();
    }

    private void Update()
    {
        if (_alarmTimeLeft > 0f)
        {
            _alarmTimeLeft -= Time.deltaTime;

            if (_alarmTimeLeft <= 0f)
            {
                DeactivateAlarm();
            }

            if (Time.time % 0.3f < 0.15f)
            {
                _light.SetActive(true);
            }
            else
            {
                _light.SetActive(false);
            }
        }
        else
        {
            if (Time.time % 1f < 0.5f)
            {
                _light.SetActive(true);
            }
            else
            {
                _light.SetActive(false);
            }
        }
    }
}

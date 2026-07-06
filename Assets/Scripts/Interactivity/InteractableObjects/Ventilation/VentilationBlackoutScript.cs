using System;
using Kit.Effects;
using UnityEngine;

public class VentilationBlackoutScript : MonoBehaviour
{
    [SerializeField]
    private TransparencyScript _transparencyScript;
    [SerializeField]
    private float _distanceFromClosestVentilationAtWhichBlackoutIsActivated = 0.5f;

    private bool _isBlackoutActive;
    private bool _isPlayerInVentilation;

    public delegate void OnBlackoutActivated();
    public static OnBlackoutActivated OnBlackoutActivatedEvent;

    public delegate void OnBlackoutDeactivated();
    public static OnBlackoutDeactivated OnBlackoutDeactivatedEvent;

    private void Start()
    {
        PlayerScript.Instance.OnPlayerPositionStateChangedEvent += OnPlayerPositionStateChanged;
    }

    private void OnDestroy()
    {
        if (PlayerScript.Instance != null)
        {
            PlayerScript.Instance.OnPlayerPositionStateChangedEvent -= OnPlayerPositionStateChanged;
        }
    }

    private void OnPlayerPositionStateChanged(PlayerPositionState playerPositionState, PlayerPositionState previousPlayerPositionState)
    {
        _isPlayerInVentilation = playerPositionState == PlayerPositionState.InVentilation;
    }

    private void EnableBlackout()
    {
        _transparencyScript.IsShowed = true;
        _isBlackoutActive = true;
        OnBlackoutActivatedEvent?.Invoke();
    }

    private void DisableBlackout()
    {
        _transparencyScript.IsShowed = false;
        _isBlackoutActive = false;
        OnBlackoutDeactivatedEvent?.Invoke();
    }

    private void Update()
    {
        if (_isPlayerInVentilation == false)
        {
            if (_isBlackoutActive)
            {
                DisableBlackout();
            }

            return;
        }

        VentilationPath ventilationPath = PlayerScript.Instance.CurrentVentilationPath;

        if (ventilationPath == null)
        {
            return;
        }

        float minDistance = float.MaxValue;

        foreach (VentilationScript ventilationScript in ventilationPath.ventilationScripts)
        {
            float distance = Vector2.Distance(PlayerScript.Instance.transform.position, ventilationScript.transform.position);

            if (distance < minDistance)
            {
                minDistance = distance;
            }
        }

        if (minDistance > _distanceFromClosestVentilationAtWhichBlackoutIsActivated)
        {
            if (_isBlackoutActive == false)
            {
                EnableBlackout();
            }
        }
        else
        {
            if (_isBlackoutActive)
            {
                DisableBlackout();
            }
        }
    }
}

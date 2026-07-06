using System.Collections;
using System.Collections.Generic;
using Kit.Camera;
using UnityEngine;
using Kit.UI;
using Kit.Interaction;

public enum SpyingHoleType
{
    DoorKeyHole,
    OpenWindow,
    Crack,
    FullView
}

public class SpyingHoleScript : GLKeyInteractableObjectScript
{
    [SerializeField]
    private SpyingHoleType _spyingHoleType;
    public SpyingHoleType SpyingHoleType => _spyingHoleType;

    private TeleporterScript _teleporterScript;

    public delegate void OnSpyingStart(Vector2 targetPosition, SpyingHoleScript spyingHoleScript);
    public static event OnSpyingStart OnSpyingStartEvent;

    public delegate void OnSpyingExit(SpyingHoleScript spyingHoleScript);
    public static event OnSpyingExit OnSpyingExitEvent;

    protected override void Awake()
    {
        base.Awake();

        if (TryGetComponent<TeleporterScript>(out var teleporterScript))
        {
            _teleporterScript = teleporterScript;
        }
    }

    public override bool IsInteractivityBlocked()
    {
        if (PlayerScript.Instance.PlayerActionState != PlayerActionState.Normal)
        {
            return true;
        }

        if (PlayerScript.Instance.PlayerActionState == PlayerActionState.ActiveCombat ||
            PlayerScript.Instance.PlayerPositionState == PlayerPositionState.InVentilation)
        {
            return true;
        }

        if (_teleporterScript != null &&
            _teleporterScript.TeleporterState is TeleporterState.Blocked or TeleporterState.ProhibitedToInteractWith)
        {
            return true;
        }

        return base.IsInteractivityBlocked();
    }

    private bool _interactionStarted = false;
    private bool InteractionStarted
    {
        set
        {
            OnInteractionStarted(value);
            _interactionStarted = value;
        }
    }

    private void OnInteractionStarted(bool value)
    {
        if (value && (_interactionStarted == false))
        {
            // EffectsScript.Instance.BlackScreenTransition.Play();
        }
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        if (_interactionStarted)
        {
            Debug.LogError("SpyingHoleScript: OnDisable() while interacting. This is not expected! " +
                           "Check if the teleporter is in the exceptions for area optimization.");
            PlayerCameraTrackerScript.Instance.transform.localPosition = new Vector3();
            OnSpyingExitEvent?.Invoke(this);
            _interactionStarted = false;
        }
    }

    public override void OnInteractableAreaLeave()
    {
        base.OnInteractableAreaLeave();

        if (_interactionStarted)
        {
            PlayerCameraTrackerScript.Instance.transform.localPosition = new Vector3();
            OnSpyingExitEvent?.Invoke(this);
            _interactionStarted = false;
        }
    }

    public override void Interact(InteractorScript interactorScript)
    {
        SetHelperMode(HelperMode.Interaction);

        if (PlayerScript.Instance.PlayerActionState == PlayerActionState.Normal)
        {
            if (IsTriggered())
            {
                if (_interactionStarted == false)
                {
                    _interactionStarted = true;
                    PlayerCameraTrackerScript.Instance.transform.position = _teleporterScript.ReturnTeleportPosition(PlayerScript.Instance);
                    OnSpyingStartEvent?.Invoke(_teleporterScript.ReturnTeleportPosition(PlayerScript.Instance), this);
                }

                _interactionStarted = true;
            }
            else
            {
                if (_interactionStarted)
                {
                    PlayerCameraTrackerScript.Instance.transform.localPosition = new Vector3();
                    OnSpyingExitEvent?.Invoke(this);
                }

                _interactionStarted = false;
            }
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using Kit.Effects;
using Kit.UI;
using Kit.Interaction;

public enum VentilationDirection
{
    Up,
    Down,
    Left,
    Right
}

public enum VentilationPathType
{
    Vertical,
    Horizontal
}

[System.Serializable]
public class VentilationPath
{
    [System.NonSerialized]
    public VentilationPathType ventilationPathType;
    [System.NonSerialized]
    public List<VentilationScript> ventilationScripts = new List<VentilationScript>();
}

[System.Serializable]
public class VTag
{
    public VentilationScript connectedVentilationScript;
    [FormerlySerializedAs("direction")] 
    public VentilationDirection _ventilationDirection;
}

public class VentilationScript : GLKeyInteractableObjectScript
{
    [Header("Main variables")]
    public int ventilationTag;
    [Header("Set either this for ventilation paths")]
    public List<VTag> otherVTags = new List<VTag>();
    [Header("Or this for instant teleport")]
    [SerializeField]
    private bool _teleportInstantly;
    [FormerlySerializedAs("teleportingVentilationScript")]
    [SerializeField]
    private VentilationScript _teleportingVentilationScript;
    [SerializeField]
    private Vector2 _teleportingPosition;
    [Space(10f)]
    [Tooltip("If enabled, is active only when player is crouching")]
    public bool isOfHiddenType = false;
    public bool isOnShelf = false;
    [Tooltip("If enabled, will be half opaque indicating that this ventilation is on the wall closer to the camera that the main character (depricated)")]
    public bool isInternal = false;
    [SerializeField]
    private List<TransparencyScript> _blackoutOverlayTransparencyScripts = new();

    [SerializeField]
    private List<VentilationPortalScript> _ventilationPortals = new();
    public List<VentilationPortalScript> VentilationPortals => _ventilationPortals;

    [Header("Debug")]
    [System.NonSerialized]
    public float opacity;

    [System.NonSerialized]
    public List<VentilationPath> ventilationPaths = new List<VentilationPath>();

    private Animator _animator;

    public delegate void OnVentilationEnter();
    public static OnVentilationEnter OnVentilationEnterEvent;

    public delegate void OnVentilationExit();
    public static OnVentilationExit OnVentilationExitEvent;

    protected override void Awake()
    {
        base.Awake();

        for (int i = 0; i < otherVTags.Count; i++)
        {
            VentilationPath ventilationPath = new VentilationPath();

            if (otherVTags[i]._ventilationDirection is VentilationDirection.Down or VentilationDirection.Up)
            {
                ventilationPath.ventilationPathType = VentilationPathType.Vertical;
            }
            else
            {
                ventilationPath.ventilationPathType = VentilationPathType.Horizontal;
            }

            ventilationPath.ventilationScripts.Add(this);
            ventilationPath.ventilationScripts.Add(otherVTags[i].connectedVentilationScript);

            ventilationPaths.Add(ventilationPath);
        }

        _animator = GetComponent<Animator>();
        VentilationBlackoutScript.OnBlackoutActivatedEvent += OnEnableBlackout;
        VentilationBlackoutScript.OnBlackoutDeactivatedEvent += OnDisableBlackout;
    }

    protected override void Start()
    {
        base.Start();

        if (isInternal == false)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, 8f);
            opacity = 1f;
        }
        else
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, -8f);
            opacity = 0.75f;
        }

        OnDisableBlackout();
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        VentilationBlackoutScript.OnBlackoutActivatedEvent -= OnEnableBlackout;
        VentilationBlackoutScript.OnBlackoutDeactivatedEvent -= OnDisableBlackout;
    }

    private void OnEnableBlackout()
    {
        foreach (TransparencyScript blackoutOverlayTransparencyScript in _blackoutOverlayTransparencyScripts)
        {
            blackoutOverlayTransparencyScript.IsShowed = true;
        }
    }

    private void OnDisableBlackout()
    {
        foreach (TransparencyScript blackoutOverlayTransparencyScript in _blackoutOverlayTransparencyScripts)
        {
            blackoutOverlayTransparencyScript.IsShowed = false;
        }
    }

    public override bool IsInteractivityBlocked()
    {
        if (PlayerScript.Instance.PlayerActionState == PlayerActionState.ActiveCombat || 
            PlayerScript.Instance.PlayerPositionState == PlayerPositionState.InHideout ||
            PlayerScript.Instance.IsTransportingHumanoid)
        {
            return true;
        }

        if (PlayerScript.Instance.PlayerPositionState == PlayerPositionState.InVentilation)
        {
            if (Vector2.Distance(gameObject.transform.position, PlayerScript.Instance.Position()) > 1f)
            {
                return true;
            }
        }
        else
        {
            if (PlayerScript.Instance.MovementType == MovementType.Running ||
                (isOfHiddenType && PlayerScript.Instance.MovementType != MovementType.Crouching))
            {
                return true;
            }
        }

        return base.IsInteractivityBlocked();
    }

    public void PlayAnimation()
    {
        if (_animator != null)
        {
            _animator.Play("Close");
        }
    }

    protected override void Action(InteractorScript interactorScript)
    {
        base.Action(interactorScript);

        if (PlayerScript.Instance.PlayerPositionState == PlayerPositionState.InVentilation)
        {
            PlayerScript.Instance.SetPlayerPositionState(PlayerPositionState.Normal);
            PlayerScript.Instance.RigidBody.gravityScale = 1f;
            PlayerScript.Instance.RigidBody.simulated = true;
            PlayerScript.Instance.RigidBody.bodyType = RigidbodyType2D.Dynamic;
            PlayerScript.Instance.GetComponent<Collider2D>().enabled = true;
            PlayerScript.Instance.SetPosition(gameObject.transform.position.x, gameObject.transform.position.y);
            PlayerScript.Instance.CurrentVentilationPath = null;

            OnVentilationExitEvent?.Invoke();

            PlayAnimation();
        }
        else
        {
            if (_teleportInstantly == false)
            {
                PlayerScript.Instance.SetPlayerPositionState(PlayerPositionState.InVentilation);
                PlayerScript.Instance.RigidBody.gravityScale = 0f;
                PlayerScript.Instance.GetComponent<Collider2D>().enabled = false;
                PlayerScript.Instance.SetPosition(transform.position.x, transform.position.y);

                OnVentilationEnterEvent?.Invoke();

                PlayAnimation();
            }
            else
            {
                if (_teleportingVentilationScript != null)
                {
                    PlayerScript.Instance.Teleport(_teleportingVentilationScript.gameObject.transform.position);
                    PlayerScript.Instance.RigidBody.velocity = Vector2.zero;
                }
                else
                {
                    PlayerScript.Instance.Teleport(_teleportingPosition);
                }

                EffectsScript.Instance.BlackScreenTransition.Play();
                PlayAnimation();
                _teleportingVentilationScript.PlayAnimation();
            }
        }
    }
}

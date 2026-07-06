using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.Saving;
using Kit.Effects;
using Kit.UI;
using Kit.Interaction;

public enum HelperForAreaCoverType
{
    Static,
    Dynamic
}

public class AreaCoverScript : GLKeyInteractableObjectScript, ISaveable
{
    [Header("AreaCoverScript")]
    [SerializeField]
    private HelperForAreaCoverType _helperForAreaCoverType;

    [SerializeField]
    private List<Transform> _helperPositions = new List<Transform>(); // Show if AreaCoverType == ButtonNeededToHideDynamic

    [SerializeField]
    private float _playerExtraDepth = 1f;
    public float PlayerExtraDepth => _playerExtraDepth;

    [SerializeField]
    private int _coverTag;
    public int CoverTag => _coverTag;

    [Header("Debug")]
    private bool _isBeingUsed = false;
    public bool IsBeingUsed => _isBeingUsed;

    private bool _isStayingInside = false;

    private BoxCollider2D _boxCollider2D;

    protected override void Awake()
    {
        base.Awake();
    }

    public override bool IsInteractivityBlocked()
    {
        if (PlayerScript.Instance.PlayerActionState == PlayerActionState.ActiveCombat ||
            PlayerScript.Instance.PlayerPositionState == PlayerPositionState.InVentilation ||
            PlayerScript.Instance.IsTransportingHumanoid)
        {
            return true;
        }

        return base.IsInteractivityBlocked();
    }

    public void TryExitAreaCover()
    {
        if (_isBeingUsed == false)
        {
            return;
        }

        _isStayingInside = false;

        if (PlayerScript.Instance.PlayerPositionState == PlayerPositionState.InArea)
        {
            PlayerScript.Instance.SetPlayerPositionState(PlayerPositionState.Normal);
        }

        _isBeingUsed = false;
    }

    public override void Interact(InteractorScript interactorScript)
    {
        _isStayingInside = true;

        if (PlayerScript.Instance.PlayerActionState == PlayerActionState.Combat)
        {
            TryExitAreaCover();
            return;
        }

        SetHelperMode(HelperMode.Interaction);

        if (PlayerScript.Instance.PlayerPositionState != PlayerPositionState.InArea)
        {
            if (IsTriggered())
            {
                if ((_isBeingUsed == false) && (PlayerScript.Instance.PlayerActionState == PlayerActionState.Normal))
                {
                    _isBeingUsed = true;
                    PlayerScript.Instance.SetPlayerPositionState(PlayerPositionState.InArea);
                    PlayerScript.Instance.SetMovementType(MovementType.Crouching);
                    EffectsScript.Instance.BlackScreenTransition.Play();
                }
            }
        }
        else
        {
            if (IsTriggered())
            {
                if (_isBeingUsed)
                {
                    _isBeingUsed = false;
                    PlayerScript.Instance.SetPlayerPositionState(PlayerPositionState.Normal);
                    EffectsScript.Instance.BlackScreenTransition.Play();
                }
            }
        }
    }

    private void OnDisable()
    {
        TryExitAreaCover();
    }

    private void UpdateHelper()
    {
        if (IsNonInteractable())
        {
            return;
        }

        if (IsInteractivityBlocked())
        {
            return;
        }

        if (_isStayingInside == false)
        {
            return;
        }

        if (_helperForAreaCoverType == HelperForAreaCoverType.Dynamic)
        {
            if (_helperPositions.Count == 0)
            {
                Debug.LogError("AreaCoverType is ButtonNeededToHideDynamic, but no helper positions found!");
                return;
            }

            Transform closestHelperPosition = _helperPositions[0];
            float minDistance = Vector2.Distance(PlayerScript.Instance.Position(), _helperPositions[0].position);

            for (int i = 1; i < _helperPositions.Count; i++)
            {
                float distance = Vector2.Distance(PlayerScript.Instance.Position(), _helperPositions[0].position);

                if (distance < minDistance)
                {
                    minDistance = distance;
                    closestHelperPosition = _helperPositions[i];
                }
            }

            HelperScript.gameObject.transform.position = new Vector3(closestHelperPosition.position.x, closestHelperPosition.position.y, HelperScript.gameObject.transform.position.z);
        }
    }

    private void Update()
    {
        UpdateHelper();
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool("AreaCover" + _coverTag + "IsBeingUsed", _isBeingUsed, sceneSensitive: true);
    }

    public void Load()
    {
        _isBeingUsed = SaveSystem.SavePrefs.GetBool("AreaCover" + _coverTag + "IsBeingUsed", sceneSensitive: true);
    }
}

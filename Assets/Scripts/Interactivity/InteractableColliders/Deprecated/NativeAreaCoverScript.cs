using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.UI;

[RequireComponent(typeof(Collider2D))]
public class NativeAreaCoverScript : MonoBehaviour
{
    [SerializeField]
    private float _playerExtraDepth = 1f;
    public float PlayerExtraDepth => _playerExtraDepth;

    private bool _isBeingUsed = false;
    public bool IsBeingUsed => _isBeingUsed;

    private bool IsInteractivityBlocked()
    {
        if ((PlayerScript.Instance.PlayerActionState == PlayerActionState.ActiveCombat) || (PlayerScript.Instance.PlayerPositionState == PlayerPositionState.InVentilation) ||
            (UIScript.Instance.CurrentUIModeScript != null) || PlayerScript.Instance.IsTransportingHumanoid)
        {
            return true;
        }

        return false;
    }

    private void TryExitAreaCover()
    {
        if (_isBeingUsed == false)
        {
            return;
        }

        if (PlayerScript.Instance.PlayerPositionState == PlayerPositionState.InArea)
        {
            PlayerScript.Instance.SetPlayerPositionState(PlayerPositionState.Normal);
        }

        _isBeingUsed = false;
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (IsInteractivityBlocked())
        {
            return;
        }

        if ((PlayerScript.Instance.PlayerActionState == PlayerActionState.Normal) && (PlayerScript.Instance.MovementType != MovementType.Running))
        {
            PlayerScript.Instance.SetPlayerPositionState(PlayerPositionState.InArea);
        }
        else
        {
            TryExitAreaCover();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        TryExitAreaCover();
    }

    private void OnDisable()
    {
        TryExitAreaCover();
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class GarbageTeleportation
{
    [SerializeField]
    private bool _shouldTeleportPlayer = false;
    public bool ShouldTeleportPlayer => _shouldTeleportPlayer;

    [SerializeField]
    private Transform _teleportTransform;
    public Transform TeleportTransform => _teleportTransform;
}

public class GarbageDisposalScript : MonoBehaviour
{
    public static GarbageDisposalScript Current = null;

    [SerializeField]
    private bool _isFlipped = false;

    [SerializeField]
    private Transform _lowerTransform;
    public Transform LowerTransform => _lowerTransform;

    [SerializeField]
    private Transform _upperTransform;
    public Transform UpperTransform => _upperTransform;

    [SerializeField]
    private GarbageTeleportation _garbageTeleportation;
    public GarbageTeleportation GarbageTeleportation => _garbageTeleportation;

    public void Enter(GarbageDisposalEntranceScript garbageDisposalEntranceScript)
    {
        PlayerScript.Instance.SetPlayerPositionState(PlayerPositionState.InGarbageDisposal);
        PlayerScript.Instance.RigidBody.gravityScale = 0f;
        PlayerScript.Instance.GetComponent<Collider2D>().enabled = false;
        PlayerScript.Instance.SetPosition(garbageDisposalEntranceScript.transform.position.x, garbageDisposalEntranceScript.transform.position.y);

        PlayerScript.Instance.RigidBody.velocity = new Vector2(0, 0);

        GarbageDisposalScript.Current = this;
    }

    public void Leave()
    {
        Leave(null);
    }

    public void Leave(GarbageDisposalEntranceScript garbageDisposalEntranceScript)
    {
        PlayerScript.Instance.SetPlayerPositionState(PlayerPositionState.Normal);
        PlayerScript.Instance.RigidBody.gravityScale = 1f;
        PlayerScript.Instance.GetComponent<Collider2D>().enabled = true;

        if (garbageDisposalEntranceScript != null)
        {
            PlayerScript.Instance.SetPosition(garbageDisposalEntranceScript.transform.position.x, garbageDisposalEntranceScript.transform.position.y);
        }

        GarbageDisposalScript.Current = null;
    }
}

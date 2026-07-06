using System;
using System.Collections.Generic;
using UnityEngine;

public class BlockingOutlineObjectScript : MonoBehaviour
{
    private static List<BlockingOutlineObjectScript> _visible = new();
    public static IReadOnlyList<BlockingOutlineObjectScript> Visible => _visible;

    private SpriteRenderer _spriteRenderer;
    public SpriteRenderer SpriteRenderer => _spriteRenderer;

    private bool _needsBlockingUpdate;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();

        if (_spriteRenderer == null)
        {
            Debug.LogError($"BlockingOutlineObjectScript on {gameObject.name} requires either a SpriteRenderer component.", this);
        }
    }

    public bool IsBlocking(BlockedOutlineObjectScript blockedOutlineObjectScript)
    {
        if (blockedOutlineObjectScript != null)
        {
            var blockedTransform = blockedOutlineObjectScript.transform;
            var blockedBounds = blockedTransform.GetComponent<SpriteRenderer>().bounds;

            var thisBounds = GetComponent<SpriteRenderer>().bounds;

            return thisBounds.min.x <= blockedBounds.max.x &&
                   thisBounds.max.x >= blockedBounds.min.x && thisBounds.min.y <= blockedBounds.max.y &&
                   thisBounds.max.y >= blockedBounds.min.y;
        }

        return false;
    }

    private void OnBecameVisible()
    {
        _visible.Add(this);

        foreach (BlockedOutlineObjectScript blockedOutlineObjectScript in BlockedOutlineObjectScript.Visible)
        {
            blockedOutlineObjectScript.UpdateBeingBlockedFor(this);
        }
    }

    private void OnBecameInvisible()
    {
        _visible.Remove(this);

        foreach (BlockedOutlineObjectScript blockedOutlineObjectScript in BlockedOutlineObjectScript.Visible)
        {
            blockedOutlineObjectScript.UpdateBeingBlockedFor(this);
        }
    }
}

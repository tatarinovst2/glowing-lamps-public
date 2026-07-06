using System.Collections.Generic;
using UnityEngine;

public class BlockedOutlineObjectScript : MonoBehaviour
{
    private static readonly List<BlockedOutlineObjectScript> _visible = new();
    public static IReadOnlyList<BlockedOutlineObjectScript> Visible => _visible;

    [SerializeField]
    private GameObject _outlineObject;

    private SpriteRenderer _spriteRenderer;
    public SpriteRenderer SpriteRenderer => _spriteRenderer;

    private List<BlockingOutlineObjectScript> _blockedBy = new();

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnBecameVisible()
    {
        if (!_visible.Contains(this))
        {
            _visible.Add(this);
        }

        UpdateBeingBlocked();
    }

    private void OnBecameInvisible()
    {
        _visible.Remove(this);

        if (_outlineObject != null)
        {
            _outlineObject.SetActive(false);
        }
    }

    private void UpdateBeingBlocked()
    {
        _blockedBy.Clear();

        foreach (BlockingOutlineObjectScript blocker in BlockingOutlineObjectScript.Visible)
        {
            if (blocker.IsBlocking(this))
            {
                _blockedBy.Add(blocker);
            }
        }

        if (_outlineObject != null)
        {
            _outlineObject.SetActive(_blockedBy.Count > 0);
        }
    }

    public void UpdateBeingBlockedFor(BlockingOutlineObjectScript blockingObject)
    {
        if (blockingObject == null || blockingObject.SpriteRenderer == null)
        {
            return;
        }

        if (blockingObject.SpriteRenderer.isVisible == false)
        {
            _blockedBy.Remove(blockingObject);
        }

        if (blockingObject.IsBlocking(this) && _blockedBy.Contains(blockingObject) == false)
        {
            _blockedBy.Add(blockingObject);
        }

        if (_outlineObject != null)
        {
            _outlineObject.SetActive(_blockedBy.Count > 0);
        }
    }
}

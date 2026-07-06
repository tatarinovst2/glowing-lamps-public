using System;
using System.Collections.Generic;
using Kit.Saving;
using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(ObjectAdderScript))]
public class DoorBlockerScript : MonoBehaviour, ITeleporterAndDoorBlocking, ISaveable
{
    [SerializeField]
    private Sprite _defaultSprite;
    public Sprite DefaultSprite => _defaultSprite;
    [SerializeField]
    private Sprite _blockingTeleporterSprite;
    public Sprite BlockingTeleporterSprite => _blockingTeleporterSprite;
    [SerializeField]
    private Sprite _blockingDoorFromLeftSprite;
    public Sprite BlockingDoorFromLeftSprite => _blockingDoorFromLeftSprite;
    [SerializeField]
    private Sprite _blockingDoorFromRightSprite;
    public Sprite BlockingDoorFromRightSprite => _blockingDoorFromRightSprite;

    [SerializeField]
    private bool _becomeStaticWhenBlocking = true;
    [SerializeField]
    private List<GameObject> _objectToDisableWhenBlocking;
    [SerializeField]
    private bool _resetScaleWhenPickedUp = true;

    private SpriteRenderer _spriteRenderer;
    private Collider2D _collider2D;
    private Rigidbody2D _rigidbody2D;
    private ObjectAdderScript _objectAdderScript;

    private TeleporterScript _blockedTeleporterScript;
    private DoorScript _blockedDoorScript;

    private bool _wasStatic;
    private bool _shouldBeStatic;

    private LayerMask _moveAwayLayerMask;
    private readonly RaycastHit2D[] _moveAwayHits = new RaycastHit2D[8];

    private const float MoveAwayMaxDistance = 1f;
    private const float MoveAwayClearance = 0.02f;
    private const float MoveAwayMinDistance = 0.05f;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _objectAdderScript = GetComponent<ObjectAdderScript>();
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _collider2D = GetComponent<Collider2D>();

        _moveAwayLayerMask = LayerMask.GetMask("Ground", "Walls", "Stairs", "GroundOnlyForObjects");

        if (_rigidbody2D != null)
        {
            _wasStatic = _rigidbody2D.bodyType == RigidbodyType2D.Static;
        }

        if (TryGetComponent<ObjectAdderScript>(out ObjectAdderScript objectAdderScript))
        {
            objectAdderScript.OnObjectAdderTakenEvent += OnObjectAdderTaken;
        }
    }

    private void OnDestroy()
    {
        if (TryGetComponent<ObjectAdderScript>(out ObjectAdderScript objectAdderScript))
        {
            objectAdderScript.OnObjectAdderTakenEvent -= OnObjectAdderTaken;
        }
    }

    private void OnObjectAdderTaken()
    {
        RestoreDefaults();

        if (_resetScaleWhenPickedUp)
        {
            transform.localScale = Vector3.one;
        }
    }

    public static TeleporterScript GetPossibleTeleporterFor(Vector2 position)
    {
        TeleporterScript teleporter = null;

        foreach (TeleporterScript teleporterScript in MainScript.Instance.TeleporterScripts)
        {
            if (teleporterScript.IsBlockedByObject)
            {
                continue;
            }

            if (teleporterScript.TeleporterState is TeleporterState.Smashed)
            {
                continue;
            }

            if (Vector2.Distance(teleporterScript.transform.position, position) < 0.4f)
            {
                teleporter = teleporterScript;
                break;
            }
        }

        return teleporter;
    }

    public static DoorScript GetPossibleDoorFor(Vector2 position)
    {
        DoorScript door = null;

        foreach (DoorScript doorScript in MainScript.Instance.DoorScripts)
        {
            if (doorScript.IsBlockedByObject)
            {
                continue;
            }

            if (doorScript.DoorState is DoorState.OpenedLeft or DoorState.OpenedRight)
            {
                continue;
            }

            if (Vector2.Distance(doorScript.transform.position, position) < 0.8f)
            {
                door = doorScript;
                break;
            }
        }

        return door;
    }

    public void GetMovedAway(BotScript botScript)
    {
        if (botScript == null)
        {
            Debug.LogError("BotScript is null, cannot move away from bot.");
            RestoreDefaults();
            return;
        }

        Vector2 oppositeDirection = ((Vector2)transform.position - botScript.Position()).x >= 0f ? Vector2.right : Vector2.left;

        bool preferredPossible = TryGetMoveAwayCandidate(oppositeDirection, out Vector3 oppositeDirectionPosition, out float preferredMove);
        bool otherPossible = TryGetMoveAwayCandidate(-oppositeDirection, out Vector3 otherDirectionPosition, out float otherMove);

        if (preferredPossible && (otherPossible == false || preferredMove >= otherMove))
        {
            transform.position = oppositeDirectionPosition;
        }
        else if (otherPossible)
        {
            transform.position = otherDirectionPosition;
        }

        RestoreDefaults();
    }

    private bool TryGetMoveAwayCandidate(Vector2 direction, out Vector3 candidatePosition, out float movedDistance)
    {
        Vector3 start = transform.position;
        candidatePosition = start;
        movedDistance = 0f;

        float halfWidth = GetHalfWidth();
        float castDistance = MoveAwayMaxDistance + halfWidth;

        int hitCount = Physics2D.RaycastNonAlloc(start, direction, _moveAwayHits, castDistance, _moveAwayLayerMask);
        float furthestCastDistance = castDistance;

        for (int i = 0; i < hitCount; i++)
        {
            RaycastHit2D hit = _moveAwayHits[i];

            if (hit.collider == null)
            {
                continue;
            }

            if (hit.distance < furthestCastDistance)
            {
                furthestCastDistance = hit.distance;
            }
        }

        float allowedMoveAwayDistance = furthestCastDistance - halfWidth - MoveAwayClearance;
        allowedMoveAwayDistance = Mathf.Clamp(allowedMoveAwayDistance, 0f, MoveAwayMaxDistance);

        if (allowedMoveAwayDistance < MoveAwayMinDistance)
        {
            return false;
        }

        movedDistance = allowedMoveAwayDistance;
        candidatePosition = start + (Vector3)(direction.normalized * allowedMoveAwayDistance);
        return true;
    }

    private float GetHalfWidth()
    {
        if (TryGetComponent<PlaceableScript>(out PlaceableScript placeableWeapon))
        {
            return Mathf.Max(0.005f, placeableWeapon.HalfWidth);
        }

        if (_collider2D != null)
        {
            return Mathf.Max(0.005f, _collider2D.bounds.extents.x);
        }

        Debug.LogError("DoorBlockerScript: Cannot determine half width, no ObjectPlaceableWeaponScript or Collider2D found. " +
                       "Defaulting to 0.1f.");
        return 0.1f;
    }

    public void RestoreDefaults()
    {
        _spriteRenderer.sprite = _defaultSprite;

        if (_blockedTeleporterScript)
        {
            _blockedTeleporterScript.SetIsBlockedByObject(false);
            _blockedTeleporterScript = null;
        }

        if (_blockedDoorScript)
        {
            _blockedDoorScript.RemoveBlocking(this);
            _blockedDoorScript = null;
        }

        //

        SetRigidbodyShouldBeStatic(false);
        SetCollidersActivity(true);
    }

    public void BlockTeleporter(TeleporterScript teleporterScript)
    {
        if (teleporterScript == null)
        {
            Debug.LogError("TeleporterScript is null, cannot block teleporter.");
            return;
        }

        teleporterScript.SetIsBlockedByObject(true, this);
        _blockedTeleporterScript = teleporterScript;
        _spriteRenderer.sprite = _blockingTeleporterSprite;

        //

        SetRigidbodyShouldBeStatic(true);
    }

    public void BlockDoor(DoorScript doorScript)
    {
        if (doorScript == null)
        {
            Debug.LogError("DoorScript is null, cannot block door.");
            return;
        }

        if (PlayerScript.Instance.Position().x < doorScript.transform.position.x)
        {
            _spriteRenderer.sprite = _blockingDoorFromLeftSprite;
            doorScript.SetIsBlockedByObjectLeft(true, this);
        }
        else
        {
            _spriteRenderer.sprite = _blockingDoorFromRightSprite;
            doorScript.SetIsBlockedByObjectRight(true, this);
        }

        _blockedDoorScript = doorScript;

        //

        SetCollidersActivity(false);
        SetRigidbodyShouldBeStatic(true);
    }

    private void SetCollidersActivity(bool isActive)
    {
        if (_collider2D != null)
        {
            _collider2D.enabled = isActive;
        }

        foreach (GameObject objectToDisable in _objectToDisableWhenBlocking)
        {
            objectToDisable.SetActive(isActive);
        }
    }

    private void SetRigidbodyShouldBeStatic(bool shouldBeStatic)
    {
        if (_rigidbody2D != null)
        {
            if (shouldBeStatic && _shouldBeStatic == false)
            {
                _wasStatic = _rigidbody2D.bodyType == RigidbodyType2D.Static;
            }

            _shouldBeStatic = shouldBeStatic;

            if (shouldBeStatic == false)
            {
                _rigidbody2D.bodyType = _wasStatic ? RigidbodyType2D.Static : RigidbodyType2D.Dynamic;
            }
            else
            {
                _rigidbody2D.bodyType = RigidbodyType2D.Static;
            }
        }
    }

    public void Save()
    {
        if (_blockedTeleporterScript != null)
        {
            SaveSystem.SavePrefs.SetInt($"Object{_objectAdderScript.ObjectTag}BlockedTeleporterTag",
                _blockedTeleporterScript.TeleporterTag, sceneSensitive: true);
        }

        if (_blockedDoorScript != null)
        {
            SaveSystem.SavePrefs.SetInt($"Object{_objectAdderScript.ObjectTag}BlockedDoorTag",
                _blockedDoorScript.DoorTag, sceneSensitive: true);
        }
    }

    public void Load()
    {
        if (SaveSystem.SavePrefs.HasKey($"Object{_objectAdderScript.ObjectTag}BlockedTeleporterTag", sceneSensitive: true))
        {
            int blockedTeleporterTag = SaveSystem.SavePrefs.GetInt($"Object{_objectAdderScript.ObjectTag}BlockedTeleporterTag", sceneSensitive: true);

            foreach (TeleporterScript teleporterScript in MainScript.Instance.TeleporterScripts)
            {
                if (teleporterScript.TeleporterTag == blockedTeleporterTag)
                {
                    BlockTeleporter(teleporterScript);
                    break;
                }
            }
        }

        if (SaveSystem.SavePrefs.HasKey($"Object{_objectAdderScript.ObjectTag}BlockedDoorTag", sceneSensitive: true))
        {
            int blockedDoorTag = SaveSystem.SavePrefs.GetInt($"Object{_objectAdderScript.ObjectTag}BlockedDoorTag", sceneSensitive: true);

            foreach (DoorScript doorScript in MainScript.Instance.DoorScripts)
            {
                if (doorScript.DoorTag == blockedDoorTag)
                {
                    BlockDoor(doorScript);
                    break;
                }
            }
        }
    }
}

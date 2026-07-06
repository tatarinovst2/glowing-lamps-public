using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class TwoDMovementUnit
{
    [SerializeField]
    private HumanoidScript _humanoidScript;
    public HumanoidScript HumanoidScript => _humanoidScript;

    [SerializeField]
    private GameObject _fakeGround;
    public GameObject FakeGround => _fakeGround;

    private EdgeCollider2D _fakeGroundEdgeCollider;
    public EdgeCollider2D FakeGroundEdgeCollider => _fakeGroundEdgeCollider;

    private TwoDMovementEdgeColliderScript _twoDMovementEdgeColliderScript;
    public TwoDMovementEdgeColliderScript TwoDMovementEdgeColliderScript => _twoDMovementEdgeColliderScript;

    private float _timeLeftToWaitForEdgeCollision = 0f;
    public float TimeLeftToWaitForEdgeCollision => _timeLeftToWaitForEdgeCollision;

    public void SetTimeLeftToWaitForEdgeCollision(float time)
    {
        _timeLeftToWaitForEdgeCollision = time;
    }

    public TwoDMovementUnit(HumanoidScript humanoidScript, GameObject fakeGround)
    {
        _humanoidScript = humanoidScript;
        _fakeGround = fakeGround;

        if (_fakeGround == null)
        {
            Debug.LogError("Fake ground cannot be null.");
            return;
        }

        _fakeGroundEdgeCollider = _fakeGround.GetComponent<EdgeCollider2D>();

        if (_fakeGroundEdgeCollider == null)
        {
            Debug.LogError("Fake ground prefab must have an EdgeCollider2D component.");
            return;
        }

        _twoDMovementEdgeColliderScript = _fakeGround.GetComponent<TwoDMovementEdgeColliderScript>();
        
        if (_twoDMovementEdgeColliderScript == null)
        {
            Debug.LogError("Fake ground prefab must have a TwoDMovementEdgeColliderScript component.");
            return;
        }

        InitializeCollisions();
    }

    private void InitializeCollisions()
    {
        foreach (HumanoidScript humanoidScript in MainScript.Instance.HumanoidScripts)
        {
            Collider2D humanoidCollider = humanoidScript.CapsuleCollider;

            if (humanoidCollider != null)
            {
                Physics2D.IgnoreCollision(_fakeGroundEdgeCollider, humanoidCollider, true);
            }
            else
            {
                Debug.LogWarning($"Humanoid {humanoidScript.name} does not have a Collider2D component.");
            }
        }
    }

    public void SetIgnoreCollisionWithHumanoid(bool ignore)
    {
        Physics2D.IgnoreCollision(_fakeGroundEdgeCollider, _humanoidScript.CapsuleCollider, ignore);
    }

    public void SetFakeGroundPositionY(float y)
    {
        Vector3 position = _fakeGround.transform.position;
        position.y = y;
        _fakeGround.transform.position = position;
    }

    public void IncrementFakeGroundPositionY(float increment)
    {
        Vector3 position = _fakeGround.transform.position;
        position.y += increment;
        _fakeGround.transform.position = position;
    }

    public void OuterUpdate()
    {
        if (_timeLeftToWaitForEdgeCollision > 0f)
        {
            _timeLeftToWaitForEdgeCollision -= Time.deltaTime;

            if (_timeLeftToWaitForEdgeCollision <= 0f)
            {
                SetIgnoreCollisionWithHumanoid(true);
            }
        }
    }
}

public class TwoDMovementZoneScript : MonoBehaviour
{
    private static List<TwoDMovementZoneScript> _active = new();
    public static List<TwoDMovementZoneScript> Active => _active;

    [SerializeField]
    private GameObject _fakeGroundPrefab;
    [SerializeField]
    private float _offset = 1 / 30f;

    private List<TwoDMovementUnit> _twoDMovementUnits = new();

    public TwoDMovementUnit GetTwoDMovementUnit(HumanoidScript humanoidScript)
    {
        foreach (TwoDMovementUnit unit in _twoDMovementUnits)
        {
            if (unit.HumanoidScript == humanoidScript)
            {
                return unit;
            }
        }

        return null;
    }

    private BoxCollider2D _boxCollider2D;

    private void Awake()
    {
        _boxCollider2D = GetComponent<BoxCollider2D>();

        if (_boxCollider2D == null)
        {
            Debug.LogError("BoxCollider2D component is missing on the TwoDMovementZoneScript GameObject.");
        }
    }

    private void OnEnable()
    {
        if (!_active.Contains(this))
        {
            _active.Add(this);
        }
    }

    private void OnDisable()
    {
        if (_active.Contains(this))
        {
            _active.Remove(this);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        HumanoidScript humanoidScript = other.GetComponent<HumanoidScript>();

        if (humanoidScript != null)
        {
            TwoDMovementUnit existingUnit = GetTwoDMovementUnit(humanoidScript);

            if (existingUnit != null)
            {
                if (existingUnit.TimeLeftToWaitForEdgeCollision <= 0f)
                {
                    humanoidScript.SetTwoDMovementZoneScript(this);
                }

                return;
            }

            humanoidScript.SetTwoDMovementZoneScript(this);

            GameObject fakeGround = GetNewFakeGround();

            if (fakeGround == null)
            {
                Debug.LogError("Failed to create fake ground for humanoid: " + humanoidScript.name);
                return;
            }

            TwoDMovementUnit newUnit = new TwoDMovementUnit(humanoidScript, fakeGround);

            float humanoidYPosition = humanoidScript.transform.position.y;
            float humanoidHeight = humanoidScript.CapsuleCollider.bounds.size.y * 0.5f;

            if (humanoidScript is PlayerScript)
            {
                PlayerScript.Instance.OnHasJumpedChangedEvent += OnPlayerHasJumpedChanged;
                newUnit.TwoDMovementEdgeColliderScript.OnEdgeColliderContactEvent += OnGroundEdgeColliderContact;
            }

            newUnit.SetFakeGroundPositionY(humanoidYPosition - humanoidHeight);

            _twoDMovementUnits.Add(newUnit);
        }
    }

    private void OnDestroy()
    {
        foreach (TwoDMovementUnit unit in _twoDMovementUnits)
        {
            if (unit.HumanoidScript is PlayerScript)
            {
                if (PlayerScript.Instance != null)
                {
                    PlayerScript.Instance.OnHasJumpedChangedEvent -= OnPlayerHasJumpedChanged;
                }

                unit.TwoDMovementEdgeColliderScript.OnEdgeColliderContactEvent -= OnGroundEdgeColliderContact;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        HumanoidScript humanoidScript = other.GetComponent<HumanoidScript>();

        if (humanoidScript != null)
        {
            TwoDMovementUnit unit = GetTwoDMovementUnit(humanoidScript);

            if (unit != null && humanoidScript.TwoDMovementZoneScript == this)
            {
                humanoidScript.SetTwoDMovementZoneScript(null);
            }
        }
    }

    private void OnPlayerHasJumpedChanged(bool hasJumped)
    {
        if (hasJumped && PlayerScript.Instance.TwoDMovementZoneScript == this)
        {
            TwoDMovementUnit unit = GetTwoDMovementUnit(PlayerScript.Instance);

            if (unit == null)
            {
                Debug.LogError("No TwoDMovementUnit found for the PlayerScript.");
                return;
            }

            unit.SetIgnoreCollisionWithHumanoid(false);
            unit.SetTimeLeftToWaitForEdgeCollision(10f);

            PlayerScript.Instance.SetTwoDMovementZoneScript(null);
        }
    }

    private void OnGroundEdgeColliderContact(TwoDMovementEdgeColliderScript edgeColliderScript, // Means player landed on the edge collider
        HumanoidScript humanoidScript)
    {
        if (humanoidScript is PlayerScript)
        {
            if (PlayerScript.Instance.IsJumping) // Player is jumping up. Waiting for the player to descend.
            {
                return;
            }

            TwoDMovementUnit unit = GetTwoDMovementUnit(humanoidScript);

            if (unit == null)
            {
                Debug.LogError("No TwoDMovementUnit found for the PlayerScript.");
                return;
            }

            unit.SetIgnoreCollisionWithHumanoid(true);
            unit.SetTimeLeftToWaitForEdgeCollision(0f);

            PlayerScript.Instance.SetTwoDMovementZoneScript(this);
        }
    }

    public float GetMaxYPosition()
    {
        return transform.position.y + _boxCollider2D.size.y * 0.5f - _offset;
    }

    public float GetMinYPosition()
    {
        return transform.position.y - _boxCollider2D.size.y * 0.5f + _offset;
    }

    public void UpdateFakeGroundPosition(HumanoidScript humanoidScript)
    {
        TwoDMovementUnit unit = GetTwoDMovementUnit(humanoidScript);

        if (unit == null)
        {
            Debug.LogError("No TwoDMovementUnit found for the given HumanoidScript.");
            return;
        }

        float humanoidYPosition = humanoidScript.transform.position.y;
        float humanoidHeight = humanoidScript.CapsuleCollider.size.y * 0.5f;

        unit.SetFakeGroundPositionY(humanoidYPosition - humanoidHeight);
    }

    private GameObject GetNewFakeGround()
    {
        GameObject fakeGround = Instantiate(_fakeGroundPrefab, transform);

        // Make sure the collider length matches the zone size
        EdgeCollider2D edgeCollider = fakeGround.GetComponent<EdgeCollider2D>();

        if (edgeCollider.points.Length != 2)
        {
            Debug.LogError("EdgeCollider2D on the fake ground prefab must have exactly 2 points.");
            return null;
        }

        Vector2[] points = new Vector2[2];
        points[0] = new Vector2(-_boxCollider2D.size.x * 0.5f, 0f);
        points[1] = new Vector2(_boxCollider2D.size.x * 0.5f, 0f);

        edgeCollider.points = points;

        return fakeGround;
    }

    private void LateUpdate()
    {
        foreach (TwoDMovementUnit unit in _twoDMovementUnits)
        {
            unit.OuterUpdate();
        }
    }

    public bool IsPositionInsideZone(Vector3 position)
    {
        float minX = transform.position.x - _boxCollider2D.size.x * 0.5f;
        float maxX = transform.position.x + _boxCollider2D.size.x * 0.5f;
        float minY = transform.position.y - _boxCollider2D.size.y * 0.5f;
        float maxY = transform.position.y + _boxCollider2D.size.y * 0.5f;

        return position.x >= minX && position.x <= maxX && position.y >= minY && position.y <= maxY;
    }
}

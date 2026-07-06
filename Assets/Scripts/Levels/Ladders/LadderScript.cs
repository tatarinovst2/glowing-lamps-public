using System;
using System.Collections;
using System.Collections.Generic;
using RBush;
using UnityEngine;
using UnityEditor;
using UnityEngine.Serialization;

public enum MovementAllowedType
{
    Linear,
    UpDepends,
    DownDepends,
    UpAndDownDepend
}

public enum LadderMovementDirection
{
    Right,
    Left
}

public class LadderScript : MonoBehaviour, ISpatialData
{
    private Envelope _envelope;
    public Envelope Envelope => _envelope;

    [Header("Main variables")]
    [SerializeField]
    private bool _isFlipped;
    public bool IsFlipped => _isFlipped;

    [FormerlySerializedAs("movementAllowedType")]
    [SerializeField]
    private MovementAllowedType _movementAllowedType = MovementAllowedType.Linear;

    [SerializeField]
    private float _upperTransformAreaXDistance = 1.2f;
    public float UpperTransformAreaXDistance => _upperTransformAreaXDistance;

    [SerializeField]
    private float _lowerTransformAreaXDistance = 1.2f;
    public float LowerTransformAreaXDistance => _lowerTransformAreaXDistance;

    [Header("Debug")]
    [SerializeField]
    private float _height = 1.5f;
    [SerializeField]
    private float _width = 2.4f;

    [SerializeField]
    private Transform _upperTransform;
    public Transform UpperTransform => _upperTransform;

    [SerializeField]
	private Transform _lowerTransform;
    public Transform LowerTransform => _lowerTransform;

    private Collider2D _collider;
    public Collider2D Collider => _collider;

    private void Awake()
    {
        _collider = GetComponent<Collider2D>();

        if (_isFlipped == false)
        {
            _envelope = new Envelope(minX: _lowerTransform.position.x - _lowerTransformAreaXDistance,
                minY: _lowerTransform.position.y - 0.1f,
                maxX: _upperTransform.position.x + _upperTransformAreaXDistance,
                maxY: _upperTransform.position.y + 0.1f);
        }
        else
        {
            _envelope = new Envelope(minX: _upperTransform.position.x - _upperTransformAreaXDistance,
                minY: _lowerTransform.position.y - 0.1f,
                maxX: _lowerTransform.position.x + _lowerTransformAreaXDistance,
                maxY: _upperTransform.position.y + 0.1f);
        }
    }

    public void DebugMovementTransforms()
    {
        Vector2 upperPosition = _upperTransform.position;
        Vector2 lowerPosition = _lowerTransform.position;

        Debug.Log("Upper X: " + upperPosition.x + " Upper Y: " + upperPosition.y);
        Debug.Log("Lower X: " + lowerPosition.x + " Lower Y: " + lowerPosition.y);
    }

    public bool IsInsideTheLadderArea(Vector2 position)
    {
        if (position.y > _upperTransform.position.y ||
            position.y < _lowerTransform.position.y ||
            position.x > _upperTransform.position.x ||
            position.x < _lowerTransform.position.x)
        {
            return false;
        }

        if (DistanceToSurface(position) > 0.08f)
        {
            return true;
        }
        
        if (_isFlipped == false && 
            IsToTheLeftOfLine(_lowerTransform.position, _upperTransform.position, position))
        {
            return true;
        }

        return (_isFlipped &&
                IsToTheLeftOfLine(_lowerTransform.position, _upperTransform.position, position) == false);
        
        bool IsToTheLeftOfLine(Vector2 a, Vector2 b, Vector2 vector2)
        {
            return (b.x - a.x) * (vector2.y - a.y) - (b.y - a.y) * (vector2.x - a.x) > 0;
        }
    }

    public float DistanceToSurface(Vector2 position)
    {
        return DistanceToSegment(LowerTransform.position, UpperTransform.position, position);
        
        float DistanceToSegment(Vector2 a, Vector2 b, Vector2 point)
        {
            Vector2 ab = b - a;
            Vector2 ap = point - a;
            Vector2 bp = point - b;

            if (Vector2.Dot(ab, ap) < 0)
            {
                return Vector2.Distance(a, point);
            }

            if (Vector2.Dot(-ab, bp) < 0)
            {
                return Vector2.Distance(b, point);
            }

            return Vector2.Distance(a, point) * Mathf.Sin(Vector2.Angle(ab, ap) * Mathf.Deg2Rad);
        }
    }

    public bool IsMovementForSnappingToLowerTransform(Movement movement)
    {
        if (movement.Up)
        {
            return true;
        }

        if (_movementAllowedType is MovementAllowedType.Linear or MovementAllowedType.UpDepends)
        {
            if ((movement.Right) && (_isFlipped == false))
            {
                return true;
            }
        
            if ((movement.Left) && (_isFlipped))
            {
                return true;
            }
        }

        return false;
    }
    
    public bool IsMovementForSnappingToUpperTransform(Movement movement)
    {
        if (movement.Down)
        {
            return true;
        }

        if (_movementAllowedType is MovementAllowedType.Linear or MovementAllowedType.DownDepends)
        {
            if ((movement.Left) && (_isFlipped == false))
            {
                return true;
            }
        
            if ((movement.Right) && (_isFlipped))
            {
                return true;
            }
        }

        return false;
    }

    public bool IsMovementForLeavingLowerTransform(Movement movement)
    {
        if (movement.Down)
        {
            return true;
        }
        
        if (_movementAllowedType is MovementAllowedType.Linear or MovementAllowedType.UpDepends)
        {
            if ((movement.Left) && (_isFlipped == false))
            {
                return true;
            }
        
            if ((movement.Right) && (_isFlipped))
            {
                return true;
            }
        }

        return false;
    }
    
    public bool IsMovementForLeavingUpperTransform(Movement movement)
    {
        if (movement.Up)
        {
            return true;
        }

        if (_movementAllowedType is MovementAllowedType.Linear or MovementAllowedType.DownDepends)
        {
            if ((movement.Right) && (_isFlipped == false))
            {
                return true;
            }
        
            if ((movement.Left) && (_isFlipped))
            {
                return true;
            }
        }

        return false;
    }

    public Vector2 SnapToNormal(LadderMovementDirection ladderMovementDirection)
    {
        float slopeAngle = GetSlopeAngle();

        return ladderMovementDirection switch
        {
            LadderMovementDirection.Right => ReturnVectorRotatedByAngle(Vector2.right, slopeAngle),
            LadderMovementDirection.Left => ReturnVectorRotatedByAngle(Vector2.left, slopeAngle),
            _ => throw new ArgumentOutOfRangeException(nameof(ladderMovementDirection), ladderMovementDirection, null)
        };
    }
    
    private float GetSlopeAngle()
    {
        Vector2 upperPosition = _upperTransform.position;
        Vector2 lowerPosition = _lowerTransform.position;

        if (lowerPosition.x > upperPosition.x)
        {
            return Mathf.Atan2(lowerPosition.y - upperPosition.y, lowerPosition.x - upperPosition.x) * Mathf.Rad2Deg;
        }
        else
        {
            return Mathf.Atan2(upperPosition.y - lowerPosition.y, upperPosition.x - lowerPosition.x) * Mathf.Rad2Deg;
        }
    }
    
    private static Vector2 ReturnVectorRotatedByAngle(Vector2 vector, float angle)
    {
        float angleRad = angle * Mathf.Deg2Rad;
            
        float x = vector.x * Mathf.Cos(angleRad) - vector.y * Mathf.Sin(angleRad);
        float y = vector.x * Mathf.Sin(angleRad) + vector.y * Mathf.Cos(angleRad);
            
        return new Vector2(x, y);
    }

    public bool IgnoreCollisionByDefault()
    {
        return _movementAllowedType != MovementAllowedType.Linear;
    }

    public void CalculateMovementTransforms()
    {
        /*
         * 
        SpriteRenderer ladderRenderer = GetComponent<SpriteRenderer>();
         * 
        if (isFlipped == false)
        {
            _upperTransform.position = new Vector3(
                (ladderRenderer.bounds.max.x) - 0.27f, //28

                (ladderRenderer.bounds.max.y) + 0.67f,

                transform.position.z);

            _lowerTransform.position = new Vector3(
                (ladderRenderer.bounds.min.x) - 0.5f,

                (ladderRenderer.bounds.min.y) + 0.67f,

                transform.position.z);
        }
        else
        {
            _upperTransform.position = new Vector3(
                (ladderRenderer.bounds.min.x) + 0.41f,

                (ladderRenderer.bounds.max.y) + 0.67f,

                transform.position.z);

            _lowerTransform.position = new Vector3(
                (ladderRenderer.bounds.max.x) + 0.55f,

                (ladderRenderer.bounds.min.y) + 0.67f,

                transform.position.z);
        }
        */

#if UNITY_EDITOR

        EditorUtility.SetDirty(gameObject);

#endif
        Vector3 position = transform.position;
        
        if (_isFlipped == false)
        {
            _upperTransform.localPosition = new Vector3(
                (_width * 0.5f) - 0.273333f, //28

                (_height * 0.5f) + 0.66667f,

                position.z);

            _lowerTransform.localPosition = new Vector3(
                (-_width * 0.5f) - 0.5f,

                (-_height * 0.5f) + 0.66667f,

                position.z);
        }
        else
        {
            _upperTransform.localPosition = new Vector3(
                (-_width * 0.5f) + 0.41f,

                (_height * 0.5f) + 0.66667f,

                position.z);

            _lowerTransform.localPosition = new Vector3(
                (_width * 0.5f) + 0.55f,

                (-_height * 0.5f) + 0.66667f,

                position.z);
        }
    }
}

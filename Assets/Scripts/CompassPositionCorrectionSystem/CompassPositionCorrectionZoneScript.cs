using System.Collections.Generic;
using UnityEngine;

public class CompassPositionCorrectionZoneScript : MonoBehaviour
{
    [SerializeField]
    private Transform _pivotPoint;
    [SerializeField]
    private Vector2 _projectedPivotPosition;
    [SerializeField]
    private float _projectedDepth;

    [SerializeField]
    private List<CompassPositionCorrectionSubzone> _subzones = new();

    private BoxCollider2D _boxCollider2D;

    private void Awake()
    {
        _boxCollider2D = GetComponent<BoxCollider2D>();
        if (_boxCollider2D == null)
        {
            Debug.LogError("BoxCollider2D component is missing on CompassPositionCorrectionZoneScript.");
        }
    }

    public bool IsPositionInsideZone(Vector2 position)
    {
        return _boxCollider2D.OverlapPoint(position);
    }

    public Vector2 GetProjectedPosition(Vector2 worldPosition)
    {
        foreach (var subzone in _subzones)
        {
            if (subzone.IsPositionInsideSubzone(worldPosition))
            {
                return subzone.GetProjectedPosition(worldPosition);
            }
        }

        Vector2 offsetFromPivot = worldPosition - new Vector2(_pivotPoint.position.x, _pivotPoint.position.y);
        return _projectedPivotPosition + offsetFromPivot;
    }

    public float GetCorrectedDepth(Vector2 worldPosition)
    {
        foreach (var subzone in _subzones)
        {
            if (subzone.IsPositionInsideSubzone(worldPosition))
            {
                return subzone.GetProjectedDepth();
            }
        }

        return _projectedDepth;
    }
}

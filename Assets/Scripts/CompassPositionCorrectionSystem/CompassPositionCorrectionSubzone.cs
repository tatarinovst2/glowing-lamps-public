using UnityEngine;

[System.Serializable]
public class CompassPositionCorrectionSubzone
{
    [SerializeField]
    private Transform _pivotPoint;
    [SerializeField]
    private Vector2 _projectedPivotPosition;
    [SerializeField]
    private float _projectedDepth;
    [SerializeField]
    private Transform _lowerLeftCorner;
    [SerializeField]
    private Transform _upperRightCorner;

    public bool IsPositionInsideSubzone(Vector2 position)
    {
        return position.x >= _lowerLeftCorner.position.x &&
               position.x <= _upperRightCorner.position.x &&
               position.y >= _lowerLeftCorner.position.y &&
               position.y <= _upperRightCorner.position.y;
    }

    public Vector2 GetProjectedPosition(Vector2 worldPosition)
    {
        Vector2 offsetFromPivot = worldPosition - new Vector2(_pivotPoint.position.x, _pivotPoint.position.y);
        return _projectedPivotPosition + offsetFromPivot;
    }

    public float GetProjectedDepth()
    {
        return _projectedDepth;
    }
}

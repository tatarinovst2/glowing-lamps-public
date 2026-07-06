using UnityEngine;

public class ClimbableBoxControlScript : MonoBehaviour
{
    [SerializeField]
    private EdgeCollider2D _upCollider;
    [SerializeField]
    private EdgeCollider2D _rightCollider;
    [SerializeField]
    private EdgeCollider2D _downCollider;
    [SerializeField]
    private EdgeCollider2D _leftCollider;

    private EdgeCollider2D[] _allColliders;

    private void Awake()
    {
        _allColliders = new[] { _upCollider, _rightCollider, _downCollider, _leftCollider };
    }

    private void Update()
    {
        UpdateTopCollider();
    }

    private void UpdateTopCollider()
    {
        EdgeCollider2D bestCollider = null;
        float highestDotProduct = float.NegativeInfinity;

        foreach (EdgeCollider2D edgeCollider2D in _allColliders)
        {
            if (edgeCollider2D == null)
            {
                continue;
            }

            Vector2 worldNormal = GetWorldOutwardNormal(edgeCollider2D);
            float dot = Vector2.Dot(worldNormal, Vector2.up);

            if (dot > highestDotProduct)
            {
                highestDotProduct = dot;
                bestCollider = edgeCollider2D;
            }
        }

        foreach (EdgeCollider2D edgeCollider2D in _allColliders)
        {
            if (edgeCollider2D == null)
            {
                continue;
            }

            edgeCollider2D.gameObject.SetActive(edgeCollider2D == bestCollider);
        }
    }

    private Vector2 GetWorldOutwardNormal(EdgeCollider2D col)
    {
        Vector2 p1 = col.transform.TransformPoint(col.points[0]);
        Vector2 p2 = col.transform.TransformPoint(col.points[1]);

        Vector2 edgeDirection = (p2 - p1).normalized;

        Vector2 normal = new Vector2(-edgeDirection.y, edgeDirection.x);

        Vector2 mid = (p1 + p2) * 0.5f;
        Vector2 center = (Vector2)transform.position;
        Vector2 fromCenter = (mid - center).normalized;

        if (Vector2.Dot(normal, fromCenter) < 0f)
        {
            normal = -normal;
        }

        return normal;
    }
}

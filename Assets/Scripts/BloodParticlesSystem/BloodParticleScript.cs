using System;
using Kit.Utility;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D), typeof(Rigidbody2D))]
public class BloodParticleScript : MonoBehaviour
{
    private BoxCollider2D _boxCollider;
    private Rigidbody2D _rigidBody;

    private void Awake()
    {
        _boxCollider = GetComponent<BoxCollider2D>();
        _rigidBody = GetComponent<Rigidbody2D>();
    }

    public void Reset()
    {
        _boxCollider.enabled = true;
        _rigidBody.simulated = true;
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        float halfHeight = _boxCollider.size.y / 2f;
        Vector2 bestPoint = transform.position;
        Vector2 bestNormal = Vector2.up;
        float bestDist = float.MaxValue;

        if (other.gameObject.GetComponent<DoorScript>()) // Can move
        {
            GetComponent<RemoveOnTimeScript>().ForceFinish();
        }

        if (other.collider is EdgeCollider2D edge)
        {
            Vector2[] points = edge.points;

            for (int i = 0; i < points.Length - 1; i++)
            {
                Vector2 p1 = edge.transform.TransformPoint(points[i]);
                Vector2 p2 = edge.transform.TransformPoint(points[i + 1]);

                Vector2 closest = ClosestPointOnLineSegment(p1, p2, transform.position);

                float dist = Vector2.SqrMagnitude((Vector2)transform.position - closest);

                if (dist < bestDist)
                {
                    bestDist = dist;
                    bestPoint = closest;

                    // Compute normal (perpendicular to edge)
                    Vector2 edgeDir = (p2 - p1).normalized;
                    bestNormal = new Vector2(-edgeDir.y, edgeDir.x); // perpendicular

                    // Make sure normal points toward particle
                    if (Vector2.Dot(bestNormal, (Vector2)transform.position - closest) < 0)
                    {
                        bestNormal = -bestNormal;
                    }
                }
            }
        }
        else if (other.collider is BoxCollider2D box)
        {
            Bounds bounds = box.bounds;

            Vector2[] corners = new Vector2[]
            {
                new Vector2(bounds.min.x, bounds.min.y),
                new Vector2(bounds.max.x, bounds.min.y),
                new Vector2(bounds.max.x, bounds.max.y),
                new Vector2(bounds.min.x, bounds.max.y)
            };

            for (int i = 0; i < 4; i++)
            {
                Vector2 p1 = corners[i];
                Vector2 p2 = corners[(i + 1) % 4];

                Vector2 closest = ClosestPointOnLineSegment(p1, p2, transform.position);

                float dist = Vector2.SqrMagnitude((Vector2)transform.position - closest);

                if (dist < bestDist)
                {
                    bestDist = dist;
                    bestPoint = closest;

                    Vector2 edgeDir = (p2 - p1).normalized;
                    bestNormal = new Vector2(-edgeDir.y, edgeDir.x);

                    if (Vector2.Dot(bestNormal, (Vector2)transform.position - closest) < 0)
                    {
                        bestNormal = -bestNormal;
                    }
                }
            }
        }
        else
        {
            bestPoint = other.collider.ClosestPoint(transform.position);

            // fallback normal
            bestNormal = ((Vector2)transform.position - bestPoint).normalized;
        }

        // Snap along surface normal instead of just Y
        transform.position = new Vector3(
            bestPoint.x + bestNormal.x * halfHeight,
            bestPoint.y + bestNormal.y * halfHeight,
            transform.position.z
        );

        _rigidBody.velocity = Vector2.zero;
        _boxCollider.enabled = false;
        _rigidBody.simulated = false;
    }

    // Uses Ax + By + C projection, then clamps to segment
    private Vector2 ClosestPointOnLineSegment(Vector2 p1, Vector2 p2, Vector2 point)
    {
        float A = p2.y - p1.y;
        float B = p1.x - p2.x;
        float C = p2.x * p1.y - p1.x * p2.y;

        float denom = A * A + B * B;

        if (denom == 0f)
        {
            return p1;
        }

        float x = (B * (B * point.x - A * point.y) - A * C) / denom;
        float y = (A * (-B * point.x + A * point.y) - B * C) / denom;

        Vector2 projected = new Vector2(x, y);

        float t = Vector2.Dot(projected - p1, p2 - p1) / (p2 - p1).sqrMagnitude;
        t = Mathf.Clamp01(t);

        return p1 + t * (p2 - p1);
    }
}

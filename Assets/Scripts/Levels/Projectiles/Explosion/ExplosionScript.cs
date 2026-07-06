using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using Random = UnityEngine.Random;
using Kit.Utility;
using Debug = UnityEngine.Debug;

public class ExplosionScript : MonoBehaviour
{
    [Header("Explosion")]
    [SerializeField]
    private float _horizontalRadiusOfPuffs = 2.5f;
    [SerializeField]
    private float _verticalPercentage = 0.7f;
    [SerializeField]
    private int _numberOfMaxSmokes = 64;
    [SerializeField]
    private float _poissonMinDistanceFactor = 1.8f;
    [SerializeField]
    private float _extraY = 0.3f;
    [SerializeField]
    private bool _produceSoundForBots;
    [SerializeField]
    private Vector2 _soundRange = new(8f, 5f);
    [SerializeField]
    private float _soundIntensity = 80f;

    [Header("Puffs")]
    [SerializeField]
    private float _timeToBeActive = 10f;
    [SerializeField]
    private List<GameObject> _smokePuffPrefabs = new();
    [SerializeField]
    private List<GameObject> _objectsToSpawn = new();

    public delegate void OnExplode(ExplosionScript explosionScript);
    public static event OnExplode OnExplodeEvent;

    private List<Vector2> GenerateEllipticalDistribution()
    {
        // Define the horizontal and vertical radii of the ellipse
        float a = _horizontalRadiusOfPuffs;
        float b = _horizontalRadiusOfPuffs * _verticalPercentage;

        // Calculate the center of the ellipse
        Vector2 center = (Vector2)transform.position;

        // Calculate the minimum distance between points based on the desired number of points
        // Area of ellipse = π * a * b
        // Density (points per unit area) = numberOfMaxSmokes / Area
        // Minimum distance ≈ sqrt(1 / (density * π)) = sqrt(a * b / numberOfMaxSmokes)
        float minDistance = Mathf.Sqrt((_poissonMinDistanceFactor * a * b) / _numberOfMaxSmokes);

        // Perform Poisson Disk Sampling within the bounding rectangle
        PoissonDiscSampler sampler = new PoissonDiscSampler(2 * a, 2 * b, minDistance);

        // Filter points to include only those inside the ellipse
        List<Vector2> ellipticalPoints = new List<Vector2>(_numberOfMaxSmokes);

        foreach (var point in sampler.Samples())
        {
            Vector2 centeredPoint = point - new Vector2(a, b);

            if (Mathf.Pow(centeredPoint.x / a, 2) + Mathf.Pow(centeredPoint.y / b, 2) <= 1f)
            {
                ellipticalPoints.Add(centeredPoint + center);

                if (ellipticalPoints.Count >= _numberOfMaxSmokes)
                {
                    break; // Limit to the maximum number of smoke puffs
                }
            }
        }

        // Optional: Log a warning if not enough points were generated
        if (ellipticalPoints.Count < _numberOfMaxSmokes)
        {
            Debug.LogWarning($"Only {ellipticalPoints.Count} points were generated within the ellipse. Consider adjusting the minimum distance or the number of maximum smokes.");
        }

        return ellipticalPoints;
    }

    public void Explode()
    {
        List<Vector2> randomDistribution = GenerateEllipticalDistribution();

        // Choosing positions that are possible & adding extra Y

        List<Vector2> resultPositions = new List<Vector2>();

        for (int i = 0; i < randomDistribution.Count; i++)
        {
            if (CustomPhysics.IsVisibilityBlocked(gameObject.transform.position, randomDistribution[i] + new Vector2(0f, _extraY), includeSmokeAsMask: false) == false)
            {
                resultPositions.Add(randomDistribution[i] + new Vector2(0f, _extraY));
            }
        }

        // Spawning

        for (int i = 0; i < resultPositions.Count; i++)
        {
            GameObject smokeObject = Instantiate(_smokePuffPrefabs[Random.Range(0, _smokePuffPrefabs.Count)]) as GameObject;

            float timeLeftBeforeActivation = (Vector2.Distance(gameObject.transform.position, resultPositions[i]) / 3f) - 0.4f;
            float timeToBeActive = _timeToBeActive + Random.Range(_timeToBeActive / -10f, _timeToBeActive / 10f);

            smokeObject.GetComponent<SmokePuffScript>().Configure(timeLeftBeforeActivation, timeToBeActive);
            smokeObject.transform.position = new Vector3(resultPositions[i].x, resultPositions[i].y, 3f + Random.Range(0.1f, 0.9f));
        }

        foreach (GameObject objectToSpawn in _objectsToSpawn)
        {
            Instantiate(objectToSpawn, gameObject.transform.position, Quaternion.identity);
        }

        // Sound for bots

        if (_produceSoundForBots)
        {
            MainScript.Instance.MakeSound(gameObject.transform.position, _soundRange, _soundIntensity,
                shouldNormalizeToLines: true, perpetratorScript: null, disturbanceReason: DisturbanceReason.Explosion);
        }
        
        OnExplodeEvent?.Invoke(this);
    }
}

// private class PointForSorting
// {
//     public Vector2 Position { get; private set; }
//     public bool IsDeactivated { get; set; }
//
//     public PointForSorting(Vector2 position)
//     {
//         Position = position;
//         IsDeactivated = false;
//     }
// }
//
// private struct PointForSortingPair : IComparable<PointForSortingPair>
// {
//     public int Index1 { get; private set; }
//     public int Index2 { get; private set; }
//     public float Distance { get; private set; }
//
//     internal PointForSortingPair(int index1, int index2, float distance)
//     {
//         Index1 = index1;
//         Index2 = index2;
//         Distance = distance;
//     }
//
//     public int CompareTo(PointForSortingPair other)
//     {
//         return Distance.CompareTo(other.Distance);
//     }
// }
//
    // private List<Vector2> GenerateEllipticalDistributionOld() // TODO: This is a good algorithm, but this could still be precomputed
    // {
    //     int desiredCount = _numberOfMaxSmokes;
    //     int oversampleFactor = 3;
    //     int totalPointsNeeded = desiredCount * oversampleFactor;
    //
    //     float a = _horizontalRadiusOfPuffs; // Horizontal radius
    //     float b = _horizontalRadiusOfPuffs * _verticalPercentage; // Vertical radius
    //
    //     Vector2 center = (Vector2)transform.position + new Vector2(0f, _extraY);
    //
    //     List<PointForSorting> points = new List<PointForSorting>(totalPointsNeeded);
    //
    //     // Step 1: Generate N * 3 random points within the bounding rectangle and filter inside ellipse
    //     for (int i = 0; i < totalPointsNeeded; i++)
    //     {
    //         float x = UnityEngine.Random.Range(-a, a);
    //         float y = UnityEngine.Random.Range(-b, b);
    //         Vector2 pointPosition = new Vector2(x, y);
    //
    //         if (Mathf.Pow(x / a, 2) + Mathf.Pow(y / b, 2) <= 1f)
    //         {
    //             points.Add(new PointForSorting(pointPosition + center));
    //         }
    //     }
    //
    //     // Check if enough points are generated
    //     if (points.Count < desiredCount)
    //     {
    //         Debug.LogWarning("Not enough points generated within the ellipse. Consider increasing the oversample factor.");
    //         // Optionally, handle this case as needed (e.g., regenerate points)
    //     }
    //
    //     int pointCount = points.Count;
    //
    //     // Step 2: Compute all pair-wise distances and store them in a min heap (priority queue)
    //     PriorityQueue<PointForSortingPair, float> minHeap = new PriorityQueue<PointForSortingPair, float>();
    //
    //     for (int i = 0; i < pointCount; i++)
    //     {
    //         for (int j = i + 1; j < pointCount; j++)
    //         {
    //             float distance = Vector2.Distance(points[i].Position, points[j].Position);
    //             PointForSortingPair forSortingPair = new PointForSortingPair(i, j, distance);
    //             minHeap.Enqueue(forSortingPair, distance);
    //         }
    //     }
    //
    //     // Step 3: Convert the heap to a sorted list (ascending order of distance)
    //     List<PointForSortingPair> sortedPairs = new List<PointForSortingPair>(minHeap.Count);
    //
    //     while (minHeap.Count > 0)
    //     {
    //         sortedPairs.Add(minHeap.Dequeue());
    //     }
    //
    //     // Step 4: Iterate through the sorted list from closest to furthest and deactivate points
    //     int activePoints = pointCount;
    //
    //     foreach (PointForSortingPair pair in sortedPairs)
    //     {
    //         if (activePoints <= desiredCount)
    //         {
    //             break;
    //         }
    //
    //         PointForSorting point1 = points[pair.Index1];
    //         PointForSorting point2 = points[pair.Index2];
    //
    //         if (!point1.IsDeactivated && !point2.IsDeactivated)
    //         {
    //             // Deactivate one of the points. Here, we choose to deactivate the second point.
    //             point2.IsDeactivated = true;
    //             activePoints--;
    //             // Optionally, log or perform additional actions here
    //             // Debug.Log($"Deactivated point {pair.Index2} due to proximity to point {pair.Index1} (Distance: {pair.Distance})");
    //         }
    //     }
    //
    //     // Step 5: Compile the list of active points
    //     List<Vector2> selectedPoints = new List<Vector2>(desiredCount);
    //
    //     foreach (PointForSorting point in points)
    //     {
    //         if (!point.IsDeactivated)
    //         {
    //             selectedPoints.Add(point.Position);
    //             if (selectedPoints.Count >= desiredCount)
    //             {
    //                 break;
    //             }
    //         }
    //     }
    //
    //     return selectedPoints;
    // }

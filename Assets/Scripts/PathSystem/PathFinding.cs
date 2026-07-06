using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using RBush;
using UnityEngine;
using UnityEngine.Serialization;
using Debug = UnityEngine.Debug;

public readonly struct PathBlockResult
{
    public readonly bool IsBlocked;
    public readonly Vector2 FinalPosition;
    public readonly Vector2 CutPosition;
    public readonly DoorScript BlockingDoor;
    public readonly int SegmentIndex;
    public readonly float DistanceAlongRoute;

    public PathBlockResult(bool isBlocked, Vector2 finalPosition, Vector2 cutPosition, DoorScript blockingDoor,
        int segmentIndex, float distanceAlongRoute = 0f)
    {
        IsBlocked = isBlocked;
        FinalPosition = finalPosition;
        CutPosition = cutPosition;
        BlockingDoor = blockingDoor;
        SegmentIndex = segmentIndex;
        DistanceAlongRoute = distanceAlongRoute;
    }
}

[System.Serializable]
public class PointPathsLoader
{
    [SerializeField]
    private PointScript _pointScript;
    public PointScript PointScript => _pointScript;

    [SerializeField]
    private List<Path> _paths = new();
    public List<Path> Paths => _paths;

    public PointPathsLoader()
    {

    }

    public PointPathsLoader(List<Path> paths, PointScript pointScript)
    {
        _paths = paths;
        _pointScript = pointScript;
    }
}

[DefaultExecutionOrder(-90)]
public class PathFinding : MonoBehaviour
{
    private static PathFinding _instance;

    public static PathFinding Instance
    {
        get
        {
#if UNITY_EDITOR
            if (_instance is null)
            {
                _instance = FindObjectOfType<PathFinding>();
            }
#endif
            return _instance;
        }
    }

    [FormerlySerializedAs("mainScript")]
    [SerializeField]
    private MainScript _mainScript;
    public MainScript MainScript
    {
        get => _mainScript;
        set => _mainScript = value;
    }

    [SerializeField]
    private List<PointPathsLoader> _pointPathInfos = new();
    public List<PointPathsLoader> PointPathInfos => _pointPathInfos;

    private List<Path> GetPaths()
    {
        List<Path> paths = new List<Path>();

        foreach (PointPathsLoader pointPathInfo in _pointPathInfos)
        {
            paths.AddRange(pointPathInfo.Paths);
        }

        return paths;
    }

    [System.NonSerialized]
    public List<DoorScript> doorScripts = new();
    [System.NonSerialized]
    public List<TeleporterScript> teleporterScripts = new();

    [SerializeField]
    private List<PointScript> _pointScripts = new();
    public List<PointScript> PointScripts => _pointScripts;

    [System.NonSerialized]
    public List<PointScript> cashedPointScripts = new();

    private RBush<PointScript> _pointRTree = new(4);

    private const float InwardsOrOutwardsMovementDistance = 3f;

    private void Awake()
    {
        _instance = this;
    }

    private void Start()
    {
        _pointRTree.BulkLoad(_pointScripts);
    }

    private List<PointScript> _pointScriptsForSearch = new();

    public PointScript PointScriptFor(Vector2 position)
    {
        for (int i = cashedPointScripts.Count - 1; i >= 0; i--)
        {
            if (position.x <= cashedPointScripts[i].maxX && position.y <= cashedPointScripts[i].maxY && position.x >= cashedPointScripts[i].minX && position.y >= cashedPointScripts[i].minY)
            {
                PointScript cashedPointScript = cashedPointScripts[i];
                MoveObjectUpInCash<PointScript>(cashedPointScripts, cashedPointScript, i);
                return cashedPointScript;
            }
        }

        if (_pointRTree is null)
        {
            Debug.LogError("PointRTree is null");
            return null;
        }

        _pointScriptsForSearch.Clear();
        _pointRTree.SearchNonAlloc(new Envelope(position.x, position.y), _pointScriptsForSearch);

        if (_pointScriptsForSearch.Count == 0)
        {
            Debug.LogWarning("Couldn't find pointScript for position = " + position);
            return null;
        }

        if (_pointScriptsForSearch.Count > 1)
        {
            if (_pointScriptsForSearch.Count == 2) // It is okay if it is on the border of 2 points
            {
                if (_pointScriptsForSearch[0].IsBordering(position) && _pointScriptsForSearch[1].IsBordering(position))
                {
                    return _pointScriptsForSearch[0];
                }
            }

            StringBuilder stringBuilder = new StringBuilder();
            foreach (PointScript pointScript in _pointScriptsForSearch)
            {
                stringBuilder.Append(pointScript.gameObject.name + " ");
            }
            Debug.LogError("Found more than one pointScript for position = " + position + " Points: " + stringBuilder);
            return null;
        }

        AddToCash(cashedPointScripts, _pointScriptsForSearch[0], MainScript.Instance.BotScripts.Count);
        return _pointScriptsForSearch[0];
    }

    public Path FindPath(Vector2 startingPosition, Vector2 finishingPosition)
    {
        PointScript startingPoint = PointScriptFor(startingPosition);
        PointScript finishingPoint = PointScriptFor(finishingPosition);

        //Break if points are unreachable

        if ((startingPoint == null) || (finishingPoint == null))
        {
            return null;
        }

        return startingPoint.GetPath(finishingPoint);
    }

    public void FindPointScripts()
    {
        _pointScripts = new List<PointScript>();

        List<GameObject> obj = GetAllObjectsOnlyInScene();

        foreach (GameObject thisObject in obj)
        {
            if (thisObject.TryGetComponent<PointScript>(out var pointScript))
            {
                _pointScripts.Add(pointScript);
            }
        }

        for (int i = 0; i < _pointScripts.Count; i++)
        {
            _pointScripts[i].Configure();
            _pointScripts[i].pointTag = 10 + i;
        }

        List<GameObject> GetAllObjectsOnlyInScene()
        {
            List<GameObject> objectsInScene = new List<GameObject>();

            foreach (GameObject go in Resources.FindObjectsOfTypeAll(typeof(GameObject)) as GameObject[])
            {
                if (!(go.scene.name is null or ""))
                {
                    objectsInScene.Add(go);
                }
            }

            return objectsInScene;
        }
    }

    public void GeneratePaths()
    {
        _pointPathInfos = new List<PointPathsLoader>();

        foreach (PointScript pointScript in _pointScripts)
        {
            _pointPathInfos.Add(pointScript.GeneratePaths());
        }

        Debug.Log("GENERATED!");
    }

    // EXPLORE POSITIONS AWAY LOGIC

    public List<Vector2> GetPositionsAway(Vector2 originPosition, float maxDistance, float minDistance = 0f,
        BotScript botScript = null, bool checkForPathsBeingBlocked = false, float botRadius = 0.3f,
        bool exploreInwardsOrOutwards = false)
    {
        List<Vector2> resultPositions = new();

        if (maxDistance < 0f)
        {
            Debug.LogError("GetPositionsAway() maxDistance is negative.");
            return resultPositions;
        }

        minDistance = Mathf.Max(0f, minDistance);

        if (minDistance > maxDistance)
        {
            (minDistance, maxDistance) = (maxDistance, minDistance);
        }

        Vector2? originPositionOnLines = PositionOnLines(originPosition, out PointScript neighbourPointScript1,
            out PointScript neighbourPointScript2);

        if (originPositionOnLines.HasValue == false)
        {
            Debug.LogWarning("Couldn't find originPositionOnLines for originPosition = " + originPosition);
            return resultPositions;
        }

        Vector2 originOnLines = originPositionOnLines.Value;

        List<(PointScript, PointScript)> checkedLines = new();

        if (neighbourPointScript1 != null && neighbourPointScript2 != null)
        {
            checkedLines.Add((neighbourPointScript1, neighbourPointScript2));
        }

        ExploreInitialDirection(targetPointScript: neighbourPointScript1, oppositePointScript: neighbourPointScript2);
        ExploreInitialDirection(targetPointScript: neighbourPointScript2, oppositePointScript: neighbourPointScript1);

        return resultPositions;

        void ExploreInitialDirection(PointScript targetPointScript, PointScript oppositePointScript)
        {
            if (targetPointScript == null)
            {
                return;
            }

            float distanceToTargetPoint = Vector2.Distance(originOnLines, targetPointScript.Position);

            List<PointScript> pathPoints = new();

            if (oppositePointScript != null)
            {
                pathPoints.Add(oppositePointScript);
            }

            pathPoints.Add(targetPointScript);

            // Max distance is reached before this point.
            if (distanceToTargetPoint >= maxDistance)
            {
                Vector2 targetPosition;

                if (distanceToTargetPoint <= 0.001f)
                {
                    targetPosition = originOnLines;
                }
                else
                {
                    float distanceMultiplier = maxDistance / distanceToTargetPoint;

                    targetPosition = originOnLines + (targetPointScript.Position - originOnLines) * distanceMultiplier;
                }

                TryAddMaxDistanceCandidate(targetPosition, pathPoints, maxDistance);
                return;
            }

            // We can reach this point before maxDistance.
            // If it is blocked before reaching it, add the shortened position and stop.
            bool canReachTargetPoint = CanReachCandidateOrAddBlocked(targetPointScript.Position,
                pathPoints, distanceToTargetPoint);

            if (canReachTargetPoint == false)
            {
                return;
            }

            ExploreLines(currentPointScript: targetPointScript, cumulativeDistance: distanceToTargetPoint,
                pathPoints: pathPoints, checkedLines: checkedLines);
        }

        void ExploreLines(PointScript currentPointScript, float cumulativeDistance, List<PointScript> pathPoints,
            List<(PointScript, PointScript)> checkedLines)
        {
            if (currentPointScript == null)
            {
                return;
            }

            if (cumulativeDistance >= maxDistance)
            {
                return;
            }

            bool hadAnyUncheckedExit = false;

            foreach (PointScript nextPointScript in currentPointScript.GetConnectedPointScripts(
                         includeInwardsOrOutwards: exploreInwardsOrOutwards))
            {
                if (nextPointScript == null)
                {
                    continue;
                }

                if (checkedLines.Contains((currentPointScript, nextPointScript)) ||
                    checkedLines.Contains((nextPointScript, currentPointScript)))
                {
                    continue;
                }

                hadAnyUncheckedExit = true;

                bool isInwardsOrOutwards =
                    currentPointScript.inwardsOrOutwardsPoint == nextPointScript;

                float distanceToNextPoint = isInwardsOrOutwards
                    ? InwardsOrOutwardsMovementDistance
                    : Vector2.Distance(currentPointScript.Position, nextPointScript.Position);

                float nextCumulativeDistance = cumulativeDistance + distanceToNextPoint;

                List<PointScript> newPathPoints = new(pathPoints);

                if (newPathPoints.Count == 0 || newPathPoints[^1] != nextPointScript)
                {
                    newPathPoints.Add(nextPointScript);
                }

                List<(PointScript, PointScript)> newCheckedLines = new(checkedLines);
                newCheckedLines.Add((currentPointScript, nextPointScript));

                // If this edge reaches maxDistance.
                if (nextCumulativeDistance >= maxDistance)
                {
                    Vector2 targetPosition;

                    if (isInwardsOrOutwards)
                    {
                        // Teleporter/inwards-outwards is discrete.
                        // If the abstract movement would exceed maxDistance,
                        // we do not create a fake halfway teleporter position.
                        if (nextCumulativeDistance > maxDistance)
                        {
                            continue;
                        }

                        targetPosition = nextPointScript.Position;
                    }
                    else
                    {
                        float distanceMultiplier = (maxDistance - cumulativeDistance) / distanceToNextPoint;

                        targetPosition = currentPointScript.Position +
                            (nextPointScript.Position - currentPointScript.Position) * distanceMultiplier;
                    }

                    TryAddMaxDistanceCandidate(targetPosition, newPathPoints, maxDistance);
                    continue;
                }

                // Whole edge is inside maxDistance.
                // Check whether it is blocked before continuing past it.
                bool canReachNextPoint = CanReachCandidateOrAddBlocked(nextPointScript.Position, newPathPoints,
                    nextCumulativeDistance);

                if (canReachNextPoint == false)
                {
                    continue;
                }

                ExploreLines(currentPointScript: nextPointScript, cumulativeDistance: nextCumulativeDistance,
                    pathPoints: newPathPoints, checkedLines: newCheckedLines);
            }

            // Real dead end: no unchecked outgoing edge.
            if (hadAnyUncheckedExit == false)
            {
                if (IsDistanceInsideRange(cumulativeDistance))
                {
                    AddResultPosition(currentPointScript.Position);
                }
            }
        }

        void TryAddMaxDistanceCandidate(Vector2 targetPosition, List<PointScript> pathPoints, float intendedDistance)
        {
            if (CanReachCandidateOrAddBlocked(targetPosition, pathPoints, intendedDistance) == false)
            {
                return;
            }

            if (IsDistanceInsideRange(intendedDistance))
            {
                AddResultPosition(targetPosition);
            }
        }

        bool CanReachCandidateOrAddBlocked(Vector2 targetPosition, List<PointScript> pathPoints,
            float intendedDistance)
        {
            if (checkForPathsBeingBlocked == false)
            {
                return true;
            }

            if (pathPoints == null || pathPoints.Count == 0)
            {
                return true;
            }

            Path candidatePath = new Path(pathPoints, intendedDistance);

            PathBlockResult blockResult = CheckPathBlocked(originOnLines, targetPosition,
                candidatePath, botRadius, botScript);

            if (blockResult.IsBlocked == false)
            {
                return true;
            }

            if (IsDistanceInsideRange(blockResult.DistanceAlongRoute))
            {
                AddResultPosition(blockResult.FinalPosition);
            }

            return false;
        }

        bool IsDistanceInsideRange(float distance)
        {
            return distance >= minDistance && distance <= maxDistance;
        }

        void AddResultPosition(Vector2 position)
        {
            const float duplicateDistanceSqr = 0.01f * 0.01f;

            for (int i = 0; i < resultPositions.Count; i++)
            {
                if ((resultPositions[i] - position).sqrMagnitude <= duplicateDistanceSqr)
                {
                    return;
                }
            }

            resultPositions.Add(position);
        }
    }

    //

    public static Vector2? PositionOnLines(Vector2 position)
    {
        return PositionOnLines(position, out _, out _);
    }

    public static Vector2? PositionOnLines(Vector2 position, out PointScript neighbourPointScript1, out PointScript neighbourPointScript2)
    {
        List<PointScript> closestPoints = new List<PointScript>();

        PointScript pointScriptForPoint = Instance.PointScriptFor(position);

        if (pointScriptForPoint)
        {
            closestPoints.Add(pointScriptForPoint);
            closestPoints.AddRange(pointScriptForPoint.GetConnectedPointScripts());
        }
        else
        {
            for (int i = 0; i < PathFinding.Instance.PointScripts.Count; i++)
            {
                if ((Vector2.Distance(position, PathFinding.Instance.PointScripts[i].Position) < 30f))
                {
                    closestPoints.Add(PathFinding.Instance.PointScripts[i]);
                }
            }
        }

        float minDistance = 10000f;
        Vector2? closestVector = null;

        neighbourPointScript1 = null;
        neighbourPointScript2 = null;

        List<int> checkedClosestPointTags = new List<int>();

        for (int i = 0; i < closestPoints.Count; i++)
        {
            List<PointScript> connectedPoints = closestPoints[i].GetConnectedPointScripts();

            for (int j = 0; j < connectedPoints.Count; j++)
            {
                if (checkedClosestPointTags.Contains(connectedPoints[j].pointTag) == false)
                {
                    Vector2 closestPointOnLine = ClosestPositionToLineBetween(closestPoints[i].transform.position, connectedPoints[j].transform.position, position);
                    float distance = Vector2.Distance(closestPointOnLine, position);

                    if (distance < minDistance)
                    {
                        minDistance = distance;
                        closestVector = closestPointOnLine;

                        neighbourPointScript1 = closestPoints[i];
                        neighbourPointScript2 = connectedPoints[j];
                    }
                }
            }

            checkedClosestPointTags.Add(closestPoints[i].pointTag);
        }

        if (closestVector == null)
        {
            Debug.LogError("Couldn't find closest point on lines for position = " + position);
        }

        return closestVector;
    }

    public static bool OutOfAreas(Vector2 position)
    {
        foreach (PointScript pointScript in PathFinding.Instance.PointScripts)
        {
            if ((position.x <= pointScript.maxX) && (position.x >= pointScript.minX) && (position.y >= pointScript.minY) && (position.y <= pointScript.maxY))
            {
                return false;
            }
        }

        return true;
    }

    public static Vector2 ClosestPositionToLineBetween(Vector2 position1, Vector2 position2, Vector2 target)
    {
        //Get heading
        Vector2 heading = (position2 - position1);
        float magnitudeMax = heading.magnitude;
        heading.Normalize();

        //Do projection from the point but clamp it
        Vector2 lhs = target - position1;
        float dotP = Vector2.Dot(lhs, heading);
        dotP = Mathf.Clamp(dotP, 0f, magnitudeMax);
        return position1 + heading * dotP;
    }

    public Path PathClosestToDistance(List<Path> paths, float length)
    {
        float minDifference = 1000f;
        Path result = null;

        for (int i = 0; i < paths.Count; i++)
        {
            float difference = Mathf.Abs(paths[i].Length - length);

            if (difference < minDifference)
            {
                minDifference = difference;
                result = paths[i];
            }
        }

        return result;
    }

    public static float DistanceOnPointsBetween(Vector2 position1, Vector2 position2)
    {
        Vector2? pointOnlines1 = PositionOnLines(position1, out var neighbourPoint1Script1, out var neighbourPoint1Script2);
        Vector2? pointOnLines2 = PositionOnLines(position2, out var neighbourPoint2Script1, out var neighbourPoint2Script2);

        if (pointOnlines1.HasValue == false || pointOnLines2.HasValue == false)
        {
            Debug.LogError("Couldn't find points on lines for position1 = " + position1 + " and position2 = " + position2);
            return 1000f;
        }

        if (((neighbourPoint1Script1.pointTag == neighbourPoint2Script1.pointTag) || (neighbourPoint1Script1.pointTag == neighbourPoint2Script2.pointTag)) &&
            ((neighbourPoint1Script2.pointTag == neighbourPoint2Script1.pointTag) || (neighbourPoint1Script2.pointTag == neighbourPoint2Script2.pointTag)))
        {
            return Vector2.Distance(pointOnlines1.Value, pointOnLines2.Value);
        }
        else if ((neighbourPoint1Script1.pointTag == neighbourPoint2Script1.pointTag) || (neighbourPoint1Script1.pointTag == neighbourPoint2Script2.pointTag) ||
            (neighbourPoint1Script2.pointTag == neighbourPoint2Script1.pointTag) || (neighbourPoint1Script2.pointTag == neighbourPoint2Script2.pointTag))
        {
            Path path = MainScript.Instance.PathFinding.FindPath(pointOnlines1.Value, pointOnLines2.Value);

            if (path is null)
            {
                return 1000f;
            }

            return (Vector2.Distance(position1, path.Points[0].gameObject.transform.position) + (Vector2.Distance(position2, path.Points[0].gameObject.transform.position)));
        }
        else
        {
            Path path = MainScript.Instance.PathFinding.FindPath(pointOnlines1.Value, pointOnLines2.Value);

            if (path is null)
            {
                return 1000f;
            }

            float extra1 = 0f;

            if ((neighbourPoint1Script1.pointTag == path.Points[1].pointTag) || (neighbourPoint1Script2.pointTag == path.Points[1].pointTag))
            {
                extra1 = -Vector2.Distance(position1, path.Points[0].gameObject.transform.position);
            }
            else
            {
                extra1 = Vector2.Distance(position1, path.Points[0].gameObject.transform.position);
            }

            float extra2 = 0f;

            if ((neighbourPoint2Script1.pointTag == path.Points[path.Points.Count - 2].pointTag) || (neighbourPoint2Script2.pointTag == path.Points[path.Points.Count - 2].pointTag))
            {
                extra2 = -Vector2.Distance(position2, path.Points[path.Points.Count - 1].gameObject.transform.position);
            }
            else
            {
                extra2 = Vector2.Distance(position2, path.Points[path.Points.Count - 1].gameObject.transform.position);
            }

            return path.Length + extra1 + extra2;
        }
    }

    private void OnDestroy()
    {
        _instance = null;
    }

    /*

    Path GeneratePath(PointScript startingPoint, PointScript finishingPoint, out Path alternativePath)
    {
        ...
        
        // Checking if path is blocked

        for (int j = 0; j < resultPath.points.Count - 1; j++)
        {
            if (IsBlocked(resultPath.points[j], resultPath.points[j + 1]) == true)
            {
                resultPath.isBlocked = true;
                resultPath.blockedPointInts.Add(resultPath.points[j].pointTag);
                resultPath.blockedPointInts.Add(resultPath.points[j + 1].pointTag);
            }
        }
    }

    */

    // BLOCKING CHECKS

    public PathBlockResult CheckPathBlocked(Vector2 start, Vector2 finish, Path path, float botRadius = 0.3f,
        BotScript botScript = null)
    {
        if (path == null)
        {
            return new PathBlockResult(false, finish, finish, null, -1);
        }

        List<(Vector2 position, PointScript pointScript)> route = BuildMovementRoute(start, finish, path);

        if (route.Count < 2)
        {
            return new PathBlockResult(false, finish, finish, null, -1);
        }

        float bestDistanceAlongRoute = float.PositiveInfinity;

        bool foundBlock = false;
        Vector2 bestCutPosition = finish;
        Vector2 bestFinalPosition = finish;
        DoorScript bestDoor = null;
        int bestSegmentIndex = -1;

        float accumulatedDistance = 0f; // Distance for previous segments, not including the current segment

        for (int i = 0; i < route.Count - 1; i++)
        {
            Vector2 positionA = route[i].position;
            Vector2 positionB = route[i + 1].position;

            PointScript pointScriptA = route[i].pointScript;
            PointScript pointScriptB = route[i + 1].pointScript;

            Vector2 segment = positionB - positionA;
            float geometricSegmentLength = segment.magnitude;

            bool isInwardsOrOutwards = pointScriptA != null && pointScriptB != null &&
                                       pointScriptA.inwardsOrOutwardsPoint == pointScriptB;

            float segmentLength = isInwardsOrOutwards ? InwardsOrOutwardsMovementDistance : geometricSegmentLength;

            if (segmentLength <= 0.001f)
            {
                continue;
            }

            if (isInwardsOrOutwards) // TELEPORTERS
            {
                TeleporterScript teleporterScript = UsefulFunctions.TeleporterScriptFor(pointScriptA.Position);

                if (teleporterScript != null &&
                    CanGoThroughTeleporter(teleporterScript, route[i], route[i + 1], botScript) == false)
                {
                    if (accumulatedDistance >= bestDistanceAlongRoute)
                    {
                        continue;
                    }

                    Vector2 finalPosition = positionA;

                    foundBlock = true;
                    bestDistanceAlongRoute = accumulatedDistance;
                    bestCutPosition = positionA;
                    bestFinalPosition = finalPosition;
                    bestDoor = null;
                    bestSegmentIndex = i;
                }
            }
            else // DOORS
            {
                HashSet<DoorScript> candidateDoors = CollectBlockingDoorCandidates(route[i], route[i + 1], botScript);

                Vector2 direction = segment / segmentLength;

                foreach (DoorScript door in candidateDoors)
                {
                    if (door == null)
                    {
                        continue;
                    }

                    if (TryCutSegmentByDoor(positionA, positionB, door, botRadius, out Vector2 cutPosition,
                            out float tOnSegment) == false)
                    {
                        continue;
                    }

                    float globalDistance = accumulatedDistance + tOnSegment * segmentLength;

                    if (globalDistance >= bestDistanceAlongRoute)
                    {
                        continue;
                    }

                    float stopBackDistance = 0.05f;

                    Vector2 finalPosition = cutPosition - direction * stopBackDistance;

                    foundBlock = true;
                    bestDistanceAlongRoute = globalDistance;
                    bestCutPosition = cutPosition;
                    bestFinalPosition = finalPosition;
                    bestDoor = door;
                    bestSegmentIndex = i;
                }
            }

            accumulatedDistance += segmentLength;
        }

        if (foundBlock == false)
        {
            return new PathBlockResult(false, finish, finish, null, -1);
        }

        return new PathBlockResult(true, bestFinalPosition, bestCutPosition, bestDoor, bestSegmentIndex,
            bestDistanceAlongRoute);
    }

    private List<(Vector2, PointScript)> BuildMovementRoute(Vector2 start, Vector2 finish, Path path)
    {
        IReadOnlyList<PointScript> points = path.Points;

        List<(Vector2, PointScript)> route = new();
        route.Add((start, points[0]));

        int firstPointIndex = 0;
        int lastPointIndex = points.Count - 1;

        Vector2? startOnLine = PositionOnLines(start, out PointScript startNeighbour1, out PointScript startNeighbour2);
        Vector2? finishOnLine = PositionOnLines(finish, out PointScript finishNeighbour1, out PointScript finishNeighbour2);

        // If start and finish is on the same line, then the bot should go directly
        // to finish instead of going to path[0], and that would be it
        if (startOnLine.HasValue && finishOnLine.HasValue)
        {
            if ((startNeighbour1 == finishNeighbour1 && startNeighbour2 == finishNeighbour2) ||
                (startNeighbour1 == finishNeighbour2 && startNeighbour2 == finishNeighbour1))
            {
                route.Add((finish, points[^1]));
                return route;
            }
        }

        // If start is already between path[0] and path[1],
        // then the bot should continue toward path[1], not go back to path[0].
        if (startOnLine.HasValue && points.Count >= 2)
        {
            if (startNeighbour1 == points[1] || startNeighbour2 == points[1])
            {
                firstPointIndex = 1;
            }
        }

        // If finish is between path[last - 1] and path[last],
        // then the bot should stop at finish instead of walking all the way to path[last].
        if (finishOnLine.HasValue && points.Count >= 2)
        {
            int previousIndex = points.Count - 2;

            if (finishNeighbour1 == points[previousIndex] || finishNeighbour2 == points[previousIndex])
            {
                lastPointIndex = previousIndex;
            }
        }

        for (int i = firstPointIndex; i <= lastPointIndex; i++)
        {
            route.Add((points[i].Position, points[i]));
        }

        route.Add((finish, points[^1]));

        return route;
    }

    private HashSet<DoorScript> CollectBlockingDoorCandidates((Vector2 position, PointScript pointScript) routeA,
        (Vector2 position, PointScript pointScript) routeB, BotScript botScript = null)
    {
        HashSet<DoorScript> candidateDoorScripts = new();

        PointScript[] pointsScriptsToCheck = { routeA.pointScript, routeB.pointScript };

        foreach (PointScript pointScript in pointsScriptsToCheck)
        {
            if (pointScript == null)
            {
                continue;
            }

            foreach (DoorScript doorScript in pointScript.DoorScriptsInside)
            {
                if (doorScript == null)
                {
                    continue;
                }

                if (CanGoThroughDoor(doorScript, routeA, routeB, botScript))
                {
                    continue;
                }

                candidateDoorScripts.Add(doorScript);
            }
        }

        return candidateDoorScripts;
    }

    private bool CanGoThroughDoor(DoorScript doorScript, (Vector2 position, PointScript pointScript) routeA,
        (Vector2 position, PointScript pointScript) routeB, BotScript botScript = null)
    {
        if (doorScript == null)
        {
            return true;
        }

        // Door open
        if (doorScript.DoorState != DoorState.Locked && doorScript.IsBlockedByObject == false)
        {
            return true;
        }

        // Has key
        if (doorScript.DoorState == DoorState.Locked && doorScript.IsBlockedByObject == false && botScript != null)
        {
            if (botScript.BotInventoryScript.HasDoorKey(doorScript.DoorKeyToOpen))
            {
                return true;
            }
        }

        // If the door is not between the two points in the X axis, then it shouldn't be processed by this edge
        if (doorScript.transform.position.x < Mathf.Min(routeA.position.x, routeB.position.x) ||
            doorScript.transform.position.x > Mathf.Max(routeA.position.x, routeB.position.x))
        {
            return true;
        }

        // If the only blocking object is from the entry side (A), then NPC can open the door
        if (doorScript.DoorState != DoorState.Locked && doorScript.IsBlockedByObject)
        {
            if (doorScript.TeleporterAndDoorBlockingLeft != null &&
                doorScript.TeleporterAndDoorBlockingRight == null &&
                routeA.position.x < doorScript.transform.position.x)
            {
                return true;
            }

            if (doorScript.TeleporterAndDoorBlockingRight != null &&
                doorScript.TeleporterAndDoorBlockingLeft == null &&
                routeA.position.x > doorScript.transform.position.x)
            {
                return true;
            }
        }

        return false;
    }

    private bool TryCutSegmentByDoor(Vector2 pointA, Vector2 pointB, DoorScript doorScript, float botRadius,
        out Vector2 cutPosition, out float tOnSegment)
    {
        cutPosition = default;
        tOnSegment = 0f;

        Bounds bounds = doorScript.BoxCollider.bounds;

        // Expand by bot radius so this tests the NPC center point.
        bounds.Expand(botRadius * 2f);

        Vector2 min = bounds.min;
        Vector2 max = bounds.max;

        if (TrySegmentAabbIntersection(pointA, pointB, min, max, out tOnSegment) == false)
        {
            return false;
        }

        tOnSegment = Mathf.Clamp01(tOnSegment);
        cutPosition = Vector2.Lerp(pointA, pointB, tOnSegment);

        return true;

        bool TrySegmentAabbIntersection(Vector2 a, Vector2 b, Vector2 min, Vector2 max,
            out float tEnter)
        {
            tEnter = 0f;
            float tExit = 1f;

            Vector2 d = b - a;

            if (ClipSlab(a.x, d.x, min.x, max.x, ref tEnter, ref tExit) == false)
            {
                return false;
            }

            if (ClipSlab(a.y, d.y, min.y, max.y, ref tEnter, ref tExit) == false)
            {
                return false;
            }

            return tEnter <= tExit;
        }

        bool ClipSlab(float start, float direction, float min, float max, ref float tEnter, ref float tExit)
        {
            const float epsilon = 0.000001f;

            if (Mathf.Abs(direction) < epsilon)
            {
                return start >= min && start <= max;
            }

            float t1 = (min - start) / direction;
            float t2 = (max - start) / direction;

            if (t1 > t2)
            {
                (t1, t2) = (t2, t1);
            }

            tEnter = Mathf.Max(tEnter, t1);
            tExit = Mathf.Min(tExit, t2);

            return tEnter <= tExit;
        }
    }

    private bool CanGoThroughTeleporter(TeleporterScript teleporterScript, (Vector2 position, PointScript pointScript) routeA,
        (Vector2 position, PointScript pointScript) routeB, BotScript botScript = null)
    {
        if (teleporterScript == null)
        {
            return true;
        }

        // Teleporter open
        if (teleporterScript.TeleporterState != TeleporterState.Locked && teleporterScript.IsBlockedByObject == false)
        {
            return true;
        }

        // Has key
        if (teleporterScript.TeleporterState == TeleporterState.Locked && teleporterScript.IsBlockedByObject == false && botScript != null)
        {
            if (botScript.BotInventoryScript.HasDoorKey(teleporterScript.DoorKeyToOpen))
            {
                return true;
            }
        }

        // If the blocking object is on the entry side (A), then NPC can open the teleporter
        if (teleporterScript.TeleporterState != TeleporterState.Locked && teleporterScript.IsBlockedByObject)
        {
            if (teleporterScript.TeleporterAndDoorBlocking != null &&
                teleporterScript.ConnectedTeleporterScript.TeleporterAndDoorBlocking == null)
            {
                return true;
            }
        }

        return false;
    }

    //

    public static MovementDirection ReturnMovementInsideOnePointArea(PointScript pointScript, Vector2 targetPosition,
        Vector2 botPosition, bool normalizeToLines = false)
    {
        if (normalizeToLines)
        {
            targetPosition = PositionOnLines(targetPosition, out _, out _).GetValueOrDefault(targetPosition);
            botPosition = PositionOnLines(botPosition, out _, out _).GetValueOrDefault(botPosition);
        }

        float xDifference = targetPosition.x - botPosition.x;
        float yDifference = targetPosition.y - botPosition.y;

        if (pointScript.WayOfMoving == WayOfMoving.Both)
        {
            if (yDifference < -0.05f)
            {
                return MovementDirection.Down;
            }

            if (yDifference > 0.05f)
            {
                return MovementDirection.Up;
            }

            if (xDifference > 0.05f)
            {
                return MovementDirection.Right;
            }

            if (xDifference < -0.05f)
            {
                return MovementDirection.Left;
            }
        }
        else if (pointScript.WayOfMoving == WayOfMoving.Horizontal)
        {
            if (xDifference > 0.05f)
            {
                return MovementDirection.Right;
            }

            if (xDifference < -0.05f)
            {
                return MovementDirection.Left;
            }
        }
        else if (pointScript.WayOfMoving == WayOfMoving.Vertical)
        {
            float distance = Vector2.Distance(targetPosition, botPosition);

            if (yDifference < -0f && distance > 0.05f)
            {
                return MovementDirection.Down;
            }

            if (yDifference > 0f && distance > 0.05f)
            {
                return MovementDirection.Up;
            }
        }

        return MovementDirection.None;
    }

    public static void MoveObjectUpInCash<T>(List<T> thisList, T thisObject, int index)
    {
        thisList.RemoveAt(index);

        thisList.Add(thisObject);
    }

    public static void AddToCash<T>(List<T> thisList, T thisObject, int maxListCount)
    {
        if (thisList.Count > maxListCount)
        {
            thisList.RemoveAt(0);
        }

        thisList.Add(thisObject);
    }
}

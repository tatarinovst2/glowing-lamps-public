using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using RBush;
using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

[System.Serializable]
public enum PointDirection
{
    Up,
    Down,
    Left,
    Right,
    InwardsOrOutwards
}

public enum PointLocation
{
    Room,
    Ladder,
    Street
}

public enum WayOfMoving
{
    Horizontal,
    Vertical,
    Both
}

[HideInInspector]
[System.Serializable]
public class Path
{
    [FormerlySerializedAs("length")]
    [SerializeField]
    private float _length;
    public float Length => _length;
    [FormerlySerializedAs("points")]
    [SerializeField]
    private List<PointScript> _points = new();
    public IReadOnlyList<PointScript> Points => _points;
    [FormerlySerializedAs("done")]
    [SerializeField]
    private bool _done;
    public bool Done => _done;

    internal void SetLength(float length)
    {
        _length = length;
    }

    internal void GrowPath(PointScript pointScript, float distance)
    {
        _points.Add(pointScript);
        _length += distance;
    }

    internal void SetDone(bool done)
    {
        _done = done;
    }

    public PointScript GetStartPoint()
    {
        return _points[0];
    }

    public PointScript GetFinishPoint()
    {
        return _points[_points.Count - 1];
    }

    public Path()
    {
        
    }

    public Path(Path path)
    {
        _length = path.Length;
        _points = new List<PointScript>(path._points);
        _done = path._done;
    }

    public Path(IEnumerable<PointScript> points, float length, bool done = false)
    {
        _points = new List<PointScript>(points);
        _length = length;
        _done = done;
    }

    public bool ContainsPath(Path path)
    {
        if (_points.Count < path._points.Count)
        {
            return false;
        }

        for (int i = 0; i < _points.Count; i++)
        {
            if (_points[i] == path._points[0])
            {
                bool isSame = true;

                for (int j = 0; j < path._points.Count; j++)
                {
                    if (i + j >= _points.Count)
                    {
                        isSame = false;
                        break;
                    }

                    if (_points[i + j] != path._points[j])
                    {
                        isSame = false;
                        break;
                    }
                }

                if (isSame)
                {
                    return true;
                }
            }
        }

        return false;
    }

    public bool Contains(PointScript pointScript)
    {
        return _points.Contains(pointScript);
    }

    public override string ToString()
    {
        string result = "";

        result += "Length: " + Length + " ";

        foreach (PointScript pointScript in _points)
        {
            result += pointScript.name + " ";
        }

        return result;
    }
}

public class PointScript : MonoBehaviour, ISpatialData
{
    private Envelope _envelope;
    public Envelope Envelope => _envelope;

    [Header("Main variables")]
    public PointScript upPoint = null;
    public PointScript leftPoint = null;
    public PointScript downPoint = null;
    public PointScript rightPoint = null;
    public PointScript inwardsOrOutwardsPoint = null;
    public bool canBeUsedForReinforcments = false;
    public int zLevel = 0;

    [System.NonSerialized]
    public int pointTag;
    public PointLocation pointLocation = PointLocation.Room; //Used for sounds and shit

    public GameObject maxXObject;
    public GameObject maxYObject;
    public GameObject minXObject;
    public GameObject minYObject;

    public bool shouldUseGameObjects = true;

    private void UseGameObjects()
    {
        maxX = maxXObject.transform.position.x;
        maxY = maxYObject.transform.position.y;
        minX = minXObject.transform.position.x;
        minY = minYObject.transform.position.y;
    }

    [Header("Numbers")]
    public float maxX;
    public float maxY;
    public float minX;
    public float minY;

    [Header("Debug")]
    private List<PointDirection> _directions = new();
    public List<PointDirection> Directions => _directions;
    private WayOfMoving _wayOfMoving; //Used for AI & Moving
    public WayOfMoving WayOfMoving => _wayOfMoving;

    private List<PointScript> _connectedPointScripts = new();
    private List<PointScript> _allConnectedPointScripts = new();

    private Dictionary<PointScript, Path> _pathsDictionary = new();
    private Dictionary<PointScript, List<Path>> _alternativePathsDictionary = new();

    private Vector2 _position;
    public Vector2 Position => _position;

    private List<DoorScript> _doorScriptsInside = new();
    public IReadOnlyList<DoorScript> DoorScriptsInside => _doorScriptsInside;

    private void Awake()
    {
        //

        _envelope = new Envelope(minX, minY, maxX, maxY);

        //

        PointPathsLoader pointPathsLoader = null;

        foreach (PointPathsLoader pointPathInfo1 in PathFinding.Instance.PointPathInfos)
        {
            if (pointPathInfo1.PointScript == this)
            {
                pointPathsLoader = pointPathInfo1;
            }
        }

        // Reset

        _pathsDictionary = new Dictionary<PointScript, Path>();
        _alternativePathsDictionary = new Dictionary<PointScript, List<Path>>();

        // Stack

        foreach (Path newPath in pointPathsLoader.Paths)
        {
            if (_pathsDictionary.ContainsKey(newPath.GetFinishPoint()) == false)
            {
                _pathsDictionary[newPath.GetFinishPoint()] = newPath;
            }
            else
            {
                if (_pathsDictionary[newPath.GetFinishPoint()].Length < newPath.Length)
                {
                    if (_alternativePathsDictionary.ContainsKey(newPath.GetFinishPoint()))
                    {
                        _alternativePathsDictionary[newPath.GetFinishPoint()].Add(newPath);
                    }
                    else
                    {
                        _alternativePathsDictionary[newPath.GetFinishPoint()] = new List<Path>();
                        _alternativePathsDictionary[newPath.GetFinishPoint()].Add(newPath);
                    }
                }
                else
                {
                    Path longerPath = _pathsDictionary[newPath.GetFinishPoint()];

                    _pathsDictionary[newPath.GetFinishPoint()] = newPath;

                    if (_alternativePathsDictionary.ContainsKey(longerPath.GetFinishPoint()))
                    {
                        _alternativePathsDictionary[longerPath.GetFinishPoint()].Add(longerPath);
                    }
                    else
                    {
                        _alternativePathsDictionary[longerPath.GetFinishPoint()] = new List<Path>();
                        _alternativePathsDictionary[longerPath.GetFinishPoint()].Add(longerPath);
                    }
                }
            }
        }

        // Configure

        Configure();
    }

    private void Start()
    {
        SetDoorScriptsInside();
    }

    public Path GetPath(PointScript finishingPointScript)
    {
        if (_pathsDictionary.ContainsKey(finishingPointScript) == false)
        {
            return null;
        }

        return _pathsDictionary[finishingPointScript];
    }

    public List<Path> GetAlternativePaths(PointScript finishingPointScript)
    {
        if (_alternativePathsDictionary.ContainsKey(finishingPointScript) == false)
        {
            return null;
        }

        return _alternativePathsDictionary[finishingPointScript];
    }

    public PointPathsLoader GeneratePaths()
    {
        // Creating all possible paths

        List<Path> paths = new List<Path>();

        Path basicPath = new Path(new List<PointScript> { this }, 0f, false);
        paths.Add(basicPath);

        bool allPathsAreFound = false;

        int o = 0;

        while (allPathsAreFound == false)
        {
            int k = 0;
            o += 1;
            List<Path> newPaths = new List<Path>();

            for (int i = 0; i < paths.Count; i++)
            {
                Path path = paths[i];
                PointScript lastPoint = path.Points[path.Points.Count - 1];

                if (path.Done == false)
                {
                    bool right = false;
                    bool left = false;
                    bool up = false;
                    bool down = false;
                    bool inwardsOrOutwards = false;

                    for (int j = 0; j < lastPoint._directions.Count; j++)
                    {
                        if (lastPoint._directions[j] == PointDirection.Down)
                        {
                            down = true;
                        }
                        else if (lastPoint._directions[j] == PointDirection.Up)
                        {
                            up = true;
                        }
                        else if (lastPoint._directions[j] == PointDirection.Left)
                        {
                            left = true;
                        }
                        else if (lastPoint._directions[j] == PointDirection.Right)
                        {
                            right = true;
                        }
                        else if (lastPoint._directions[j] == PointDirection.InwardsOrOutwards)
                        {
                            inwardsOrOutwards = true;
                        }
                    }

                    if (left)
                    {
                        Path newPath = new Path(path);

                        if (path.Contains(lastPoint.leftPoint) == false)
                        {
                            PointScript newPoint = lastPoint.leftPoint;

                            float distance = Mathf.Sqrt(((newPoint.gameObject.transform.position.x - lastPoint.gameObject.transform.position.x) *
                                                        (newPoint.gameObject.transform.position.x - lastPoint.gameObject.transform.position.x)) +
                                                        ((newPoint.gameObject.transform.position.y - lastPoint.gameObject.transform.position.y) *
                                                        (newPoint.gameObject.transform.position.y - lastPoint.gameObject.transform.position.y)));

                            newPath.GrowPath(newPoint, distance);
                            newPaths.Add(newPath);
                            path.SetDone(true);
                            k += 1;
                        }
                    }

                    if (right)
                    {
                        Path newPath = new Path(path);

                        if (path.Contains(lastPoint.rightPoint) == false)
                        {
                            PointScript newPoint = lastPoint.rightPoint;

                            float distance = Mathf.Sqrt(((newPoint.gameObject.transform.position.x - lastPoint.gameObject.transform.position.x) *
                                                        (newPoint.gameObject.transform.position.x - lastPoint.gameObject.transform.position.x)) +
                                                        ((newPoint.gameObject.transform.position.y - lastPoint.gameObject.transform.position.y) *
                                                        (newPoint.gameObject.transform.position.y - lastPoint.gameObject.transform.position.y)));

                            newPath.GrowPath(newPoint, distance);
                            newPaths.Add(newPath);
                            path.SetDone(true);
                            k += 1;
                        }
                    }

                    if (up)
                    {
                        Path newPath = new Path(path);

                        if (path.Contains(lastPoint.upPoint) == false)
                        {
                            PointScript newPoint = lastPoint.upPoint;

                            float distance = Mathf.Sqrt(((newPoint.gameObject.transform.position.x - lastPoint.gameObject.transform.position.x) *
                                                        (newPoint.gameObject.transform.position.x - lastPoint.gameObject.transform.position.x)) +
                                                        ((newPoint.gameObject.transform.position.y - lastPoint.gameObject.transform.position.y) *
                                                        (newPoint.gameObject.transform.position.y - lastPoint.gameObject.transform.position.y)));

                            newPath.GrowPath(newPoint, distance);
                            newPaths.Add(newPath);
                            path.SetDone(true);
                            k += 1;
                        }
                    }

                    if (down)
                    {
                        Path newPath = new Path(path);

                        if (path.Contains(lastPoint.downPoint) == false)
                        {
                            PointScript newPoint = lastPoint.downPoint;

                            float distance = Mathf.Sqrt(((newPoint.gameObject.transform.position.x - lastPoint.gameObject.transform.position.x) *
                                                        (newPoint.gameObject.transform.position.x - lastPoint.gameObject.transform.position.x)) +
                                                        ((newPoint.gameObject.transform.position.y - lastPoint.gameObject.transform.position.y) *
                                                        (newPoint.gameObject.transform.position.y - lastPoint.gameObject.transform.position.y)));

                            newPath.GrowPath(newPoint, distance);
                            newPaths.Add(newPath);
                            path.SetDone(true);
                            k += 1;
                        }
                    }

                    if (inwardsOrOutwards)
                    {
                        Path newPath = new Path(path);

                        if (path.Contains(lastPoint.inwardsOrOutwardsPoint) == false)
                        {
                            PointScript newPoint = lastPoint.inwardsOrOutwardsPoint;

                            newPath.GrowPath(newPoint, 0f);
                            newPaths.Add(newPath);
                            path.SetDone(true);
                            k += 1;
                        }
                    }
                }
            }

            if (k == 0)
            {
                allPathsAreFound = true;
            }

            k = 0;

            foreach (Path newPath in newPaths)
            {
                paths.Add(newPath);
            }

            if (o > 10000)
            {
                allPathsAreFound = true;
            }
        }

        return new PointPathsLoader(paths, this);
    }

    public void Configure()
    {
        SetConnectedPointScripts();
        SetDirections();

        if (shouldUseGameObjects)
        {
            UseGameObjects();
        }

        _position = transform.position;
    }

    private void SetConnectedPointScripts()
    {
        List<PointScript> result = new List<PointScript>();

        if (upPoint)
        {
            result.Add(upPoint);
        }

        if (leftPoint)
        {
            result.Add(leftPoint);
        }

        if (rightPoint)
        {
            result.Add(rightPoint);
        }

        if (downPoint)
        {
            result.Add(downPoint);
        }

        _connectedPointScripts = result;

        if (inwardsOrOutwardsPoint)
        {
            _allConnectedPointScripts = new List<PointScript>(result);
            _allConnectedPointScripts.Add(inwardsOrOutwardsPoint);
        }
        else
        {
            _allConnectedPointScripts = new List<PointScript>(result);
        }
    }

    public List<PointScript> GetConnectedPointScripts(bool includeInwardsOrOutwards = false)
    {
        if (includeInwardsOrOutwards)
        {
            return _allConnectedPointScripts;
        }

        return _connectedPointScripts;
    }

    private void SetDirections()
    {
        _directions = new List<PointDirection>();

        if (upPoint)
        {
            _directions.Add(PointDirection.Up);
        }

        if (leftPoint)
        {
            _directions.Add(PointDirection.Left);
        }

        if (downPoint)
        {
            _directions.Add(PointDirection.Down);
        }

        if (rightPoint)
        {
            _directions.Add(PointDirection.Right);
        }

        if (inwardsOrOutwardsPoint)
        {
            _directions.Add(PointDirection.InwardsOrOutwards);
        }

        bool containsHor = false;
        bool containsVer = false;

        for (int i = 0; i < _directions.Count; i++)
        {
            if ((_directions[i] == PointDirection.Left) || (_directions[i] == PointDirection.Right))
            {
                containsHor = true;
            }

            if ((_directions[i] == PointDirection.Up) || (_directions[i] == PointDirection.Down))
            {
                containsVer = true;
            }
        }

        if (containsVer && containsHor)
        {
            _wayOfMoving = WayOfMoving.Both;
        }
        else if (containsVer)
        {
            _wayOfMoving = WayOfMoving.Vertical;
        }
        else if (containsHor)
        {
            _wayOfMoving = WayOfMoving.Horizontal;
        }
    }

    private void SetDoorScriptsInside()
    {
        _doorScriptsInside = MainScript.Instance.DoorsRTree.Search(_envelope).ToList();
    }

    public bool IsInside(Vector2 position)
    {
        if ((position.x <= maxX) && (position.y <= maxY) && (position.x >= minX) && (position.y >= minY))
        {
            return true;
        }

        return false;
    }

    public bool IsBordering(Vector2 position)
    {
        if (Mathf.Approximately(position.x, maxX) ||
            Mathf.Approximately(position.y, maxY) ||
            Mathf.Approximately(position.x, minX) ||
            Mathf.Approximately(position.y, minY))
        {
            return true;
        }

        return false;
    }
}

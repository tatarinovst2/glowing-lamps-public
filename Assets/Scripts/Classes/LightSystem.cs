using System;
using System.Collections.Generic;
using UnityEngine;
using Kit.Camera;
using RBush;

public class LightSystem : MonoBehaviour
{
    private static LightSystem _instance;
    public static LightSystem Instance => _instance;

    private RBush<LightScript> _lightsRTree = new(4);
    public RBush<LightScript> LightsRTree => _lightsRTree;
    private RBush<LightScript> _allLightsRTree = new(4);
    public RBush<LightScript> AllLightsRTree => _allLightsRTree;

    private HashSet<LightScript> _visibleLights = new();
    private List<LightScript> _currentVisibleLights = new();
    private HashSet<LightScript> _lightsToDeactivate = new();
    private HashSet<LightScript> _lightsToActivate = new();

    private void Awake()
    {
        _instance = this;
    }

    private void Start()
    {
        _lightsRTree.BulkLoad(MainScript.Instance.LightScripts);

        List<LightScript> allLightScripts = new List<LightScript>();
        allLightScripts.AddRange(MainScript.Instance.LightScripts);
        allLightScripts.AddRange(MainScript.Instance.OtherLightScripts);

        _allLightsRTree.BulkLoad(allLightScripts);

        // Set all lights to inactive, we will activate only those that are visible and keep track of them

        foreach (LightScript lightScript in MainScript.Instance.LightScripts)
        {
            lightScript.gameObject.SetActive(false);
        }

        foreach (LightScript lightScript in MainScript.Instance.OtherLightScripts)
        {
            lightScript.gameObject.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }

    private void Update()
    {
        Envelope cameraEnvelope = new Envelope(minX: CameraScript.Main.Camera.transform.position.x - CameraScript.Main.Camera.orthographicSize * CameraScript.Main.Camera.aspect,
            minY: CameraScript.Main.Camera.transform.position.y - CameraScript.Main.Camera.orthographicSize,
            maxX: CameraScript.Main.Camera.transform.position.x + CameraScript.Main.Camera.orthographicSize * CameraScript.Main.Camera.aspect,
            maxY: CameraScript.Main.Camera.transform.position.y + CameraScript.Main.Camera.orthographicSize);

        _currentVisibleLights.Clear();
        _allLightsRTree.SearchNonAlloc(cameraEnvelope, _currentVisibleLights);

        // Let's find lights that were visible before but are not visible now using set difference
        _lightsToDeactivate.Clear();
        _lightsToDeactivate.UnionWith(_visibleLights);
        _lightsToDeactivate.ExceptWith(_currentVisibleLights);

        foreach (LightScript lightScript in _lightsToDeactivate)
        {
            lightScript.gameObject.SetActive(false);
        }

        // Let's find lights that are visible now but were not visible before using set difference
        _lightsToActivate.Clear();
        _lightsToActivate.UnionWith(_currentVisibleLights);
        _lightsToActivate.ExceptWith(_visibleLights);

        foreach (LightScript lightScript in _lightsToActivate)
        {
            lightScript.gameObject.SetActive(true);
        }
    }
}

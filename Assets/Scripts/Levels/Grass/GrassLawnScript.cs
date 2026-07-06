using System;
using System.Collections.Generic;
using Kit.Camera;
using UnityEngine;
using Random = UnityEngine.Random;
using UnityEditor;

[Serializable]
public class GrassLawnGenerationInfo
{
    [SerializeField] private GrassGroup[] _grassGroups;
    public GrassGroup[] GrassGroups => _grassGroups;
    [SerializeField] private float _lawnWidth;
    public float LawnWidth => _lawnWidth;
    [SerializeField] private float _lawnHeight;
    public float LawnHeight => _lawnHeight;
    [SerializeField] private LawnType _lawnType;
    public LawnType LawnType => _lawnType;
    [SerializeField] private int _seed = -1;
    public int Seed => _seed;

    [SerializeField] private float _attractionFactor;
    public float AttractionFactor => _attractionFactor;
    [SerializeField] private float _attractionRadius;
    public float AttractionRadius => _attractionRadius;

    [Range(0f, 1f)]
    [SerializeField] private float _avoidanceFactor;
    public float AvoidanceFactor => _avoidanceFactor;
    [SerializeField] private float _avoidanceRadius;
    public float AvoidanceRadius => _avoidanceRadius;

    [Header("Pixel Perfect Grass")]
    [SerializeField]
    private bool _pixelPerfectGrass;
    public bool PixelPerfectGrass => _pixelPerfectGrass;
    [SerializeField]
    private int _pixelsPerUnit = 16;
    public int PixelsPerUnit => _pixelsPerUnit;

    [Header("Depth")]
    [SerializeField]
    private bool _setDepth = true;
    public bool SetDepth => _setDepth;
    [SerializeField]
    private float _baseDepth = 0f;
    public float BaseDepth => _baseDepth;
    [SerializeField]
    private float _yToDepthFactor = 0.02f;
    public float YToDepthFactor => _yToDepthFactor;

    public GrassLawnGenerationInfo()
    {
        
    }

    public GrassLawnGenerationInfo(GrassGroup[] grassGroups, float lawnWidth, float lawnHeight, LawnType lawnType,
        int seed, float attractionFactor, float attractionRadius, float avoidanceFactor, float avoidanceRadius,
        bool pixelPerfectGrass, int pixelsPerUnit, bool setDepth, float baseDepth, float yToDepthFactor)
    {
        _grassGroups = grassGroups;
        _lawnWidth = lawnWidth;
        _lawnHeight = lawnHeight;
        _lawnType = lawnType;
        _seed = seed;
        _attractionFactor = attractionFactor;
        _attractionRadius = attractionRadius;
        _avoidanceFactor = avoidanceFactor;
        _avoidanceRadius = avoidanceRadius;
        _pixelPerfectGrass = pixelPerfectGrass;
        _pixelsPerUnit = pixelsPerUnit;
        _setDepth = setDepth;
        _baseDepth = baseDepth;
        _yToDepthFactor = yToDepthFactor;
    }
}

public class GrassLawnScript : MonoBehaviour
{
    [SerializeField]
    private GrassLawnGenerationInfo _generationInfo;

    private List<GameObject> _spawnedGrass = new();
    private GrassScript[] _grassScripts;
    private bool _triggersEnabled = true;

    private void Start()
    {
        _grassScripts = GetComponentsInChildren<GrassScript>();

        List<Transform> interactableObjects = new List<Transform>();
        interactableObjects.Add(PlayerScript.Instance.transform);
    }

    public void SaveInfo(GrassLawnGenerationInfo info)
    {
        _generationInfo = info;
    }

    private void ClearPreviousGrass()
    {
        foreach (Transform child in transform)
        {
            if (child.gameObject.TryGetComponent(out GrassScript _))
            {
                if (_spawnedGrass.Contains(child.gameObject))
                {
                    continue;
                }

                DestroyImmediate(child.gameObject);
            }
        }

        foreach (var grass in _spawnedGrass)
        {
            DestroyImmediate(grass);
        }

        _spawnedGrass.Clear();
    }

    public void GenerateGrassLawn()
    {
#if UNITY_EDITOR
        // Check that attraction radius is larger than avoidance radius if both are enabled

        if (_generationInfo.AttractionFactor > 0f && _generationInfo.AvoidanceFactor > 0f)
        {
            if (_generationInfo.AttractionRadius < _generationInfo.AvoidanceRadius)
            {
                Debug.LogError("Attraction radius must be larger than avoidance radius if both are enabled! Aborting...");
                return;
            }
        }

        //

        ClearPreviousGrass();

        int usedSeed = _generationInfo.Seed == -1 ? System.DateTime.Now.Millisecond : _generationInfo.Seed;

        Random.InitState(usedSeed);

        foreach (var grassGroup in _generationInfo.GrassGroups)
        {
            int cycleCount1 = 0;

            int spawnCount = 0;

            while (spawnCount < grassGroup.NumSpawned)
            {
                cycleCount1 += 1;

                if (cycleCount1 > 10000)
                {
                    Debug.LogError("Too many cycles, aborting");
                    break;
                }

                Vector3 spawnPosition = new Vector3();

                int cycleCount2 = 0;

                while (true)
                {
                    cycleCount2 += 1;

                    if (cycleCount2 > 10000)
                    {
                        Debug.LogError("Too many cycles, aborting");
                        break;
                    }

                    Vector2 spawnPositionNormalized;

                    if (_generationInfo.LawnType == LawnType.Rectangle)
                    {
                        spawnPositionNormalized = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f));
                    }
                    else
                    {
                        spawnPositionNormalized = Random.insideUnitCircle;
                    }

                    spawnPosition = new Vector2(spawnPositionNormalized.x * (_generationInfo.LawnWidth / 2), spawnPositionNormalized.y * (_generationInfo.LawnHeight / 2));

                    // Convert to pixel perfect position if enabled
                    if (_generationInfo.PixelPerfectGrass)
                    {
                        spawnPosition = new Vector2(Mathf.Round(spawnPosition.x * _generationInfo.PixelsPerUnit) / _generationInfo.PixelsPerUnit, 
                            Mathf.Round(spawnPosition.y * _generationInfo.PixelsPerUnit) / _generationInfo.PixelsPerUnit);
                    }

                    // Avoid spawning where other grasses were already spawned
                    float avoidanceChance = Random.value;

                    if (avoidanceChance < _generationInfo.AvoidanceFactor && _spawnedGrass.Count > 0)
                    {
                        bool closeEnough = false;

                        foreach (var existingGrass in _spawnedGrass)
                        {
                            float distance = Vector2.Distance(existingGrass.transform.localPosition, spawnPosition);
                            
                            if (distance < _generationInfo.AvoidanceRadius)
                            {
                                closeEnough = true;
                                break;
                            }
                        }

                        if (closeEnough)
                        {
                            continue;
                        }
                    }

                    // Apply attraction towards existing grasses
                    float attractionChance = Random.value;

                    if (attractionChance < _generationInfo.AttractionFactor && _spawnedGrass.Count > 0)
                    {
                        bool closeEnough = false;

                        foreach (var existingGrass in _spawnedGrass)
                        {
                            float distance = Vector2.Distance(existingGrass.transform.localPosition, spawnPosition);

                            if (distance < _generationInfo.AttractionRadius)
                            {
                                closeEnough = true;
                                break;
                            }
                        }

                        if (closeEnough == false)
                        {
                            continue;
                        }
                    }

                    // Check if the spawn position is within the group bounds
                    if (_generationInfo.LawnType == LawnType.Oval)
                    {
                        float distanceToCenterNormalized = spawnPositionNormalized.magnitude;

                        if (distanceToCenterNormalized > grassGroup.MinRadius &&
                            distanceToCenterNormalized < grassGroup.MaxRadius)
                        {
                            break;
                        }
                    }
                    else
                    {
                        if (spawnPosition.x > -_generationInfo.LawnWidth / 2 &&
                            spawnPosition.x < _generationInfo.LawnWidth / 2 &&
                            spawnPosition.y > -_generationInfo.LawnHeight / 2 &&
                            spawnPosition.y < _generationInfo.LawnHeight / 2)
                        {
                            break;
                        }
                    }
                }

                GameObject grassPrefab = grassGroup.GrassPrefabs[Random.Range(0, grassGroup.GrassPrefabs.Length)];
                GameObject newGrass = PrefabUtility.InstantiatePrefab(grassPrefab, transform) as GameObject;

                if (_generationInfo.SetDepth)  // Set the depth based on the Y position
                {
                    float depth = _generationInfo.BaseDepth + spawnPosition.y * _generationInfo.YToDepthFactor;
                    spawnPosition = new Vector3(spawnPosition.x, spawnPosition.y, depth);
                    Debug.Log($"Setting depth for grass at {spawnPosition} to {depth}");
                }

                newGrass.transform.localPosition = spawnPosition;
                newGrass.isStatic = true;

                Debug.Log($"Grass has local position {newGrass.transform.localPosition} and depth {newGrass.transform.localPosition.z}");
                Debug.Log($"Grass has position {newGrass.transform.position} and depth {newGrass.transform.position.z}");
                _spawnedGrass.Add(newGrass);

                spawnCount += 1;
            }
        }

        gameObject.isStatic = true;
#endif
    }

    private void Update()
    {
        bool insideCamera = false;

        Vector2 position = transform.position;

        foreach (CameraScript cameraScript in CameraScript.All)
        {
            // Choose one of the four closest corners to the camera

            Vector2 cameraPosition = cameraScript.transform.position;

            Vector2[] corners = new Vector2[4];

            corners[0] = new Vector2(_generationInfo.LawnWidth / 2, _generationInfo.LawnHeight / 2) + position;
            corners[1] = new Vector2(_generationInfo.LawnWidth / 2, -_generationInfo.LawnHeight / 2) + position;
            corners[2] = new Vector2(-_generationInfo.LawnWidth / 2, _generationInfo.LawnHeight / 2) + position;
            corners[3] = new Vector2(-_generationInfo.LawnWidth / 2, -_generationInfo.LawnHeight / 2) + position;

            float closestDistance = float.MaxValue;
            Vector2 closestCorner = Vector2.zero;

            foreach (Vector2 corner in corners)
            {
                float distance = Vector2.Distance(cameraPosition, corner);

                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestCorner = corner;
                }
            }

            if (cameraScript.IsWorldPositionInCameraView(closestCorner))
            {
                insideCamera = true;
                break;
            }
        }

        if (_triggersEnabled != insideCamera)
        {
            _triggersEnabled = insideCamera;

            foreach (GrassScript grassScript in _grassScripts)
            {
                grassScript.gameObject.SetActive(_triggersEnabled);
            }
        }
    }
}

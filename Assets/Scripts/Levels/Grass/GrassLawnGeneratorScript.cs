using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public enum LawnType
{
    Oval,
    Rectangle
}

public class GrassLawnGeneratorScript : MonoBehaviour
{
    [Header("Lawn Settings")]
    [SerializeField] private GrassGroup[] _grassGroups;
    [SerializeField] private float _lawnWidth;
    [SerializeField] private float _lawnHeight;
    [SerializeField] private LawnType _lawnType;
    [SerializeField] private int _seed = -1;
    
    [Header("Grass Spawning Settings")]
    [Range(0f, 1f)]
    [Tooltip("Chance that a grass object will spawn inside the attraction radius of another grass object")]
    [SerializeField] private float _attractionFactor;
    [Tooltip("Radius around each grass object that other grass objects will be attracted to")]
    [SerializeField] private float _attractionRadius;
    
    [Range(0f, 1f)]
    [Tooltip("Chance that a grass object will not spawn inside the avoidance radius of another grass object")]
    [SerializeField] private float _avoidanceFactor;
    [Tooltip("Radius around each grass object that other grass objects will avoid")]
    [SerializeField] private float _avoidanceRadius;
    
    [Header("Pixel Perfect Grass")]
    [SerializeField] private bool _pixelPerfectGrass;
    [SerializeField] private int _pixelsPerUnit = 16;

    [Header("Depth")]
    [SerializeField] private bool _setDepth = true;
    [SerializeField] private float _baseDepth = 0f;
    [SerializeField] private float _yToDepthFactor = 0.02f;

    [SerializeField] private GameObject _grassParentPrefab;

    private List<GameObject> _spawnedGrass = new();
    
    private Transform _grassParent;

    private void ClearPreviousGrass()
    {
        _spawnedGrass.Clear();
    }

    public void GenerateGrassLawn()
    {
        if (_attractionFactor > 0f && _avoidanceFactor > 0f)
        {
            if (_attractionRadius < _avoidanceRadius)
            {
                Debug.LogError("Attraction radius must be larger than avoidance radius if both are enabled! Aborting...");
                return;
            }
        }

        GameObject grassParent = Instantiate(_grassParentPrefab, transform.position, Quaternion.identity);

        ClearPreviousGrass();

        int usedSeed = _seed == -1 ? System.DateTime.Now.Millisecond : _seed;
        Random.InitState(usedSeed);
        grassParent.name = $"Grass Lawn {usedSeed}";

        _grassParent = grassParent.transform;

        GrassLawnScript lawnScript = _grassParent.GetComponent<GrassLawnScript>();
        if (lawnScript == null)
        {
            lawnScript = _grassParent.gameObject.AddComponent<GrassLawnScript>();
        }

        lawnScript.SaveInfo(ToGrassLawnGenerationInfo());
        lawnScript.GenerateGrassLawn();
    }

    private GrassLawnGenerationInfo ToGrassLawnGenerationInfo()
    {
        List<GrassGroup> grassGroups = new List<GrassGroup>();

        foreach (var grassGroup in _grassGroups)
        {
            grassGroups.Add(grassGroup.DeepCopy());
        }

        return new GrassLawnGenerationInfo(grassGroups.ToArray(), 
            _lawnWidth, _lawnHeight, _lawnType, _seed, _attractionFactor, 
            _attractionRadius, _avoidanceFactor, 
            _avoidanceRadius, _pixelPerfectGrass, _pixelsPerUnit,
            _setDepth, _baseDepth, _yToDepthFactor);
    }
}

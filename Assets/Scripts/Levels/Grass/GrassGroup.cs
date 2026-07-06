using UnityEngine;
using UnityEngine.Serialization;

[System.Serializable]
public class GrassGroup
{
    [SerializeField] private GameObject[] _grassPrefabs;
    [SerializeField] private float _minRadius;
    [SerializeField] private float _maxRadius;
    [SerializeField] private int _numSpawned;

    public GameObject[] GrassPrefabs => _grassPrefabs;
    public float MinRadius => _minRadius;
    public float MaxRadius => _maxRadius;
    public int NumSpawned => _numSpawned;

    public GrassGroup()
    {
        
    }
    
    public GrassGroup(GameObject[] grassPrefabs, float minRadius, float maxRadius, int numSpawned)
    {
        _grassPrefabs = grassPrefabs;
        _minRadius = minRadius;
        _maxRadius = maxRadius;
        _numSpawned = numSpawned;
    }
    
    public GrassGroup Copy()
    {
        return new GrassGroup(_grassPrefabs, _minRadius, _maxRadius, _numSpawned);
    }
    
    public GrassGroup DeepCopy()
    {
        GameObject[] grassPrefabs = new GameObject[_grassPrefabs.Length];
        
        for (int i = 0; i < _grassPrefabs.Length; i++)
        {
            grassPrefabs[i] = _grassPrefabs[i];
        }
        
        return new GrassGroup(grassPrefabs, _minRadius, _maxRadius, _numSpawned);
    }
}
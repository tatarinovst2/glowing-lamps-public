using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class GrassMapFillingScript : MonoBehaviour
{
    [SerializeField]
    private List<GameObject> _grassPrefabs = new();
    [SerializeField]
    private Vector2 _blockSize = new(10f, 10f);
    [SerializeField]
    private Vector2 _blockOffset;
    [SerializeField]
    private Rect _mapBounds;

    private void ClearChildren()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(transform.GetChild(i).gameObject);
        }
    }

    public void FillMap()
    {
#if UNITY_EDITOR
        ClearChildren();
        
        for (float x = _mapBounds.xMin; x < _mapBounds.xMax; x += _blockSize.x)
        {
            for (float y = _mapBounds.yMin; y < _mapBounds.yMax; y += _blockSize.y)
            {
                Vector2 blockPosition = new(x, y);
                Vector2 spawnPosition = blockPosition + _blockOffset;
                
                GameObject grassPrefab = _grassPrefabs[Random.Range(0, _grassPrefabs.Count)];
                GameObject spawnedGrass = PrefabUtility.InstantiatePrefab(grassPrefab, transform) as GameObject;
                spawnedGrass.transform.localPosition = spawnPosition;
            }
        }
#endif
    }
}

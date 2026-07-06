using System;
using UnityEngine;

public class SparkSystem : MonoBehaviour
{
    private static SparkSystem _instance;
    public static SparkSystem Instance => _instance;

    [SerializeField]
    private GameObject _smallSparkPrefab;
    public GameObject SmallSparkPrefab => _smallSparkPrefab;

    [SerializeField]
    private GameObject _bigSparkPrefab;
    public GameObject BigSparkPrefab => _bigSparkPrefab;

    private void Awake()
    {
        _instance = this;
    }

    private void OnDestroy()
    {
        _instance = null;
    }
}

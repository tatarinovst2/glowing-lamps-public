using System;
using System.Collections.Generic;
using Kit.Saving;
using UnityEngine;
using UnityEngine.Serialization;

[System.Serializable]
internal class Instantiateable
{
    [SerializeField]
    private string _instantiateableName;
    public string InstantiateableName => _instantiateableName;

    [SerializeField]
    private GameObject _placeablePrefab;
    public GameObject PlaceablePrefab => _placeablePrefab;
}

public class InstantiateableSystem : MonoBehaviour, IPreSaveable
{
    private static InstantiateableSystem _instance;
    public static InstantiateableSystem Instance => _instance;

    private static int _latestPlaceableTag = 10000;

    [SerializeField]
    private Instantiateable[] _instantiateables;

    private List<InstantiateableObjectScript> _instantiateableObjectScripts = new();
    public List<InstantiateableObjectScript> InstantiateableObjectScripts => _instantiateableObjectScripts;

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public static int GenerateNewPlaceableTag()
    {
        _latestPlaceableTag += 1;

        return _latestPlaceableTag - 1;
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetInt("InstantiateableSystem" + "InstantiateableObjectScripts" + "Count",
            _instantiateableObjectScripts.Count);

        for (int i = 0; i < _instantiateableObjectScripts.Count; i++)
        {
            SaveSystem.SavePrefs.SetString("InstantiateableSystem" + "InstantiateableObjectScripts" + i + "InstantiateableName",
                _instantiateableObjectScripts[i].InstantiateableName);
            SaveSystem.SavePrefs.SetInt("InstantiateableSystem" + "InstantiateableObjectScripts" + i + "InstantiateableTag",
                _instantiateableObjectScripts[i].InstantiateableTag);
            SaveSystem.SavePrefs.SetVector3("InstantiateableSystem" + "InstantiateableObjectScripts" + i + "Position",
                _instantiateableObjectScripts[i].transform.position);
        }

        //

        SaveSystem.SavePrefs.SetInt("InstantiateableSystem" + "LatestPlaceableTag", _latestPlaceableTag);
    }

    public void Load()
    {
        int instantiateableObjectScriptsCount = SaveSystem.SavePrefs.GetInt("InstantiateableSystem" + "InstantiateableObjectScripts" + "Count");

        for (int i = 0; i < instantiateableObjectScriptsCount; i++)
        {
            string instantiateableName = SaveSystem.SavePrefs.GetString("InstantiateableSystem" + "InstantiateableObjectScripts" + i + "InstantiateableName");
            int instantiateableTag = SaveSystem.SavePrefs.GetInt("InstantiateableSystem" + "InstantiateableObjectScripts" + i + "InstantiateableTag");
            Vector3 position = SaveSystem.SavePrefs.GetVector3("InstantiateableSystem" + "InstantiateableObjectScripts" + i + "Position");

            foreach (var instantiateable in _instantiateables)
            {
                if (instantiateable.InstantiateableName == instantiateableName)
                {
                    Instantiate(instantiateable.PlaceablePrefab, position, Quaternion.identity).GetComponent<InstantiateableObjectScript>().Configure(instantiateableTag);
                    break;
                }
            }
        }

        //

        _latestPlaceableTag = SaveSystem.SavePrefs.GetInt("InstantiateableSystem" + "LatestPlaceableTag", _latestPlaceableTag);
    }
}

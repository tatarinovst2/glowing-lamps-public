using Kit.Saving;
using UnityEngine;

public class RespawnPointSystem : MonoBehaviour, ISaveable
{
    private static RespawnPointSystem _instance;
    public static RespawnPointSystem Instance => _instance;

    [SerializeField]
    private RespawnPointScript _defaultRespawnPointScript;
    public RespawnPointScript DefaultRespawnPointScript => _defaultRespawnPointScript;

    private RespawnPointScript _currentRespawnPointScript;
    public RespawnPointScript CurrentRespawnPointScript => _currentRespawnPointScript;

    public void SetAsCurrent(RespawnPointScript respawnPointScript)
    {
        _currentRespawnPointScript = respawnPointScript;
    }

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

    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }

    public void Save()
    {
        if (_currentRespawnPointScript != null)
        {
            SaveSystem.SavePrefs.SetInt("CurrentRespawnPointScript", _currentRespawnPointScript.RespawnPointTag, sceneSensitive: true);
        }
        else
        {
            SaveSystem.SavePrefs.SetInt("CurrentRespawnPointScript", 0, sceneSensitive: true);
        }
    }

    public void Load()
    {
        int currentRespawnPointTag = SaveSystem.SavePrefs.GetInt("CurrentRespawnPointScript", sceneSensitive: true);

        if (currentRespawnPointTag > 0)
        {
            _currentRespawnPointScript = UsefulFunctions.RespawnPointScriptWithTag(currentRespawnPointTag);
        }
        else
        {
            _currentRespawnPointScript = null;
        }
    }
}

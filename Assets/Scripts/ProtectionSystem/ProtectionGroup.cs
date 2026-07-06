using System.Collections.Generic;
using Kit.Dialogue;
using Kit.Saving;
using UnityEngine;
using UnityEngine.Serialization;

[System.Serializable]
public class ProtectionGroup
{
    [SerializeField]
    private string _protectionGroupName;
    public string ProtectionGroupName => _protectionGroupName;
    [SerializeField]
    private List<BotScript> _botsUnderProtection;
    public List<BotScript> BotsUnderProtection => _botsUnderProtection;
    [SerializeField]
    private int _pointsToTriggerProtection = 3;
    [SerializeField]
    private List<BotScript> _botsToSpawn;
    [SerializeField]
    private DialogueStarter _dialogueStarter;
    [SerializeField]
    private List<Transform> _spawnPoints;

    private List<BotScript> _botsAssaulted = new();
    private bool _isProtectionTriggered;
    public bool IsProtectionTriggered => _isProtectionTriggered;

    public void RegisterAssault(BotScript botScript)
    {
        if (!_botsAssaulted.Contains(botScript))
        {
            _botsAssaulted.Add(botScript);

            if (_isProtectionTriggered == false && _botsAssaulted.Count == _pointsToTriggerProtection)
            {
                TriggerProtection();
            }
        }
    }

    public Vector2 ChooseSpawnPoint()
    {
        Transform playerTransform = PlayerScript.Instance.transform;
        Transform chosenPoint = _spawnPoints[0];

        float maxDistance = Vector2.Distance(playerTransform.position, chosenPoint.position);

        foreach (Transform spawnPoint in _spawnPoints)
        {
            float distance = Vector2.Distance(playerTransform.position, spawnPoint.position);

            if (distance > maxDistance)
            {
                maxDistance = distance;
                chosenPoint = spawnPoint;
            }
        }

        return chosenPoint.position;
    }

    public void TriggerProtection()
    {
        if (_isProtectionTriggered)
        {
            Debug.LogWarning("Protection is already triggered!");
            return;
        }

        _isProtectionTriggered = true;
        Vector2 spawnPoint = ChooseSpawnPoint();

        foreach (BotScript botScript in _botsToSpawn)
        {
            botScript.Spawn(spawnPoint);
        }

        Debug.Log("Protection triggered!");
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool("ProtectionGroup" + _protectionGroupName + "IsProtectionTriggered", _isProtectionTriggered);

        foreach (BotScript botScript in _botsAssaulted)
        {
            SaveSystem.SavePrefs.SetBool("ProtectionGroup" + _protectionGroupName + "Bot" + botScript.BotTag + "IsAssaulted", true);
        }
    }
}

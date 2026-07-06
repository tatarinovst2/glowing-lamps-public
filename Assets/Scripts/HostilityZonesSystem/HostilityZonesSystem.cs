using System;
using System.Collections.Generic;
using UnityEngine;
using Kit.Messages;
using Kit.UI;

public enum HostilityZoneType
{
    Neutral,
    Hostile
}

[Serializable]
public class HostilityZoneGroup
{
    [SerializeField]
    private Message _message;
    public Message Message => _message;

    [SerializeField]
    private HostilityZoneType _hostilityZoneType;
    public HostilityZoneType HostilityZoneType => _hostilityZoneType;

    [SerializeField]
    private List<HostilityZoneScript> _hostilityZoneScripts = new();
    public List<HostilityZoneScript> HostilityZoneScripts => _hostilityZoneScripts;

    [SerializeField]
    private List<BotScript> _botScriptsNativeToZone = new();
    public List<BotScript> BotScriptsNativeToZone => _botScriptsNativeToZone;

    private Dictionary<BotScript, int> _botCounts = new();

    private List<BotScript> _botScriptsInZone = new();
    public List<BotScript> BotScriptsInZone => _botScriptsInZone;

    private int _playerZoneCount;
    public bool IsPlayerInZone => _playerZoneCount > 0;

    private bool _prevIsPlayerInZone;

    public void Configure()
    {
        foreach (HostilityZoneScript hostilityZoneScript in _hostilityZoneScripts)
        {
            if (hostilityZoneScript == null)
            {
                Debug.LogError("One of the hostility zone scripts is null!");
                continue;
            }

            hostilityZoneScript.OnHumanoidEnterZoneEvent += OnHumanoidEnterZone;
            hostilityZoneScript.OnHumanoidExitZoneEvent += OnHumanoidExitZone;
        }

        foreach (BotScript botScript in _botScriptsNativeToZone)
        {
            if (botScript == null)
            {
                Debug.LogError("One of the bot scripts native to zone is null!");
                continue;
            }

            botScript.SetNativeHostilityZoneGroup(this);
        }
    }

    public void Unconfigure()
    {
        foreach (HostilityZoneScript hostilityZoneScript in _hostilityZoneScripts)
        {
            if (hostilityZoneScript == null)
            {
                continue;
            }

            hostilityZoneScript.OnHumanoidEnterZoneEvent -= OnHumanoidEnterZone;
            hostilityZoneScript.OnHumanoidExitZoneEvent -= OnHumanoidExitZone;
        }
    }

    private void OnHumanoidEnterZone(HumanoidScript humanoidScript)
    {
        if (humanoidScript is PlayerScript)
        {
            _playerZoneCount++;
        }
        else if (humanoidScript is BotScript botScript)
        {
            if (_botCounts.TryGetValue(botScript, out var count))
            {
                _botCounts[botScript] = count + 1;
            }
            else
            {
                _botCounts[botScript] = 1;
                _botScriptsInZone.Add(botScript);

                botScript.SetCurrentHostilityZoneGroup(this);
            }
        }
    }

    private void OnHumanoidExitZone(HumanoidScript humanoidScript)
    {
        if (humanoidScript is PlayerScript)
        {
            _playerZoneCount = Math.Max(_playerZoneCount - 1, 0);
        }
        else if (humanoidScript is BotScript botScript)
        {
            if (_botCounts.TryGetValue(botScript, out var count))
            {
                count = Math.Max(count - 1, 0);

                if (count == 0)
                {
                    _botCounts.Remove(botScript);
                    _botScriptsInZone.Remove(botScript);

                    botScript.SetCurrentHostilityZoneGroup(null);
                }
                else
                {
                    _botCounts[botScript] = count;
                }
            }
        }
    }

    public void ShowMessage()
    {
        var color = _hostilityZoneType == HostilityZoneType.Hostile
            ? UIMessageColorScheme.Red
            : UIMessageColorScheme.Default;
        UIMessagePresenterControllerScript.Instance.ShowMessage(_message, color);
    }

    public void CheckZoneChanges()
    {
        if (_prevIsPlayerInZone != IsPlayerInZone)
        {
            if (IsPlayerInZone)
            {
                PlayerScript.Instance.SetCurrentHostilityZoneGroup(this);
            }
            else
            {
                PlayerScript.Instance.SetCurrentHostilityZoneGroup(null);
            }

            _prevIsPlayerInZone = IsPlayerInZone;
        }
    }

    public bool IsPositionInZone(Vector2 position)
    {
        foreach (HostilityZoneScript hostilityZoneScript in _hostilityZoneScripts)
        {
            if (hostilityZoneScript.IsPositionInZone(position))
            {
                return true;
            }
        }

        return false;
    }
}

public class HostilityZonesSystem : MonoBehaviour
{
    private static HostilityZonesSystem _instance;
    public static HostilityZonesSystem Instance => _instance;

    [SerializeField]
    private List<HostilityZoneGroup> _hostilityZoneGroups = new();
    [SerializeField]
    private HostilityZoneType _defaultHostilityZoneType = HostilityZoneType.Neutral;
    [SerializeField]
    private Message _defaultMessage;

    private HostilityZoneGroup _prevPlayerHostilityZoneGroup;

    private void Awake()
    {
        if (_defaultMessage == null)
        {
            Debug.LogError("Default message is not set in HostilityZonesSystem.");
        }

        foreach (var hostilityZoneGroup in _hostilityZoneGroups)
        {
            hostilityZoneGroup.Configure();
        }

        if (_instance == null)
        {
            _instance = this;
        }
        else
        {
            Debug.LogError("Multiple instances of HostilityZonesSystem detected. Destroying the new instance.");
            Destroy(this);
        }
    }

    private void OnDestroy()
    {
        foreach (var hostilityZoneGroup in _hostilityZoneGroups)
        {
            hostilityZoneGroup.Unconfigure();
        }

        if (_instance == this)
        {
            _instance = null;
        }
    }

    private void UpdatePlayerHostilityZoneGroup()
    {
        HostilityZoneGroup newHostilityZoneGroup = PlayerScript.Instance.CurrentHostilityZoneGroup;

        if (newHostilityZoneGroup != null)
        {
            if (_prevPlayerHostilityZoneGroup != newHostilityZoneGroup)
            {
                _prevPlayerHostilityZoneGroup = newHostilityZoneGroup;
                _prevPlayerHostilityZoneGroup.ShowMessage();
            }
        }
        else
        {
            if (_prevPlayerHostilityZoneGroup != null)
            {
                _prevPlayerHostilityZoneGroup = null;
                UIMessagePresenterControllerScript.Instance.ShowMessage(_defaultMessage,
                    _defaultHostilityZoneType == HostilityZoneType.Hostile ? UIMessageColorScheme.Red : UIMessageColorScheme.Default);
            }
        }
    }

    private void LateUpdate()
    {
        foreach (var zoneGroup in _hostilityZoneGroups)
        {
            zoneGroup.CheckZoneChanges();
        }

        UpdatePlayerHostilityZoneGroup();
    }

    public HostilityZoneType GetHostilityZoneType(Vector2 position)
    {
        foreach (var zoneGroup in _hostilityZoneGroups)
        {
            if (zoneGroup.IsPositionInZone(position))
            {
                return zoneGroup.HostilityZoneType;
            }
        }

        return _defaultHostilityZoneType;
    }
}

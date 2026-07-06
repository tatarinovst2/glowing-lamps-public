using UnityEngine;

public class AssaultedBot
{
    private BotScript _botScript;
    public BotScript BotScript => _botScript;

    private float _timeSinceAssault = 0f;
    public float TimeSinceAssault => _timeSinceAssault;

    private bool _hasSeenPlayerBeingAggressive = false;
    public bool HasSeenPlayerBeingAggressive => _hasSeenPlayerBeingAggressive;

    private bool _isRegistered = false;
    public bool IsRegistered => _isRegistered;

    private ProtectionGroup _protectionGroup;
    public ProtectionGroup ProtectionGroup => _protectionGroup;

    public void Register()
    {
        _isRegistered = true;
        _protectionGroup.RegisterAssault(_botScript);
    }

    public void SetHasSeenPlayerBeingAggressive(bool hasSeenPlayerBeingAggressive)
    {
        _hasSeenPlayerBeingAggressive = hasSeenPlayerBeingAggressive;
    }

    public void ResetTimeSinceAssault()
    {
        _timeSinceAssault = 0f;
    }

    public void OuterUpdate()
    {
        _timeSinceAssault += Time.deltaTime;
    }

    public AssaultedBot(BotScript botScript, ProtectionGroup protectionGroup)
    {
        _botScript = botScript;
        _protectionGroup = protectionGroup;
    }
}

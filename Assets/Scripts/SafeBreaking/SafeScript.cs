using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.Saving;
using Kit.UI;
using Kit.Interaction;

public enum SafeState
{
	Locked,
	Opened,
	Blocked
}

public enum SafeBreakingDifficulty
{
    Easy,
    Medium,
    Hard
}

public class SafeScript : GLKeyInteractableObjectScript, ISaveable
{
    [Header("Main variables")]
    [SerializeField]
    private int _securityLockTag;

    [SerializeField]
    private SafeBreakingDifficulty _difficultyFactor;
    [SerializeField]
    private AudioSource _alarmAudioSource;

    [Header("Fill either of these")]
    [SerializeField]
    private string _groupNameTheSafeBelongsTo;
    [SerializeField]
    private BotScript[] _botScriptsToAlert;

    private SafeState _safeState;
    private Group _group;

    [SerializeField]
    private List<GameObject> _blockableObjectsBySafe = new();
    private List<IBlockableBySafe> _blockablesBySafe = new();

    protected override void Start()
    {
        base.Start();

        _group = GroupSystem.Instance.GetGroup(_groupNameTheSafeBelongsTo);

        if (_blockableObjectsBySafe.Count == 0)
        {
            _blockablesBySafe.AddRange(GetComponents<IBlockableBySafe>());
        }
        else
        {
            foreach (GameObject blockableObject in _blockableObjectsBySafe)
            {
                if (blockableObject.TryGetComponent<IBlockableBySafe>(out var blockableBySafe))
                {
                    _blockablesBySafe.Add(blockableBySafe);
                }
                else
                {
                    Debug.LogError($"Object {blockableObject.name} doesn't have IBlockableBySafe interface!");
                }
            }
        }

        foreach (IBlockableBySafe blockableBySafe in _blockablesBySafe)
        {
            blockableBySafe.SetBlockedBySafe(_safeState is SafeState.Blocked or SafeState.Locked);
        }
    }

    public void SetSafeState(SafeState safeState)
    {
        if (safeState == SafeState.Blocked)
        {
            StartCoroutine(BlockForSecondsCoroutine(30f));
        }

        if (safeState is SafeState.Opened && _safeState is not SafeState.Opened)
        {
            foreach (IBlockableBySafe blockableBySafe in _blockablesBySafe)
            {
                blockableBySafe.SetBlockedBySafe(false);
            }
        }

        _safeState = safeState;
    }

    private IEnumerator BlockForSecondsCoroutine(float seconds)
    {
    	_safeState = SafeState.Blocked;
        AlertBots();

    	yield return new WaitForSeconds(seconds);

    	_safeState = SafeState.Locked;
    }

    private void AlertBots()
    {
        _alarmAudioSource.Play();

        // If the safe belongs to a group, alert all bots in that group that are 10f away

        List<BotScript> botsToAlert = new List<BotScript>();

        if (_group != null)
        {
            botsToAlert = _group.GetAllBotScripts();
        }
        else
        {
            botsToAlert = new List<BotScript>(_botScriptsToAlert);
        }

        MainScript.Instance.MakeSound(transform.position, new Vector2(15f, 10f), 100f,
            goingToCheckPosition: transform.position, disturbanceReason: DisturbanceReason.SecurityAlarm, botScripts: botsToAlert);
    }

    public void OnHitExplosionPuff()
    {
        if (_safeState is SafeState.Opened)
        {
            return;
        }

        SetSafeState(SafeState.Opened);
    }

    protected override void Action(InteractorScript interactorScript)
    {
        base.Action(interactorScript);

        SafeBreakingSystem.Instance.ExecuteIntro(_difficultyFactor, this);
    }

    public override bool IsInteractivityBlocked()
    {
        if (PlayerScript.Instance.PlayerPositionState == PlayerPositionState.InHideout ||
             PlayerScript.Instance.PlayerPositionState == PlayerPositionState.InVentilation)
        {
            return true;
        }

        if (PlayerScript.Instance.MovementType == MovementType.Running ||
            PlayerScript.Instance.MovementType == MovementType.Crouching)
        {
            return true;
        }

        if (_safeState is SafeState.Opened)
        {
            return true;
        }

        return base.IsInteractivityBlocked();
    }

    public void Load()
    {
        _safeState = (SafeState)SaveSystem.SavePrefs.GetInt("SecurityLock" + _securityLockTag + "SecurityLockState", sceneSensitive: true);
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetInt("SecurityLock" + _securityLockTag + "SecurityLockState", (int)_safeState, sceneSensitive: true);
    }
}

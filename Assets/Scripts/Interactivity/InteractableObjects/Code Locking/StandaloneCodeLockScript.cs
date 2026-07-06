using System;
using System.Collections.Generic;
using Kit.Interaction;
using Kit.Messages;
using Kit.Saving;
using Kit.UI;
using UnityEngine;

public class StandaloneCodeLockScript : GLKeyInteractableObjectScript, ISaveable, ICodeable
{
    [SerializeField]
    private int _codeLockTag;
    public int CodeLockTag => _codeLockTag;

    [SerializeField]
    private int _correctCode;
    public int CorrectCode => _correctCode;

    private bool _unlocked;

    [SerializeField]
    private List<GameObject> _blockableObjectsBySafe = new();
    private List<IBlockableBySafe> _blockablesBySafe = new();

    protected override void Start()
    {
        base.Start();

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
            blockableBySafe.SetBlockedBySafe(!_unlocked);
        }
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

        if (_unlocked)
        {
            return true;
        }

        return base.IsInteractivityBlocked();
    }

    protected override void Action(InteractorScript interactorScript)
    {
        base.Action(interactorScript);

        UICodeLockModeScript uiCodeLockModeScript = UIScript.Instance.GetModeScript<UICodeLockModeScript>();

        if (uiCodeLockModeScript == null)
        {
            Debug.LogError("UICodeLockModeScript is not found");
            return;
        }

        if (uiCodeLockModeScript)
        {
            uiCodeLockModeScript.Activate(_correctCode, this);
        }
    }

    public void Unlock()
    {
        _unlocked = true;

        foreach (IBlockableBySafe blockableBySafe in _blockablesBySafe)
        {
            blockableBySafe.SetBlockedBySafe(false);
        }
    }

    public void OnHitExplosionPuff()
    {
        if (_unlocked)
        {
            return;
        }

        Unlock();
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool("StandaloneCodeLock" + _codeLockTag, _unlocked);
    }

    public void Load()
    {
        _unlocked = SaveSystem.SavePrefs.GetBool("StandaloneCodeLock" + _codeLockTag);

        if (_unlocked)
        {
            Unlock();
        }
    }
}

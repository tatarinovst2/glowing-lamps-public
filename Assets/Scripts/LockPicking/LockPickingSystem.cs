using System;
using Kit.Items;
using Kit.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LockPickingSystem : MonoBehaviour
{
    private static LockPickingSystem _instance;
    public static LockPickingSystem Instance => _instance;

    private KeyLockingScript _currentKeyLockingScript;

    private void Awake()
    {
        _instance = this;
        
        UILockPickingScript.OnLockPickedEvent += OnLockPicked;
    }

    private void OnDestroy()
    {
        _instance = null;
        UILockPickingScript.OnLockPickedEvent -= OnLockPicked;
    }

    public void NewGame(KeyLockingScript keyLockingScript)
    {
        _currentKeyLockingScript = keyLockingScript;

        if (keyLockingScript.TeleporterScript)
        {
            UILockPickingScript.SetSeed($"{SceneManager.GetActiveScene().name} Teleporter {keyLockingScript.TeleporterScript.TeleporterTag}");
        }
        else if (keyLockingScript.DoorScript)
        {
            UILockPickingScript.SetSeed($"{SceneManager.GetActiveScene().name} Door {keyLockingScript.DoorScript.DoorTag}");
        }

        UIScript.Instance.ActivateUIMode<UILockPickingModeScript>();
    }

    private void OnLockPicked()
    {
        if (_currentKeyLockingScript == null)
        {
            Debug.LogError("Current key locking script is null");

            if (UIScript.Instance.CurrentUIModeScript is UILockPickingModeScript)
            {
                UIScript.Instance.DeactivateUIMode<UILockPickingModeScript>();
            }

            return;
        }

        UIScript.Instance.DeactivateUIMode<UILockPickingModeScript>();
        _currentKeyLockingScript.Unlock();
        ItemSystem.Instance.TryUseItem(ItemType.Lockpicks, 1);
    }
}

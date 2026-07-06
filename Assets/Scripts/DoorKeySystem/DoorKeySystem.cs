using System;
using System.Collections.Generic;
using Kit.Saving;
using UnityEngine;

public class DoorKeySystem : MonoBehaviour
{
    private static DoorKeySystem _instance;
    public static DoorKeySystem Instance => _instance;

    private List<DoorKeyScript> _doorKeyScripts = new();
    public List<DoorKeyScript> DoorKeyScripts => _doorKeyScripts;

    private Dictionary<BotScript, List<DoorKeyScript>> _botDoorKeyDictionary = new();

    private void Awake()
    {
        _instance = this;
    }

    private void Start()
    {
        foreach (DoorKeyScript doorKeyScript in MainScript.Instance.DoorKeyScripts)
        {
            if (doorKeyScript.OwnerBotScript != null && doorKeyScript.HoldsOnBot)
            {
                if (_botDoorKeyDictionary.ContainsKey(doorKeyScript.OwnerBotScript) == false)
                {
                    _botDoorKeyDictionary.Add(doorKeyScript.OwnerBotScript, new List<DoorKeyScript>());
                }

                _botDoorKeyDictionary[doorKeyScript.OwnerBotScript].Add(doorKeyScript);
            }
        }
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }

    public static bool IsDoorKeyTaken(DoorKey doorKey, out DoorKeyScript doorKeyScript)
    {
        doorKeyScript = null;

        for (int i = 0; i < MainScript.Instance.DoorKeyScripts.Count; i++)
        {
            if (MainScript.Instance.DoorKeyScripts[i].DoorKey == doorKey)
            {
                doorKeyScript = MainScript.Instance.DoorKeyScripts[i];

                if (doorKeyScript.IsTaken)
                {
                    return true;
                }
            }
        }

        if (doorKeyScript is null)
        {
            Debug.LogError("There is no doorKey with name + " + doorKey.DoorKeyName + " - DoorKeyScriptWithTag()");
        }

        return false;
    }

    public static bool IsDoorKeyWithNameTaken(string doorKeyName, out DoorKeyScript doorKeyScript)
    {
        doorKeyScript = null;

        for (int i = 0; i < MainScript.Instance.DoorKeyScripts.Count; i++)
        {
            if (string.Equals(MainScript.Instance.DoorKeyScripts[i].DoorKey.DoorKeyName,
                doorKeyName, StringComparison.CurrentCultureIgnoreCase))
            {
                doorKeyScript = MainScript.Instance.DoorKeyScripts[i];

                if (doorKeyScript.IsTaken)
                {
                    return true;
                }
            }
        }

        if (doorKeyScript is null)
        {
            Debug.LogError("There is no doorKey with name + " + doorKeyName + " - DoorKeyScriptWithTag()");
        }

        return false;
    }

    public static bool IsDoorKeyOfTagTaken(int doorKeyTag, out DoorKeyScript doorKeyScript)
    {
        doorKeyScript = null;

        for (int i = 0; i < MainScript.Instance.DoorKeyScripts.Count; i++)
        {
            if (MainScript.Instance.DoorKeyScripts[i].GetComponent<DoorKeyScript>().DoorKeyTag == doorKeyTag)
            {
                doorKeyScript = MainScript.Instance.DoorKeyScripts[i].GetComponent<DoorKeyScript>();

                if (doorKeyScript.IsTaken)
                {
                    return true;
                }
            }
        }

        if (doorKeyScript is null)
        {
            Debug.LogError("There is no doorKey with tag + " + doorKeyTag + " - DoorKeyScriptWithTag()");
        }

        return false;
    }

    public DoorKeyScript DoorKeyScriptWithTag(int doorKeyTag)
    {
        for (int i = 0; i < MainScript.Instance.DoorKeyScripts.Count; i++)
        {
            if (MainScript.Instance.DoorKeyScripts[i].GetComponent<DoorKeyScript>().DoorKeyTag == doorKeyTag)
            {
                return MainScript.Instance.DoorKeyScripts[i].GetComponent<DoorKeyScript>();
            }
        }

        Debug.LogError("There is no doorKey with tag + " + doorKeyTag + " - DoorKeyScriptWithTag()");
        return null;
    }

    public void MoveKeyToBot(DoorKeyScript doorKeyScript, BotScript botScript)
    {
        if (doorKeyScript.OwnerBotScript != null && doorKeyScript.HoldsOnBot)
        {
            if (_botDoorKeyDictionary.ContainsKey(doorKeyScript.OwnerBotScript))
            {
                _botDoorKeyDictionary[doorKeyScript.OwnerBotScript].Remove(doorKeyScript);

                if (doorKeyScript.OwnerBotScript.BotInventoryScript != null)
                {
                    doorKeyScript.OwnerBotScript.BotInventoryScript.TryRemoveDoorKey(doorKeyScript);
                }
            }
        }

        doorKeyScript.HangOnBot(botScript);

        if (_botDoorKeyDictionary.ContainsKey(botScript) == false)
        {
            _botDoorKeyDictionary.Add(botScript, new List<DoorKeyScript>());
        }

        _botDoorKeyDictionary[botScript].Add(doorKeyScript);
    }

    public List<DoorKeyScript> ReturnKeysHangingOnBot(BotScript botScript)
    {
        if (_botDoorKeyDictionary.ContainsKey(botScript))
        {
            return _botDoorKeyDictionary[botScript];
        }

        return new List<DoorKeyScript>();
    }
}

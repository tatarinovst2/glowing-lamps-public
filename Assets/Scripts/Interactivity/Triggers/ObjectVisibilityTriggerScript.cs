using System;
using System.Collections.Generic;
using Kit.Saving;
using UnityEngine;

public class ObjectVisibilityTriggerScript : MonoBehaviour, ISaveable
{
    [SerializeField]
    private bool _repeatable;
    public bool Repeatable => _repeatable;
    [SerializeField]
    private string _triggerName;
    public string TriggerName => _triggerName;

    [SerializeField]
    private bool _isAbleToFire = true;
    public bool IsAbleToFire => _isAbleToFire;

    [SerializeField]
    private List<HumanoidScript> _targetHumanoids = new();

    private bool _hasFired;
    protected bool HasFired => _hasFired;

    public delegate void OnObjectVisibilityTriggerFire(ObjectVisibilityTriggerScript objectVisibilityTriggerScript, HumanoidScript initiatorHumanoid);
    public static event OnObjectVisibilityTriggerFire OnObjectVisibilityTriggerFireEvent;

    private List<HumanoidScript> _humanoidsInTrigger = new();
    private List<HumanoidScript> _humanoidsForWhichTriggerHasFired = new();

    public void Reset()
    {
        _hasFired = false;
    }

    public void SetIsAbleToFire(bool isAbleToFire)
    {
        _isAbleToFire = isAbleToFire;
    }

    private bool DoesHumanoidSeeTrigger(HumanoidScript humanoidScript)
    {
        if (humanoidScript is PlayerScript)
        {
            if (CustomPhysics.IsVisibilityBlocked(humanoidScript.transform.position, transform.position))
            {
                return false;
            }

            return true;
        }

        if (humanoidScript is BotScript botScript)
        {
            return CustomPhysics.ShouldSeeThePoint(botScript, transform.position, false, false, 6f, 2f);
        }

        throw new ArgumentException("HumanoidScript is neither PlayerScript nor BotScript in ObjectVisibilityTriggerScript " + name + ", humanoidScript " + humanoidScript.name);
    }

    protected void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<HumanoidScript>() == null)
        {
            return;
        }

        HumanoidScript humanoidScript = collision.GetComponent<HumanoidScript>();

        if (_humanoidsInTrigger.Contains(humanoidScript) == false &&
            (_targetHumanoids.Contains(humanoidScript) || _targetHumanoids.Count == 0))
        {
            _humanoidsInTrigger.Add(humanoidScript);
        }
    }

    protected void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<HumanoidScript>() == null)
        {
            return;
        }

        HumanoidScript humanoidScript = collision.GetComponent<HumanoidScript>();

        if (_humanoidsInTrigger.Contains(humanoidScript))
        {
            _humanoidsInTrigger.Remove(humanoidScript);
        }
    }

    protected void OnTriggerStay2D(Collider2D other)
    {
        if (_isAbleToFire == false)
        {
            return;
        }

        if (_repeatable == false && _hasFired)
        {
            return;
        }

        foreach (HumanoidScript humanoidScript in _humanoidsInTrigger)
        {
            if (DoesHumanoidSeeTrigger(humanoidScript))
            {
                if (_humanoidsForWhichTriggerHasFired.Contains(humanoidScript) == false)
                {
                    _humanoidsForWhichTriggerHasFired.Add(humanoidScript);

                    OnObjectVisibilityTriggerFireEvent?.Invoke(this, humanoidScript);
                    _hasFired = true;
                }
            }
        }
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool("ObjectVisibilityTrigger" + _triggerName + "HasFired", _hasFired, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool("ObjectVisibilityTrigger" + _triggerName + "IsAbleToFire", IsAbleToFire, sceneSensitive: true);
    }

    public void Load()
    {
        _hasFired = SaveSystem.SavePrefs.GetBool("ObjectVisibilityTrigger" + _triggerName + "HasFired", sceneSensitive: true);

        if (SaveSystem.SavePrefs.HasKey("ObjectVisibilityTrigger" + _triggerName + "IsAbleToFire"))
        {
            _isAbleToFire = SaveSystem.SavePrefs.GetBool("TriggerSpace" + _triggerName + "IsAbleToFire",
                sceneSensitive: true);
        }
    }
}

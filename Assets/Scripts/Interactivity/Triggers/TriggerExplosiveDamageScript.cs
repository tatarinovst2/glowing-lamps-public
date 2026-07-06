using System.Collections.Generic;
using Kit.Interaction;
using Kit.Saving;
using UnityEngine;

public class TriggerExplosiveDamageScript : TriggerScript, ISaveable
{
    [SerializeField]
    private string _triggerName;
    public string TriggerName => _triggerName;

    [SerializeField]
    private List<GameObject> _debrisOnDamage = new();
    public List<GameObject> DebrisOnDamage => _debrisOnDamage;

    [SerializeField]
    private bool _replaceWithObject;
    public bool ReplaceWithObject => _replaceWithObject;
    [SerializeField]
    private List<GameObject> _objectsToBeReplacedWith;
    public List<GameObject> ObjectsToBeReplacedWith => _objectsToBeReplacedWith;
    [SerializeField]
    private List<GameObject> _objectsToHide;
    public List<GameObject> ObjectsToHide => _objectsToHide;

    [SerializeField]
    private bool _playSoundOnHit;
    public bool PlaySoundOnHit => _playSoundOnHit;
    [SerializeField]
    private AudioSource _audioSource;

    private bool _isOutdated;
    public bool IsOutdated => _isOutdated;
    private bool _hasFired;
    public bool HasFired => _hasFired;

    public delegate void OnExplosiveDamageTriggerFire(TriggerExplosiveDamageScript triggerExplosiveDamageScript);
    public static event OnExplosiveDamageTriggerFire OnExplosiveTriggerDamageFireEvent;

    private void Awake()
    {
        if (_playSoundOnHit && _audioSource == null)
        {
            Debug.LogError($"AudioSource is missing on {gameObject.name}. Please connect an AudioSource component.");
        }
    }

    public void SetIsOutdated(bool isOutdated)
    {
        _isOutdated = isOutdated;
    }

    public void OnHitExplosionPuff(HumanoidScript attackerScript)
    {
        if (attackerScript == null)
        {
            Fire(null);
        }
        else
        {
            Fire(attackerScript.gameObject);
        }
    }

    protected override void Fire(GameObject initiatorObject)
    {
        if (_hasFired || _isOutdated)
        {
            return;
        }

        if (_playSoundOnHit && _audioSource != null)
        {
            _audioSource.Play();
        }

        foreach (GameObject debris in _debrisOnDamage)
        {
            debris.SetActive(true);
        }

        if (_replaceWithObject)
        {
            foreach (GameObject objectToBeReplacedWith in _objectsToBeReplacedWith)
            {
                objectToBeReplacedWith.SetActive(true);
            }

            foreach (GameObject objectToHide in _objectsToHide)
            {
                objectToHide.SetActive(false);
            }
        }

        _hasFired = true;
        base.Fire(initiatorObject);
        OnExplosiveTriggerDamageFireEvent?.Invoke(this);
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool("ExplosiveDamageTrigger" + _triggerName + "HasFired", _hasFired, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool("ExplosiveDamageTrigger" + _triggerName + "IsOutdated", _isOutdated, sceneSensitive: true);
    }

    public void Load()
    {
        _hasFired = SaveSystem.SavePrefs.GetBool("ExplosiveDamageTrigger" + _triggerName + "HasFired", sceneSensitive: true);
        _isOutdated = SaveSystem.SavePrefs.GetBool("ExplosiveDamageTrigger" + _triggerName + "IsOutdated", sceneSensitive: true);

        if (_hasFired)
        {
            if (_replaceWithObject)
            {
                gameObject.SetActive(false);

                foreach (GameObject objectToBeReplacedWith in _objectsToBeReplacedWith)
                {
                    objectToBeReplacedWith.SetActive(true);
                }

                foreach (GameObject objectToHide in _objectsToHide)
                {
                    objectToHide.SetActive(false);
                }
            }
        }
    }
}

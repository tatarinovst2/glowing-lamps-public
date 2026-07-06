using System;
using System.Collections;
using System.Collections.Generic;
using Kit.Interaction;
using Kit.Saving;
using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(Collider2D))]
public class TriggerDamageScript : TriggerScript, IDamageable, ISaveable
{
    [SerializeField]
    private string _triggerName;
    public string TriggerName => _triggerName;
    [SerializeField]
    private float _health = 1f;
    private float _maxHealth;
    public float Health => _health;
    [FormerlySerializedAs("_debreeOnDamage")]
    [SerializeField]
    private List<GameObject> _debrisOnDamage = new();
    [SerializeField]
    private bool _replaceWithObject;
    [SerializeField]
    private GameObject _finalDebris;
    [SerializeField]
    private GameObject _objectToBeReplacedWith;
    [SerializeField]
    private bool _playSoundOnHit;
    [SerializeField]
    private List<AudioClip> _hitSounds = new();
    private bool _isOutdated;
    public bool IsOutdated => _isOutdated;
    private bool _hasFired;
    public bool HasFired => _hasFired;
    [SerializeField]
    private AudioSource _audioSource;

    public delegate void OnDamageTriggerFire(TriggerDamageScript triggerDamageScript, GameObject initiatorObject);
    public static event OnDamageTriggerFire OnTriggerDamageFireEvent;

    private void Awake()
    {
        if (_playSoundOnHit && _hitSounds.Count == 0)
        {
            Debug.LogError($"Hit sounds list is empty for {gameObject.name}. Please add at least one sound clip.");
        }

        if (_playSoundOnHit && _audioSource == null)
        {
            Debug.LogError($"AudioSource is missing on {gameObject.name}. Please connect an AudioSource component.");
        }

        _maxHealth = _health;
    }

    public void SetIsOutdated(bool isOutdated)
    {
        _isOutdated = isOutdated;
    }

    public void GetHit(float damage, HumanoidScript attackerScript, bool lethal = false)
    {
        _health -= damage;

        // Activate debris based on the maximum health thresholds
        for (int i = 0; i < _debrisOnDamage.Count; i++)
        {
            // Compute threshold for debris[i]
            float threshold = _maxHealth - ((_maxHealth / (_debrisOnDamage.Count + 1)) * (i + 1));

            if (_health <= threshold)
            {
                if (_debrisOnDamage[i] != null && !_debrisOnDamage[i].activeSelf)
                {
                    _debrisOnDamage[i].SetActive(true);
                }
            }
        }

        if (_playSoundOnHit && _hitSounds.Count > 0)
        {
            int randomIndex = UnityEngine.Random.Range(0, _hitSounds.Count);
            _audioSource.PlayOneShot(_hitSounds[randomIndex]);
        }

        if (_health <= 0f)
        {
            _health = 0f;

            if (_finalDebris != null)
            {
                _finalDebris.SetActive(true);
            }

            if (_replaceWithObject)
            {
                gameObject.SetActive(false);
                _objectToBeReplacedWith?.SetActive(true);
            }

            Fire(attackerScript.gameObject == null ? null : attackerScript.gameObject);
        }
    }

    protected override void Fire(GameObject initiatorObject)
    {
        if (_hasFired || _isOutdated)
        {
            return;
        }

        base.Fire(initiatorObject);

        _hasFired = true;
        OnTriggerDamageFireEvent?.Invoke(this, initiatorObject);
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool("DamageTrigger" + _triggerName + "HasFired", _hasFired, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool("DamageTrigger" + _triggerName + "IsOutdated", _isOutdated, sceneSensitive: true);
        SaveSystem.SavePrefs.SetFloat("DamageTrigger" + _triggerName + "Health", _health, sceneSensitive: true);
    }

    public void Load()
    {
        _hasFired = SaveSystem.SavePrefs.GetBool("DamageTrigger" + _triggerName + "HasFired", sceneSensitive: true);
        _isOutdated = SaveSystem.SavePrefs.GetBool("DamageTrigger" + _triggerName + "IsOutdated", sceneSensitive: true);
        _health = SaveSystem.SavePrefs.GetFloat("DamageTrigger" + _triggerName + "Health", sceneSensitive: true);

        if (_health <= 0f)
        {
            _health = 0f;

            if (_replaceWithObject)
            {
                gameObject.SetActive(false);
                _objectToBeReplacedWith?.SetActive(true);
            }
        }
    }
}

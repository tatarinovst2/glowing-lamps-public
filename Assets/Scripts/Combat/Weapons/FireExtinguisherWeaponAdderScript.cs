using System;
using Kit.Saving;
using UnityEngine;

public class FireExtinguisherWeaponAdderScript : MonoBehaviour, ISaveable
{
    [SerializeField]
    private int _fireExtinguisherTag;
    [SerializeField]
    private float _workingDuration = 10f;
    private float _fullDuration;
    private ObjectAdderScript _objectAdderScript;

    private void Awake()
    {
        _objectAdderScript = GetComponent<ObjectAdderScript>();
        _fullDuration = _workingDuration;
    }

    private void Start()
    {
        _objectAdderScript.OnObjectAdderTakenEvent += OnObjectAdderTaken;
        _objectAdderScript.OnObjectAdderDroppedEvent += OnObjectAdderDropped;
    }

    private void OnDestroy()
    {
        if (_objectAdderScript != null)
        {
            _objectAdderScript.OnObjectAdderTakenEvent -= OnObjectAdderTaken;
            _objectAdderScript.OnObjectAdderDroppedEvent -= OnObjectAdderDropped;
        }
    }

    private void OnObjectAdderTaken()
    {
        FireExtinguisherRangedWeaponScript.SetDurationLeft(_workingDuration, _fullDuration);
    }

    private void OnObjectAdderDropped()
    {
        _workingDuration = FireExtinguisherRangedWeaponScript.DurationLeft;
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetFloat("FireExtinguisher" + _fireExtinguisherTag + "WorkingDuration", _workingDuration, sceneSensitive: true);
    }

    public void Load()
    {
        _workingDuration = SaveSystem.SavePrefs.GetFloat("FireExtinguisher" + _fireExtinguisherTag + "WorkingDuration", sceneSensitive: true);
    }
}

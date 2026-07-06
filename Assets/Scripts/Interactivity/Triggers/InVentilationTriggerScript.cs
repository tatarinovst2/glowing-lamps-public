using System;
using System.Collections.Generic;
using Kit.Interaction;
using Kit.Saving;
using UnityEngine;

public class InVentilationTriggerScript : TriggerScript, ISaveable // Target is always Player
{
    private static List<InVentilationTriggerScript> _active = new();
    public static IReadOnlyList<InVentilationTriggerScript> Active => _active;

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
    private bool _blockPath;
    public bool BlockPath => _blockPath;

    private bool _hasFired;
    protected bool HasFired => _hasFired;

    private BoxCollider2D _boxCollider2D;

    public delegate void OnInVentilationTriggerFire(InVentilationTriggerScript inVentilationTriggerScript);
    public static event OnInVentilationTriggerFire OnInVentilationTriggerFireEvent;

    private void Awake()
    {
        _boxCollider2D = GetComponent<BoxCollider2D>();
    }

    private void OnEnable()
    {
        _active.Add(this);
    }

    private void OnDisable()
    {
        _active.Remove(this);
    }

    public void Reset()
    {
        _hasFired = false;
    }

    public void SetIsAbleToFire(bool isAbleToFire)
    {
        _isAbleToFire = isAbleToFire;
    }

    private void Update()
    {
        if (_isAbleToFire == false)
        {
            return;
        }

        if (_repeatable == false && _hasFired)
        {
            return;
        }

        Vector2 playerPosition = PlayerScript.Instance.transform.position;

        if (_boxCollider2D.OverlapPoint(playerPosition))
        {
            Fire(PlayerScript.Instance.gameObject);
        }
    }

    protected override void Fire(GameObject initiatorObject)
    {
        _hasFired = true;
        OnInVentilationTriggerFireEvent?.Invoke(this);

        base.Fire(initiatorObject);
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool("InVentilationTrigger" + _triggerName + "HasFired", _hasFired, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool("InVentilationTrigger" + _triggerName + "IsAbleToFire", _isAbleToFire, sceneSensitive: true);
    }

    public void Load()
    {
        _hasFired = SaveSystem.SavePrefs.GetBool("InVentilationTrigger" + _triggerName + "HasFired", sceneSensitive: true);
        _isAbleToFire = SaveSystem.SavePrefs.GetBool("InVentilationTrigger" + _triggerName + "IsAbleToFire", sceneSensitive: true);
    }

    public bool IsInside()
    {
        return _boxCollider2D.OverlapPoint(PlayerScript.Instance.transform.position);
    }
}

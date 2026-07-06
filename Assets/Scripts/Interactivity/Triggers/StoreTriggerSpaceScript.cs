using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.Dialogue;
using Kit.Interaction;
using UnityEngine.Serialization;

public class StoreTriggerSpaceScript : TriggerSpaceScript
{
    [Header("Main variables")]
    [FormerlySerializedAs("storeScript")]
    [SerializeField]
    private StoreScript _storeScript;
    public StoreScript StoreScript => _storeScript;
    [SerializeField]
    private bool _isInIllegalZone;
    public bool IsInIllegalZone => _isInIllegalZone;
    [SerializeField]
    [FormerlySerializedAs("botScriptToTrigger")]
    private BotScript _botScriptToTrigger;
    public BotScript BotScriptToTrigger => _botScriptToTrigger;
    [FormerlySerializedAs("dialogueStarter")]
    [SerializeField]
    private DialogueStarter _dialogueStarter;
    public DialogueStarter DialogueStarter => _dialogueStarter;
    [SerializeField]
    private StoreLeavingTurnAround _storeLeavingTurnAround;
    public StoreLeavingTurnAround StoreLeavingTurnAround => _storeLeavingTurnAround;
    [SerializeField]
    private string _attackResponseName;
    public string AttackResponseName => _attackResponseName;

    public delegate void OnStoreTriggerFire(StoreTriggerSpaceScript storeTriggerSpaceScript, HumanoidScript humanoidScript, BotScript botScript);
    public event OnStoreTriggerFire OnStoreTriggerFireEvent;

    protected override void Fire(GameObject initiatorObject)
    {
        if (_botScriptToTrigger.State is State.Dead or State.Unconscious)
        {
            return;
        }

        if (_isInIllegalZone && _storeScript.AccessToIllegalZoneProvided == false)
        {
            return;
        }

        base.Fire(initiatorObject);

        if (initiatorObject.TryGetComponent(out HumanoidScript humanoidScript))
        {
            OnStoreTriggerFireEvent?.Invoke(this, humanoidScript, _botScriptToTrigger);
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using Kit.Configuration;
using UnityEngine;
using RBush;
using UnityEngine.Serialization;

public enum CoverType
{
    None,
    LeftFromObject,
    RightFromObject
}

public class CoverScript : MonoBehaviour, IConfigurable, ISpatialData
{
    private Envelope _envelope;
    public Envelope Envelope => _envelope;

    [FormerlySerializedAs("coverType")]
    [SerializeField]
    private CoverType _coverType;
    public CoverType CoverType => _coverType;

    [SerializeField]
    private float _zoneLength = 0.25f;
    public float ZoneLength => _zoneLength;

    private HumanoidScript _humanoidScript;
    public HumanoidScript HumanoidScript => _humanoidScript;

    public void Configure()
    {
        InitializeEnvelope();
    }

    private void InitializeEnvelope()
    {
        _envelope = new Envelope(transform.position.x, transform.position.y);
    }

    public bool IsBeingUsed()
    {
        return (_humanoidScript != null);
    }

    public void Use(HumanoidScript humanoidScript)
    {
        _humanoidScript = humanoidScript;
        humanoidScript.TakenCoverScript = this;
    }

    public void Clear(HumanoidScript supposedHumanoidScript)
    {
        if (_humanoidScript == null)
        {
            return;
        }

        if (_humanoidScript.HumanoidTag != supposedHumanoidScript.HumanoidTag)
        {
            return;
        }

        if (_humanoidScript.TakenCoverScript)
        {
            if (_humanoidScript.TakenCoverScript == this)
            {
                _humanoidScript.TakenCoverScript = null;
            }
        }

        _humanoidScript = null;
    }

    public void Clear()
    {
        Clear(_humanoidScript);
    }

    private void CheckIfIsStillTaken()
    {
        if (_humanoidScript == null)
        {
            return;
        }

        if (_humanoidScript.humanoidType == HumanoidType.Player)
        {
            float distance = Vector2.Distance(PlayerScript.Instance.Position(), transform.position);

            if (distance > 2f)
            {
                Clear();
            }
        }
        else
        {
            BotScript botScript = (BotScript)_humanoidScript;

            if (botScript.State != State.Combat)
            {
                Clear();
            }
            else
            {
                if (botScript is CombatBotScript combatBotScript)
                {
                    if ((combatBotScript.CombatMode != CombatMode.Cover) && 
                        (combatBotScript.CombatMode != CombatMode.GoingForCover))
                    {
                        Clear();
                    }
                }
            }
        }
    }

    private void Update()
    {
        CheckIfIsStillTaken();
    }
}

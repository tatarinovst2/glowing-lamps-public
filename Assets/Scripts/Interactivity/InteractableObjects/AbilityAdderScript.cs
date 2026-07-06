using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.Saving;
using Kit.UI;
using UnityEngine.Serialization;
using Kit.Interaction;

public class AbilityAdderScript : GLKeyInteractableObjectScript, ISaveable, ICompassable
{
    [Header("Main variables")]
    public Ability abilityToAdd;
    public int abilityAdderTag;

    [Header("Optional")]
    [FormerlySerializedAs("isTaken")]
    [SerializeField]
    protected bool _isTaken;
    public bool IsTaken => _isTaken;

    private SpriteRenderer _spriteRenderer;
    public SpriteRenderer SpriteRenderer => _spriteRenderer;

    protected override void Awake()
    {
        base.Awake();

        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void TryTake()
    {
        if (_isTaken)
        {
            Debug.LogError("Interactable object is already taken!");
            return;
        }
        
        AbilitySystem.Instance.AddAbility(abilityToAdd);
        gameObject.SetActive(false);
        _isTaken = true;
    }

    public override bool IsInteractivityBlocked()
    {
        if (PlayerScript.Instance.PlayerPositionState is PlayerPositionState.InHideout or PlayerPositionState.InVentilation ||
            PlayerScript.Instance.IsTransportingHumanoid)
        {
            return true;
        }

        if (_isTaken)
        {
            return true;
        }

        return base.IsInteractivityBlocked();
    }

    protected override void Action(InteractorScript interactorScript)
    {
        base.Action(interactorScript);
        
        TryTake();
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool("AbilityAdder" + abilityAdderTag + "IsTaken", IsTaken, sceneSensitive: true);
    }

    public void Load()
    {
        _isTaken = SaveSystem.SavePrefs.GetBool("AbilityAdder" + abilityAdderTag + "IsTaken", sceneSensitive: true);

        if (_isTaken)
        {
            gameObject.SetActive(false);
        }
    }
}

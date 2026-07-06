using UnityEngine;
using Kit.Items;
using Kit.UI;
using Kit.Interaction;

public class BotStealthAttackKeyInteractableScript : GLKeyInteractableObjectScript
{
    private BotScript _botScript = null;

    public delegate void OnPlayerStealthAttacking(BotScript botUnderStealthAttack);
    public static event OnPlayerStealthAttacking OnPlayerStealthAttackingEvent;

    private float _initialXLeftMax;
    private float _initialXRightMax;

    protected override void Awake()
    {
        base.Awake();

        _botScript = GetComponent<BotScript>();

        if (_botScript is null)
        {
            Debug.LogError("BotStealthAttackInteractableScript: BotScript not found!");
            enabled = false;
            return;
        }

        if (_botScript.Attackable == false)
        {
            enabled = false;
        }

        _initialXLeftMax = XLeftMax;
        _initialXRightMax = XRightMax;
    }

    public override bool IsInteractivityBlocked()
    {
        if (_botScript.State is State.Dead or State.Unconscious)
        {
            return true;
        }

        if (PlayerScript.Instance.PlayerPositionState is PlayerPositionState.InHideout or PlayerPositionState.InVentilation ||
            PlayerScript.Instance.IsTransportingHumanoid)
        {
            return true;
        }

        if (//PlayerScript.Instance.PlayerActionState == PlayerActionState.ActiveCombat || 
            PlayerScript.Instance.MovementType == MovementType.Running)
        {
            return true;
        }

        if ((_botScript.CurrentLadderScript is not null &&
             PlayerScript.Instance.CurrentLadderScript is not null &&
             _botScript.CurrentLadderScript == PlayerScript.Instance.CurrentLadderScript) == false
            && Mathf.Abs(PlayerScript.Instance.Position().y - _botScript.Position().y) > 0.15f)
        {
            return true;
        }

        if (PlayerScript.Instance.MovementType != MovementType.Crouching && PlayerScript.Instance.PlayerPositionState != PlayerPositionState.InCover)
        {
            return true;
        }

        return base.IsInteractivityBlocked();
    }

    public override void Interact(InteractorScript interactorScript)
    {
        SetHelperMode(HelperMode.Interaction);

        if (IsTriggered())
        {
            PlayerScript.Instance.SetStealthAttacking(true);
            PlayerScript.Instance.SetIsFlipped(_botScript.Transform.position.x < PlayerScript.Instance.Position().x);

            _botScript.SetState(State.BeingStealthAttacked); //TODO - check if works
            _botScript.SetGoingToCheckPosition(PlayerScript.Instance.Position());

            if (ArtifactSystem.Instance.IsArtifactEquipped(ArtifactNames.PioneerTie))
            {
                _botScript.GetHit(6f * Time.deltaTime, PlayerScript.Instance);
            }
            else
            {
                _botScript.GetHit(3f * Time.deltaTime, PlayerScript.Instance);
            }

            _botScript.SetIsFlipped(PlayerScript.Instance.IsFlipped);

            if (_botScript.IsFlipped == false)
            {
                _botScript.Transform.position = new Vector3(PlayerScript.Instance.Position().x + 0.23333f, PlayerScript.Instance.Position().y, _botScript.Transform.position.z);
            }
            else
            {
                _botScript.Transform.position = new Vector3(PlayerScript.Instance.Position().x - 0.23333f, PlayerScript.Instance.Position().y, _botScript.Transform.position.z);
            }

            if (_botScript.Health <= 0f)
            {
                // ItemSystem.Instance.TryUseItem(ItemType.Goo, 1);

                PlayerScript.Instance.SetStealthAttacking(false);
            }

            _botScript.GetStealthAttacked();
            OnPlayerStealthAttackingEvent?.Invoke(_botScript);

            MainScript.Instance.MakeSound(_botScript.Position(),new Vector2(4f, 2f), 
                VariablesSystem.Instance.Variables.stealthAttackSoundIntensity.ReturnValue() * Time.deltaTime,
                perpetratorScript: PlayerScript.Instance, alertNeutralBots: true);

            // Set Helper
            float ratio = _botScript.ReturnHealthRatio();

            if (ratio >= 0.75f)
            {
                SetHelperMode(HelperMode.Progress0);
            }
            else if (ratio >= 0.5f)
            {
                SetHelperMode(HelperMode.Progress1);
            }
            else if (ratio >= 0.25f)
            {
                SetHelperMode(HelperMode.Progress2);
            }
            else
            {
                SetHelperMode(HelperMode.Progress3);
            }
        }
    }

    protected override void LateUpdate()
    {
        base.LateUpdate();

        if (IsTriggered() && _botScript.State is State.BeingStealthAttacked)
        {
            _xLeftMax = _initialXLeftMax * 2f;
            _xRightMax = _initialXRightMax * 3f;

            if (_botScript.IsFlipped == false)
            {
                _botScript.Transform.position = new Vector3(PlayerScript.Instance.Position().x + 0.23333f, PlayerScript.Instance.Position().y, _botScript.Transform.position.z);
            }
            else
            {
                _botScript.Transform.position = new Vector3(PlayerScript.Instance.Position().x - 0.23333f, PlayerScript.Instance.Position().y, _botScript.Transform.position.z);
            }
        }
        else
        {
            _xLeftMax = _initialXLeftMax;
            _xRightMax = _initialXRightMax;
        }
    }
}

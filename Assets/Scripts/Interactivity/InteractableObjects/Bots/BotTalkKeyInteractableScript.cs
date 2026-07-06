using System.Collections;
using UnityEngine;
using Kit.Dialogue;
using Kit.Effects;
using Kit.UI;
using Kit.Interaction;

public class BotTalkKeyInteractableScript : GLKeyInteractableObjectScript
{
    protected BotScript _botScript;
    protected GLDialogueableNpcScript _dialogueableNpcScript;

    [SerializeField]
    protected bool _blockWhenNonBaseAction;
    public bool BlockWhenNonBaseAction => _blockWhenNonBaseAction;

    public delegate void OnCustomInterrogationStarted(GLDialogueableNpcScript dialogueableNpcScript);
    public static OnCustomInterrogationStarted OnCustomInterrogationStartedEvent;

    protected override void Awake()
    {
        base.Awake();

        _botScript = GetComponent<BotScript>();
        _dialogueableNpcScript = GetComponent<GLDialogueableNpcScript>();

        if (_botScript is null)
        {
            Debug.LogError("BotTalkInteractableScript: BotScript not found!");
            enabled = false;
        }

        if (_dialogueableNpcScript is null)
        {
            Debug.LogError("BotTalkInteractableScript: DialogueableNpcScript not found!");
            enabled = false;
        }
    }

    public override bool IsInteractivityBlocked()
    {
        if (_botScript.State is State.Dead or State.Unconscious &&
            _dialogueableNpcScript.InterrogationAvailable() == false)
        {
            return true;
        }

        if (_botScript.State is State.BeingStealthAttacked or State.Fleeing or State.Sleeping)
        {
            return true;
        }

        if (PlayerScript.Instance.PlayerActionState == PlayerActionState.ActiveCombat ||
            PlayerScript.Instance.PlayerPositionState is PlayerPositionState.InHideout or PlayerPositionState.InVentilation)
        {
            return true;
        }

        if (_botScript == null)
        {
            return true;
        }

        if (_botScript.InHideout)
        {
            return true;
        }

        if (_botScript.PlayerRelationship.GetViewTowards() == ViewTowards.AttackOnSight &&
            _botScript.State is not State.Dead and not State.Unconscious)
        {
            return true;
        }

        if (_dialogueableNpcScript.CanTalk() == false)
        {
            return true;
        }

        if (_botScript.IsSmoked || _botScript.IsStunned) // TODO: Should this be in _dialogueableNpcScript.CanTalk()?
        {
            return true;
        }

        return base.IsInteractivityBlocked();
    }

    private bool CheckIfPositionIsNotBlocked(Vector2 position)
    {
        float playerWidth = PlayerScript.Instance.Collider.bounds.size.x;

        Vector2 leftPosition = position - new Vector2(playerWidth / 2, 0f);
        Vector2 rightPosition = position + new Vector2(playerWidth / 2, 0f);

        RaycastHit2D leftHit = Physics2D.Raycast(leftPosition, rightPosition - leftPosition, playerWidth,
            LayerMask.GetMask("Walls", "Ground"));

        if (leftHit.collider != null)
        {
            return false;
        }

        return true;
    }

    private Vector2 GetPosition(DialogueStarter dialogueStarter)
    {
        return GetPosition(dialogueStarter.DialogueStartConfiguration);
    }

    private Vector2 GetPosition(DialogueStartConfiguration dialogueStartConfiguration, float offsetX = 1.5f)
    {
        if (dialogueStartConfiguration == DialogueStartConfiguration.Left)
        {
            return transform.position + new Vector3(-offsetX, 0f, 0f);
        }

        if (dialogueStartConfiguration == DialogueStartConfiguration.Right)
        {
            return transform.position + new Vector3(offsetX, 0f, 0f);
        }

        if (dialogueStartConfiguration == DialogueStartConfiguration.Closest)
        {
            if (PlayerScript.Instance.Position().x < transform.position.x)
            {
                return transform.position + new Vector3(-offsetX, 0f, 0f);
            }

            return transform.position + new Vector3(offsetX, 0f, 0f);
        }

        return transform.position;
    }

    private IEnumerator MoveIntoPositionCoroutine(DialogueStarter dialogueStarter)
    {
        Vector2 positionToGoTo = GetPosition(dialogueStarter);

        if (CheckIfPositionIsNotBlocked(positionToGoTo) == false)
        {
            if (dialogueStarter.DialogueStartConfiguration == DialogueStartConfiguration.Closest) // Try the other side
            {
                positionToGoTo = GetPosition(PlayerScript.Instance.Position().x < transform.position.x
                    ? DialogueStartConfiguration.Left
                    : DialogueStartConfiguration.Right);

                if (CheckIfPositionIsNotBlocked(positionToGoTo) == false)
                {
                    TalkTo();
                    yield break;
                }
            }
            else
            {
                TalkTo();
                yield break;
            }
        }

        Vector2? positionOnLines = PathFinding.PositionOnLines(positionToGoTo);

        if (positionOnLines == null)
        {
            Debug.LogWarning("MoveIntoPositionCoroutine() - positionOnLines is null for " + name);
            TalkTo();
            yield break;
        }

        float distanceOnPoints = PathFinding.DistanceOnPointsBetween(positionToGoTo, PlayerScript.Instance.Position());

        if (distanceOnPoints > 6f)
        {
            TalkTo();
            yield break;
        }

        float maxTime = 5f;
        float time = 0f;

        PlayerScript.Instance.WipeAllTemporaryActions();
        PlayerScript.Instance.SetFrozenState(FrozenState.Cutscene);

        if (distanceOnPoints > 4)
        {
            PlayerScript.Instance.AddTemporaryActionFirst(new Action(ActionState.Running, positionOnLines.Value));
        }
        else
        {
            PlayerScript.Instance.AddTemporaryActionFirst(new Action(ActionState.Walking, positionOnLines.Value));
        }

        PlayerScript.Instance.AddTemporaryActionLast(new Action(ActionState.Standing, positionOnLines.Value,
            float.PositiveInfinity));

        while (time < maxTime)
        {
            if (_botScript.TwoDMovementZoneScript != null ||
                PlayerScript.Instance.TwoDMovementZoneScript != null)
            {
                if (Mathf.Abs(_botScript.transform.position.y - PlayerScript.Instance.Position().y) < 1f &&
                    Mathf.Abs(_botScript.transform.position.x - PlayerScript.Instance.Position().x) < 0.15f)
                {
                    break;
                }
            }

            if (Vector2.Distance(PlayerScript.Instance.Position(), positionOnLines.Value) < 0.15f)
            {
                break;
            }

            if (PlayerScript.Instance.State == State.Standing)
            {
                break;
            }

            time += Time.deltaTime;

            yield return null;
        }

        PlayerScript.Instance.WipeAllTemporaryActions();
        PlayerScript.Instance.Movement = new Movement(MovementDirection.None);
        PlayerScript.Instance.SetFrozenState(FrozenState.None);

        TalkTo();
    }

    public void TeleportIntoPosition(DialogueStartConfiguration dialogueStartConfiguration, float offsetX = 1.5f)
    {
        Vector2 positionToGoTo = GetPosition(dialogueStartConfiguration, offsetX);

        if (CheckIfPositionIsNotBlocked(positionToGoTo) == false)
        {
            if (dialogueStartConfiguration == DialogueStartConfiguration.Closest) // Try the other side
            {
                positionToGoTo = GetPosition(PlayerScript.Instance.Position().x < transform.position.x
                    ? DialogueStartConfiguration.Left
                    : DialogueStartConfiguration.Right, offsetX);

                if (CheckIfPositionIsNotBlocked(positionToGoTo) == false)
                {
                    return;
                }
            }
            else
            {
                return;
            }
        }

        Vector2? positionOnLines = PathFinding.PositionOnLines(positionToGoTo);

        if (positionOnLines == null)
        {
            Debug.LogWarning("TeleportIntoPosition() - positionOnLines is null for " + name);
            return;
        }

        PlayerScript.Instance.SetPosition(positionOnLines.Value);
        EffectsScript.Instance.BlackScreenTransition.Play();
    }

    public void EnsureNotOverlappingByTeleportation()
    {
        if (Vector2.Distance(PlayerScript.Instance.Position(), _botScript.Position()) < 0.8f)
        {
            TeleportIntoPosition(DialogueStartConfiguration.Closest, 0.8f);
        }
    }

    public bool TryToTalkTo()
    {
        if (IsInteractivityBlocked() || IsNonInteractable())
        {
            return false;
        }

        TalkTo();

        return true;
    }

    private void TalkTo()
    {
        if (_botScript.State is State.Dead or State.Unconscious &&
            _dialogueableNpcScript.InterrogationAvailable())
        {
            if (_dialogueableNpcScript.CustomInterrogation)
            {
                OnCustomInterrogationStartedEvent?.Invoke(_dialogueableNpcScript);
                return;
            }

            PlayerScript.Instance.RigidBody.velocity = Vector2.zero;
            PlayerScript.Instance.SetIsFlipped(_botScript.transform.position.x < PlayerScript.Instance.Position().x);

            _botScript.Spawn(_botScript.Transform.position, _botScript.IsFlipped);
            _botScript.WipeAllTemporaryActions();
            _botScript.SetState(State.Standing);

            _botScript.PlayerRelationship.SetViewTowards(ViewTowards.TotallyNeutral);

            EffectsScript.Instance.BlackScreenTransition.Play();

            DialogueStarter interrogationDialogueStarter = _dialogueableNpcScript.InterrogationDialogueStarter;

            if (interrogationDialogueStarter == null)
            {
                Debug.LogError("BotTalkKeyInteractableScript: InterrogationDialogueStarter not found!");
                return;
            }

            interrogationDialogueStarter.Execute(_dialogueableNpcScript);
            _dialogueableNpcScript.SetDidInterrogate(true);

            return;
        }

        PlayerScript.Instance.RigidBody.velocity = Vector2.zero;
        PlayerScript.Instance.SetIsFlipped(_botScript.transform.position.x < PlayerScript.Instance.Position().x);

        _dialogueableNpcScript.TryToTalkTo();
    }

    protected override void Action(InteractorScript interactorScript)
    {
        //botScript.isFlipped = (PlayerScript.Instance.Position().x < botScript.transform.position.x);

        DialogueStarter dialogueStarter = _dialogueableNpcScript.TalkToLinePack.DialogueStarter;

        if (dialogueStarter && dialogueStarter.DialogueStartConfiguration != DialogueStartConfiguration.Immediate)
        {
            StartCoroutine(MoveIntoPositionCoroutine(dialogueStarter));
            return;
        }

        TalkTo();
    }

    // public override void Interact()
    // {
    //     if (_dialogueableNpcScript.CanTalk())
    //     {
    //         _botScript.SetHelperMode(HelperMode.Interaction);
    //
    //         if (IsTriggered())
    //         {
    //             //botScript.isFlipped = (PlayerScript.Instance.Position().x < botScript.transform.position.x);
    //             PlayerScript.Instance.SetIsFlipped(_botScript.transform.position.x < PlayerScript.Instance.Position().x);
    //
    //             _dialogueableNpcScript.TryToTalkTo();
    //         }
    //     }
    //
    //     //TODO add pause afterwards plus has to say a line or smth
    //     //if enemy would start conv than just "Hello" otherwise just "whistle"
    // }
}

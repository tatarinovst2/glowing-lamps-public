using System.Collections;
using Kit.Interaction;
using Kit.UI;
using UnityEngine;

public class ButtonObjectScript : GLKeyInteractableObjectScript
{
    [SerializeField]
    private float _timeBlockedAfterUsage = 0.5f;

    private bool _isBlocked;

    public delegate void OnButtonPressed();
    public event OnButtonPressed OnButtonPressedEvent;

    private Animator _animator;

    protected override void Awake()
    {
        base.Awake();

        _animator = GetComponent<Animator>();
    }

    protected override void Start()
    {
        base.Start();

        if (_animator == null)
        {
            return;
        }

        _animator.Play("Idle");
    }

    private IEnumerator BlockCoroutine()
    {
        _isBlocked = true;

        yield return new WaitForSeconds(_timeBlockedAfterUsage);

        _isBlocked = false;
    }

    public void PlayPressedAnimation()
    {
        if (_animator != null)
        {
            _animator.Play("Pressed");
        }
    }

    public override bool IsInteractivityBlocked()
    {
        if (PlayerScript.Instance.PlayerPositionState is PlayerPositionState.InHideout or PlayerPositionState.InVentilation)
        {
            return true;
        }

        if (_isBlocked)
        {
            return true;
        }

        return base.IsInteractivityBlocked();
    }

    protected override void Action(InteractorScript interactorScript)
    {
        base.Action(interactorScript);

        OnButtonPressedEvent?.Invoke();
        StartCoroutine(BlockCoroutine());

        if (_animator != null)
        {
            _animator.Play("Pressed");
        }
    }
}

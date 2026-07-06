using Kit.Interaction;
using Kit.UI;
using UnityEngine;

public class AnimatedInteractableScript : GLKeyInteractableObjectScript
{
    [SerializeField]
    private bool _isCycled;
    [SerializeField]
    private float _blockInteractivityTime = 1f;

    private Animator _animator;
    private bool _isPlaying;
    private bool _isInteractivityBlocked;

    protected override void Start()
    {
        base.Start();

        _animator = GetComponent<Animator>();
    }

    public override bool IsInteractivityBlocked()
    {
        if (PlayerScript.Instance.PlayerActionState != PlayerActionState.Normal ||
            PlayerScript.Instance.PlayerPositionState is PlayerPositionState.InHideout
                or PlayerPositionState.InVentilation || PlayerScript.Instance.IsTransportingHumanoid)
        {
            return true;
        }

        if (_isInteractivityBlocked)
        {
            return true;
        }

        if (_isPlaying && _isCycled == false)
        {
            return true;
        }

        return base.IsInteractivityBlocked();
    }

    protected override void Action(InteractorScript interactorScript)
    {
        base.Action(interactorScript);

        TryPlay();
    }

    public void TryPlay()
    {
        if (_isCycled)
        {
            if (_isPlaying == false)
            {
                _animator.Play("ToMain", -1, 0f);

                _isPlaying = true;

                StartCoroutine(BlockInteractivityCoroutine(_blockInteractivityTime));
            }
            else
            {
                _animator.Play("ToIdle", -1, 0f);

                _isPlaying = false;

                StartCoroutine(BlockInteractivityCoroutine(_blockInteractivityTime));
            }
        }
        else
        {
            if (_isPlaying)
            {
                return;
            }

            _animator.Play("Cycle", -1, 0f);
            _isPlaying = true;

            StartCoroutine(SetIsPlayingAsFalseCoroutine(_blockInteractivityTime));
        }
    }

    private System.Collections.IEnumerator SetIsPlayingAsFalseCoroutine(float animationLength)
    {
        yield return new WaitForSeconds(animationLength);

        _isPlaying = false;
    }

    private System.Collections.IEnumerator BlockInteractivityCoroutine(float blockInteractivityTime)
    {
        _isInteractivityBlocked = true;

        yield return new WaitForSeconds(blockInteractivityTime);

        _isInteractivityBlocked = false;
    }
}

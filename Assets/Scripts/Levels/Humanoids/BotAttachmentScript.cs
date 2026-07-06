using System;
using System.Collections.Generic;
using Kit.Saving;
using UnityEngine;

[System.Serializable]
internal class AnimationMap
{
    [SerializeField]
    private string _animationName;
    public string AnimationName => _animationName;
    [SerializeField]
    private string _newAnimationName;
    public string NewAnimationName => _newAnimationName;
}

public class BotAttachmentScript : MonoBehaviour, ISaveable
{
    [SerializeField]
    private string _attachmentName;
    public string AttachmentName => _attachmentName;

    [SerializeField]
    private bool _shouldBeAttached = true;
    public bool ShouldBeAttached => _shouldBeAttached;
    private bool _isAttached = false;
    public bool IsAttached => _isAttached;

    [SerializeField]
    private float _xOffset = 0.5f;
    public float XOffset => _xOffset;

    [SerializeField]
    private float _zOffset = -0.0001f;
    public float ZOffset => _zOffset;

    [SerializeField]
    private BotScript _botScript;

    [SerializeField]
    private List<AnimationMap> _animationMaps;
    [SerializeField]
    private AnimatorOverrideController _animatorOverrideController;
    [SerializeField]
    private bool _hideSpriteWhenAttached = true;

    private float _maxAttachmentDistance = 0.2f;

    private SpriteRenderer _spriteRenderer;
    private AnimatorOverrideController _originalAnimatorOverrideController;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        if (_botScript == null)
        {
            Debug.LogError("BotAttachmentScript: BotScript is not assigned.");
            return;
        }

        _originalAnimatorOverrideController = _botScript.Animator.runtimeAnimatorController as AnimatorOverrideController;
    }

    public void SetShouldBeAttached(bool shouldBeAttached)
    {
        _shouldBeAttached = shouldBeAttached;
    }

    public bool AttachmentPossible()
    {
        if (_botScript == null)
        {
            return false;
        }

        if (_botScript.State is State.Dead or State.Unconscious or State.Inactive or State.Sleeping or
            State.BeingStealthAttacked)
        {
            return false;
        }

        Vector2 attachmentPosition = new Vector2(transform.position.x, transform.position.y);

        if (_botScript.IsFlipped == false)
        {
            attachmentPosition.x = _botScript.Position().x + _xOffset;
        }
        else
        {
            attachmentPosition.x = _botScript.Position().x - _xOffset;
        }

        if (Vector2.Distance(attachmentPosition, transform.position) > _maxAttachmentDistance)
        {
            return false;
        }

        return true;
    }

    public string GetNewAnimationName(string animationName)
    {
        foreach (AnimationMap animationMap in _animationMaps)
        {
            if (animationMap.AnimationName == animationName)
            {
                return animationMap.NewAnimationName;
            }
        }

        return animationName;
    }

    private void AttachToBot()
    {
        if (_botScript == null)
        {
            return;
        }

        _isAttached = true;

        if (_hideSpriteWhenAttached)
        {
            if (_spriteRenderer != null)
            {
                _spriteRenderer.enabled = false;
            }
        }

        if (_animatorOverrideController != null)
        {
            _botScript.Animator.runtimeAnimatorController = _animatorOverrideController;
        }
    }

    private void DetachFromBot()
    {
        if (_botScript == null)
        {
            return;
        }

        _isAttached = false;

        if (_hideSpriteWhenAttached)
        {
            if (_spriteRenderer != null)
            {
                _spriteRenderer.enabled = true;
            }
        }

        if (_originalAnimatorOverrideController != null)
        {
            _botScript.Animator.runtimeAnimatorController = _originalAnimatorOverrideController;
        }
    }

    private void LateUpdate()
    {
        if (_shouldBeAttached)
        {
            if (_isAttached == false && AttachmentPossible())
            {
                AttachToBot();
            }
            else if (_isAttached && AttachmentPossible() == false)
            {
                DetachFromBot();
            }
        }
        else if (_shouldBeAttached == false && _isAttached)
        {
            DetachFromBot();
        }
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool($"BotAttachment{_attachmentName}ShouldBeAttached", _shouldBeAttached,
            sceneSensitive: true);
    }

    public void Load()
    {
        _shouldBeAttached = SaveSystem.SavePrefs.GetBool($"BotAttachment{_attachmentName}ShouldBeAttached", true,
            sceneSensitive: true);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.UI;
using Kit.Interaction;

public interface IStashable
{
    public bool IsTaken { get; }
    public void Activate();
    public void Deactivate();
}

[RequireComponent(typeof(SpriteRenderer))]
public class StashScript : GLKeyInteractableObjectScript, IBlockableBySafe
{
    [Header("Opening and closing")]
    [SerializeField]
    private bool _isOpened;
    public bool IsOpened => _isOpened;

    [SerializeField]
    private List<GameObject> _objectsInside = new();

    [SerializeField]
    private Animator _doorAnimator;

    private IStashable[] _stashables;
    public IStashable[] Stashables => _stashables;
    private bool _isBlockedBySafe;
    public bool IsBlockedBySafe => _isBlockedBySafe;

    public void SetBlockedBySafe(bool isBlockedBySafe)
    {
        if (isBlockedBySafe == false && _isBlockedBySafe)
        {
            Open();
        }

        _isBlockedBySafe = isBlockedBySafe;
    }

    protected override void Awake()
    {
        base.Awake();

        List<IStashable> stashables = new List<IStashable>();

        for (int i = 0; i < _objectsInside.Count; i++)
        {
            if (_objectsInside[i].TryGetComponent<IStashable>(out var stashable))
            {
                stashables.Add(stashable);
            }
            else
            {
                Debug.LogError($"Object {_objectsInside[i].name} doesn't have IStashable interface!");
            }
        }

        _stashables = stashables.ToArray();
    }

    protected override void Start()
    {
        base.Start();

        foreach (var stashable in _stashables)
        {
            if (stashable.IsTaken)
            {
                continue;
            }

            if (_isOpened)
            {
                stashable.Activate();
            }
            else
            {
                stashable.Deactivate();
            }
        }
    }

    public override bool IsInteractivityBlocked()
    {
        if (PlayerScript.Instance.PlayerActionState == PlayerActionState.ActiveCombat ||
            PlayerScript.Instance.PlayerPositionState == PlayerPositionState.InVentilation ||
            _isBlockedBySafe)
        {
            return true;
        }

        return base.IsInteractivityBlocked();
    }

    protected override void Action(InteractorScript interactorScript)
    {
        base.Action(interactorScript);

        if (IsOpened == false)
        {
            Open();
        }
        else
        {
            Close();
        }
    }

    public void Open()
    {
        _isOpened = true;

        _doorAnimator.Play("Open");

        foreach (var stashable in _stashables)
        {
            if (stashable.IsTaken)
            {
                continue;
            }

            stashable.Activate();
        }
    }

    public void Close()
    {
        _isOpened = false;

        _doorAnimator.Play("Close");

        foreach (var stashable in _stashables)
        {
            stashable.Deactivate();
        }
    }
}

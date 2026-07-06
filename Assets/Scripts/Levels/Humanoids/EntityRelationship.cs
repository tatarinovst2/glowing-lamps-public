using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[System.Serializable]
public class OutfitException
{
    private Outfit _outfit;
    public Outfit Outfit => _outfit;

    private ViewTowards _viewTowards;
    public ViewTowards ViewTowards => _viewTowards;

    public void SetViewTowards(ViewTowards viewTowards)
    {
        _viewTowards = viewTowards;
    }

    public bool IsActive()
    {
        if (_outfit != null)
        {
            if (OutfitSystem.Instance.CurrentOutfit == _outfit)
            {
                return true;
            }
        }

        return false;
    }

    public OutfitException(Outfit outfit, ViewTowards viewTowards)
    {
        _outfit = outfit;
        _viewTowards = viewTowards;
    }
}

[System.Serializable]
public class PlayerRelationship : EntityRelationship
{
    public override HumanoidScript HumanoidScript => PlayerScript.Instance;

    [SerializeField]
    private List<OutfitException> _exceptions = new();
    public List<OutfitException> Exceptions => _exceptions;

    public void AddOutfitException(Outfit outfit, ViewTowards viewTowards)
    {
        foreach (OutfitException exception in _exceptions)
        {
            if (exception.Outfit == outfit)
            {
                exception.SetViewTowards(viewTowards);
                return;
            }
        }

        _exceptions.Add(new OutfitException(outfit, viewTowards));
    }

    public void RemoveOutfitException(Outfit outfit)
    {
        for (int i = _exceptions.Count - 1; i >= 0; i--)
        {
            if (_exceptions[i].Outfit == outfit)
            {
                _exceptions.RemoveAt(i);
                return;
            }
        }
    }

    public override void SetViewTowards(ViewTowards viewTowards, ViewTowardsUpdateRule viewTowardsUpdateRule = ViewTowardsUpdateRule.All)
    {
        if (viewTowardsUpdateRule == ViewTowardsUpdateRule.ActiveOnly)
        {
            foreach (OutfitException exception in _exceptions)
            {
                if (exception.IsActive())
                {
                    exception.SetViewTowards(viewTowards);
                    OnSetViewTowards(viewTowards, viewTowardsUpdateRule);
                    return;
                }
            }

            _viewTowards = viewTowards;
            OnSetViewTowards(viewTowards, viewTowardsUpdateRule);
            return;
        }

        if (viewTowardsUpdateRule == ViewTowardsUpdateRule.DefaultOnly)
        {
            _viewTowards = viewTowards;
            OnSetViewTowards(viewTowards, viewTowardsUpdateRule);
            return;
        }

        foreach (OutfitException exception in _exceptions)
        {
            exception.SetViewTowards(viewTowards);
        }

        _viewTowards = viewTowards;
        OnSetViewTowards(viewTowards, viewTowardsUpdateRule);
    }

    public override ViewTowards GetViewTowards()
    {
        foreach (OutfitException exception in _exceptions)
        {
            if (exception.IsActive())
            {
                return exception.ViewTowards;
            }
        }

        return base.GetViewTowards();
    }

    public PlayerRelationship(ViewTowards viewTowards) : base(viewTowards)
    {
        
    }
}

[System.Serializable]
public class BotRelationship : EntityRelationship
{
    [FormerlySerializedAs("humanoidScript")]
    [SerializeField]
    private HumanoidScript _humanoidScript;
    public override HumanoidScript HumanoidScript => _humanoidScript;

    public BotRelationship(HumanoidScript humanoidScript, ViewTowards viewTowards) : base(viewTowards)
    {
        _humanoidScript = humanoidScript;
    }
}

public enum ViewTowardsUpdateRule
{
    All,
    ActiveOnly,
    DefaultOnly
}

[System.Serializable]
public abstract class EntityRelationship
{
    public abstract HumanoidScript HumanoidScript { get; }

    [SerializeField]
    protected ViewTowards _viewTowards;
    public ViewTowards ViewTowards => _viewTowards;

    public virtual ViewTowards GetViewTowards()
    {
        return _viewTowards;
    }

    private Visibility _visibility = Visibility.False;
    public Visibility Visibility => _visibility;

    private float _timeSeenLast;
    public float TimeSeenLast => _timeSeenLast;

    private float _timeAbsoluteSeenLast;
    public float TimeAbsoluteSeenLast => _timeAbsoluteSeenLast;

    private VisibleThrough _visibleThrough;
    public VisibleThrough VisibleThrough => _visibleThrough;

    private Vector2 _supposedPosition;
    public Vector2 SupposedPosition => _supposedPosition;

    public void SetSupposedPosition(Vector2 supposedPosition)
    {
        _supposedPosition = supposedPosition;
    }

    public void SetVisibility(Visibility visibility, VisibleThrough visibleThrough = VisibleThrough.Default)
    {
        _visibility = visibility;
        _visibleThrough = visibleThrough;

        if (visibility is Visibility.True or Visibility.AbsoluteTrue)// or Visibility.BorderTrue)
        {
            _timeSeenLast = Time.time;
        }

        if (visibility is Visibility.AbsoluteTrue)
        {
            _timeAbsoluteSeenLast = Time.time;
        }
    }

    public virtual void SetViewTowards(ViewTowards viewTowards, ViewTowardsUpdateRule viewTowardsUpdateRule = ViewTowardsUpdateRule.All)
    {
        if (_viewTowards == viewTowards)
        {
            return;
        }

        _viewTowards = viewTowards;
        OnSetViewTowards(viewTowards, viewTowardsUpdateRule);
    }

    public delegate void OnSetViewTowardsDelegate(ViewTowards viewTowards, ViewTowardsUpdateRule viewTowardsUpdateRule);
    public event OnSetViewTowardsDelegate OnSetViewTowardsEvent;

    protected void OnSetViewTowards(ViewTowards viewTowards, ViewTowardsUpdateRule viewTowardsUpdateRule = ViewTowardsUpdateRule.All)
    {
        OnSetViewTowardsEvent?.Invoke(viewTowards, viewTowardsUpdateRule);
    }

    public bool IsSeen()
    {
        return _visibility is Visibility.AbsoluteTrue or Visibility.True or Visibility.BorderTrue;
    }

    public bool IsActive()
    {
        return HumanoidScript.IsActive();
    }

    public Vector2 Position()
    {
        return HumanoidScript.Position();
    }

    public HumanoidType ReturnHumanoidType()
    {
        return HumanoidScript.humanoidType;
    }

    public EntityRelationship(ViewTowards viewTowards)
    {
        _viewTowards = viewTowards;
    }
}

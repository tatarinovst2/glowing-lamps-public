using System;
using System.Collections;
using System.Collections.Generic;
using Kit.Configuration;
using UnityEngine;
using Kit.Controls;
using Kit.Spatial;
using Kit.UI;
using RBush;
using UnityEngine.Serialization;

namespace Kit.Interaction
{
    public enum InteractivityOptimizationType
    {
        RTree,
        SpatialGrid,
        None
    }

    public abstract class KeyInteractableObjectScript : MonoBehaviour, IConfigurable, ISpatialData, ISpatialGridObject
    {
        private Envelope _envelope;
        public Envelope Envelope => _envelope;

        private Rect? _bounds = null;
        public Rect Bounds
        {
            get
            {
                if (_bounds.HasValue == false)
                {
                    _bounds = new Rect(transform.position.x - _xLeftMax, transform.position.y - _yDownMax,
                        _xLeftMax + _xRightMax, _yDownMax + _yUpMax);
                }

                return _bounds.Value;
            }
        }

        public static readonly List<KeyInteractableObjectScript> Active = new(); // All enabled interactable objects
        public static readonly List<KeyInteractableObjectScript> All = new(); // Literally all interactable objects

        public static readonly List<KeyInteractableObjectScript> RTreeOptimized = new(); // Those that were static and existed in the scene from the start
        public static readonly List<KeyInteractableObjectScript> ActiveNonOptimized = new(); // Those that are not optimized

        private bool _isRTreeOptimized;
        public bool IsRTreeOptimized => _isRTreeOptimized;

        [Header("Interactivity area")]
        [FormerlySerializedAs("yUpMax")]
        [SerializeField]
        protected float _yUpMax = 1f;
        public float YUpMax => _yUpMax;

        [FormerlySerializedAs("yDownMax")]
        [SerializeField]
        protected float _yDownMax = 1f;
        public float YDownMax => _yDownMax;

        [SerializeField]
        protected float _xLeftMax = 1f;
        public float XLeftMax => _xLeftMax;

        [SerializeField]
        protected float _xRightMax = 1f;
        public float XRightMax => _xRightMax;

        [SerializeField]
        private float _priorityBonus;
        public float PriorityBonus => _priorityBonus;

        [Header("Interactable object variables")]
        [SerializeField]
        private bool _shouldUpdateXMaxDirection;
        public bool ShouldUpdateXMaxDirection => _shouldUpdateXMaxDirection;

        [SerializeField]
        private InteractivityOptimizationType
            _interactivityOptimizationType = InteractivityOptimizationType.SpatialGrid;
        public InteractivityOptimizationType InteractivityOptimizationType => _interactivityOptimizationType;

        [SerializeField]
        private Binder _binder;
        private Bind _bind;
        public Bind Bind => _bind;

        [SerializeField]
        private BinderTrigger _binderTrigger;
        public BinderTrigger BinderTrigger => _binderTrigger;

        [SerializeField]
        private float _clickHoldThreshold = 0.5f;
        [SerializeField]
        private bool _holdAsSlider;

        public bool ShouldHoldBind => _binderTrigger is BinderTrigger.HoldLong or BinderTrigger.Hold;

        [Header("Only for holding")]
        [SerializeField]
        private float _pressTime = 1f;
        private float _timeSinceStartedPressing;
        private bool _isPressing;
        public bool IsPressing => _isPressing;

        [Header("Audio")]
        [SerializeField]
        private bool _produceInteractionAudioSound = true;
        [SerializeField]
        private AudioClip _customInteractionAudioClip;
        [SerializeField]
        private float _customInteractionAudioClipVolume = 1f;

        [Header("Links")]
        [FormerlySerializedAs("helperScript")]
        [SerializeField]
        private HelperScript _helperScript;
        public HelperScript HelperScript => _helperScript;

        private Transform _transform;
        public Transform Transform => _transform;

        protected virtual void Awake()
        {
            _transform = GetComponent<Transform>();

            if (All.Contains(this) == false)
            {
                All.Add(this);
            }
        }

        protected virtual void Start()
        {
            if (_helperScript != null)
            {
                _helperScript.ConfigureShouldShowHoldSign(ShouldHoldBind);
            }
        }

        public virtual void Configure()
        {
            if (All.Contains(this) == false)
            {
                All.Add(this);
            }

            if (_interactivityOptimizationType == InteractivityOptimizationType.RTree)
            {
                _isRTreeOptimized = true;

                if (gameObject.isStatic == false)
                {
                    Debug.LogWarning("Object is not static, but is set to be optimized using RTree. " +
                                     "This is not recommended since the nodes aren't meant to be updated. " +
                                     "Use grid optimization for that. GameObject: " + gameObject.name);
                }

                if (RTreeOptimized.Contains(this) == false)
                {
                    RTreeOptimized.Add(this);
                    InitializeEnvelope();
                }
            }
        }

        private void InitializeEnvelope()
        {
            _envelope = new Envelope(minX: transform.position.x - _xLeftMax, 
                minY: transform.position.y - _yDownMax,
                maxX: transform.position.x + _xRightMax,
                maxY: transform.position.y + _yUpMax);
        }

        public InteractivityOptimizationType GetProposedOptimizationType()
        {
            if (gameObject.isStatic)
            {
                Transform parent = transform.parent;

                while (parent != null)
                {
                    if (parent.gameObject.isStatic == false)
                    {
                        return InteractivityOptimizationType.SpatialGrid;
                    }

                    parent = parent.parent;
                }

                return InteractivityOptimizationType.RTree;
            }

            return InteractivityOptimizationType.SpatialGrid;
        }

        protected bool IsTriggered()
        {
            if (InteractionSystem.Instance.BindsWithUpQuickForced.Contains(_bind) && _binderTrigger is BinderTrigger.Down or BinderTrigger.Up)
            {
                return _bind.IsTriggered(BinderTrigger.UpQuick, _clickHoldThreshold);
            }

            return _bind.IsTriggered(_binderTrigger, _clickHoldThreshold);
        }

        protected virtual void OnEnable()
        {
            if (_binder == null)
            {
                Debug.LogError("Binder is null for" + gameObject.name);
            }

            Bind bind = ControlsScript.InGameControls.BindWithName(_binder.BindName);

            if (bind == null)
            {
                Debug.LogError("No bind found with name: " + _binder.BindName + " for " + gameObject.name);
                return;
            }

            _bind = bind;

            if (_helperScript != null)
            {
                _helperScript.SetBind(bind);
            }

            Active.Add(this);

            if (_interactivityOptimizationType == InteractivityOptimizationType.RTree)
            {
                if (gameObject.isStatic == false)
                {
                    Debug.LogWarning("Object is not static, but is set to be optimized using RTree. " +
                                     "This is not recommended since the nodes aren't meant to be updated. " +
                                     "Use grid optimization for that. GameObject: " + gameObject.name);
                }

                if (_isRTreeOptimized == false && InteractionSystem.Instance.FirstFrame == false) // We were probably instantiated during the game
                {
                    Debug.LogWarning("Object was probably instantiated during the game, but is set to be optimized using RTree." +
                                     "This is not supported. Will use grid optimization instead. GameObject: " + gameObject.name);

                    if (InteractionSystem.Instance.SpatialGrid.Contains(this) == false)
                    {
                        InteractionSystem.Instance.SpatialGrid.Insert(this);
                    }
                }
            }
            else if (_interactivityOptimizationType == InteractivityOptimizationType.SpatialGrid)
            {
                if (InteractionSystem.Instance.SpatialGrid.Contains(this) == false)
                {
                    InteractionSystem.Instance.SpatialGrid.Insert(this);
                }
            }
            else
            {
                if (ActiveNonOptimized.Contains(this) == false)
                {
                    ActiveNonOptimized.Add(this);
                }
            }
        }

        protected virtual void OnDisable()
        {
            Active.Remove(this);

            SetHelperMode(HelperMode.Hidden);

            if (_interactivityOptimizationType == InteractivityOptimizationType.RTree)
            {
                if (InteractionSystem.Instance != null && InteractionSystem.Instance.SpatialGrid != null)
                {
                    if (InteractionSystem.Instance.SpatialGrid.Contains(this))
                    {
                        InteractionSystem.Instance.SpatialGrid.Remove(this);
                    }
                }
            }
            else if (_interactivityOptimizationType == InteractivityOptimizationType.SpatialGrid)
            {
                if (InteractionSystem.Instance != null && InteractionSystem.Instance.SpatialGrid != null)
                {
                    if (InteractionSystem.Instance.SpatialGrid.Contains(this))
                    {
                        InteractionSystem.Instance.SpatialGrid.Remove(this);
                    }
                }
            }
            else if (_interactivityOptimizationType == InteractivityOptimizationType.None)
            {
                if (ActiveNonOptimized.Contains(this))
                {
                    ActiveNonOptimized.Remove(this);
                }
            }
        }

        protected virtual void OnDestroy()
        {
            All.Remove(this);

            if (_isRTreeOptimized)
            {
                RTreeOptimized.Remove(this);
            }
        }

        public void Rebind(Bind bind)
        {
            _bind = bind;

            if (_helperScript != null)
            {
                _helperScript.SetBind(bind);
            }
        }

        public void SetHelperMode(HelperMode mode)
        {
            if (_helperScript)
            {
                _helperScript.SetMode(mode);
            }
        }

        private IEnumerator PressCoroutine(InteractorScript interactorScript)
        {
            _timeSinceStartedPressing = 0f;
            _isPressing = true;

            InteractionSoundScript.Instance.PlayHoldInteractionSound(this);

            while (_timeSinceStartedPressing < _pressTime)
            {
                if (IsTriggered() == false)
                {
                    _timeSinceStartedPressing = 0f;
                    _isPressing = false;
                    yield break;
                }

                if (_timeSinceStartedPressing > _pressTime * 0.75f)
                {
                    SetHelperMode(HelperMode.Progress3);
                }
                else if (_timeSinceStartedPressing > _pressTime * 0.5f)
                {
                    SetHelperMode(HelperMode.Progress2);
                }
                else if (_timeSinceStartedPressing > _pressTime * 0.25f)
                {
                    SetHelperMode(HelperMode.Progress1);
                }
                else
                {
                    SetHelperMode(HelperMode.Progress0);
                }

                yield return null;

                _timeSinceStartedPressing += Time.deltaTime;
            }

            Action(interactorScript);
            OnActionConcluded();

            // Reset

            _timeSinceStartedPressing = 0f;
            _isPressing = false;
        }

        public virtual void Interact(InteractorScript interactorScript)
        {
            if (_binderTrigger is BinderTrigger.Hold or BinderTrigger.HoldLong && _holdAsSlider == false)
            {
                if (IsTriggered())
                {
                    if (_isPressing == false)
                    {
                        StartCoroutine(PressCoroutine(interactorScript));
                    }
                }
                else
                {
                    SetHelperMode(HelperMode.Interaction);
                }

                return;
            }

            SetHelperMode(HelperMode.Interaction);

            if (IsTriggered())
            {
                if (_holdAsSlider)
                {
                    _helperScript.Jiggle();
                }

                Action(interactorScript);
                OnActionConcluded();
            }
        }

        protected virtual void PlayActionSound()
        {
            if (_produceInteractionAudioSound == false)
            {
                return;
            }

            InteractionSoundScript.Instance.PlayActionSound(_customInteractionAudioClip, _customInteractionAudioClipVolume);
        }

        protected virtual void Action(InteractorScript interactorScript)
        {
            PlayActionSound();
        }

        protected virtual void OnActionConcluded()
        {
            if (Bind != null)
            {
                Bind.IgnoreUntilNextDown();
            }
        }

        private Vector2 _lastPosition;

        protected virtual void LateUpdate()
        {
            if (_interactivityOptimizationType == InteractivityOptimizationType.SpatialGrid)
            {
                Vector2 currentPosition = transform.position;

                // Check whether the position is the same within some threshold
                if ((currentPosition - _lastPosition).sqrMagnitude > 0.01f)
                {
                    _bounds = new Rect(currentPosition.x - _xLeftMax, currentPosition.y - _yDownMax,
                        _xLeftMax + _xRightMax, _yDownMax + _yUpMax);
                    InteractionSystem.Instance.SpatialGrid.UpdatePosition(this);
                    _lastPosition = currentPosition;
                }
            }
        }

        public bool IsNonInteractable()
        {
            if (HelperScript == null)
            {
                return true;
            }

            if (gameObject.activeInHierarchy == false)
            {
                return true;
            }

            if (enabled == false)
            {
                return true;
            }

            return false;
        }

        public virtual bool IsInteractivityBlocked()
        {
            return false;
        }

        public virtual void OnInteractableAreaLeave()
        {
            SetHelperMode(HelperMode.Hidden);
        }

        public virtual void OnInteractableAreaEnter()
        {

        }
    }
}

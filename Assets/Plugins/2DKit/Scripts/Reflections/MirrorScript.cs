using System;
using System.Collections;
using System.Collections.Generic;
using Kit.Configuration;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;

namespace Kit.Reflections
{
    [DefaultExecutionOrder(200)]
    [RequireComponent(typeof(SpriteMask))]
    [RequireComponent(typeof(SortingGroup))]
    [RequireComponent(typeof(Collider2D))]
    public class MirrorScript : MonoBehaviour, IConfigurable
    {
        [Header("Mirror effect")]
        [SerializeField]
        private bool _useMirrorAsAnchor;
        [SerializeField]
        private Vector2 _reflectionOffset = new(0.5f, 0.1f);
        [SerializeField]
        private Vector2 _reflectionMovementOffsetMultiplier = new(1f, 1f);
        [SerializeField]
        private Vector2 _reflectionScaleModifier = new(1f, 1f);
        [SerializeField]
        private bool _optimizeByVisibility = true;

        [SerializeField]
        private float _alpha = 0.5f;
        [SerializeField]
        private bool _takeDepthIntoAccount;

        [Header("Links")]
        [SerializeField]
        private SpriteMask _spriteMask;

        [Header("Debug")]
        private GameObject _mirroredObjectPrefab;
        private List<ReflectionScript> _reflectionScripts = new();
        private List<MirrorableObjectScript> _mirrorableObjectScripts = new();

        private Collider2D _collider2D;
        public Collider2D Collider2D => _collider2D;

        private bool _visible = true;
        public bool Visible => _visible;

        public void SetIsVisible(bool isVisible)
        {
            if (isVisible == _visible)
            {
                return;
            }

            _visible = isVisible;

            if (enabled && isVisible)
            {
                WakeUp();
            }
            else if (enabled && isVisible == false)
            {
                Sleep();
            }
        }

        private void Awake()
        {
            _mirroredObjectPrefab = Resources.Load<GameObject>("Reflections/Reflection");
            _collider2D = GetComponent<Collider2D>();

            if (_optimizeByVisibility && gameObject.isStatic == false)
            {
                Debug.LogError("The 'Optimize' option is enabled, but the mirror object is not static. " +
                               "Please make the mirror object static or disable the 'Optimize' option.", this);
                _optimizeByVisibility = false;
            }
        }

        public void Configure()
        {
            if (_optimizeByVisibility && gameObject.isStatic)
            {
                if (MirrorOptimizationSystem.Instance == null)
                {
                    Debug.LogWarning("MirrorOptimizationSystem instance not found in the scene. " +
                                   "Please add a MirrorOptimizationSystem to the scene for mirror optimization to work.", this);
                    return;
                }

                MirrorOptimizationSystem.Instance.RegisterMirror(this);
            }
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.gameObject.TryGetComponent<MirrorableObjectScript>(out var mirrorableObjectScript))
            {
                GameObject reflectionObject = Instantiate<GameObject>(_mirroredObjectPrefab);
                ReflectionScript reflectionScript = reflectionObject.GetComponent<ReflectionScript>();

                reflectionScript.GetComponent<SpriteRenderer>().maskInteraction =
                    SpriteMaskInteraction.VisibleInsideMask;

                Transform reflectionTransform = reflectionScript.transform;

                reflectionTransform.parent = _spriteMask.transform;

                mirrorableObjectScript.AddReflectionScript(reflectionScript);

                reflectionScript.Configure(mirrorableObjectScript);
                reflectionScript.UpdateReflection(_reflectionOffset, _reflectionMovementOffsetMultiplier,
                    _reflectionScaleModifier, gameObject, _useMirrorAsAnchor, _alpha, _takeDepthIntoAccount);

                _reflectionScripts.Add(reflectionScript);
                _mirrorableObjectScripts.Add(mirrorableObjectScript);
            }
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.gameObject.TryGetComponent<MirrorableObjectScript>(out var mirrorableObjectScript))
            {
                if (_mirrorableObjectScripts.Contains(mirrorableObjectScript))
                {
                    int reflectionScriptIndex = _mirrorableObjectScripts.IndexOf(mirrorableObjectScript);
                    ReflectionScript reflectionScript = _reflectionScripts[reflectionScriptIndex];
                    
                    mirrorableObjectScript.RemoveReflectionScript(reflectionScript);
                    Destroy(reflectionScript.gameObject);
                    
                    _reflectionScripts.Remove(reflectionScript);
                    _mirrorableObjectScripts.Remove(mirrorableObjectScript);
                }
            }
        }

        private void WakeUp()
        {
            _collider2D.enabled = true;
        }

        private void Sleep()
        {
            _collider2D.enabled = false;

            foreach (ReflectionScript reflectionScript in _reflectionScripts)
            {
                Destroy(reflectionScript.gameObject);
            }

            _reflectionScripts.Clear();
            _mirrorableObjectScripts.Clear();
        }

        private void OnEnable()
        {
            if (_visible)
            {
                WakeUp();
            }
        }

        private void OnDisable()
        {
            if (_visible)
            {
                Sleep();
            }
        }

        private void LateUpdate()
        {
            if (_visible == false)
            {
                return;
            }

            foreach (ReflectionScript reflectionScript in _reflectionScripts)
            {
                reflectionScript.UpdateReflection(_reflectionOffset, _reflectionMovementOffsetMultiplier,
                    _reflectionScaleModifier, gameObject, _useMirrorAsAnchor, _alpha, _takeDepthIntoAccount);
            }
        }
    }
}

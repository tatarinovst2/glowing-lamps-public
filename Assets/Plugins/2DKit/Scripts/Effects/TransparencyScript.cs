using System.Collections.Generic;
using UnityEngine;
using TMPro;

namespace Kit.Effects
{
    public class TransparencyScript : MonoBehaviour
    {
        [Header("Main Variables")]
        [Space(10f)]
        [SerializeField]
        private bool _changesOpacity = true;

        [SerializeField]
        private bool _showOnAwake = true;
        [SerializeField]
        private bool _disableWhenTransparent = false;
        [SerializeField]
        private float _timeToKeepBeingTransparent = 0.05f;
        [SerializeField]
        private float _timeToShowItself = 0.2f;
        [SerializeField]
        private float _timeToHideItself = 0.2f;
        public float TimeToHideItself => _timeToHideItself;

        [SerializeField]
        private bool _destroyAfterBecameTransparent;
        public bool DestroyAfterBecameTransparent => _destroyAfterBecameTransparent;

        private float _opacity;
        public float Opacity => _opacity;
        private float _timeLeftToKeepBeingTransparent;

        private bool _isShowed;

        public bool IsShowed
        {
            get => _isShowed;

            set
            {
                // if ((value == false) && _isShowed)
                // {
                //     OnIsHidden();
                // }

                if (value == true && _disableWhenTransparent)
                {
                    gameObject.SetActive(true);
                }

                _isShowed = value;
            }
        }

        [Header("Objects to Change Opacity")]
        [Space(10f)]
        [SerializeField]
        private List<TextMeshPro> _textMeshPros;

        [SerializeField]
        private List<SpriteRenderer> _spriteRenderers;

        [Header("Optional")]
        [Space(10f)]
        [SerializeField]
        private bool _usesTimerForHideCommand;

        [SerializeField]
        private float _willHideAfterTimer = 0f;
        private float _timeLeftTillHiding;
        // private UIMoverScript _uiMoverScript;

        [SerializeField]
        private List<Color> _referenceColorsWithAlphas = new();

        public List<Color> ReferenceColorsWithAlphas
        {
            get => _referenceColorsWithAlphas;
            set => _referenceColorsWithAlphas = value;
        }

        private void Awake()
        {
            if (_showOnAwake)
            {
                _isShowed = true;
            }

            if (_changesOpacity)
            {
                _timeLeftToKeepBeingTransparent = _timeToKeepBeingTransparent;
                _timeLeftTillHiding = _willHideAfterTimer;
                UpdateObjectsOpacity();

                foreach (var textMeshPro in _textMeshPros)
                {
                    textMeshPro.ForceMeshUpdate();
                }
            }
            else
            {
                _opacity = 1f;
            }

            // if (TryGetComponent<UIMoverScript>(out var uiMover))
            // {
            //     _uiMoverScript = uiMover;
            // }
        }

        private void Update()
        {
            if (_changesOpacity)
            {
                if (_isShowed)
                {
                    TryAddOpacity();

                    if (_usesTimerForHideCommand && (_opacity >= 1f))
                    {
                        _timeLeftTillHiding -= Time.unscaledDeltaTime;

                        if (_timeLeftTillHiding <= 0f)
                        {
                            _isShowed = false;
                        }
                    }
                }
                else
                {
                    TryRemoveOpacity();

                    if (_destroyAfterBecameTransparent && (_opacity <= 0f))
                    {
                        Destroy(gameObject);
                    }
                    else if (_disableWhenTransparent && (_opacity <= 0f))
                    {
                        gameObject.SetActive(false);
                    }
                }
            }
        }

        private void TryAddOpacity()
        {
            if (_opacity < 1f)
            {
                if (_timeLeftToKeepBeingTransparent > 0f)
                {
                    _opacity = 0f;
                    _timeLeftToKeepBeingTransparent -= Time.unscaledDeltaTime;
                }
                else
                {
                    _opacity += Time.unscaledDeltaTime / _timeToShowItself;
                }
            }
            else
            {
                _opacity = 1f;
            }

            UpdateObjectsOpacity();
        }

        private void TryRemoveOpacity()
        {
            if (_opacity > 0f)
            {
                _opacity -= Time.unscaledDeltaTime / _timeToHideItself;
            }
            else
            {
                _timeLeftToKeepBeingTransparent = _timeToKeepBeingTransparent;
                _opacity = 0f;
            }

            UpdateObjectsOpacity();
        }

        private void UpdateObjectsOpacity()
        {
            for (int i = 0; i < _spriteRenderers.Count; i++)
            {
                if (i < _referenceColorsWithAlphas.Count)
                {
                    var color = _spriteRenderers[i].color;
                    color.a = _opacity * _referenceColorsWithAlphas[i].a;
                    _spriteRenderers[i].color = color;
                }
                else
                {
                    var color = _spriteRenderers[i].color;
                    color.a = _opacity;
                    _spriteRenderers[i].color = color;
                }
            }

            for (int i = 0; i < _textMeshPros.Count; i++)
            {
                if (_opacity <= 0f)
                {
                    _textMeshPros[i].enabled = false;
                }
                else
                {
                    _textMeshPros[i].enabled = true;
                }

                var color = _textMeshPros[i].color;
                color.a = _opacity;
                _textMeshPros[i].color = color;
            }
        }

        // private void OnIsHidden()
        // {
        //     if (_uiMoverScript)
        //     {
        //         _uiMoverScript.Activate();
        //     }
        // }

        public void ForceHide()
        {
            _isShowed = false;
            _opacity = 0f;
            UpdateObjectsOpacity();
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace Kit.UI
{
    public class UITransparencyScript : MonoBehaviour
    {
        [Header("Main variables")]
        [SerializeField]
        private bool _changesOpacity = true;

        [SerializeField]
        private bool _showOnAwake = true;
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

        [SerializeField]
        private float _opacity;
        public float Opacity => _opacity;
        private float _timeLeftToKeepBeingTransparent;

        private bool _isShowed;

        public bool IsShowed
        {
            get => _isShowed;

            set
            {
                if ((value == false) && _isShowed)
                {
                    OnIsHidden();
                }

                _isShowed = value;
            }
        }

        [Header("Objects to change opacity")]
        [SerializeField]
        private List<TextMeshProUGUI> _textMeshPros;

        [SerializeField]
        private List<Image> _images;

        [Header("Optional")]
        [SerializeField]
        private bool _usesTimerForHideCommand;

        [SerializeField]
        private float _willHideAfterTimer;
        private float _timeLeftTillHiding;
        private UIMoverScript _uiMoverScript;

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

            if (_changesOpacity == false)
            {
                _opacity = 1f;
            }
            else
            {
                _timeLeftToKeepBeingTransparent = _timeToKeepBeingTransparent;
                _timeLeftTillHiding = _willHideAfterTimer;
                UpdateObjectsOpacity();

                foreach (TextMeshProUGUI textMeshPro in _textMeshPros)
                {
                    textMeshPro.ForceMeshUpdate();
                }
            }

            if (TryGetComponent<UIMoverScript>(out var uiUpMoverScript))
            {
                _uiMoverScript = uiUpMoverScript;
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
            for (int i = 0; i < _images.Count; i++)
            {
                // if (_opacity <= 0f || _images[i].sprite == null)
                // {
                //     _images[i].enabled = false;
                // }
                // else
                // {
                //     _images[i].enabled = true;
                // }

                if (i < _referenceColorsWithAlphas.Count)
                {
                    _images[i].color = new Color(_images[i].color.r, _images[i].color.g, _images[i].color.b,
                        _opacity * _referenceColorsWithAlphas[i].a);
                }
                else
                {
                    _images[i].color = new Color(_images[i].color.r, _images[i].color.g, _images[i].color.b, _opacity);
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

                _textMeshPros[i].color = new Color(_textMeshPros[i].color.r, _textMeshPros[i].color.g,
                    _textMeshPros[i].color.b, _opacity);
            }
        }

        private void OnIsHidden()
        {
            if (_uiMoverScript)
            {
                _uiMoverScript.Activate();
            }
        }
        
        public void ForceHide()
        {
            _isShowed = false;
            _opacity = 0f;

            UpdateObjectsOpacity();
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
                }
            }
        }
    }
}

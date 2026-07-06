using UnityEngine;
using UnityEngine.UI;

namespace Kit.UI
{
    public class UIBlurScript : MonoBehaviour
    {
        [Header("Main variables")]
        [Space(10f)]
        [SerializeField]
        private float _maxBlurRadius = 1.5f;
        [SerializeField]
        private float _timeToShowOrHideItself = 0.2f;

        [SerializeField]
        private Image _darkeningImage;
        [SerializeField]
        private float _maxOpacity = 0.25f;

        [Header("Debug")]
        [Space(10f)]
        private Image _image;

        private float _currentBlurRadius;
        private float _currentOpacity;

        private bool _isActive;
        public bool IsActive => _isActive;

        private float _darkeningToBlurUpdateSpeedRatio = 1.0f;

        public void SetActive(bool isActive)
        {
            _isActive = isActive;

            if (isActive)
            {
                gameObject.SetActive(true);
            }
        }

        private void Awake()
        {
            _image = GetComponent<Image>();
            _image.material = new Material(_image.material);
            _image.material.SetFloat("_Size", _currentBlurRadius);
            // _image.material.SetFloat("_Radius", _currentBlurRadius);
        }

        private void TryIncreaseBlur()
        {
            if (_currentBlurRadius < _maxBlurRadius)
            {
                _currentBlurRadius += Time.unscaledDeltaTime / (_timeToShowOrHideItself / _maxBlurRadius);
            }
            else
            {
                _currentBlurRadius = _maxBlurRadius;
            }

            if (_currentOpacity < _maxOpacity)
            {
                _currentOpacity += (Time.unscaledDeltaTime / (_timeToShowOrHideItself / _maxOpacity)) * _darkeningToBlurUpdateSpeedRatio;
            }
            else
            {
                _currentOpacity = _maxOpacity;
            }
        }

        private void TryDecreaseBlur()
        {
            if (_currentBlurRadius > 0f)
            {
                _currentBlurRadius -= Time.unscaledDeltaTime / (_timeToShowOrHideItself / _maxBlurRadius);
            }
            else
            {
                _currentBlurRadius = 0f;
            }

            if (_currentOpacity > 0f)
            {
                _currentOpacity -= (Time.unscaledDeltaTime / (_timeToShowOrHideItself / _maxOpacity)) * _darkeningToBlurUpdateSpeedRatio;
            }
            else
            {
                _currentOpacity = 0f;
            }

            if (_currentOpacity == 0f && _currentBlurRadius == 0f)
            {
                gameObject.SetActive(false);
            }
        }

        private void Update()
        {
            if (IsActive)
            {
                TryIncreaseBlur();
            }
            else
            {
                TryDecreaseBlur();
            }

            _image.material.SetFloat("_Size", _currentBlurRadius);
            // image.material.SetFloat("_Radius", currentBlurRadius);

            if (_darkeningImage != null)
            {
                _darkeningImage.color = new Color(_darkeningImage.color.r, _darkeningImage.color.g, _darkeningImage.color.b, _currentOpacity);
            }
        }
    }
}

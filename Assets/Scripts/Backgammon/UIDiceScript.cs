using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Backgammon
{
    public class UIDiceScript : MonoBehaviour
    {
        [SerializeField]
        private Sprite[] _numberSprites;

        [SerializeField]
        private Image _background;
        [SerializeField]
        private Image _image;

        [SerializeField]
        private Color _backgroundColor;

        private float _backgroundShowDuration;

        private Coroutine _currentCoroutine;

        private void Start()
        {
            _background.color = new Color(_backgroundColor.r, _backgroundColor.g, _backgroundColor.b, 0f);
        }

        public void Hide()
        {
            _image.color = new Color(1f, 1f, 1f, 0f);
            _background.color = new Color(1f, 1f, 1f, 0f);

            if (_currentCoroutine != null)
            {
                StopCoroutine(_currentCoroutine);
            }
        }

        public void ShowNumber(int number)
        {
            _currentCoroutine = StartCoroutine(ShowNumberCoroutine(number));
        }

        private IEnumerator ShowNumberCoroutine(int number)
        {
            _image.color = new Color(1f, 1f, 1f, 1f);
            _image.sprite = _numberSprites[number - 1];

            _background.color = new Color(1f, 1f, 1f, 1f);

            float timeSinceShowedBackground = 0f;

            while (timeSinceShowedBackground < _backgroundShowDuration)
            {
                timeSinceShowedBackground += Time.unscaledDeltaTime;
                yield return null;
            }

            while (_background.color.a > 0f)
            {
                _background.color = new Color(1f, 1f, 1f, _background.color.a - Time.unscaledDeltaTime);
            }

            _currentCoroutine = null;
        }
    }
}
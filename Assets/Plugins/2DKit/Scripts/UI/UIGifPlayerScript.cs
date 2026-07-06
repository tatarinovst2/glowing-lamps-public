using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Kit.UI
{
    public class UIGifPlayerScript : MonoBehaviour
    {
        [Header("Main variables")] [SerializeField]
        private string _folderPath;

        [SerializeField] private float _framesPerSecond = 10f;
        [SerializeField] private bool _loop = true;
        [SerializeField] private float _delay;

        private float _timePerFrame;
        private int _currentFrame;
        private Sprite[] _frames;
        private Image _image;

        public void Configure(string folderPath)
        {
            _folderPath = folderPath;
        }

        public void Configure(string folderPath, float framesPerSecond, bool loop)
        {
            _folderPath = folderPath;
            _framesPerSecond = framesPerSecond;
            _loop = loop;
        }

        public void Configure(string folderPath, float framesPerSecond, bool loop, float delay)
        {
            _folderPath = folderPath;
            _framesPerSecond = framesPerSecond;
            _loop = loop;
            _delay = delay;
        }

        private void Awake()
        {
            _image = GetComponent<Image>();
        }

        private void Start()
        {
            LoadFrames();
            _timePerFrame = 1f / _framesPerSecond;
            _currentFrame = 0;
            StartCoroutine(PlayGif(_delay));
        }

        private void LoadFrames()
        {
            if (string.IsNullOrEmpty(_folderPath))
            {
                Debug.LogError(
                    $"Folder path ({_folderPath}) is empty! Please, set it in the inspector or call Configure method.");
                return;
            }

            var sprites = Resources.LoadAll<Sprite>(_folderPath);
            _frames = new Sprite[sprites.Length];

            for (int i = 0; i < sprites.Length; i++)
            {
                _frames[i] = sprites[i];
            }
        }

        private IEnumerator PlayGif(float delay)
        {
            yield return new WaitForSeconds(delay);

            while (true)
            {
                _image.sprite = _frames[_currentFrame];
                _currentFrame = (_currentFrame + 1) % _frames.Length;

                if (!_loop && _currentFrame == 0)
                {
                    break;
                }

                yield return new WaitForSeconds(_timePerFrame);
            }
        }
    }
}
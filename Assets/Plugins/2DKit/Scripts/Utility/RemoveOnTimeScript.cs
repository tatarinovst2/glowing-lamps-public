using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Kit.Utility
{
    public class RemoveOnTimeScript : MonoBehaviour
    {
        [Header("Main variables")]
        [SerializeField]
        private float _timeBeforeDestruction = 10f;

        [SerializeField]
        private float _randomnessInSeconds;
        [SerializeField]
        private float _fadingOutTime = 1f;

        [SerializeField]
        private bool _destroyOnFinish = true;

        [Header("Links")]
        [SerializeField]
        private List<GameObject> _childrenToFadeOut = new();

        [Header("Debug")]
        private List<SpriteRenderer> _spriteRenderers = new();
        private List<Image> _images = new();
        private List<AudioSource> _audioSources = new();
        private List<SpawnerScript> _spawnerScripts = new();

        private float _alpha = 1f;
        private float _timeLeftBeforeDestruction;

        public delegate void OnRemoveOnTime(GameObject removedGameObject);
        public event OnRemoveOnTime OnRemoveOnTimeEvent;

        private void Awake()
        {
            for (int i = 0; i < _childrenToFadeOut.Count; i++)
            {
                SpriteRenderer childSpriteRenderer = _childrenToFadeOut[i].GetComponent<SpriteRenderer>();
                AudioSource childAudioSource = _childrenToFadeOut[i].GetComponent<AudioSource>();
                SpawnerScript childSpawnerScript = _childrenToFadeOut[i].GetComponent<SpawnerScript>();
                Image childImage = _childrenToFadeOut[i].GetComponent<Image>();

                if (childSpriteRenderer != null)
                {
                    _spriteRenderers.Add(childSpriteRenderer);
                }

                if (childAudioSource != null)
                {
                    _audioSources.Add(childAudioSource);
                }

                if (childSpawnerScript != null)
                {
                    _spawnerScripts.Add(childSpawnerScript);
                }

                if (childImage != null)
                {
                    _images.Add(childImage);
                }
            }

            SpriteRenderer mainSpriteRenderer = GetComponent<SpriteRenderer>();
            AudioSource mainAudioSource = GetComponent<AudioSource>();
            SpawnerScript mainSpawnerScript = GetComponent<SpawnerScript>();
            Image mainImage = GetComponent<Image>();

            if (mainSpriteRenderer != null)
            {
                _spriteRenderers.Add(mainSpriteRenderer);
            }

            if (mainAudioSource != null)
            {
                _audioSources.Add(mainAudioSource);
            }

            if (mainSpawnerScript != null)
            {
                _spawnerScripts.Add(mainSpawnerScript);
            }

            if (mainImage != null)
            {
                _images.Add(mainImage);
            }

            _timeLeftBeforeDestruction = _timeBeforeDestruction;

            if (_randomnessInSeconds > 0f)
            {
                _timeLeftBeforeDestruction += Random.Range(-_randomnessInSeconds, _randomnessInSeconds);
            }
        }

        public void Restart()
        {
            _timeLeftBeforeDestruction = _timeBeforeDestruction;

            if (_randomnessInSeconds > 0f)
            {
                _timeLeftBeforeDestruction += Random.Range(-_randomnessInSeconds, _randomnessInSeconds);
            }

            _alpha = 1f;

            gameObject.SetActive(true);
        }

        public void ForceFinish()
        {
            _timeLeftBeforeDestruction = 0f;
        }

        private void Update()
        {
            _timeLeftBeforeDestruction -= Time.deltaTime;

            if (_timeLeftBeforeDestruction > 0f)
            {
                return;
            }

            if (_spriteRenderers.Count == 0 && _audioSources.Count == 0 && _spawnerScripts.Count == 0 &&
                _images.Count == 0)
            {
                OnRemoveOnTimeEvent?.Invoke(gameObject);

                if (_destroyOnFinish)
                {
                    Destroy(gameObject);
                }
                else
                {
                    gameObject.SetActive(false);
                }

                return;
            }

            float alphaChange = (1f / _fadingOutTime) * Time.deltaTime;
            float alphaClamped = Mathf.Max(0.01f, _alpha);

            foreach (SpriteRenderer spriteRenderer in _spriteRenderers)
            {
                spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g,
                    spriteRenderer.color.b, spriteRenderer.color.a - alphaChange * (spriteRenderer.color.a / alphaClamped));
            }

            foreach (AudioSource audioSource in _audioSources)
            {
                if (audioSource != null)
                {
                    audioSource.volume -= alphaChange * (audioSource.volume / alphaClamped);
                }
            }

            foreach (SpawnerScript spawnerScript in _spawnerScripts)
            {
                spawnerScript.SetSpawnIntervalMultiplier(1f / alphaClamped);
            }

            foreach (Image image in _images)
            {
                image.color = new Color(image.color.r, image.color.g,
                    image.color.b, image.color.a - alphaChange * (image.color.a / alphaClamped));
            }

            _alpha -= (1f / _fadingOutTime) * Time.deltaTime;

            if (_alpha <= 0f)
            {
                OnRemoveOnTimeEvent?.Invoke(gameObject);

                if (_destroyOnFinish)
                {
                    Destroy(gameObject);
                }
                else
                {
                    gameObject.SetActive(false);
                }
            }
        }
    }
}

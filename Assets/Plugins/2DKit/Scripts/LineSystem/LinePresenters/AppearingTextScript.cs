using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TMPro;

namespace Kit.Lines
{
    [DefaultExecutionOrder(900)]
    public class AppearingTextScript : MonoBehaviour
    {
        public static readonly int DefaultCharactersShownPerSecond = 20;

        private TextMeshProUGUI _textMeshProUI;
        public TextMeshProUGUI TextMeshProUI => _textMeshProUI;
        private TextMeshPro _textMeshPro;
        public TextMeshPro TextMeshPro => _textMeshPro;

        [Header("Audio")]
        [SerializeField]
        private AudioSource _audioSource;
        [SerializeField]
        private AudioSource _soundEffectAudioSource;
        [SerializeField]
        private AudioClip _textSound;
        [SerializeField]
        private bool _automaticallyCreatePauses = true;
        [SerializeField]
        private float _pauseDurationMultiplier = 1f;

        [TextArea]
        private string _textToShow;
        public string TextToShow => _textToShow;

        private string _pureText;

        private int _charactersShownPerSecond;
        public int CharactersShownPerSecond => _charactersShownPerSecond;

        private int _currentVisibleCharactersAmount;
        public int CurrentVisibleCharactersAmount => _currentVisibleCharactersAmount;

        private float _timeElapsedSinceLastAddition;

        private EffectsTextScript _effectsTextScript;

        public delegate void NewCharactersShown(int currentCharactersAmount, int previousCharactersAmount);
        public event NewCharactersShown OnNewCharactersShownEvent;

        public void SetCharactersShownPerSecond(int charactersShownPerSecond)
        {
            _charactersShownPerSecond = charactersShownPerSecond;
        }

        private void Awake()
        {
            if (TryGetComponent<TextMeshProUGUI>(out var textMeshProUI))
            {
                _textMeshProUI = textMeshProUI;
            }

            if (TryGetComponent<TextMeshPro>(out var textMeshPro))
            {
                _textMeshPro = textMeshPro;
            }

            _effectsTextScript = GetComponent<EffectsTextScript>();

            if (_textMeshPro == null && _textMeshProUI == null)
            {
                Debug.LogError("No TextMeshPro or TextMeshProUGUI component found on this object.");
            }
        }

        public void NewCycle(string rawText, int charactersShownPerSecond)
        {
            if (_effectsTextScript == null)
            {
                _textToShow = rawText;
            }
            else
            {
                _textToShow = _effectsTextScript.Preprocess(rawText);
            }

            _pureText = RichText.PureText(_textToShow);

            enabled = true;

            _charactersShownPerSecond = charactersShownPerSecond;
            _currentVisibleCharactersAmount = 0;
            _timeElapsedSinceLastAddition = 0;

            if (_textMeshPro != null)
            {
                _textMeshPro.text = _textToShow;
                SetMaxVisibleCharacters(0);
            }
            else if (_textMeshProUI != null)
            {
                _textMeshProUI.text = _textToShow;
                SetMaxVisibleCharacters(0);
            }

            if (_audioSource != null)
            {
                _audioSource.clip = _textSound;
                _audioSource.Play();
            }
        }

        public void PlayEffect(AudioClip audioClip)
        {
            if (_soundEffectAudioSource == null)
            {
                return;
            }

            _soundEffectAudioSource.clip = audioClip;
            _soundEffectAudioSource.Play();
        }

        public void SkipToFull()
        {
            _currentVisibleCharactersAmount = _pureText.Length;
        }

        private IEnumerator PauseAudioSourceCoroutine(float pauseTime)
        {
            _audioSource.Pause();
            
            yield return new WaitForSeconds(pauseTime);
            
            if (_currentVisibleCharactersAmount < _pureText.Length)
            {
                _audioSource.UnPause();
            }
        }

        private void OnEnable()
        {
            if (_textToShow == null)
            {
                return;
            }

            if (_audioSource != null && _currentVisibleCharactersAmount < _pureText.Length)
            {
                _audioSource.Play();
            }
        }

        private void OnDisable()
        {
            if (_audioSource != null)
            {
                _audioSource.Stop();
            }
        }

        private void SetMaxVisibleCharacters(int maxVisibleCharacters)
        {
            if (_textMeshPro != null)
            {
                _textMeshPro.maxVisibleCharacters = maxVisibleCharacters;
            }
            else if (_textMeshProUI != null)
            {
                _textMeshProUI.maxVisibleCharacters = maxVisibleCharacters;
            }

            TMP_Text textComponent = _textMeshPro != null ? _textMeshPro : _textMeshProUI;

            if (textComponent != null)
            {
                textComponent.ForceMeshUpdate();
            }
        }

        private void Update()
        {
            if (_currentVisibleCharactersAmount >= _pureText.Length)
            {
                enabled = false;

                SetMaxVisibleCharacters(_pureText.Length);

                if (_audioSource != null)
                {
                    _audioSource.Stop();
                }

                return;
            }

            _timeElapsedSinceLastAddition += Time.deltaTime;

            float timePerCharacter = 1f / _charactersShownPerSecond;

            int charactersToAdd = (int)(_timeElapsedSinceLastAddition / timePerCharacter);
            int charactersToShow = charactersToAdd + _currentVisibleCharactersAmount;

            _timeElapsedSinceLastAddition -= charactersToAdd * timePerCharacter;

            if (_audioSource != null && charactersToShow < _pureText.Length && _automaticallyCreatePauses)
            {
                char currentCharacter = _pureText[charactersToShow];

                if (currentCharacter == ' ')
                {
                    StartCoroutine(PauseAudioSourceCoroutine(1f * _pauseDurationMultiplier / _charactersShownPerSecond));
                }
            }

            int previousVisibleCharactersAmount = _currentVisibleCharactersAmount;

            _currentVisibleCharactersAmount = Mathf.Min(charactersToShow, _pureText.Length);

            SetMaxVisibleCharacters(_currentVisibleCharactersAmount);

            OnNewCharactersShownEvent?.Invoke(_currentVisibleCharactersAmount, previousVisibleCharactersAmount);
        }
    }
}

using System.Collections.Generic;
using UnityEngine;
using Kit.Localization;
using UnityEngine.Serialization;

namespace Kit.Lines
{
    [System.Serializable]
    [CreateAssetMenu(menuName = "Kit/Lines/Line")]
    public class Line : ScriptableObject, ILocalizable
    {
        private TalkingScript _talkingScript;

        public TalkingScript TalkingScript
        {
            get => _talkingScript;
            set => _talkingScript = value;
        }

        private float _duration;
        public float Duration => _duration;

        [FormerlySerializedAs("textData")] [SerializeField]
        private TextData _textData;

        public TextData TextData => _textData;
        [SerializeField] private AudioData _audioData;
        public AudioData AudioData => _audioData;

        [FormerlySerializedAs("_lineItemName")] [FormerlySerializedAs("lineName")]
        [SerializeField]
        private string _lineName;

        public string LineName => _lineName;

        public string LocalizableName => _lineName;

        public void Localize(TextData textData)
        {
            _textData = textData;
        }

        public void Localize(Localize localizedLine)
        {
            _textData = localizedLine.TextData;
        }

        public void ConfigureDuration(float charactersShownPerSecond, string rawString)
        {
            string pureString = RichText.PureText(rawString);

            EffectsTextScript.Preprocess(rawString, out var effectSpans);

            _duration = pureString.Length / charactersShownPerSecond + 2f;

            foreach (TextPresenterEffectSpan effectSpan in effectSpans)
            {
                if (effectSpan.TextPresenterEffect is PauseTextPresenterEffect)
                {
                    _duration += effectSpan.GetValue<float>();
                }
                else if (effectSpan.TextPresenterEffect is SpeedTextPresenterEffect)
                {
                    int spanLength = effectSpan.EndIndex - effectSpan.StartIndex;
                    
                    _duration += spanLength / (effectSpan.GetValue<float>() * charactersShownPerSecond) - spanLength / charactersShownPerSecond;
                }
            }

            if (_duration < 5f)
            {
                _duration = 5f;
            }
        }

        public bool IsEmpty()
        {
            string text = _textData.StringForCurrentLanguage();

            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] != ' ')
                {
                    return false;
                }
            }

            return true;
        }

        public void InitializeBase(string lineName)
        {
            _lineName = lineName;
        }

        // ONLY WITH AUDIO // TODO: Do I need this?

        public void WithAudioAutoSetDurationForLanguage(string languageCode)
        {
            if (_duration == 0f)
            {
                foreach (LocalizedAudio localizedAudio in _audioData.LocalizedAudios)
                {
                    if (localizedAudio.Language.LanguageCode == languageCode)
                    {
                        _duration = localizedAudio.AudioClip.length;
                        break;
                    }
                }
            }

            if (_duration == 0f)
            {
                Debug.LogError($"Language with code {languageCode} is not found! And default language is not set!");
            }
        }

        public float WithAudioReturnDurationForLanguage(string languageCode)
        {
            if (_duration == 0f)
            {
                WithAudioAutoSetDurationForLanguage(languageCode);
            }

            return _duration;
        }
    }
}
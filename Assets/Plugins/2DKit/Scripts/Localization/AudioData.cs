using System;
using UnityEngine;

namespace Kit.Localization
{
    [Serializable]
    public class AudioData
    {
        [SerializeField]
        private LocalizedAudio[] _localizedAudios;
        public LocalizedAudio[] LocalizedAudios => _localizedAudios;
    
        public AudioClip AudioForCurrentLanguage => AudioFor(LocalizationSystem.Instance.CurrentLanguage.LanguageCode);

        public AudioClip AudioFor(string languageCode)
        {
            if (_localizedAudios.Length == 0)
            {
                return null;
            }
        
            foreach (LocalizedAudio localizedAudio in _localizedAudios)
            {
                if (localizedAudio.Language.LanguageCode == languageCode)
                {
                    return localizedAudio.AudioClip;
                }
            }
        
            // if (DefaultLocalizedAudio != null)
            // {
            //     Debug.LogWarning($"Language with code {languageCode} is not found. Default language will be used.");
            //     return DefaultLocalizedAudio.AudioClip;
            // }
        
            Debug.LogError($"Language with code {languageCode} is not found! And default language is not set!");
            return null;
        }
    }
    
    [Serializable]
    public class LocalizedAudio
    {
        private Language _language;
        public Language Language => _language;
    
        private AudioClip _audioClip;
        public AudioClip AudioClip => _audioClip;
    
        public LocalizedAudio(Language language, AudioClip audioClip)
        {
            _language = language;
            _audioClip = audioClip;
        }
    }
}
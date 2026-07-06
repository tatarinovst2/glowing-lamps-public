using UnityEngine;

namespace Kit.UI
{
    [RequireComponent(typeof(AudioSource))]
    public class UIAudioSource : MonoBehaviour
    {
        private static UIAudioSource _instance;
        public static UIAudioSource Instance => _instance;

        private AudioSource _audioSource;
        
        private void Awake()
        {
            _instance = this;
            _audioSource = GetComponent<AudioSource>();
        }

        private void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }

        public void Play(AudioClip audioClip)
        {
            _audioSource.clip = audioClip;
            _audioSource.Play();
        }
    }
}
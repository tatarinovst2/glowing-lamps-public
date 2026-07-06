using System.Collections;
using UnityEngine;

namespace Kit.Interaction
{
    [RequireComponent(typeof(AudioSource))]
    public class InteractionSoundScript : MonoBehaviour
    {
        private static InteractionSoundScript _instance = null;
        public static InteractionSoundScript Instance => _instance;
        
        [SerializeField]
        private AudioClip _interactSound;
        [SerializeField]
        private AudioClip _holdSound;
        
        private AudioSource _audioSource;
        
        private void Awake()
        {
            _instance = this;

            _audioSource = GetComponent<AudioSource>();
            
            // KeyInteractableObjectScript.OnKeyInteractableActionEvent += OnKeyInteractableAction;
            // KeyInteractableObjectScript.OnStartedPressingKeyInteractableEvent += PlayHoldInteractionSound;
        }
        
        private void OnDestroy()
        {
            _instance = null;
            
            // KeyInteractableObjectScript.OnKeyInteractableActionEvent -= OnKeyInteractableAction;
            // KeyInteractableObjectScript.OnStartedPressingKeyInteractableEvent -= PlayHoldInteractionSound;
        }

        public void PlayActionSound(AudioClip audioClip = null, float volume = 1f)
        {
            if (audioClip == null)
            {
                _audioSource.clip = _interactSound;
                _audioSource.Play();
                _audioSource.volume = volume;
                return;
            }

            _audioSource.clip = audioClip;
            _audioSource.Play();
            _audioSource.volume = volume;
        }
        
        // private void OnKeyInteractableAction(KeyInteractableObjectScript keyInteractableObjectScript)
        // {
        //     if (keyInteractableObjectScript.UseDefaultInteractionAudioClip == false &&
        //         keyInteractableObjectScript.CustomInteractionAudioClip != null)
        //     {
        //         _audioSource.clip = keyInteractableObjectScript.CustomInteractionAudioClip;
        //         _audioSource.Play();
        //     }
        //     else if (keyInteractableObjectScript.UseDefaultInteractionAudioClip)
        //     {
        //         _audioSource.clip = _interactSound;
        //         _audioSource.Play();
        //     }
        // }

        public void PlayHoldInteractionSound(KeyInteractableObjectScript keyInteractableObjectScript)
        {
            StartCoroutine(PlayHoldInteractionSoundCoroutine(keyInteractableObjectScript));
        }

        private IEnumerator PlayHoldInteractionSoundCoroutine(KeyInteractableObjectScript keyInteractableObjectScript)
        {
            _audioSource.clip = _holdSound;
            _audioSource.Play();
            
            while (keyInteractableObjectScript.IsPressing)
            {
                yield return null;
            }
            
            if (_audioSource.isPlaying &&
                _audioSource.clip == _holdSound)
            {
                _audioSource.Stop();
            }
        }
    }
}

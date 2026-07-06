using System;
using UnityEngine;

namespace Kit.Dialogue
{
    public class ConversationBeaconScript : MonoBehaviour
    {
        private AudioSource _audioSource;

        private void Awake()
        {
            _audioSource = GetComponent<AudioSource>();

            if (_audioSource == null)
            {
                Debug.LogError("AudioSource component is missing on the ConversationBeaconScript GameObject.");
            }
        }

        public void Deactivate()
        {
            if (_audioSource == null)
            {
                _audioSource = GetComponent<AudioSource>();

                if (_audioSource == null)
                {
                    Debug.LogError("AudioSource component is missing on the ConversationBeaconScript GameObject.");
                    return;
                }
            }

            _audioSource.loop = false;
            _audioSource.Stop();
            _audioSource.enabled = false;
            _audioSource = null;
        }
    }
}

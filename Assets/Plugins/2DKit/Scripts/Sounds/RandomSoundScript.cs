using UnityEngine;

namespace Kit.Sounds
{
    public class RandomSoundScript : MonoBehaviour
    {
        [SerializeField]
        private bool _playOnAwake = true;
        [SerializeField]
        private AudioClip[] _audioClips;

        private AudioSource _audioSource;

        private void Awake()
        {
            _audioSource = GetComponent<AudioSource>();
        }

        private void Start()
        {
            if (_playOnAwake)
            {
                PlayRandomSound();
            }
        }

        public void PlayRandomSound()
        {
            if (_audioClips.Length == 0)
            {
                return;
            }

            _audioSource.clip = _audioClips[Random.Range(0, _audioClips.Length)];
            _audioSource.Play();
        }
    }
}

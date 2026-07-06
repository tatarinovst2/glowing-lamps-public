using UnityEngine;

namespace Kit.Sounds
{
    [RequireComponent(typeof(BoxCollider2D))]
    [RequireComponent(typeof(AudioSource))]
    public class AmbientSoundTriggerScript : MonoBehaviour
    {
        private AudioSource _audioSource;
        private bool _isPlayerInside;

        private GameObject _player;

        private void Awake()
        {
            _audioSource = GetComponent<AudioSource>();

            if (_audioSource == null)
            {
                Debug.LogError("No AudioSource for AmbientSoundTriggerScript found");
            }
            
            _audioSource.loop = true;

            _player = PlayerBeaconScript.Instance.gameObject;
        }

        private void Start()
        {
            BoxCollider2D boxCollider = GetComponent<BoxCollider2D>();

            if (boxCollider.bounds.Contains(PlayerBeaconScript.Instance.Transform.position))
            {
                PlayAmbientSound();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject == _player && !_isPlayerInside)
            {
                PlayAmbientSound();
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.gameObject == _player)
            {
                StopAmbientSound();
            }
        }

        private void PlayAmbientSound()
        {
            if (!_audioSource.isPlaying)
            {
                _audioSource.Play();
            }

            _isPlayerInside = true;
        }

        private void StopAmbientSound()
        {
            _audioSource.Stop();
            _isPlayerInside = false;
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace Kit.Lines
{
    public class LineSoundEffectSystem : MonoBehaviour
    {
        private static LineSoundEffectSystem _instance;
        public static LineSoundEffectSystem Instance => _instance;

        [SerializeField]
        private List<AudioClip> _sounds;
        public List<AudioClip> Sounds => _sounds;

        private void Awake()
        {
            _instance = this;
        }

        private void OnDestroy()
        {
            _instance = null;
        }

        public AudioClip GetSound(string soundName)
        {
            AudioClip audioClip = _sounds.Find(sound => sound.name == soundName);

            return audioClip;
        }
    }
}

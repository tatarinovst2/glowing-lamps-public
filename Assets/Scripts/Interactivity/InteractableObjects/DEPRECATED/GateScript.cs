using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.Saving;
using UnityEngine.Serialization;

namespace GlowingLamps.Deprecated
{
    [RequireComponent(typeof(Animator))]
    public class GateScript : EnabledScript, ISaveable
    {
        private Animator _animator;

        private void Awake()
        {
            _animator = GetComponent<Animator>();

            Debug.LogError("This version of GateScript is deprecated.");
        }

        [SerializeField] private int _gateTag = 100;

        public override void OnDisable()
        {
            _animator.Play("ToOpened");
        }

        public override void OnEnable()
        {
            _animator.Play("ToClosed");
        }

        public void Save()
        {
            SaveSystem.SavePrefs.SetBool("Gate" + _gateTag + "IsEnabled", isEnabled, sceneSensitive: true);
        }

        public void Load()
        {
            isEnabled = SaveSystem.SavePrefs.GetBool("Gate" + _gateTag + "IsEnabled", sceneSensitive: true);

            if (isEnabled)
            {
                _animator.Play("Closed");
            }
            else
            {
                _animator.Play("Opened");
            }
        }
    }
}

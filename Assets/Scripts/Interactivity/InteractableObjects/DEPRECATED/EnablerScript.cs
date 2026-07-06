using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.Saving;
using Kit.UI;
using Kit.Interaction;

namespace GlowingLamps.Deprecated
{
    public enum EnablerType
    {
        Button,
        Switch,
        ShotEnabled,
        Lever
    }

    public class EnablerScript : GLKeyInteractableObjectScript, ISaveable
    {
        [Header("Main variables")] public EnablerType enablerType = EnablerType.Button;
        public int enablerTag;
        public GameObject enabledObject;

        public float timeBlockedAfterUsage = 0.5f;
        public bool isBlocked { get; private set; } = false;

        private bool isEnabled = false;

        public bool wasUsed { get; private set; } = false;

        private Animator _animator;

        protected override void Awake()
        {
            base.Awake();

            _animator = GetComponent<Animator>();
        }

        protected override void Start()
        {
            base.Start();

            if (_animator == null)
            {
                return;
            }

            _animator.Play("Idle");
        }

        public override bool IsInteractivityBlocked()
        {
            if ((PlayerScript.Instance.PlayerActionState == PlayerActionState.ActiveCombat) ||
                PlayerScript.Instance.PlayerPositionState is PlayerPositionState.InHideout
                    or PlayerPositionState.InVentilation ||
                PlayerScript.Instance.IsTransportingHumanoid)
            {
                return true;
            }

            if (isBlocked)
            {
                return true;
            }

            if ((enablerType == EnablerType.Lever) && wasUsed)
            {
                return true;
            }

            return base.IsInteractivityBlocked();
        }

        protected override void Action(InteractorScript interactorScript)
        {
            base.Action(interactorScript);

            if (enabledObject.TryGetComponent<EnabledScript>(out var enabledScript))
            {
                if (enablerType == EnablerType.Lever)
                {
                    wasUsed = true;
                }

                if (enabledScript.IsEnabled == false)
                {
                    enabledScript.IsEnabled = true;
                    isEnabled = true;
                }
                else
                {
                    enabledScript.IsEnabled = false;
                    isEnabled = false;
                }

                StartCoroutine(BlockCoroutine());

                if (_animator == null)
                {
                    return;
                }

                switch (enablerType)
                {
                    case EnablerType.Button:
                        _animator.Play("Pushed");
                        break;

                    case EnablerType.Switch:
                        if (isEnabled)
                        {
                            _animator.Play("Enabled");
                        }
                        else
                        {
                            _animator.Play("Disabled");
                        }

                        break;

                    case EnablerType.Lever:
                        if (isEnabled)
                        {
                            _animator.Play("Enabled");
                        }
                        else
                        {
                            _animator.Play("Disabled");
                        }

                        break;

                    default:
                        break;
                }
            }
            else
            {
                Debug.LogError("No EnabledScript on enabledobject!");
            }
        }

        private IEnumerator BlockCoroutine()
        {
            isBlocked = true;

            yield return new WaitForSeconds(timeBlockedAfterUsage);

            isBlocked = false;
        }

        public void Save()
        {
            SaveSystem.SavePrefs.SetBool("Enabler" + enablerTag + "IsEnabled", isEnabled, sceneSensitive: true);
            SaveSystem.SavePrefs.SetBool("Enabler" + enablerTag + "WasUsed", wasUsed, sceneSensitive: true);
        }

        public void Load()
        {
            isEnabled = SaveSystem.SavePrefs.GetBool("Enabler" + enablerTag + "IsEnabled", sceneSensitive: true);
            wasUsed = SaveSystem.SavePrefs.GetBool("Enabler" + enablerTag + "WasUsed", sceneSensitive: true);
        }
    }
}

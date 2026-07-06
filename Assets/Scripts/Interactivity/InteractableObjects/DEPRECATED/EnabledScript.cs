using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GlowingLamps.Deprecated
{
    public class EnabledScript : MonoBehaviour
    {
        [Header("Main variables")]
        [SerializeField]
        protected bool isEnabled = false;

        public bool IsEnabled
        {
            get => isEnabled;

            set
            {
                if (value)
                {
                    OnEnable();
                }
                else
                {
                    OnDisable();
                }

                isEnabled = value;
            }
        }

        public virtual void OnEnable()
        {
        }

        public virtual void OnDisable()
        {
        }
    }
}

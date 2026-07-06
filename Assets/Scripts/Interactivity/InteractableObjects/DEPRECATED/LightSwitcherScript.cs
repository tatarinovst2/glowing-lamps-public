using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GlowingLamps.Deprecated
{
    public class LightSwitcherScript : EnabledScript
    {
        [Header("Main variables")] public List<LightScript> lightScripts = new List<LightScript>();

        public override void OnEnable()
        {
            foreach (LightScript lightScript in lightScripts)
            {
                lightScript.SetIsTurnedOn(true);
            }
        }

        public override void OnDisable()
        {
            foreach (LightScript lightScript in lightScripts)
            {
                lightScript.SetIsTurnedOn(false);
            }
        }
    }
}

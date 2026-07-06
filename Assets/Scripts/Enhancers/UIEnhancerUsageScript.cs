using System;
using Kit.Controls;
using UnityEngine;

public class UIEnhancerUsageScript : MonoBehaviour
{
    private void Update()
    {
        if (EnhancerSystem.Instance.ActiveEnhancer != null)
        {
            return;
        }

        foreach (Enhancer enhancer in EnhancerSystem.Instance.Enhancers)
        {
            Bind bind = ControlsScript.UIControls.BindWithName(enhancer.Binder.BindName);

            if (bind == null)
            {
                Debug.LogError($"{enhancer.Name} has no Bind.");
                continue;
            }

            if (bind.IsTriggered(BinderTrigger.Down))
            {
                EnhancerSystem.Instance.ActivateEnhancer(enhancer);
            }
        }
    }
}

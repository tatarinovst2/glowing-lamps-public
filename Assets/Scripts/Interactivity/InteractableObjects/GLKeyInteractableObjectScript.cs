using Kit.Interaction;
using Kit.UI;
using UnityEngine;

public class GLKeyInteractableObjectScript : KeyInteractableObjectScript
{
    public override bool IsInteractivityBlocked()
    {
        if (UIScript.Instance.CurrentUIModeScript != null ||
            PlayerScript.Instance.FrozenState != FrozenState.None)
        {
            return true;
        }

        return base.IsInteractivityBlocked();
    }
}

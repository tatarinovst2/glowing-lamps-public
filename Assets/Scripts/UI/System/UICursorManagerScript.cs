using System.Collections;
using System.Collections.Generic;
using Kit.Controls;
using UnityEngine;
using Kit.UI;

public class UICursorManagerScript : MonoBehaviour
{
    private float _timeSinceLastCursorMovement;

    private bool UpdateMouseCursorVisibility()
    {
        if (PlayerScript.Instance == null)
        {
            Debug.LogError("PlayerScript.Instance is null");
            return true;
        }

        if (PlayerScript.Instance.FrozenState == FrozenState.InDialogue)
        {
            return true;
        }

        if (UIScript.Instance.CurrentUIModeScript == null ||
            UIScript.Instance.CurrentUIModeScript is UISafeBreakingModeScript)
        {
            return false;
        }
        else
        {
            return true;
        }
    }

    private void Update()
    {
        bool canBeVisible = UpdateMouseCursorVisibility();

        if (canBeVisible)
        {
            _timeSinceLastCursorMovement += Time.unscaledDeltaTime;

            if (_timeSinceLastCursorMovement > 5f)
            {
                Cursor.visible = false;
            }

            if (ControlsScript.MouseMovement() != Vector2.zero)
            {
                Cursor.visible = true;
                _timeSinceLastCursorMovement = 0f;
            }
        }
        else
        {
            Cursor.visible = false;
        }
    }
}

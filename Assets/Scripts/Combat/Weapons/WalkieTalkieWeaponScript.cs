using System.Collections.Generic;
using Kit.Camera;
using Kit.Controls;
using Kit.UI;
using Kit.Weapons;
using UnityEngine;

public class WalkieTalkieWeaponScript : WeaponScript
{
    private bool _isCurrentWeapon;

    public override void OnSetCurrent(bool isCurrentWeapon)
    {
        base.OnSetCurrent(isCurrentWeapon);

        _isCurrentWeapon = isCurrentWeapon;

        UpdateFiringCursor();

        if (isCurrentWeapon && ControllerLayoutScript.ControllerLayout == ControllerLayout.KeyboardAndMouse)
        {
            SetUpMousePosition();
        }

        if (isCurrentWeapon == false)
        {
            foreach (TelephoneScript telephoneScript in TelephoneScript.Active)
            {
                telephoneScript.HelperScript.SetMode(HelperMode.Hidden);
            }
        }
    }

    private void SetUpMousePosition()
    {
        Vector2 playerPositionOnScreen = CameraScript.Main.Camera.WorldToScreenPoint(PlayerScript.Instance.Position());
        Vector2 mousePosition;

        if (PlayerScript.Instance.IsFlipped == false)
        {
            mousePosition = new Vector2(playerPositionOnScreen.x + 300f, playerPositionOnScreen.y + 150f);
        }
        else
        {
            mousePosition = new Vector2(playerPositionOnScreen.x - 300f, playerPositionOnScreen.y + 150f);
        }

        ControlsScript.SetMousePosition(mousePosition);
        CameraScript.Main.SnapCameraToDesiredPosition();
    }

    protected virtual Vector2 GetCursorPosition()
    {
        Vector2 cursorPosition = new Vector2();

        if (ControllerLayoutScript.ControllerLayout == ControllerLayout.KeyboardAndMouse)
        {
            // Where is the mouse cursor in the world?

            Vector2 mousePosition = ControlsScript.MousePosition();
            cursorPosition = Camera.main.ScreenToWorldPoint(mousePosition);
        }
        else
        {
            bool updateIsFlipped = true;
            
            cursorPosition = ControlsScript.InGameControls.StickWithName("Camera").Vector2;

            if (cursorPosition == new Vector2())
            {
                if (PlayerScript.Instance.IsFlipped == false)
                {
                    cursorPosition = Vector2.right;
                }
                else
                {
                    cursorPosition = Vector2.left;
                }

                updateIsFlipped = false;
            }

            // Set isFlipped

            if (updateIsFlipped)
            {
                if (cursorPosition.x > 0f)
                {
                    PlayerScript.Instance.SetIsFlipped(false);
                }
                else
                {
                    PlayerScript.Instance.SetIsFlipped(true);
                }
            }
        }

        return cursorPosition;
    }

    private void UpdateFiringCursor()
    {
        if (_isCurrentWeapon == false)
        {
            FiringCursorScript.Instance.gameObject.SetActive(false);
            return;
        }

        if (PlayerScript.Instance.FrozenState == FrozenState.None)
        {
            FiringCursorScript.Instance.gameObject.SetActive(false);
        }
        
        // if (UIScript.Instance.CurrentUIModeScript == null && MainScript.Instance.FrozenState == FrozenState.None)
        // {
        FiringCursorScript.Instance.gameObject.SetActive(true);
        // }
        // else
        // {
        //     FiringCursorScript.Instance.gameObject.SetActive(false);
        // }
    }
    
    private void UpdateCursorPosition(Vector2 fireDirection)
    {
        if (FiringCursorScript.Instance == null)
        {
            Debug.LogWarning("FiringCursorScript is not added to the scene!");
            return;
        }

        if (ControllerLayoutScript.ControllerLayout == ControllerLayout.KeyboardAndMouse)
        {
            Vector2 mousePosition = ControlsScript.MousePosition();
            FiringCursorScript.Instance.SetPosition(mousePosition);
            return;
        }

        Vector2 playerPosition = PlayerScript.Instance.Position();
        Vector2 localFirePoint = (Vector2)PlayerScript.Instance.FireOrThrowPoint.transform.position - playerPosition;

        int layerMask = 1 << 9;

        RaycastHit2D raycastHit = Physics2D.Raycast(PlayerScript.Instance.FireOrThrowPoint.transform.position, fireDirection, 3.8f, layerMask);

        if (raycastHit)
        {
            Vector2 resultPosition = raycastHit.point;

            if (resultPosition.y < playerPosition.y + localFirePoint.y - 2f)
            {
                FiringCursorScript.Instance.SetPosition(Camera.main.WorldToScreenPoint(new Vector2(resultPosition.x, playerPosition.y + localFirePoint.y - 2f)));
            }
            else
            {
                FiringCursorScript.Instance.SetPosition(Camera.main.WorldToScreenPoint(resultPosition));
            }
        }
        else
        {
            Vector2 resultPosition = (Vector2)PlayerScript.Instance.FireOrThrowPoint.transform.position + fireDirection * 3.8f;

            if (resultPosition.y < playerPosition.y + localFirePoint.y - 2f)
            {
                FiringCursorScript.Instance.SetPosition(Camera.main.WorldToScreenPoint(new Vector2(resultPosition.x, playerPosition.y + localFirePoint.y - 2f)));
            }
            else
            {
                FiringCursorScript.Instance.SetPosition(Camera.main.WorldToScreenPoint(resultPosition));
            }
        }
    }

    protected virtual void Attack(Vector2 cursorPosition)
    {
        List<TelephoneScript> availableTelephoneScripts = new();

        foreach (TelephoneScript telephoneScript in TelephoneScript.Active)
        {
            if (telephoneScript.IsRinging == false &&
                telephoneScript.IsPickedUp == false &&
                CameraScript.Main.IsWorldPositionInCameraView(telephoneScript.transform.position))
            {
                availableTelephoneScripts.Add(telephoneScript);
            }
            else
            {
                telephoneScript.HelperScript.SetMode(HelperMode.Hidden);
            }
        }

        if (availableTelephoneScripts.Count == 0)
        {
            return;
        }

        float closestDistance = float.MaxValue;
        TelephoneScript closestTelephoneScript = null;

        foreach (TelephoneScript telephoneScript in availableTelephoneScripts)
        {
            float distance = Vector2.Distance(cursorPosition, telephoneScript.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestTelephoneScript = telephoneScript;
            }
        }

        foreach (TelephoneScript telephoneScript in availableTelephoneScripts)
        {
            if (telephoneScript != closestTelephoneScript)
            {
                telephoneScript.HelperScript.SetMode(HelperMode.Hidden);
            }
            else
            {
                telephoneScript.HelperScript.SetMode(HelperMode.Interaction);
            }
        }

        if (ControlsScript.InGameControls.BindWithName("Weapon/Device").Down)
        {
            closestTelephoneScript.Ring();
        }
    }

    public override void CurrentWeaponUpdate()
    {
        base.CurrentWeaponUpdate();

        Vector2 fireDirection = GetCursorPosition();

        UpdateCursorPosition(fireDirection);

        Attack(fireDirection);
    }
}

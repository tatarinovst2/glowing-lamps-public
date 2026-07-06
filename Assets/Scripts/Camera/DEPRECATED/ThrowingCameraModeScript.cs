using UnityEngine;
using Kit.Controls;
using Kit.Camera;

public class ThrowingCameraModeScript : CameraModeScript
{
    private Vector2 _cameraShift;

    private void Awake()
    {
        Kit.Weapons.WeaponsSystem.OnWeaponChangeEvent += OnWeaponChange;
        ControllerLayoutScript.OnControllerLayoutChangeEvent += OnControllerLayoutChange;
    }
    
    private void OnDestroy()
    {
        Kit.Weapons.WeaponsSystem.OnWeaponChangeEvent -= OnWeaponChange;
        ControllerLayoutScript.OnControllerLayoutChangeEvent -= OnControllerLayoutChange;
    }
    
    private void OnWeaponChange()
    {
        if (Kit.Weapons.WeaponsSystem.Instance.CurrentWeaponScript == null)
        {
            TryExitCameraMode();
            return;
        }
        
        if (Kit.Weapons.WeaponsSystem.Instance.CurrentWeaponScript is not RangedWeaponScript)
        {
            TryExitCameraMode();
            return;
        }
        
        if (ControllerLayoutScript.ControllerLayout != ControllerLayout.KeyboardAndMouse)
        {
            TryExitCameraMode();
            return;
        }
        
        CameraScript.SetCameraMode(this);
    }
    
    private void OnControllerLayoutChange()
    {
        if (Kit.Weapons.WeaponsSystem.Instance.CurrentWeaponScript == null)
        {
            TryExitCameraMode();
            return;
        }
        
        if (Kit.Weapons.WeaponsSystem.Instance.CurrentWeaponScript is not RangedWeaponScript)
        {
            TryExitCameraMode();
            return;
        }
        
        if (ControllerLayoutScript.ControllerLayout != ControllerLayout.KeyboardAndMouse)
        {
            TryExitCameraMode();
            return;
        }
        
        CameraScript.SetCameraMode(this);
    }

    private void SetCameraShift()
    {
        Vector2 mouseWorldPosition = CameraScript.Camera.ScreenToWorldPoint(ControlsScript.MousePosition());
        Vector2 fireDirection = mouseWorldPosition - (Vector2)PlayerScript.Instance.FireOrThrowPoint.transform.position;

        if (Vector2.Distance(mouseWorldPosition, PlayerScript.Instance.Position()) > 1f)
        {
            fireDirection.Normalize();
            _cameraShift = new Vector2(fireDirection.x * CameraScript.Camera.aspect, fireDirection.y);
        }
    }
    
    public override void Run()
    {
        SetCameraShift();
        
        Vector2 playerPosition = PlayerScript.Instance.Position();
        
        CameraScript.SetDesiredCameraPosition(new Vector2(playerPosition.x + _cameraShift.x, playerPosition.y + _cameraShift.y));
    }
}
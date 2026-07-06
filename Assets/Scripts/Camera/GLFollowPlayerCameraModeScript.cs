using Kit.Camera;
using Kit.Weapons;
using UnityEngine;

public class GLFollowPlayerCameraModeScript : FollowPlayerCameraModeScript
{
    public override void Run()
    {
        if (WeaponsSystem.Instance.CurrentWeapon != WeaponsSystem.Instance.DefaultWeapon &&
            WeaponsSystem.Instance.CurrentWeapon.WeaponName != "WalkieTalkie")
        {
            SetCameraOffset(CameraOffset + (Vector2.zero - CameraOffset) * (Time.deltaTime * 2f));
            CameraScript.SetDesiredCameraPosition((Vector2)PlayerCameraTrackerScript.Instance.Transform.position + PersistantOffset + CameraOffset);
            return;
        }

        base.Run();
    }
}

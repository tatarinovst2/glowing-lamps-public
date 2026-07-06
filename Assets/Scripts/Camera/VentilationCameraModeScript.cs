using UnityEngine;
using Kit.Camera;

public class VentilationCameraModeScript : CameraModeScript
{
    private void Awake()
    {
        VentilationScript.OnVentilationEnterEvent += OnVentilationEnter;
        VentilationScript.OnVentilationExitEvent += OnVentilationExit;
    }

    private void OnVentilationEnter()
    {
        CameraScript.SetCameraMode(this);
    }

    private void OnVentilationExit()
    {
        TryExitCameraMode();
    }

    private void OnDestroy()
    {
        VentilationScript.OnVentilationEnterEvent -= OnVentilationEnter;
        VentilationScript.OnVentilationExitEvent -= OnVentilationExit;
    }

    public override void Run()
    {
        Vector2 playerPosition = PlayerCameraTrackerScript.Instance.Transform.position;

        CameraScript.SetDesiredCameraPosition(new Vector2(playerPosition.x, playerPosition.y + 1f));
    }
}

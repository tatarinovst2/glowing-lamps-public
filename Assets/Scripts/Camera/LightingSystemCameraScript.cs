using UnityEngine;
using FunkyCode;

public class LightingSystemCameraScript : MonoBehaviour
{
    private static LightingSystemCameraScript _instance;
    public static LightingSystemCameraScript Instance => _instance;
    
    private Camera _camera;
    
    private LightingManager2D _lightingManager;
    public LightingManager2D LightingManager { get => _lightingManager;
        set => _lightingManager = value;
    }
    
    private void Awake()
    {
        _instance = this;
        _camera = GetComponent<Camera>();
    }
    
    private void OnDestroy()
    {
        _instance = null;
    }

    private void LateUpdate()
    {
        // LightingSystem/CCTV keeping in check stuff

        // _camera.enabled = true;
        //
        // CameraSettings[] newCameraSettings = new CameraSettings[1];
        // newCameraSettings[0] = new CameraSettings();
        // newCameraSettings[0].cameraType = CameraSettings.CameraType.MainCameraTag;
        //
        // _lightingManager.cameraSettings = newCameraSettings;
    }
}
using UnityEngine;

namespace Kit.Camera
{
    public class CameraModeScript : MonoBehaviour
    {
        [SerializeField]
        private CameraScript _cameraScript;
        protected CameraScript CameraScript => _cameraScript;

        protected void TryExitCameraMode()
        {
            if (CameraScript.CurrentCameraMode == this)
            {
                CameraScript.SetDefaultCameraMode();
            }
        }

        public virtual void Run()
        {
        
        }
    }
}

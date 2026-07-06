using Kit.Camera;
using UnityEngine;

public class GLCameraScript : CameraScript
{
    protected override float UpdateDefaultCameraSize()
    {
        if (ArtifactSystem.Instance.IsArtifactEquipped(ArtifactNames.KGBGlasses))
        {
            return 4f;
        }

        return 3f;
    }
}

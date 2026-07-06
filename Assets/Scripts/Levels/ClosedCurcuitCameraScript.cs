using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum CameraMode
{
    Inactive,
    Green,
    Red,
    Broken
}

public class ClosedCurcuitCameraScript : MonoBehaviour
{
    [Header("Links")]
    

    public GameObject maxY;
    public GameObject maxX;
    public GameObject minY;
    public GameObject minX;

    public Camera cameraView;
    public SpriteRenderer cameraColorRenderer;

    [System.NonSerialized]
    public float awareness = 0f;

    [System.NonSerialized]
    public CameraMode cameraMode = CameraMode.Inactive;

    [System.NonSerialized]
    public int cameraTag;

    public void Break()
    {
        cameraMode = CameraMode.Broken;
        gameObject.SetActive(false);
    }

    private void Update()
    {
        awareness -= Time.deltaTime;

        if ((awareness > 60f) && (cameraMode != CameraMode.Broken))
        {
            cameraMode = CameraMode.Red;
            awareness = 60.1f;
        }
        else if (awareness < 0f)
        {
            awareness = 0f;
        }

        if (cameraMode == CameraMode.Inactive)
        {
            cameraColorRenderer.color = new Color(0f, 0f, 0f);
        }
        else if (cameraMode == CameraMode.Green)
        {
            cameraColorRenderer.color = new Color(0f, 0.7f, 0f);
        }
        else if (cameraMode == CameraMode.Red)
        {
            cameraColorRenderer.color = new Color(0.7f, 0f, 0f);
        }
        else if (cameraMode == CameraMode.Broken)
        {
            cameraColorRenderer.color = new Color(0f, 0f, 0f);
        }
    }
}

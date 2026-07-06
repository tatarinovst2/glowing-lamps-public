using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FunkyCode;
using Kit.Camera;

public class GlobalLightVolumeScript : MonoBehaviour
{
    [Header("Main variables")]
    public Color color;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent<CameraScript>(out _))
        {
            LightingManager2D.Get().profile.DarknessColor = color;
        }
    }
}

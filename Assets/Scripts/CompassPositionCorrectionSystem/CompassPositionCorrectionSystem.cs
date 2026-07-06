using System;
using UnityEngine;

public class CompassPositionCorrectionSystem : MonoBehaviour
{
    private static CompassPositionCorrectionSystem _instance;
    public static CompassPositionCorrectionSystem Instance => _instance;

    private void Awake()
    {
        _instance = this;
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }

    public Vector2 GetCorrectedPosition(Vector2 originalPosition)
    {
        foreach (CompassPositionCorrectionZoneScript compassPositionCorrectionZoneScript in MainScript.Instance
                     .CompassPositionCorrectionZoneScripts)
        {
            if (compassPositionCorrectionZoneScript.IsPositionInsideZone(originalPosition))
            {
                return compassPositionCorrectionZoneScript.GetProjectedPosition(originalPosition);
            }
        }

        return originalPosition;
    }

    public float GetCorrectedDepth(Vector2 originalPosition)
    {
        foreach (CompassPositionCorrectionZoneScript compassPositionCorrectionZoneScript in MainScript.Instance
                     .CompassPositionCorrectionZoneScripts)
        {
            if (compassPositionCorrectionZoneScript.IsPositionInsideZone(originalPosition))
            {
                return compassPositionCorrectionZoneScript.GetCorrectedDepth(originalPosition);
            }
        }

        return 0f;
    }
}

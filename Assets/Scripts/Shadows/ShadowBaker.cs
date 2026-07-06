using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShadowBaker : MonoBehaviour
{
    [SerializeField]
    private MainScript _mainScript;

    public void BakeShadows()
    {
        List<LightScript> lightScripts = new List<LightScript>();
        List<ShadowScript> shadowScripts = new List<ShadowScript>();

        foreach (GameObject thisObject in _mainScript.GetGameObjectsInScene())
        {
            if (thisObject.TryGetComponent<LightScript>(out var lightScript))
            {
                lightScripts.Add(lightScript);
            }
            else if (thisObject.TryGetComponent<ShadowScript>(out var shadowScript))
            {
                shadowScripts.Add(shadowScript);
            }
        }

        foreach (ShadowScript shadowScript in shadowScripts)
        {
            BakeShadow(shadowScript, lightScripts);
        }
    }

    private void BakeShadow(ShadowScript shadowScript, List<LightScript> lightScripts)
    {
        LightScript closestLightScript = null;
        float minDistance = float.PositiveInfinity;

        foreach (LightScript lightScript in lightScripts)
        {
            float distance = Vector2.Distance(lightScript.transform.position, shadowScript.transform.position);

            if ((distance < 10f) &&
                (distance < minDistance) &&
                (CustomPhysics.IsVisibilityBlocked(lightScript.transform.position, shadowScript.transform.position) == false))
            {
                closestLightScript = lightScript;
                minDistance = distance;
            }
        }

        shadowScript.SetParentLightScript(closestLightScript);
    }
}

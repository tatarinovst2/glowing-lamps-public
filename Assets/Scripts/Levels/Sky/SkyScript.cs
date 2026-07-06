using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.Camera;

public class SkyScript : MonoBehaviour
{
    [Header("Main variables")]
    [Space(10f)]
    [SerializeField]
    private float _minY;

    [Header("Links")]
    [Space(10f)]
    [SerializeField]
    private List<ParallaxScript> _parallaxScripts = new();

    private Transform _transform;
    
    private void Awake()
    {
        _transform = transform;
    }

    private void LateUpdate()
    {
        Vector2 cameraPosition = CameraScript.Main.transform.position;
        
        if (cameraPosition.y > _minY)
        {
            _transform.position = new Vector3(cameraPosition.x, cameraPosition.y, _transform.position.z);
        }
        else if (cameraPosition.y > _minY - 10f)
        {
            _transform.position = new Vector3(cameraPosition.x, _minY, transform.position.z);
        }

        foreach (ParallaxScript parallaxScript in _parallaxScripts)
        {
            parallaxScript.gameObject.SetActive(cameraPosition.y > _minY - 10f);
        }
    }
}

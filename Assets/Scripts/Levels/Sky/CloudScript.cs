using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloudScript : MonoBehaviour
{
    private float _speed;
    
    private Transform _transform;
    
    private void Awake()
    {
        _transform = transform;
    }

    public void Configure(float speed, float destructionTimeout)
    {
        _speed = speed;

        Invoke("DestroyAfterSeconds", destructionTimeout);
    }

    public void Configure(float speed, float destructionTimeout, Color cloudColor)
    {
        _speed = speed;
        GetComponent<SpriteRenderer>().color = cloudColor;

        Invoke("DestroyAfterSeconds", destructionTimeout);
    }

    private void DestroyAfterSeconds()
    {
        Destroy(gameObject);
    }

    private void LateUpdate()
    {
        Vector3 localPosition = _transform.localPosition;
        localPosition.x += _speed * Time.deltaTime;
        _transform.localPosition = localPosition;
    }
}

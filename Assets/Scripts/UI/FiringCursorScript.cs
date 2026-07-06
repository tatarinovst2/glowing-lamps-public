using System;
using UnityEngine;

public class FiringCursorScript : MonoBehaviour
{
    private static FiringCursorScript _instance;
    public static FiringCursorScript Instance => _instance;
    
    public void SetPosition(Vector2 vector2)
    {
        transform.position = vector2;
    }

    private void Awake()
    {
        _instance = this;
        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIHealthBarScript : MonoBehaviour
{
    [SerializeField]
    private RectTransform _barImageRectTransform;

    private void Awake()
    {
        _barImageRectTransform = GetComponent<RectTransform>();
    }

    private void Update()
    {
        _barImageRectTransform.localScale = new Vector3(PlayerScript.Instance.Health / PlayerScript.Instance.MaxHealth, 1f, 1f);
    }
}

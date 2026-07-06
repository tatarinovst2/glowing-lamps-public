using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UILockPickingSpringScript : MonoBehaviour
{
    [SerializeField]
    private List<Image> _springImages;
    [SerializeField]
    private Image _driverPinImage;

    // Optional: offset if you want spacing from pin/top
    [SerializeField]
    private float _topOffset = 0f;
    [SerializeField]
    private float _bottomOffset = 0f;

    private RectTransform _springRect;
    private RectTransform _driverPinRect;

    private void Awake()
    {
        if (_driverPinImage != null)
        {
            _driverPinRect = _driverPinImage.rectTransform;
        }

        _springRect = GetComponent<RectTransform>();
    }

    private void LateUpdate()
    {
        UpdateSpring();
    }

    private void UpdateSpring()
    {
        if (_springImages == null || _springImages.Count == 0)
        {
            return;
        }

        float topY = -_topOffset;

        // Driver pin Y top position
        float bottomY = _driverPinRect.anchoredPosition.y + _driverPinRect.rect.height / 2 + _bottomOffset -
                        _springRect.anchoredPosition.y;

        int count = _springImages.Count;

        for (int i = 0; i < count; i++)
        {
            RectTransform springRect = _springImages[i].rectTransform;
            float t = count == 1 ? 0f : (float)i / (count - 1);
            float y = Mathf.Lerp(topY, bottomY, t);  // Evenly distribute between top and bottom

            springRect.anchoredPosition = new Vector2(0f, y);
        }
    }
}

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CompassArrowScript : MonoBehaviour
{
    [SerializeField]
    private Sprite _rightArrowSprite;           // 0
    [SerializeField]
    private Sprite _rightRightUpArrowSprite;    // 22.5
    [SerializeField]
    private Sprite _rightUpArrowSprite;         // 45
    [SerializeField]
    private Sprite _rightUpUpArrowSprite;       // 67.5
    [SerializeField]
    private Sprite _upArrowSprite;              // 90

    [SerializeField]
    private Sprite _downArrowSprite;
    [SerializeField]
    private float _downArrowBobAmplitude = 8f;
    [SerializeField]
    private float _downArrowBobFrequency = 2f;

    [SerializeField]
    private TextMeshProUGUI _distanceText;
    [SerializeField]
    private Image _image;

    private bool _isInsideViewMode;
    private float _bobT;
    private Vector2 _baseLocalPos;

    private void Awake()
    {
        _baseLocalPos = ((RectTransform)transform).localPosition;
    }

    // Called by controller to set mode
    public void SetInsideViewMode(bool enabled)
    {
        if (_isInsideViewMode == enabled)
        {
            return;
        }

        _isInsideViewMode = enabled;
        _bobT = 0f;
    }

    // For “down arrow” mode: set base anchored local position near the target projection
    public void SetBaseLocalPosition(Vector2 pos)
    {
        _baseLocalPos = pos;
        RectTransform rectTransform = (RectTransform)transform;
        rectTransform.localPosition = new Vector3(pos.x, pos.y, rectTransform.localPosition.z);
    }

    private void Update()
    {
        if (_isInsideViewMode == false)
        {
            return;
        }

        _bobT += Time.unscaledDeltaTime * _downArrowBobFrequency;
        float bob = Mathf.Sin(_bobT * Mathf.PI * 2f) * _downArrowBobAmplitude;

        var rectTransform = (RectTransform)transform;
        // Bob vertically (down arrow sits slightly above target projection)
        rectTransform.localPosition = _baseLocalPos + new Vector2(0f, bob);

        _image.sprite = _downArrowSprite;
        _image.rectTransform.localEulerAngles = Vector3.zero; // ensure no rotation
    }

    // Standard compass cardinal display (edge arrow)
    public void UpdateArrowDirection(Vector2 direction)
    {
        if (_isInsideViewMode)
        {
            return; // ignore when inside-view mode is active
        }

        if (direction == Vector2.zero)
        {
            return;
        }

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        if (angle < 0f)
        {
            angle += 360f;
        }

        int quadrant = Mathf.FloorToInt(angle / 90f);   // 0..3
        float angleInQuad = angle - quadrant * 90f;     // [0..90)

        float[] baseAngles = { 0f, 22.5f, 45f, 67.5f, 90f };
        Sprite[] sprites  = {
            _rightArrowSprite,
            _rightRightUpArrowSprite,
            _rightUpArrowSprite,
            _rightUpUpArrowSprite,
            _upArrowSprite
        };

        float bestDiff = float.MaxValue;
        int bestIdx = 0;
        for (int i = 0; i < baseAngles.Length; i++)
        {
            float diff = Mathf.Abs(angleInQuad - baseAngles[i]);
            if (diff < bestDiff)
            {
                bestDiff = diff;
                bestIdx  = i;
            }
        }

        _image.sprite = sprites[bestIdx];
        _image.rectTransform.localEulerAngles = new Vector3(0f, 0f, quadrant * 90f);
    }

    public void UpdateDistanceText(float distance)
    {
        if (_isInsideViewMode)
        {
            return; // text is handled differently in inside-view mode
        }

        _distanceText.text = Mathf.RoundToInt(distance).ToString() + " m";
    }

    public void UpdateInsideViewText(float correctedDepth)
    {
        // correctedDepth > 0 => deeper; <= 0 => closer (to street level / player plane)
        string word = correctedDepth > 0f ? "Deeper" : "Closer";
        _distanceText.text = word;
    }

    public void SetDepth(float distance)
    {
        transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, -distance / 100f);
    }
}

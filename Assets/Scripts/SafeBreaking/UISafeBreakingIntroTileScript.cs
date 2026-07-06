using Kit.Controls;
using UnityEngine;
using UnityEngine.UI;

public class UISafeBreakingIntroTileScript : MonoBehaviour
{
    [SerializeField]
    private Image _image;
    [SerializeField]
    private float _extraOffset = 0f;

    private Vector2Int _position;
    public Vector2Int Position => _position;

    public void Configure(Vector2Int position)
    {
        _position = position;
    }

    public void SetColor(Color color)
    {
        _image.color = color;
    }

    public bool IsCursorPositionInside(UISafeCursorScript uiSafeCursorScript)
    {
        Vector2 mousePosition = uiSafeCursorScript.transform.position;

        if (mousePosition.x < _image.transform.position.x + _extraOffset + (_image.rectTransform.sizeDelta.x / 2f) &&
            mousePosition.x > _image.transform.position.x - _extraOffset - (_image.rectTransform.sizeDelta.x / 2f) &&
            mousePosition.y < _image.transform.position.y + _extraOffset + (_image.rectTransform.sizeDelta.y / 2f) &&
            mousePosition.y > _image.transform.position.y - _extraOffset - (_image.rectTransform.sizeDelta.y / 2f))
        {
            return true;
        }

        return false;
    }
}

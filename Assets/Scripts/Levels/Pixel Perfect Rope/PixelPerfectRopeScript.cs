using UnityEngine;

public class PixelPerfectRopeScript : MonoBehaviour
{
    [SerializeField]
    private Transform _pointATransform;
    [SerializeField]
    private Transform _pointBTransform;

    [SerializeField]
    private int _pixelDensity = 30; // Number of pixels per unit

    private Vector2 _pointA;
    private Vector2 _pointB;

    private void Start()
    {
        if (_pointATransform == null || _pointBTransform == null)
        {
            Debug.LogError("PixelPerfectRopeScript - error - please assign the point A and point B Transforms!");
            return;
        }

        _pointA = _pointATransform.position;
        _pointB = _pointBTransform.position;

        GenerateLineSprite();
    }

    private void GenerateLineSprite()
    {
        // Calculate dimensions of the line
        int width = Mathf.CeilToInt(Mathf.Abs(_pointB.x - _pointA.x) * _pixelDensity);
        int height = Mathf.CeilToInt(Mathf.Abs(_pointB.y - _pointA.y) * _pixelDensity);

        // Ensure at least 1 pixel in width or height
        width = Mathf.Max(1, width);
        height = Mathf.Max(1, height);

        // Create a new texture
        Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);

        // Initialize all pixels to transparent
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                texture.SetPixel(x, y, Color.clear);
            }
        }

        // Draw the line
        DrawLineOnTexture(texture, new Vector2(0, 0), new Vector2(width - 1, height - 1), Color.black);

        // Apply the changes to the texture
        texture.filterMode = FilterMode.Point;
        texture.Apply();

        // Create a sprite from the texture
        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0, 0), _pixelDensity);

        // Assign the sprite to the SpriteRenderer
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = sprite;
        }

        // Adjust the GameObject's position to match the first point
        transform.position = _pointA;

        // Calculate the offset of the second point relative to the first point
        Vector2 offset = (_pointB - _pointA) * _pixelDensity;

        // Adjust the SpriteRenderer's position to ensure the line stretches from _pointA to _pointB
        spriteRenderer.transform.position = new Vector3(transform.position.x + offset.x / _pixelDensity, transform.position.y + offset.y / _pixelDensity, transform.position.z);

        // Patch the inverted X axis
        if (offset.x > 0)
        {
            spriteRenderer.flipX = true;
        }
    }

    private void DrawLineOnTexture(Texture2D texture, Vector2 pointA, Vector2 pointB, Color color)
    {
        int x0 = Mathf.RoundToInt(pointA.x);
        int y0 = Mathf.RoundToInt(pointA.y);
        int x1 = Mathf.RoundToInt(pointB.x);
        int y1 = Mathf.RoundToInt(pointB.y);

        int dx = Mathf.Abs(x1 - x0);
        int dy = Mathf.Abs(y1 - y0);
        int sx = x0 < x1 ? 1 : -1;
        int sy = y0 < y1 ? 1 : -1;
        int err = dx - dy;

        while (true)
        {
            texture.SetPixel(x0, y0, color);

            if (x0 == x1 && y0 == y1) break;
            int e2 = 2 * err;
            if (e2 > -dy)
            {
                err -= dy;
                x0 += sx;
            }
            if (e2 < dx)
            {
                err += dx;
                y0 += sy;
            }
        }
    }
}

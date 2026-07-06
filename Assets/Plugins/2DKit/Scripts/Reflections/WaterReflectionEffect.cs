using UnityEngine;

namespace Kit.Reflections
{
    [DefaultExecutionOrder(500)]
    public class WaterReflectionEffect : MonoBehaviour
    {
        [SerializeField]
        private float _distortionStrength = 1f;
        [SerializeField]
        private float _waveSpeed = 30f;

        private Texture2D _originalTexture;
        private Texture2D _reflectionTexture;
        private SpriteRenderer _spriteRenderer;

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void Start()
        {
            if (_spriteRenderer != null && _spriteRenderer.sprite != null)
            {
                _originalTexture = _spriteRenderer.sprite.texture;
                _reflectionTexture = new Texture2D(_originalTexture.width, _originalTexture.height);
            }
            else
            {
                Debug.LogWarning("SpriteRenderer or sprite is not assigned!");
            }
        }

        public void UpdateReflectionTexture()
        {
            _originalTexture = _spriteRenderer.sprite.texture;

            int textureWidth = _originalTexture.width;
            int textureHeight = _originalTexture.height;

            Color[] originalPixels = _originalTexture.GetPixels();
            Color[] newPixels = new Color[originalPixels.Length];

            float time = Time.time * _waveSpeed;

            for (int y = 0; y < textureHeight; y++)
            {
                for (int x = 0; x < textureWidth; x++)
                {
                    int index = y * textureWidth + x;

                    float distanceToPivot = Vector2.Distance(
                        new Vector2(x, y),
                        _spriteRenderer.sprite.pivot
                    );

                    float randomOffset = Random.Range(-_distortionStrength, _distortionStrength);

                    int offsetX = Mathf.RoundToInt((randomOffset + _distortionStrength) * Mathf.Cos((y + time) * 2 * Mathf.PI / textureHeight) * distanceToPivot / _spriteRenderer.sprite.pixelsPerUnit);
                    int newX = Mathf.Clamp(x + offsetX, 0, textureWidth - 1);

                    newPixels[index] = originalPixels[newX + y * textureWidth];
                }
            }

            _reflectionTexture = new Texture2D(textureWidth, textureHeight);
            _reflectionTexture.SetPixels(newPixels);
            _reflectionTexture.filterMode = FilterMode.Point;
            _reflectionTexture.Apply();

            Vector2 pivotRelativeToTexture = new Vector2(
                _spriteRenderer.sprite.pivot.x / _spriteRenderer.sprite.rect.width,
                _spriteRenderer.sprite.pivot.y / _spriteRenderer.sprite.rect.height
            );

            Sprite distortedSprite = Sprite.Create(
                _reflectionTexture,
                new Rect(0, 0, textureWidth, textureHeight),
                pivotRelativeToTexture,
                _spriteRenderer.sprite.pixelsPerUnit
            );
            _spriteRenderer.sprite = distortedSprite;
        }
    }
}
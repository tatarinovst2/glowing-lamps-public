using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class AttackTransparencyScript : MonoBehaviour
{
    [SerializeField]
    private bool _shouldFadeIn = true;
    [SerializeField]
    private float _fadeInDuration = 0.1f;
    [SerializeField]
    private float _fadeOutDuration = 0.5f;

    private SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        if (_shouldFadeIn)
        {
            StartCoroutine(FadeInCoroutine());
        }
    }

    private IEnumerator FadeInCoroutine()
    {
        while (true)
        {
            _spriteRenderer.color = new Color(_spriteRenderer.color.r, _spriteRenderer.color.g, _spriteRenderer.color.b, _spriteRenderer.color.a + (1f / _fadeInDuration) * Time.deltaTime);

            if (_spriteRenderer.color.a >= 1f)
            {
                break;
            }

            yield return null;
        }
    }

    // Methods below have to be called from outside

    public IEnumerator FadeOutCoroutine()
    {
        while (true)
        {
            _spriteRenderer.color = new Color(_spriteRenderer.color.r, _spriteRenderer.color.g, _spriteRenderer.color.b, _spriteRenderer.color.a - (1f / _fadeOutDuration) * Time.deltaTime);

            if (_spriteRenderer.color.a <= 0f)
            {
                break;
            }

            yield return null;
        }
    }

    public IEnumerator FadeOutWithDestoryCoroutine()
    {
        while (true)
        {
            _spriteRenderer.color = new Color(_spriteRenderer.color.r, _spriteRenderer.color.g, _spriteRenderer.color.b, _spriteRenderer.color.a - (1f / _fadeOutDuration) * Time.deltaTime);

            if (_spriteRenderer.color.a <= 0f)
            {
                Destroy(gameObject);
                break;
            }

            yield return null;
        }
    }

    public IEnumerator FadeOutWithDeactivateCoroutine()
    {
        while (true)
        {
            _spriteRenderer.color = new Color(_spriteRenderer.color.r, _spriteRenderer.color.g, _spriteRenderer.color.b, _spriteRenderer.color.a - (1f / _fadeOutDuration) * Time.deltaTime);

            if (_spriteRenderer.color.a <= 0f)
            {
                gameObject.SetActive(false);
                break;
            }

            yield return null;
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class PlayerDepthModifierScript : MonoBehaviour
{
    private static PlayerDepthModifierScript _current;
    public static PlayerDepthModifierScript Current => _current;

    [SerializeField]
    private float _depth;
    public float Depth => _depth;

    [SerializeField]
    private List<GameObject> _objectsToMakeTransparent = new();

    [SerializeField]
    private float _fadeDuration = 0.5f;

    private float _transparentAlpha = 0.5f;
    private float _opaqueAlpha = 1f;

    private Dictionary<GameObject, Coroutine> _fadeCoroutines = new();

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.TryGetComponent<PlayerScript>(out _))
        {
            _current = this;

            foreach (var obj in _objectsToMakeTransparent)
            {
                if (_fadeCoroutines.ContainsKey(obj))
                {
                    StopCoroutine(_fadeCoroutines[obj]);
                }

                _fadeCoroutines[obj] = StartCoroutine(FadeSprite(obj, _transparentAlpha));
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.TryGetComponent<PlayerScript>(out _))
        {
            _current = null;

            foreach (var obj in _objectsToMakeTransparent)
            {
                if (_fadeCoroutines.ContainsKey(obj))
                {
                    StopCoroutine(_fadeCoroutines[obj]);
                }

                _fadeCoroutines[obj] = StartCoroutine(FadeSprite(obj, _opaqueAlpha));
            }
        }
    }

    private IEnumerator FadeSprite(GameObject obj, float targetAlpha)
    {
        if (obj.TryGetComponent<SpriteRenderer>(out SpriteRenderer spriteRenderer))
        {
            float startAlpha = spriteRenderer.color.a;
            float timeElapsed = 0f;

            while (timeElapsed < _fadeDuration)
            {
                timeElapsed += Time.deltaTime;
                float newAlpha = Mathf.Lerp(startAlpha, targetAlpha, timeElapsed / _fadeDuration);
                spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, newAlpha);
                yield return null;
            }

            spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, targetAlpha);
        }
    }
}

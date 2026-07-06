using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kit.Reflections
{
    public class MirrorableObjectScript : MonoBehaviour
    {
        private SpriteRenderer _spriteRenderer;
        public SpriteRenderer SpriteRenderer => _spriteRenderer;

        private List<ReflectionScript> _reflectionScripts = new();

        protected virtual void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        public void AddReflectionScript(ReflectionScript reflectionScript)
        {
            if (!_reflectionScripts.Contains(reflectionScript))
            {
                _reflectionScripts.Add(reflectionScript);
            }
        }

        public void RemoveReflectionScript(ReflectionScript reflectionScript)
        {
            _reflectionScripts.Remove(reflectionScript);
        }

        public virtual Sprite GetCurrentSprite()
        {
            return _spriteRenderer.sprite;
        }

        public virtual Color GetCurrentColor()
        {
            return _spriteRenderer.color;
        }

        public void UpdateReflection(Vector2 reflectionOffset, float alpha = 0.5f, Vector2? anchor = null)
        {
            // if (anchor == null)
            // {
            //     anchor = new();
            // }
            //
            // foreach (var reflectionScript in _reflectionScripts)
            // {
            //     if (gameObject.activeInHierarchy == false || SpriteRenderer.enabled == false)
            //     {
            //         reflectionScript.gameObject.SetActive(false);
            //         continue;
            //     }
            //
            //     reflectionScript.gameObject.SetActive(true);
            //
            //     if (reflectionScript.IsVisible == false)
            //     {
            //         continue;
            //     }
            //
            //     reflectionScript.SpriteRenderer.sprite = GetCurrentSprite();
            //
            //     Color reflectionSpriteRendererColor = GetCurrentColor();
            //     reflectionScript.SpriteRenderer.color = new Color(reflectionSpriteRendererColor.r,
            //         reflectionSpriteRendererColor.g,
            //         reflectionSpriteRendererColor.b,
            //         alpha);
            //     reflectionScript.SpriteRenderer.flipX = SpriteRenderer.flipX;
            //
            //     reflectionScript.transform.position = (Vector3)anchor + transform.position + new Vector3(reflectionOffset.x, reflectionOffset.y, -0.5f);
            //     reflectionScript.transform.rotation = transform.rotation;
            //
            //     if (reflectionScript.ReflectionType == ReflectionType.TopDownWater)
            //     {
            //         reflectionScript.transform.localScale = new Vector3(transform.localScale.x,
            //             -transform.localScale.y,
            //             transform.localScale.z);
            //
            //         if (reflectionScript.WaterReflectionEffect != null && reflectionScript.SpriteChanged)
            //         {
            //             reflectionScript.WaterReflectionEffect.UpdateReflectionTexture();
            //         }
            //     }
            //     else
            //     {
            //         reflectionScript.transform.localScale = transform.localScale;
            //     }
            // }
        }
    }
}

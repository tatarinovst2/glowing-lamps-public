using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Kit.Reflections
{
    public enum ReflectionType
    {
        Mirror,
        TopDownWater
    }
    
    public class ReflectionScript : MonoBehaviour
    {
        private SpriteRenderer _spriteRenderer;
        public SpriteRenderer SpriteRenderer => _spriteRenderer;
        
        private WaterReflectionEffect _waterReflectionEffect;
        public WaterReflectionEffect WaterReflectionEffect => _waterReflectionEffect;
        
        private Sprite _previousSprite;
        
        public bool SpriteChanged => _previousSprite != _spriteRenderer.sprite;
        
        [SerializeField]
        private ReflectionType _reflectionType;
        public ReflectionType ReflectionType => _reflectionType;
        
        private bool _isVisible;
        public bool IsVisible => _isVisible;

        private MirrorableObjectScript _mirrorableObjectScript;

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _waterReflectionEffect = GetComponent<WaterReflectionEffect>();
        }

        public void Configure(MirrorableObjectScript mirrorableObjectScript)
        {
            _mirrorableObjectScript = mirrorableObjectScript;
        }

        public void UpdateReflection(Vector2 offset, Vector2 movementOffsetMultiplier, Vector2 scaleModifier,
            GameObject mirror, bool useMirrorAsAnchor = false, float alpha = 0.5f, bool takeZPositionIntoAccount = false)
        {
            if (_mirrorableObjectScript.gameObject.activeInHierarchy == false ||
                _mirrorableObjectScript.SpriteRenderer.enabled == false ||
                (takeZPositionIntoAccount && _mirrorableObjectScript.transform.position.z >= mirror.transform.position.z))
            {
                _spriteRenderer.enabled = false;
                return;
            }

            _spriteRenderer.enabled = true;

            _spriteRenderer.sprite = _mirrorableObjectScript.GetCurrentSprite();

            Color reflectionSpriteRendererColor = _mirrorableObjectScript.GetCurrentColor();
            _spriteRenderer.color = new Color(reflectionSpriteRendererColor.r, reflectionSpriteRendererColor.g,
                reflectionSpriteRendererColor.b, alpha);
            _spriteRenderer.flipX = _mirrorableObjectScript.SpriteRenderer.flipX;

            if (useMirrorAsAnchor == false)
            {
                transform.position =
                    _mirrorableObjectScript.transform.position + new Vector3(offset.x, offset.y, -0.5f); // The mirrored object + offset
                Vector2 distanceToMirror = _mirrorableObjectScript.transform.position - mirror.transform.position;
                transform.position += new Vector3(
                    distanceToMirror.x *
                    movementOffsetMultiplier
                        .x, // Movement offset 1 means the reflection moves exactly like the original object
                    distanceToMirror.y * movementOffsetMultiplier.y, 0f) - (Vector3)distanceToMirror;
            }
            else
            {
                transform.position = mirror.transform.position + new Vector3(offset.x, offset.y, -0.5f);
                Vector2 distanceToMirror = _mirrorableObjectScript.transform.position - mirror.transform.position;
                transform.position += new Vector3(
                    distanceToMirror.x * movementOffsetMultiplier.x,
                    distanceToMirror.y * movementOffsetMultiplier.y, 0f);
            }

            transform.rotation = _mirrorableObjectScript.transform.rotation;

            if (ReflectionType == ReflectionType.TopDownWater)
            {
                transform.localScale = new Vector3(_mirrorableObjectScript.transform.localScale.x,
                    -_mirrorableObjectScript.transform.localScale.y,
                    _mirrorableObjectScript.transform.localScale.z);

                if (WaterReflectionEffect != null && SpriteChanged && _isVisible)
                {
                    WaterReflectionEffect.UpdateReflectionTexture();
                }

                UpdatePreviousSprite();
            }
            else
            {
                transform.localScale = new Vector3(_mirrorableObjectScript.transform.lossyScale.x * mirror.transform.lossyScale.x,
                    _mirrorableObjectScript.transform.lossyScale.y * mirror.transform.lossyScale.y,
                    _mirrorableObjectScript.transform.lossyScale.z * mirror.transform.lossyScale.z);
            }

            transform.localScale = new Vector3(
                transform.localScale.x * scaleModifier.x,
                transform.localScale.y * scaleModifier.y,
                transform.localScale.z
            );
        }

        private void OnBecameInvisible()
        {
            _isVisible = false;
        }

        private void OnBecameVisible()
        {
            _isVisible = true;
        }

        public void UpdatePreviousSprite()
        {
            _previousSprite = _spriteRenderer.sprite;
        }
    }
}

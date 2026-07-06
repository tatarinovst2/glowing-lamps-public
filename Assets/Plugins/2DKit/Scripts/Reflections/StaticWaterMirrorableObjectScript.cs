using System;
using UnityEngine;

namespace Kit.Reflections
{
    public class StaticWaterMirrorableObjectScript : MirrorableObjectScript
    {
        [SerializeField]
        private Vector2 _reflectionOffset = new();
        [SerializeField]
        private float _alpha = 0.5f;
        [SerializeField]
        private int _reflectionOrderInLayer = -12;
        
        [SerializeField]
        private Sprite _alternateSprite;
        [SerializeField]
        private Color _alternateColor = Color.white;
        
        private GameObject _mirroredObjectPrefab;

        protected override void Awake()
        {
            base.Awake();
            
            _mirroredObjectPrefab = Resources.Load<GameObject>("Reflections/Water Reflection");
            _mirroredObjectPrefab.GetComponent<SpriteRenderer>().maskInteraction = SpriteMaskInteraction.None;
        }

        public override Sprite GetCurrentSprite()
        {
            if (_alternateSprite != null)
            {
                return _alternateSprite;
            }
            
            return base.GetCurrentSprite();
        }
        
        public override Color GetCurrentColor()
        {
            if (_alternateSprite != null)
            {
                return _alternateColor;
            }
            
            return base.GetCurrentColor();
        }

        private void Start()
        {
            GameObject reflectionObject = Instantiate<GameObject>(_mirroredObjectPrefab);
            reflectionObject.name = $"Static Water Reflection of {gameObject.name}";
            
            ReflectionScript reflectionScript = reflectionObject.GetComponent<ReflectionScript>();

            Transform mirrorableObjectTransform = transform;
            Transform reflectionTransform = reflectionScript.transform;

            reflectionTransform.position = mirrorableObjectTransform.position +
                                           new Vector3(_reflectionOffset.x, _reflectionOffset.y, -0.5f);
            reflectionTransform.rotation = mirrorableObjectTransform.rotation;
            reflectionTransform.localScale = mirrorableObjectTransform.localScale;

            reflectionScript.GetComponent<SpriteRenderer>().sortingOrder = _reflectionOrderInLayer;
                
            AddReflectionScript(reflectionScript);
            
            reflectionObject.isStatic = true;
        }

        private void LateUpdate()
        {
            UpdateReflection(_reflectionOffset, _alpha);
        }
    }
}
using System.Collections.Generic;
using UnityEngine;

namespace Kit.Reflections
{
    [DefaultExecutionOrder(200)]
    public class TopDownWaterMirrorScript : MonoBehaviour
    {
        [Header("Mirror effect")]
        [SerializeField]
        private Vector2 _reflectionOffset = new();
        
        [SerializeField]
        private float _alpha = 0.5f;
        
        [SerializeField]
        private int _reflectionOrderInLayer = -12;
        
        private GameObject _mirroredObjectPrefab;
        private List<ReflectionScript> _reflectionScripts = new();
        private List<MirrorableObjectScript> _mirrorableObjectScripts = new();

        private void Awake()
        {
            _mirroredObjectPrefab = Resources.Load<GameObject>("Reflections/Water Reflection");
            _mirroredObjectPrefab.GetComponent<SpriteRenderer>().maskInteraction = SpriteMaskInteraction.None;
        }
        
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.gameObject.TryGetComponent<MirrorableObjectScript>(out var mirrorableObjectScript))
            {
                GameObject reflectionObject = Instantiate<GameObject>(_mirroredObjectPrefab);
                reflectionObject.name = $"Water Reflection of {mirrorableObjectScript.gameObject.name}";
                
                ReflectionScript reflectionScript = reflectionObject.GetComponent<ReflectionScript>();

                Transform mirrorableObjectTransform = mirrorableObjectScript.transform;
                Transform reflectionTransform = reflectionScript.transform;

                reflectionTransform.position = mirrorableObjectTransform.position +
                                               new Vector3(_reflectionOffset.x, _reflectionOffset.y, -0.5f);
                reflectionTransform.rotation = mirrorableObjectTransform.rotation;
                reflectionTransform.localScale = mirrorableObjectTransform.localScale;

                reflectionScript.GetComponent<SpriteRenderer>().sortingOrder = _reflectionOrderInLayer;
                
                mirrorableObjectScript.AddReflectionScript(reflectionScript);

                _reflectionScripts.Add(reflectionScript);
                _mirrorableObjectScripts.Add(mirrorableObjectScript);
            }
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.gameObject.TryGetComponent<MirrorableObjectScript>(out var mirrorableObjectScript))
            {
                if (_mirrorableObjectScripts.Contains(mirrorableObjectScript))
                {
                    int reflectionScriptIndex = _mirrorableObjectScripts.IndexOf(mirrorableObjectScript);
                    ReflectionScript reflectionScript = _reflectionScripts[reflectionScriptIndex];
                    
                    mirrorableObjectScript.RemoveReflectionScript(reflectionScript);
                    Destroy(reflectionScript.gameObject);
                    
                    _reflectionScripts.Remove(reflectionScript);
                    _mirrorableObjectScripts.Remove(mirrorableObjectScript);
                }
            }
        }
        
        private void LateUpdate()
        {
            for (int i = 0; i < _reflectionScripts.Count; i++)
            {
                MirrorableObjectScript mirrorableObjectScript = _mirrorableObjectScripts[i];
                mirrorableObjectScript.UpdateReflection(_reflectionOffset, _alpha);
            }
        }
    }
}
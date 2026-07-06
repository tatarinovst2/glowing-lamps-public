using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Kit.Interaction
{
    [RequireComponent(typeof(Collider2D))]
    public class TouchInteractableObjectScript : MonoBehaviour
    {
        public static readonly List<TouchInteractableObjectScript> Active = new();
        
        [SerializeField]
        private bool _isFloating;
        
        [SerializeField]
        private float _maxSpeed = 0.2f;
        [SerializeField]
        private float _jumpFactor = 0.75f;
        
        private float _speed;
        private bool _movesUp = true;
        
        private SpriteRenderer _spriteRenderer;
        
        protected virtual void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }
        
        private void OnEnable()
        {
            Active.Add(this);
        }
    
        private void OnDisable()
        {
            Active.Remove(this);
        }
    
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.gameObject.TryGetComponent(out InteractorScript _))
            {
                Action();
            }
        }
    
        protected virtual void Action()
        {
            // Override this method
        }
        
        protected IEnumerator DeactivateCoroutine(bool shouldDestroy)
        {
            if (_spriteRenderer == null)
            {
                yield break;
            }
            
            while (true)
            {
                _spriteRenderer.color = new Color(_spriteRenderer.color.r, _spriteRenderer.color.g, _spriteRenderer.color.b, _spriteRenderer.color.a - Time.deltaTime);

                if (_spriteRenderer.color.a <= 0f)
                {
                    break;
                }

                yield return null;
            }

            if (shouldDestroy)
            {
                Destroy(gameObject);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }

        private void UpdateFloating()
        {
            if (_isFloating == false)
            {
                return;
            }
            
            if (_speed > _maxSpeed)
            {
                _movesUp = false;
            }
            else if (_speed < -_maxSpeed)
            {
                _movesUp = true;
            }

            if (_movesUp)
            {
                _speed += _jumpFactor * Time.deltaTime;
            }
            else
            {
                _speed -= _jumpFactor * Time.deltaTime;
            }

            transform.localPosition += new Vector3(0, _speed * Time.deltaTime, 0);
        }

        private void Update()
        {
            UpdateFloating();
        }
    }
}

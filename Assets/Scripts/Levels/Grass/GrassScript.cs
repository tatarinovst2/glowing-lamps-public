using UnityEngine;

public enum GrassType
{
    Simplified,
    TwoSidesCollisions
}

public class GrassScript : MonoBehaviour
{
    [SerializeField]
    private GrassType _grassType;
    [Header("Simplified Grass")]
    [SerializeField]
    private Sprite _steppedOnSprite;
    [Header("Two Sides Collisions Grass")]
    [SerializeField]
    private Sprite _leftSteppedOnSprite;
    [SerializeField]
    private Sprite _rightSteppedOnSprite;
    
    private SpriteRenderer _spriteRenderer;
    private Animator _animator;

    [SerializeField]
    private bool _stopAnimator;
    
    private Sprite _originalSprite;

    private Collider2D _collider2D;
    public Collider2D Collider2D => _collider2D;
    
    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
        _collider2D = GetComponent<Collider2D>();
        
        _originalSprite = _spriteRenderer.sprite;
    }
    
    private int _stepperCount;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        _stepperCount += 1;
        
        if (_stepperCount > 1)
        {
            return;
        }
        
        if (_grassType == GrassType.Simplified)
        {
            _spriteRenderer.sprite = _steppedOnSprite;

            if (_animator != null)
            {
                if (_stopAnimator)
                {
                    _animator.enabled = false;
                }
                else
                {
                    _animator.Play("SteppedOn");
                }
            }
        }
        else
        {
            if (other.gameObject.transform.position.x < transform.position.x)
            {
                _spriteRenderer.sprite = _leftSteppedOnSprite;
            }
            else
            {
                _spriteRenderer.sprite = _rightSteppedOnSprite;
            }
            
            if (_animator != null)
            {
                if (_stopAnimator)
                {
                    _animator.enabled = false;
                }
                else if (other.gameObject.transform.position.x < transform.position.x)
                {
                    _animator.Play("SteppedOnLeft");
                }
                else
                {
                    _animator.Play("SteppedOnRight");
                }
            }
        }
    }
    
    private void OnTriggerExit2D(Collider2D other)
    {
        _stepperCount -= 1;
        
        if (_stepperCount > 0)
        {
            return;
        }

        if (_grassType == GrassType.Simplified)
        {
            _spriteRenderer.sprite = _originalSprite;

            if (_animator != null)
            {
                if (_stopAnimator)
                {
                    _animator.enabled = true;
                }
                else
                {
                    _animator.Play("Idle");
                }
            }
        }
        else
        {
            _spriteRenderer.sprite = _originalSprite;
            
            if (_animator != null)
            {
                if (_stopAnimator)
                {
                    _animator.enabled = true;
                }
                else
                {
                    _animator.Play("Idle");
                }
            }
        }
    }
}
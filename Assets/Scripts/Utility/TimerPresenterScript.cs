using UnityEngine;

public class TimerPresenterScript : MonoBehaviour
{
    [SerializeField]
    private Sprite[] _sprites;
    [SerializeField]
    private bool _emptyImageOnZero;

    private float _currentPercentage;

    private SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void SetColor(Color color)
    {
        _spriteRenderer.color = color;
    }

    public void SetPercentage(float percentage)
    {
        _currentPercentage = percentage;
        
        if (_currentPercentage < 0f)
        {
            _currentPercentage = 0f;

            if (_emptyImageOnZero)
            {
                _spriteRenderer.sprite = null;
                return;
            }
        }
        else if (_currentPercentage > 1f)
        {
            _currentPercentage = 1f;
        }
        
        int index = Mathf.FloorToInt(_currentPercentage * (_sprites.Length - 1));
        
        _spriteRenderer.sprite = _sprites[index];
    }
}

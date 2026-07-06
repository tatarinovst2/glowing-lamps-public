using System.Collections.Generic;
using UnityEngine;

public class ThrowDotsScript : MonoBehaviour
{
    private static ThrowDotsScript _instance;
    public static ThrowDotsScript Instance => _instance;

    [SerializeField]
    private List<GameObject> _throwDots = new();
    public List<GameObject> ThrowDots => _throwDots;

    private float _timeStep = 0.1f;
    private bool _wasSetThisFrame;

    private int _dotsToShow;

    private void UpdateDotsActivity()
    {
        for (int i = 0; i < _throwDots.Count; i++)
        {
            if (i < _dotsToShow)
            {
                _throwDots[i].SetActive(true);
            }
            else
            {
                _throwDots[i].SetActive(false);
            }
        }
    }

    private void OnDisable()
    {
        for (int i = 0; i < _throwDots.Count; i++)
        {
            _throwDots[i].SetActive(false);
        }
    }

    private void Awake()
    {
        _instance = this;
        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }

    public void SetParabola(Vector2 originPosition, Vector2 direction, float speed, float timeToIgnoreStairsCollision = 1f)
    {
        _wasSetThisFrame = true;

        // Set positions

        Vector2 calculatedPosition;

        for (int i = 0; i < _throwDots.Count; i++)
        {
            calculatedPosition = originPosition + (direction * (speed * i * _timeStep));

            calculatedPosition.y += Physics2D.gravity.y * (((i * _timeStep) * (i * _timeStep)) / 2f);
            _throwDots[i].transform.position = calculatedPosition;
        }

        // Set which to show

        for (int i = 0; i < _throwDots.Count - 1; i++)
        {
            int layerMask = LayerMask.GetMask("Ground", "Walls");

            if (i > 0)
            {
                if (_throwDots[i - 1].transform.position.y > _throwDots[i].transform.position.y &&
                    _timeStep * i * speed > timeToIgnoreStairsCollision)
                {
                    layerMask = LayerMask.GetMask("Ground", "Walls", "Stairs", "GroundOnlyForObjects");
                }
            }

            RaycastHit2D raycastHit = Physics2D.Linecast(_throwDots[i].transform.position, _throwDots[i + 1].transform.position, layerMask);
            
            if (raycastHit)
            {
                _dotsToShow = i + 2;
                _throwDots[i + 1].transform.position = raycastHit.point;
                UpdateDotsActivity();
                return;
            }
        }

        //

        _dotsToShow = _throwDots.Count;

        UpdateDotsActivity();
    }

    private void Update()
    {
        if (_wasSetThisFrame == false)
        {
            gameObject.SetActive(false);
        }
        else
        {
            gameObject.SetActive(true);
            _wasSetThisFrame = false;
        }
    }
}

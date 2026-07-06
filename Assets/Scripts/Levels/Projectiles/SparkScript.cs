using UnityEngine;

public class SparkScript : MonoBehaviour
{
    [SerializeField]
    private float _timeToLive = 1f;

    private float _timeLeft;

    private void Start()
    {
        _timeLeft = _timeToLive;
    }

    private void OnTriggerEnter2D(Collider2D collision) // Keep commented out. Collides with Global Light Volume otherwise
    {
        // Destroy(gameObject);
    }

    private void Update()
    {
        _timeLeft -= Time.deltaTime;
        
        if (_timeLeft <= 0f)
        {
            Destroy(gameObject);
        }
    }
}

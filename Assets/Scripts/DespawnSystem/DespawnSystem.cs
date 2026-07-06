using UnityEngine;

public class DespawnSystem : MonoBehaviour
{
    private static DespawnSystem _instance;
    public static DespawnSystem Instance => _instance;

    [SerializeField]
    private Vector2 _defaultDespawnPosition = new Vector2(-200f, -200f);
    public Vector2 DefaultDespawnPosition => _defaultDespawnPosition;

    private void Awake()
    {
        if (_instance != null)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }
}

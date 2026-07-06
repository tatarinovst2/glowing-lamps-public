using UnityEngine;

public class PlaceableScript : MonoBehaviour
{
    [SerializeField]
    private float _halfHeight;
    public float HalfHeight => _halfHeight;
    [SerializeField]
    private float _halfWidth;
    public float HalfWidth => _halfWidth;
}

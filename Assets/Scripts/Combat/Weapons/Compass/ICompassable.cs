using UnityEngine;

public interface ICompassable
{
    public GameObject gameObject { get; }
    public bool enabled { get; }
    public Transform transform { get; }

    public SpriteRenderer SpriteRenderer { get; }
}

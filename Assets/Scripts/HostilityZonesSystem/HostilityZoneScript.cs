using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class HostilityZoneScript : MonoBehaviour
{
    public delegate void OnHumanoidEnterZone(HumanoidScript humanoidScript);
    public delegate void OnHumanoidExitZone(HumanoidScript humanoidScript);

    public event OnHumanoidEnterZone OnHumanoidEnterZoneEvent;
    public event OnHumanoidExitZone OnHumanoidExitZoneEvent;

    private BoxCollider2D _boxCollider2D;

    private void Awake()
    {
        _boxCollider2D = GetComponent<BoxCollider2D>();

        if (_boxCollider2D == null)
        {
            Debug.LogError("BoxCollider2D component is missing on the HostilityZoneScript: " + gameObject.name);
        }

        if (_boxCollider2D.isTrigger == false)
        {
            Debug.LogError("BoxCollider2D is not set as trigger on the HostilityZoneScript: " + gameObject.name);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent<HumanoidScript>(out var humanoidScript))
        {
            OnHumanoidEnterZoneEvent?.Invoke(humanoidScript);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent<HumanoidScript>(out var humanoidScript))
        {
            OnHumanoidExitZoneEvent?.Invoke(humanoidScript);
        }
    }

    public bool IsPositionInZone(Vector2 position)
    {
        return _boxCollider2D.OverlapPoint(position);
    }
}

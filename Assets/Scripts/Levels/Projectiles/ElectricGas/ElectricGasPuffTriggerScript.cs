using UnityEngine;

public class ElectricGasPuffTriggerScript : MonoBehaviour
{
    [SerializeField]
    private float _timeForBeingTriggered = 0.5f;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (_timeForBeingTriggered <= 0f)
        {
            return;
        }

        if (collision.gameObject.TryGetComponent<HumanoidScript>(out var humanoidScript))
        {
            if (humanoidScript.State is not State.Dead and not State.Inactive and not State.Unconscious)
            {
                humanoidScript.GetHit(999f, null); // TODO: Think about what to do about attacker
            }
        }
    }

    private void Update()
    {
        if (_timeForBeingTriggered > 0f)
        {
            _timeForBeingTriggered -= Time.deltaTime;
        }
    }
}

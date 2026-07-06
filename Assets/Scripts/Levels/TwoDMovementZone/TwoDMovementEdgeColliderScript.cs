using System;
using UnityEngine;

public class TwoDMovementEdgeColliderScript : MonoBehaviour
{
    public delegate void OnEdgeColliderEnterDelegate(TwoDMovementEdgeColliderScript edgeColliderScript, HumanoidScript humanoidScript);
    public event OnEdgeColliderEnterDelegate OnEdgeColliderContactEvent;

    private void OnCollisionEnter2D(Collision2D other)
    {
        HumanoidScript humanoidScript = other.gameObject.GetComponent<HumanoidScript>();

        if (humanoidScript != null)
        {
            OnEdgeColliderContactEvent?.Invoke(this, humanoidScript);
        }
    }

    private void OnCollisionStay2D(Collision2D other)
    {
        HumanoidScript humanoidScript = other.gameObject.GetComponent<HumanoidScript>();

        if (humanoidScript != null)
        {
            OnEdgeColliderContactEvent?.Invoke(this, humanoidScript);
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SmokePuffTriggerScript : MonoBehaviour
{
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent<HumanoidScript>(out var humanoidScript))
        {
            humanoidScript.SetIsSmoked(true);
        }
    }
}

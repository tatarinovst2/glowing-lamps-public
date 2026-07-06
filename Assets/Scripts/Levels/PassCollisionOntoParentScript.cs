using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PassCollisionOntoParentScript : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (transform.parent.gameObject.TryGetComponent<ObjectAdderScript>(out ObjectAdderScript objectScript))
        {
            // objectScript.OnCollisionEnter2D(collision);
        }
    }
}

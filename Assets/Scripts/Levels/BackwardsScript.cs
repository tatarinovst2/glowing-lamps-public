using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackwardsScript : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    public bool shouldBeSeen;

    // Start is called before the first frame update
    private void Start()
    {
        spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    private void Update()
    {
        if (shouldBeSeen)
        {
            Color color = spriteRenderer.color;
            color.a = 0.4f;
            spriteRenderer.color = color;
        }
        else
        {
            Color color = spriteRenderer.color;
            color.a = 0f;
            spriteRenderer.color = color;
        }
    }
}

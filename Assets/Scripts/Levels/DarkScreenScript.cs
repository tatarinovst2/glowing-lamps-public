using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DarkScreenScript : MonoBehaviour
{
    [System.NonSerialized] public float opacity = 0f;
    [System.NonSerialized] public float timeToFadeOut = 1f;
    private Image image;

    private void Start()
    {
        image = GetComponent<Image>();
    }

    private void Update()
    {
        opacity -= (Time.deltaTime / timeToFadeOut);

        if (opacity <= 0f)
        {
            opacity = 0f;
            gameObject.SetActive(false);
        }
        else
        {
            gameObject.SetActive(true);
            image.color = new Color(1f, 1f, 1f, opacity);
        }
    }

    public void StartDarkScreen(float duration)
    {
        gameObject.SetActive(true);
        timeToFadeOut = duration;
        opacity = 1f;
    }
}

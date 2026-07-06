using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SoundType
{
    Line,
    Sound
}

public class SoundScript : MonoBehaviour
{
    public SoundType soundType = SoundType.Sound;

    [System.NonSerialized]
    public GameObject soundIcon;

    public AudioSource audioSource;
    [System.NonSerialized]
    public AudioClip audioClip;
    [System.NonSerialized]
    public HumanoidScript humanoidScript = null;
    [System.NonSerialized]
    public float timeLeftToPlay = 3f;

    private bool isPaused = false;

    public bool isDestroyed = false;

    private void Start()
    {
        audioSource.PlayOneShot(audioClip);
    }

    public void UpdateSoundIcon(Vector2 positionOfTarget, Vector2 positionOfCamera, Camera thisCamera)
    {
        if (soundIcon == null)
        {
            soundIcon = Instantiate(Resources.Load<GameObject>("PostScreens/SoundIcon")) as GameObject;
            soundIcon.SetActive(false);
            soundIcon.transform.position = new Vector2(0f, 0f);
        }

        soundIcon.GetComponent<SoundIconScript>().UpdateIcon(positionOfTarget, positionOfCamera, thisCamera);
    }

    public void SelfDestroy()
    {
        Destroy(soundIcon);
        Destroy(gameObject);
    }

    public void Pause()
    {
        if (isPaused == false)
        {
            isPaused = true;
            audioSource.Pause();
        }
    }

    public void UnPause()
    {
        if (isPaused)
        {
            isPaused = false;
            audioSource.UnPause();
        }
    }

    private void Update()
    {
        if (humanoidScript != null)
        {
            transform.position = humanoidScript.Position();
        }

        timeLeftToPlay -= Time.deltaTime;
    }
}

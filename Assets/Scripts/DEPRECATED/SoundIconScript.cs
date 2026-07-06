using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundIconScript : MonoBehaviour
{
    private Animator animator;

    public void UpdateIcon(Vector2 positionOfTarget, Vector2 positionOfCamera, Camera thisCamera)
    {
        if (animator == null)
        {
            animator = gameObject.GetComponent<Animator>();
        }

        gameObject.SetActive(true);

        float minXCamera = positionOfCamera.x - (thisCamera.orthographicSize * thisCamera.aspect);
        float maxXCamera = positionOfCamera.x + (thisCamera.orthographicSize * thisCamera.aspect);
        float minYCamera = positionOfCamera.y - thisCamera.orthographicSize;
        float maxYCamera = positionOfCamera.y + thisCamera.orthographicSize;

        if (positionOfTarget.x < minXCamera)
        {
            if ((positionOfTarget.y < maxYCamera) && (positionOfTarget.y > minYCamera))
            {
                gameObject.transform.eulerAngles = new Vector3(0, 0, 0);
                gameObject.transform.position = new Vector2(minXCamera + 0.5f, positionOfTarget.y);
                animator.Play("SoundIcon_General");
            }
            else if (positionOfTarget.y < minYCamera)
            {
                gameObject.transform.eulerAngles = new Vector3(0, 0, 0);
                gameObject.transform.position = new Vector2(minXCamera + 0.5f, minYCamera + 0.5f);
                animator.Play("SoundIcon_Corner");
            }
            else
            {
                gameObject.transform.eulerAngles = new Vector3(0, 0, -90);
                gameObject.transform.position = new Vector2(minXCamera + 0.5f, maxYCamera - 0.5f);
                animator.Play("SoundIcon_Corner");
            }
        }
        else if (positionOfTarget.x > maxXCamera)
        {
            if ((positionOfTarget.y < maxYCamera) && (positionOfTarget.y > minYCamera))
            {
                gameObject.transform.eulerAngles = new Vector3(0, 0, 180);
                gameObject.transform.position = new Vector2(maxXCamera - 0.5f, positionOfTarget.y);
                animator.Play("SoundIcon_General");
            }
            else if (positionOfTarget.y < minYCamera)
            {
                gameObject.transform.eulerAngles = new Vector3(0, 0, 90);
                gameObject.transform.position = new Vector2(maxXCamera - 0.5f, minYCamera + 0.5f);
                animator.Play("SoundIcon_Corner");
            }
            else
            {
                gameObject.transform.eulerAngles = new Vector3(0, 0, 180);
                gameObject.transform.position = new Vector2(maxXCamera - 0.5f, maxYCamera - 0.5f);
                animator.Play("SoundIcon_Corner");
            }
        }
        else if (positionOfTarget.y > maxYCamera)
        {
            gameObject.transform.eulerAngles = new Vector3(0, 0, -90);
            gameObject.transform.position = new Vector2(positionOfTarget.x, maxYCamera - 0.5f);
            animator.Play("SoundIcon_General");
        }
        else if (positionOfTarget.y < minYCamera)
        {
            gameObject.transform.eulerAngles = new Vector3(0, 0, 90);
            gameObject.transform.position = new Vector2(positionOfTarget.x, minYCamera + 0.5f);
            animator.Play("SoundIcon_General");
        }
        else
        {
            gameObject.SetActive(false);
            gameObject.transform.position = new Vector2(0, 100);
        }
    }
}

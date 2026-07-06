using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoxColliderScript : MonoBehaviour
{
    [Header("Main variables")]
    

    public GameObject maxYObject;
    public GameObject maxXObject;
    public GameObject minYObject;
    public GameObject minXObject;

    private float maxY;
    private float maxX;
    private float minY;
    private float minX;

    private bool firstStart = true;
    private GameObject thisGameObject;

    private void OuterStart()
    {
        maxY = maxYObject.transform.position.y;
        maxX = maxXObject.transform.position.x;
        minY = minYObject.transform.position.y;
        minX = minXObject.transform.position.x;

        thisGameObject = gameObject;
    }

    public bool IsColliding(Vector2 vector2)
    {
        if (firstStart)
        {
            OuterStart();
            firstStart = false;
        }

        if ((thisGameObject.activeInHierarchy) && (vector2.x < maxX) && (vector2.x > minX) && (vector2.y < maxY) && (vector2.y > minY))
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShelfScript: MonoBehaviour
{
    public GameObject maxY;
    public GameObject minY;
    public GameObject maxX;
    public GameObject minX;

    public bool isInsideArea(Vector2 vector)
    {
        bool result = false;

        if ((vector.y < maxY.transform.position.y) && (vector.y > minY.transform.position.y) && (vector.x > minX.transform.position.x) && (vector.x < maxX.transform.position.x))
        {
            result = true;
        }

        return result;
    }
}

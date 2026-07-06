using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SnowflakeObject
{
    public float xSpeed;
    public float ySpeed;
    public Vector3 position;

    public SnowflakeScript snowflakeScript = null;
    public bool shouldBeActive = false;

    public bool HasSnowflakeScript()
    {
        return ((snowflakeScript is null) == false);
    }
}

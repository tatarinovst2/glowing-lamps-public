using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.Camera;

public class SnowManagerScript : MonoBehaviour
{
    [Header("Main variables")]
    [Space(10f)]

    public float yMax;
    public int xMin;
    public int xMax;
    public float yDestroy;

    public float ySpeed;
    public float xSpeed;
    public float xRandomVelocityShiftMax;
    public float yRandomVelocityShiftMax;
    public float timeInterval;

    [Header("Links")]
    [Space(10f)]

    public GameObject layerObject;
    public List<GameObject> snowObjects;

    [Header("Debug")]
    [Space(10f)]
    private float timer;

    [System.NonSerialized] public bool isEnabled = true;

    private void Start()
    {
        timer = timeInterval;
        StartParticles();
    }

    public int framesToProcess = 4;
    private List<List<SnowflakeObject>> listOfSnowflakeLists = new List<List<SnowflakeObject>>(); //1 list per frame

    private void AddSnowflakeObject(SnowflakeObject snowflakeObject)
    {
        float maxXForThisList = xMin + ((xMax - xMin) * (1f / listOfSnowflakeLists.Count));
        float snowflakePositionX = snowflakeObject.position.x;

        for (int i = 0; i < listOfSnowflakeLists.Count; i++)
        {
            if (snowflakePositionX <= maxXForThisList)
            {
                listOfSnowflakeLists[i].Add(snowflakeObject);
                return;
            }
            else
            {
                maxXForThisList += ((xMax - xMin) * (1f / listOfSnowflakeLists.Count));
            }
        }

        listOfSnowflakeLists[listOfSnowflakeLists.Count - 1].Add(snowflakeObject);
    }

    private void StartParticles()
    {
        for (int i = 0; i < framesToProcess; i++)
        {
            listOfSnowflakeLists.Add(new List<SnowflakeObject>());
            timesSinceLastUpdate.Add(0f);
        }

        for (int i = xMin; i < xMax; i++)
        {
            for (int n = (int)yDestroy; n < yMax; n++)
            {
                float xPosition = i + Random.Range(0f, 0.99f);
                float yPosition = n + Random.Range(0f, 0.99f);

                SnowflakeObject snowflakeObject = new SnowflakeObject();
                snowflakeObject.position = new Vector3(xPosition, yPosition, 0f);
                snowflakeObject.xSpeed = xSpeed + (Random.Range(-xRandomVelocityShiftMax, xRandomVelocityShiftMax));
                snowflakeObject.ySpeed = ySpeed + (Random.Range(-yRandomVelocityShiftMax, yRandomVelocityShiftMax));

                AddSnowflakeObject(snowflakeObject);
            }
        }
    }

    private void SpawnParticles()
    {
        for (int i = xMin; i < xMax; i++)
        {
            float xPosition = i + Random.Range(0f, 0.99f);
            float yPosition = yMax + Random.Range(0f, timeInterval * ySpeed);

            SnowflakeObject snowflakeObject = new SnowflakeObject();
            snowflakeObject.position = new Vector3(xPosition, yPosition, 0f);
            snowflakeObject.xSpeed = xSpeed + (Random.Range(-xRandomVelocityShiftMax, xRandomVelocityShiftMax));
            snowflakeObject.ySpeed = ySpeed + (Random.Range(-yRandomVelocityShiftMax, yRandomVelocityShiftMax));

            AddSnowflakeObject(snowflakeObject);
        }
    }

    private int frame = 0;
    private List<float> timesSinceLastUpdate = new List<float>();

    private void Update()
    {
        Update(listOfSnowflakeLists[frame]);
        timesSinceLastUpdate[frame] = 0f;

        if (frame + 1 == framesToProcess)
        {
            frame = 0;
        }
        else
        {
            frame += 1;
        }

        for (int i = 0; i < timesSinceLastUpdate.Count; i++)
        {
            timesSinceLastUpdate[i] = timesSinceLastUpdate[i] + Time.deltaTime;
        }
    }

    private void Update(List<SnowflakeObject> snowflakeObjects)
    {
        if (isEnabled == false)
        {
            return;
        }

        timer -= Time.deltaTime;

        if (timer < 0f)
        {
            timer = timeInterval;
            SpawnParticles();
        }

        List<SnowflakeObject> newSnowflakeObjects = new List<SnowflakeObject>();

        for (int i = 0; i < snowflakeObjects.Count; i++)
        {
            SnowflakeObject snowflakeObject = snowflakeObjects[i];

            //Updating abstract object's position 
            bool hasSnowflakeScript = snowflakeObject.HasSnowflakeScript();

            if (hasSnowflakeScript == false)
            {
                snowflakeObject.position = new Vector3(snowflakeObject.position.x + snowflakeObject.xSpeed * timesSinceLastUpdate[frame],
                                                                        snowflakeObject.position.y + snowflakeObject.ySpeed * timesSinceLastUpdate[frame], snowflakeObject.position.z);
            }
            else
            {
                snowflakeObject.position = snowflakeObject.snowflakeScript.rigidbody2D.position;
            }

            //Setting if a particular snowflake should be hidden or not
            if (MainScript.Instance.BoxColliderScripts.Count > 0)
            {
                bool isColliding = false;

                for (int j = 0; j < MainScript.Instance.BoxColliderScripts.Count; j++)
                {
                    if (MainScript.Instance.BoxColliderScripts[j].IsColliding(snowflakeObject.position))
                    {
                        isColliding = true;
                    }
                }

                if ((Mathf.Abs(CameraScript.Main.Camera.transform.position.x - snowflakeObject.position.x) < 7f) &&
                            (Mathf.Abs(CameraScript.Main.Camera.transform.position.y - snowflakeObject.position.y) < 4f) &&
                            (isColliding == false))
                {
                    snowflakeObject.shouldBeActive = true;
                }
                else
                {
                    snowflakeObject.shouldBeActive = false;
                }
            }
            else
            {
                if ((Mathf.Abs(CameraScript.Main.Camera.transform.position.x - snowflakeObject.position.x) < 7f) &&
                            (Mathf.Abs(CameraScript.Main.Camera.transform.position.y - snowflakeObject.position.y) < 4f))
                {
                    snowflakeObject.shouldBeActive = true;
                }
                else
                {
                    snowflakeObject.shouldBeActive = false;
                }
            }

            //Updating if a particular snowflake should exist or not
            if (snowflakeObject.position.y < yDestroy)
            {
                if (hasSnowflakeScript)
                {
                    Destroy(snowflakeObject.snowflakeScript.thisGameObject);
                    snowflakeObject.snowflakeScript = null;
                    snowflakeObject.shouldBeActive = false;
                    hasSnowflakeScript = false;
                }
            }
            else
            {
                newSnowflakeObjects.Add(snowflakeObject);
            }

            if (snowflakeObject.shouldBeActive && (hasSnowflakeScript == false))
            {
                GameObject result = Instantiate(snowObjects[Random.Range(0, snowObjects.Count)]) as GameObject;
                SnowflakeScript snowflakeScript = result.GetComponent<SnowflakeScript>();
                snowflakeScript.rigidbody2D = result.GetComponent<Rigidbody2D>();
                snowflakeScript.thisGameObject = result;

                result.transform.position = snowflakeObject.position;
                snowflakeScript.rigidbody2D.velocity = new Vector2(snowflakeObject.xSpeed, snowflakeObject.ySpeed);
                result.transform.SetParent(layerObject.transform);
                snowflakeObject.snowflakeScript = snowflakeScript;
            }
            else if ((snowflakeObject.shouldBeActive == false) && hasSnowflakeScript)
            {
                Destroy(snowflakeObject.snowflakeScript.thisGameObject);
                snowflakeObject.snowflakeScript = null;
            }
        }

        listOfSnowflakeLists[frame] = newSnowflakeObjects;
    }
}

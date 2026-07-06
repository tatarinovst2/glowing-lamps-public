using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.Camera;
using Kit.Interaction;

public static class UsefulFunctions
{
    public static bool IsTheSame(List<int> firstList, List<int> secondList)
    {
        if ((firstList is null) || (secondList is null))
        {
            Debug.Log("error - IsTheSame() - a list is null");
            return false;
        }

        if (firstList.Count != secondList.Count)
        {
            return false;
        }

        for (int i = 0; i < firstList.Count; i++)
        {
            if (firstList[i] != secondList[i])
            {
                return false;
            }
        }

        return true;
    }

    public static List<GameObject> ReturnAllChildren(GameObject parent)
    {
        List<GameObject> list = new List<GameObject>();

        foreach (Transform child in parent.transform)
        {
            list.Add(child.gameObject);
        }

        List<GameObject> otherChildren = new List<GameObject>();

        for (int i = 0; i < list.Count; i++)
        {
            otherChildren.AddRange(ReturnAllChildren(list[i]));
        }

        list.AddRange(otherChildren);

        return list;
    }

    // public static PointScript PointScriptFor(Vector2 position)
    // {
    //     for (int i = PathFinding.Instance.cashedPointScripts.Count - 1; i >= 0; i--)
    //     {
    //         if ((position.x <= PathFinding.Instance.cashedPointScripts[i].maxX) && (position.y <= PathFinding.Instance.cashedPointScripts[i].maxY) && (position.x >= PathFinding.Instance.cashedPointScripts[i].minX) && (position.y >= PathFinding.Instance.cashedPointScripts[i].minY))
    //         {
    //             PointScript cashedPointScript = PathFinding.Instance.cashedPointScripts[i];
    //             MoveObjectUpInCash<PointScript>(PathFinding.Instance.cashedPointScripts, cashedPointScript, i);
    //             return cashedPointScript;
    //         }
    //     }
    //
    //     for (int i = 0; i < PathFinding.Instance.PointScripts.Count; i++)
    //     {
    //         PointScript pointScript = PathFinding.Instance.PointScripts[i];
    //
    //         if ((position.x <= pointScript.maxX) && (position.y <= pointScript.maxY) && (position.x >= pointScript.minX) && (position.y >= pointScript.minY))
    //         {
    //             AddToCash<PointScript>(PathFinding.Instance.cashedPointScripts, pointScript, MainScript.Instance.botScripts.Count);
    //             return pointScript;
    //         }
    //     }
    //
    //     Debug.LogWarning("PointScriptFor() - warning - " + position + " is unreachable");
    //
    //     return null;
    // }

    public static void UpdateCollisionsForProjectile(GameObject gameObject, HumanoidScript initialScript)
    {
        List<HumanoidScript> humanoidScripts = MainScript.Instance.HumanoidScripts; // Active? Will there be any bugs?
        
        for (int i = 0; i < humanoidScripts.Count; i++)
        {
            UpdateCollisionsForProjectile(gameObject, initialScript, humanoidScripts[i]);
        }
    }

    public static void UpdateCollisionsForProjectile(GameObject gameObject, HumanoidScript initialScript, HumanoidScript humanoidScript)
    {
        if ((initialScript.humanoidType == HumanoidType.Bot) && (humanoidScript.humanoidType == HumanoidType.Bot))
        {
            if (GroupSystem.InTheSameGroup((BotScript)initialScript, (BotScript)humanoidScript))
            {
                Physics2D.IgnoreCollision(gameObject.GetComponent<Collider2D>(), humanoidScript.gameObject.GetComponent<Collider2D>());
                return;
            }
        }

        if (humanoidScript == initialScript ||
            humanoidScript.IsInFullCoverOrHideout() ||
            (humanoidScript.Attackable == false && initialScript.humanoidType == HumanoidType.Bot))
        {
            Physics2D.IgnoreCollision(gameObject.GetComponent<Collider2D>(), humanoidScript.gameObject.GetComponent<Collider2D>());
        }
        else if (humanoidScript.IsInHalfCover())
        {
            Physics2D.IgnoreCollision(gameObject.GetComponent<Collider2D>(), humanoidScript.gameObject.GetComponent<Collider2D>(),
                (humanoidScript.IsFlipped != (gameObject.GetComponent<Rigidbody2D>().velocity.x < 0f)));
        }
        else
        {
            Physics2D.IgnoreCollision(gameObject.GetComponent<Collider2D>(), humanoidScript.gameObject.GetComponent<Collider2D>(), false);
        }
    }

    public static TeleporterScript TeleporterScriptFor(Vector2 vector2)
    {
        TeleporterScript result = null;

        float distanceMin = 1000f;
        float maxDistance = 1f;

        foreach (TeleporterScript teleporterScript in MainScript.Instance.TeleporterScripts)
        {
            float distance = Vector2.Distance(teleporterScript.transform.position, vector2);

            if ((distance < distanceMin) && (distance < maxDistance))
            {
                distanceMin = distance;

                result = teleporterScript;
            }
        }

        return result;
    }

    public static DoorScript DoorScriptWithTag(int doorScriptTag)
    {
        for (int i = 0; i < MainScript.Instance.DoorScripts.Count; i++)
        {
            if (MainScript.Instance.DoorScripts[i].DoorTag == doorScriptTag)
            {
                return MainScript.Instance.DoorScripts[i];
            }
        }

        Debug.LogError("There is no door with tag " + doorScriptTag + " - DoorScriptWithTag()");
        return null;
    }

    public static float DistanceBetweenPointAndLineDefinedByTwoPoints(Vector2 position1, Vector2 position2, Vector2 target)
    {
        Vector2 resultPoint = PathFinding.ClosestPositionToLineBetween(position1, position2, target);

        return Vector2.Distance(resultPoint, target);
    }

    public static Vector2 CenterPosition(List<BotScript> botScripts)
    {
        List<Vector2> listOfVectors = new List<Vector2>();

        for (int i = 0; i < botScripts.Count; i++)
        {
            listOfVectors.Add(botScripts[i].Position());
        }

        return CenterPosition(listOfVectors);
    }

    public static Vector2 CenterPosition(List<Vector2> listOfVectors)
    {
        Vector2 resultVector = new Vector2();

        for (int i = 0; i < listOfVectors.Count; i++)
        {
            resultVector += listOfVectors[i];
        }

        resultVector = resultVector / listOfVectors.Count;

        return resultVector;
    }

    public static void SetObjectToCameraBoundary(Vector2 positionOfTarget, GameObject objectToSet, float movedBy, float extraYMoved, Vector2 positionOfCamera, Camera thisCamera)
    {
        float minXCamera = positionOfCamera.x - (thisCamera.orthographicSize * thisCamera.aspect) + movedBy;
        float maxXCamera = positionOfCamera.x + (thisCamera.orthographicSize * thisCamera.aspect) - movedBy;
        float minYCamera = positionOfCamera.y - thisCamera.orthographicSize + movedBy;
        float maxYCamera = positionOfCamera.y + thisCamera.orthographicSize - movedBy;

        Vector2 targetPosition = new Vector2(positionOfTarget.x, positionOfTarget.y + extraYMoved);

        if (targetPosition.x < minXCamera)
        {
            if ((targetPosition.y < maxYCamera) && (positionOfTarget.y > minYCamera))
            {
                objectToSet.transform.position = new Vector2(minXCamera, targetPosition.y);
            }
            else if (targetPosition.y < minYCamera)
            {
                objectToSet.transform.position = new Vector2(minXCamera, minYCamera);
            }
            else
            {
                objectToSet.transform.position = new Vector2(minXCamera, maxYCamera);
            }
        }
        else if (targetPosition.x > maxXCamera)
        {
            if ((targetPosition.y < maxYCamera) && (positionOfTarget.y > minYCamera))
            {
                objectToSet.transform.position = new Vector2(maxXCamera, targetPosition.y);
            }
            else if (targetPosition.y < minYCamera)
            {
                objectToSet.transform.position = new Vector2(maxXCamera, minYCamera);
            }
            else
            {
                objectToSet.transform.position = new Vector2(maxXCamera, maxYCamera);
            }
        }
        else if (targetPosition.y > maxYCamera)
        {
            objectToSet.transform.position = new Vector2(targetPosition.x, maxYCamera);
        }
        else if (targetPosition.y < minYCamera)
        {
            objectToSet.transform.position = new Vector2(targetPosition.x, minYCamera);
        }
        else
        {
            objectToSet.transform.position = new Vector2(targetPosition.x, targetPosition.y);
        }
    }

    public static List<BotScript> BotScriptsInDistanceOnPoints(Vector2 target, float maxDistance)
    {
        List<BotScript> closestBotScripts = new List<BotScript>();

        for (int i = 0; i < BotScript.ActiveBotScripts.Count; i++)
        {
            BotScript botScript = BotScript.ActiveBotScripts[i];

            if (botScript.isReinforcement == false)
            {
                float distance = PathFinding.DistanceOnPointsBetween(botScript.Position(), target);

                if (distance < maxDistance)
                {
                    closestBotScripts.Add(botScript);
                }
            }
        }

        return closestBotScripts;
    }

    public static List<BotScript> BotScriptsInDistance(Vector2 target, float maxDistance)
    {
        List<BotScript> closestBotScripts = new List<BotScript>();

        for (int i = 0; i < BotScript.ActiveBotScripts.Count; i++)
        {
            BotScript botScript = BotScript.ActiveBotScripts[i];

            if (botScript.isReinforcement == false)
            {
                float distance = Vector2.Distance(botScript.Position(), target);

                if (distance < maxDistance)
                {
                    closestBotScripts.Add(botScript);
                }
            }
        }

        return closestBotScripts;
    }

    public static bool IsInCameraRange(GameObject thisGameObject, float xMaxDistance, float yMaxDistance)
    {
        Vector2 thisGameObjectPosition = thisGameObject.transform.position;
        Vector2 mainCameraPosition = CameraScript.Main.Camera.transform.position;

        if ((thisGameObjectPosition.x < mainCameraPosition.x + xMaxDistance) && (thisGameObjectPosition.x > mainCameraPosition.x - xMaxDistance) &&
            (thisGameObjectPosition.y < mainCameraPosition.y + yMaxDistance) && (thisGameObjectPosition.y > mainCameraPosition.y - yMaxDistance))
        {
            return true;
        }

        return false;
    }

    public static BotScript BotScriptWithTag(int botTag)
    {
        for (int i = 0; i < MainScript.Instance.BotScripts.Count; i++)
        {
            if (MainScript.Instance.BotScripts[i].GetComponent<BotScript>().BotTag == botTag)
            {
                return MainScript.Instance.BotScripts[i].GetComponent<BotScript>();
            }
        }

        Debug.LogError("There is no bot with this tag " + botTag + " - BotWithWithTag()");
        return null;
    }

    public static List<BotScript> BotScriptsWithTags(List<int> botTags)
    {
        List<BotScript> botScripts = new List<BotScript>();

        for (int i = 0; i < MainScript.Instance.BotScripts.Count; i++)
        {
            BotScript botScript = MainScript.Instance.BotScripts[i].GetComponent<BotScript>();

            if (botTags.Contains(botScript.BotTag))
            {
                botScripts.Add(botScript);
            }
        }

        return botScripts;
    }

    public static HumanoidScript HumanoidScriptWithTag(int humanoidTag)
    {
        for (int i = 0; i < MainScript.Instance.HumanoidScripts.Count; i++)
        {
            if (MainScript.Instance.HumanoidScripts[i].HumanoidTag == humanoidTag)
            {
                return MainScript.Instance.HumanoidScripts[i];
            }
        }

        Debug.LogError("There is no humanoid with this tag " + humanoidTag + " - HumanoidWithWithTag()");
        return null;
    }

    public static TeleporterScript TeleporterScriptWithTag(int teleporterTag)
    {
        for (int i = 0; i < MainScript.Instance.TeleporterScripts.Count; i++)
        {
            if (MainScript.Instance.TeleporterScripts[i].TeleporterTag == teleporterTag)
            {
                return MainScript.Instance.TeleporterScripts[i];
            }
        }

        Debug.LogError("There is no teleporter with tag " + teleporterTag + " - TeleporterScriptWithTag()");
        return null;
    }

    public static RespawnPointScript RespawnPointScriptWithTag(int respawnPointTag)
    {
        for (int i = 0; i < MainScript.Instance.RespawnPointScripts.Count; i++)
        {
            if (MainScript.Instance.RespawnPointScripts[i].RespawnPointTag == respawnPointTag)
            {
                return MainScript.Instance.RespawnPointScripts[i];
            }
        }

        Debug.LogError("No RespawnPoint with tag " + respawnPointTag + " found!");
        return null;
    }

    public static TriggerKeyInteractableScript TriggerInteractableWithName(string triggerName)
    {
        for (int i = 0; i < MainScript.Instance.TriggerInteractableScripts.Count; i++)
        {
            if (MainScript.Instance.TriggerInteractableScripts[i].TriggerName == triggerName)
            {
                return MainScript.Instance.TriggerInteractableScripts[i];
            }
        }

        Debug.LogError("There is no triggerInteractable with tag + " + triggerName + " - TriggerInteractableWithName()");
        return null;
    }

    public static TriggerStayScript TriggerStayWithName(string triggerName)
    {
        for (int i = 0; i < MainScript.Instance.TriggerStayScripts.Count; i++)
        {
            if (MainScript.Instance.TriggerStayScripts[i].TriggerName == triggerName)
            {
                return MainScript.Instance.TriggerStayScripts[i];
            }
        }

        Debug.LogError("There is no triggerInteractable with tag " + triggerName + " - TriggerInteractableWithName()");
        return null;
    }

    public static ObjectAdderScript ObjectScriptWithTag(int objectTag)
    {
        for (int i = 0; i < MainScript.Instance.ObjectScripts.Count; i++)
        {
            ObjectAdderScript objectAdderScript = MainScript.Instance.ObjectScripts[i].GetComponent<ObjectAdderScript>();

            if (objectAdderScript.ObjectTag == objectTag)
            {
                return objectAdderScript;
            }
        }

        Debug.LogError("There is no object with tag " + objectTag + " - ObjectScriptWithTag()");
        return null;
    }

    public static ObjectAdderScript ObjectScriptWithTag(int objectTag, bool usedForLoading)
    {
        if (usedForLoading == false)
        {
            Debug.Log("error – function meant for loading - ObjectScriptWithTag()");
        }

        for (int i = 0; i < MainScript.Instance.ObjectScripts.Count; i++)
        {
            ObjectAdderScript objectAdderScript = MainScript.Instance.ObjectScripts[i].GetComponent<ObjectAdderScript>();

            if (objectAdderScript.ObjectTag == objectTag)
            {
                return objectAdderScript;
            }
        }

        return null;
    }

    public static LightScript LightScriptWithTag(int lightTag)
    {
        for (int i = 0; i < MainScript.Instance.LightScripts.Count; i++)
        {
            if (MainScript.Instance.LightScripts[i].LightTag == lightTag)
            {
                return MainScript.Instance.LightScripts[i];
            }
        }

        for (int i = 0; i < MainScript.Instance.OtherLightScripts.Count; i++)
        {
            if (MainScript.Instance.OtherLightScripts[i].LightTag == lightTag)
            {
                return MainScript.Instance.OtherLightScripts[i];
            }
        }

        Debug.LogError("There is no light with tag: " + lightTag);
        return null;
    }

    public static Direction ReverseIsFlipped(Direction isFlipped)
    {
        if (isFlipped == Direction.Right)
        {
            return Direction.Left;
        }
        else if (isFlipped == Direction.Left)
        {
            return Direction.Right;
        }

        return Direction.DontCare;
    }

    public static float RandomSign(float number)
    {
        if (Random.Range(0, 2) == 1)
        {
            return -number;
        }

        return number;
    }

    //

    public static Vector2 VectorForAngleAndRadius(float angle, float radius)
    {
        return new Vector2(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius);
    }
}

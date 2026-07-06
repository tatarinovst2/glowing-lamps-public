using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ObjectCounter : MonoBehaviour
{
    void LateUpdate()
    {
        // Find all objects of type GameObject, including inactive ones
        GameObject[] allObjects = GetGameObjectsInScene().ToArray();

        int activeCount = 0;
        int inactiveCount = 0;

        foreach (GameObject obj in allObjects)
        {
            // Check if the object is part of the scene
            if (obj.scene.isLoaded && obj.scene.name != null)
            {
                if (obj.activeInHierarchy)
                {
                    // Object is active in hierarchy
                    activeCount++;
                }
                else
                {
                    // Object is not active in hierarchy
                    inactiveCount++;
                }
            }
        }

        // Log the counts to the Unity console
        Debug.Log("Total objects in scene: " + allObjects.Length);
        Debug.Log("Active objects in scene: " + activeCount);
        Debug.Log("Inactive objects in scene: " + inactiveCount);
    }
    
    private static List<GameObject> GetGameObjectsInScene()
    {
        /*
        List<GameObject> objectsInScene = new List<GameObject>();

        foreach (GameObject go in (GameObject[])Resources.FindObjectsOfTypeAll(typeof(GameObject)))
        {
            if (go.scene.name is not (null or ""))
            {
                objectsInScene.Add(go);
            }
        }

        return objectsInScene;
        */

        List<GameObject> rootObjects = new List<GameObject>();
        Scene scene = SceneManager.GetActiveScene();
        scene.GetRootGameObjects(rootObjects);

        List<GameObject> gameObjects = new List<GameObject>();

        foreach (var rootObject in rootObjects)
        {
            gameObjects.Add(rootObject);
            gameObjects.AddRange(GetChildren(rootObject));
        }

        return gameObjects;
    }

    private static List<GameObject> GetChildren(GameObject gameObject)
    {
        List<GameObject> children = new List<GameObject>();
        
        foreach (Transform child in gameObject.transform){
            if (child is null) continue;
            
            children.Add(child.gameObject);
            
            children.AddRange(GetChildren(child.gameObject));
        }

        return children;
    }
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(RandomizeSpritesScript))]
public class RandomizeSpritesEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        if (GUILayout.Button("RANDOMIZE SPRITES!"))
        {
            RandomizeSpritesScript currentRandomizeSpritesScript = (RandomizeSpritesScript)target;

            RandomizeSprites(currentRandomizeSpritesScript.randomzationObjectTypeName, currentRandomizeSpritesScript.sprites);
        }

        if (GUILayout.Button("RANDOMIZE ROTATION!"))
        {
            RandomizeSpritesScript currentRandomizeSpritesScript = (RandomizeSpritesScript)target;

            RandomizeRotation(currentRandomizeSpritesScript.randomzationObjectTypeName);
        }

        if (GUILayout.Button("RESET ROTATION!"))
        {
            RandomizeSpritesScript currentRandomizeSpritesScript = (RandomizeSpritesScript)target;

            ResetRotation(currentRandomizeSpritesScript.randomzationObjectTypeName);
        }
    }

    void RandomizeSprites(string randomizationObjectTypeName, List<Sprite> sprites)
    {
        foreach (GameObject gameObject in Resources.FindObjectsOfTypeAll(typeof(GameObject)) as GameObject[])
        {
            if (!((gameObject.scene.name == null) || (gameObject.scene.name == "")))
            {
                if (gameObject.TryGetComponent<RandomizeSpritesScript>(out RandomizeSpritesScript randomizeSpritesScript))
                {
                    if (randomizeSpritesScript.randomzationObjectTypeName == randomizationObjectTypeName)
                    {
                        randomizeSpritesScript.GetComponent<SpriteRenderer>().sprite = sprites[Random.Range(0, sprites.Count)];
                    }
                }
            }
        }

        Debug.Log("Sprites randomized for: " + randomizationObjectTypeName);
    }

    void RandomizeRotation(string randomizationObjectTypeName)
    {
        foreach (GameObject gameObject in Resources.FindObjectsOfTypeAll(typeof(GameObject)) as GameObject[])
        {
            if (!((gameObject.scene.name == null) || (gameObject.scene.name == "")))
            {
                if (gameObject.TryGetComponent<RandomizeSpritesScript>(out RandomizeSpritesScript randomizeSpritesScript))
                {
                    if (randomizeSpritesScript.randomzationObjectTypeName == randomizationObjectTypeName)
                    {
                        //randomizeSpritesScript.transform.ro
                    }
                }
            }
        }

        Debug.Log("Rotation randomized for: " + randomizationObjectTypeName);
    }

    void ResetRotation(string randomizationObjectTypeName)
    {
        foreach (GameObject gameObject in Resources.FindObjectsOfTypeAll(typeof(GameObject)) as GameObject[])
        {
            if (!((gameObject.scene.name == null) || (gameObject.scene.name == "")))
            {
                if (gameObject.TryGetComponent<RandomizeSpritesScript>(out RandomizeSpritesScript randomizeSpritesScript))
                {
                    if (randomizeSpritesScript.randomzationObjectTypeName == randomizationObjectTypeName)
                    {
                        //randomizeSpritesScript.GetComponent<SpriteRenderer>().sprite = sprites[Random.Range(0, sprites.Count)];
                    }
                }
            }
        }

        Debug.Log("Rotation reset for: " + randomizationObjectTypeName);
    }
}

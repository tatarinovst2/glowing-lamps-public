using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(PathFinding))]
public class PathFindingEditor : Editor
{
    public override void OnInspectorGUI()
    {
        PathFinding pathFinding = (PathFinding)target;

        GUILayout.Label("Point count: " + pathFinding.PointScripts.Count);

        if (GUILayout.Button("Generate paths"))
        {
            if (pathFinding.MainScript == null)
            {
                pathFinding.MainScript = FindObjectOfType<MainScript>();
            }

            if (pathFinding.MainScript.PathFinding == null)
            {
                pathFinding.MainScript.PathFinding = pathFinding;
            }

            // Clean start

            pathFinding.doorScripts = new List<DoorScript>();
            // pathFinding.teleporterScripts = new List<TeleporterScript>();

            // Set variables

            List<GameObject> objects = pathFinding.MainScript.GetGameObjectsInScene();

            foreach (GameObject thisObject in objects)
            {
                // if (thisObject.TryGetComponent<TeleporterScript>(out var teleporterScript))
                // {
                //     pathFinding.teleporterScripts.Add(teleporterScript);
                // }
                // else 
                if (thisObject.TryGetComponent<DoorScript>(out var doorScript))
                {
                    pathFinding.doorScripts.Add(doorScript);
                }
            }

            // for (int i = 0; i < pathFinding.teleporterScripts.Count; i++)
            // {
            //     pathFinding.teleporterScripts[i].TeleporterTag = 100 + i;
            // }

            // Find points

            pathFinding.FindPointScripts();

            // Generate paths

            pathFinding.GeneratePaths();

            //

            EditorUtility.SetDirty(pathFinding.gameObject);
        }

        if (GUILayout.Button("Check symmetry"))
        {
            // Clean start

            pathFinding.FindPointScripts();

            // Checking

            int asymmetries = 0;

            for (int i = 0; i < pathFinding.PointScripts.Count; i++)
            {
                PointScript pointScript = pathFinding.PointScripts[i];

                if (pointScript.upPoint)
                {
                    if (pointScript.upPoint.downPoint)
                    {
                        if (pointScript.upPoint.downPoint.pointTag != pointScript.pointTag)
                        {
                            Debug.Log("Asymmetry! " + pointScript.gameObject + " UP"); asymmetries += 1;
                        }
                    }
                    else
                    {
                        Debug.Log("Asymmetry! " + pointScript.gameObject + " UP"); asymmetries += 1;
                    }
                }

                if (pointScript.downPoint)
                {
                    if (pointScript.downPoint.upPoint)
                    {
                        if (pointScript.downPoint.upPoint.pointTag != pointScript.pointTag)
                        {
                            Debug.Log("Asymmetry! " + pointScript.gameObject + " DOWN"); asymmetries += 1;
                        }
                    }
                    else
                    {
                        Debug.Log("Asymmetry! " + pointScript.gameObject + " DOWN"); asymmetries += 1;
                    }
                }

                if (pointScript.leftPoint)
                {
                    if (pointScript.leftPoint.rightPoint)
                    {
                        if (pointScript.leftPoint.rightPoint.pointTag != pointScript.pointTag)
                        {
                            Debug.Log("Asymmetry! " + pointScript.gameObject + " LEFT"); asymmetries += 1;
                        }
                    }
                    else
                    {
                        Debug.Log("Asymmetry! " + pointScript.gameObject + " LEFT"); asymmetries += 1;
                    }
                }

                if (pointScript.rightPoint)
                {
                    if (pointScript.rightPoint.leftPoint)
                    {
                        if (pointScript.rightPoint.leftPoint.pointTag != pointScript.pointTag)
                        {
                            Debug.Log("Asymmetry! " + pointScript.gameObject + " RIGHT"); asymmetries += 1;
                        }
                    }
                    else
                    {
                        Debug.Log("Asymmetry! " + pointScript.gameObject + " RIGHT"); asymmetries += 1;
                    }
                }

                if (pointScript.inwardsOrOutwardsPoint)
                {
                    if (pointScript.inwardsOrOutwardsPoint.inwardsOrOutwardsPoint)
                    {
                        if (pointScript.inwardsOrOutwardsPoint.inwardsOrOutwardsPoint.pointTag != pointScript.pointTag)
                        {
                            Debug.Log("Asymmetry! " + pointScript.gameObject + " INWARDSOROUTWARDS"); asymmetries += 1;
                        }
                    }
                    else
                    {
                        Debug.Log("Asymmetry! " + pointScript.gameObject + " INWARDSOROUTWARDS"); asymmetries += 1;
                    }
                }
            }

            Debug.Log("Asymmetries = " + asymmetries);
        }
    }
}

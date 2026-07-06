using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Kit.Items;
using UnityEngine;

namespace Kit.UI.Commands
{
    [System.Serializable]
    internal class SpawnObject
    {
        [SerializeField]
        private string _spawnObjectName;
        public string SpawnObjectName => _spawnObjectName;

        [SerializeField]
        private GameObject _prefab;
        public GameObject Prefab => _prefab;
    }

    [System.Serializable]
    [CreateAssetMenu(menuName = "Kit/Console Commands/Spawn")]
    public class UIConsoleCommandSpawn : UIConsoleCommand
    {
        [SerializeField]
        private List<SpawnObject> _spawnObjects = new();
        [SerializeField]
        private float _radius = 2f;

        public override string GetName()
        {
            return "spawn";
        }

        public override string GetQuickInfo()
        {
            return "spawn [object name] [direction] | [x] [y] (--global)";
        }

        public override string GetHelp()
        {
            StringBuilder stringBuilder = new StringBuilder();

            stringBuilder.AppendLine("A command to spawn game objects in the level. Possible ways to use are: ");
            stringBuilder.AppendLine("spawn [object name]");
            stringBuilder.AppendLine("spawn [object name] [direction]");
            stringBuilder.AppendLine("spawn [object name] [x] [y]");
            stringBuilder.AppendLine("spawn [object name] [x] [y] --global");
            stringBuilder.AppendLine("Use --global to set the position globally in the scene. Otherwise, it will spawn objects relative to the player.");

            stringBuilder.AppendLine("Available objects to spawn: ");

            if (ItemSystem.Instance == null)
            {
                stringBuilder.AppendLine("Error! ItemSystem is null. Add it to the scene!");
                return stringBuilder.ToString();
            }

            foreach (SpawnObject spawnObject in _spawnObjects)
            {
                stringBuilder.Append($"{spawnObject.SpawnObjectName}\t");
            }

            return stringBuilder.ToString();
        }

        public override string Action(string[] parameters)
        {
            string objectName = parameters[0];

            GameObject prefab = GetSpawnObject(objectName);

            if (prefab == null)
            {
                return "Spawn - object not found! Check the list of spawnable objects in the console";
            }

            bool isGlobal = false;

            if (parameters.Contains("--global"))
            {
                isGlobal = true;
                parameters = parameters.Where(p => p != "--global").ToArray();
            }

            Vector2 position = Vector2.right * _radius;

            if (parameters.Length > 1)
            {
                if (parameters.Length == 2)
                {
                    if (parameters[1] == "left")
                    {
                        position = Vector2.left * _radius;
                    }
                    else if (parameters[1] == "right")
                    {
                        position = Vector2.right * _radius;
                    }
                    else if (parameters[1] == "up")
                    {
                        position = Vector2.up * _radius;
                    }
                    else if (parameters[1] == "down")
                    {
                        position = Vector2.down * _radius;
                    }
                    else
                    {
                        return
                            "Spawn - direction incorrect! Directions: left, right, up, down. If you want to spawn object in specific position, use 4 words: spawn <object name> [x] [y]";
                    }
                }
                else if (parameters.Length == 3)
                {
                    position = new Vector2(float.Parse(parameters[1]), float.Parse(parameters[2]));
                }
                else
                {
                    return "Spawn - incorrect number of parameters!";
                }
            }

            if (PlayerConsolableScript.Instance == null)
            {
                return "Spawn - player not found! Please, add PlayerConsolableScript to player";
            }

            Vector2 resultPosition = (Vector2)PlayerConsolableScript.Instance.transform.position + position;

            if (isGlobal)
            {
                resultPosition = position;
            }

            Instantiate(prefab, resultPosition, Quaternion.identity);
            return "Spawn - successful";
        }

        private GameObject GetSpawnObject(string spawnObjectName)
        {
            foreach (SpawnObject spawnObject in _spawnObjects)
            {
                if (String.Equals(spawnObject.SpawnObjectName, spawnObjectName, StringComparison.CurrentCultureIgnoreCase))
                {
                    return spawnObject.Prefab;
                }
            }

            return null;
        }
    }
}

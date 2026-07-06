using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Kit.Configuration
{
    [DefaultExecutionOrder(-145)]
    public class StartConfigurationScript : MonoBehaviour
    {
        private static StartConfigurationScript _instance;
        public static StartConfigurationScript Instance => _instance;

        private List<GameObject> _gameObjects = new();
        protected List<GameObject> GameObjects => _gameObjects;

        protected virtual void Awake()
        {
            _instance = this;
        }

        protected virtual void Start()
        {
            _gameObjects = GetGameObjectsInScene();

            ConfigureConfigurables();
        }

        protected virtual void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }

        public List<GameObject> GetGameObjectsInScene()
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

            foreach (Transform child in gameObject.transform)
            {
                if (child is null) continue;

                children.Add(child.gameObject);

                children.AddRange(GetChildren(child.gameObject));
            }

            return children;
        }

        private void ConfigureConfigurables()
        {
            foreach (GameObject thisObject in _gameObjects)
            {
                if (thisObject.GetComponents<IConfigurable>() is { } configurables)
                {
                    foreach (IConfigurable configurable in configurables)
                    {
                        configurable.Configure();
                    }
                }
            }
        }
    }
}

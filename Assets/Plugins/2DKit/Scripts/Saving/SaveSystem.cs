using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;
using Kit.Camera;

namespace Kit.Saving
{
    [DefaultExecutionOrder(-150)]
    public class SaveSystem : MonoBehaviour
    {
        public static CustomPrefs SavePrefs;

        private static IPreSaveable[] _preSaveables = Array.Empty<IPreSaveable>();
        private static ISaveable[] _saveables = Array.Empty<ISaveable>();

        public delegate void OnSaveCreated(bool shouldLoad);
        public static event OnSaveCreated OnSaveCreatedEvent;

        private void Awake()
        {
            SavePrefs = new CustomPrefs("/DefaultSave.txt");
        }

        private void Start()
        {
            FindPreSaveables();
        }

        private static void FindPreSaveables()
        {
            List<IPreSaveable> preSaveables = new List<IPreSaveable>();

            foreach (var gameObjectInScene in GetGameObjectsInScene())
            {
                IPreSaveable[] gameObjectPreSaveables = gameObjectInScene.GetComponents<IPreSaveable>();

                if (gameObjectPreSaveables != null)
                {
                    preSaveables.AddRange(gameObjectPreSaveables);
                }
            }

            _preSaveables = preSaveables.ToArray();
        }

        private static void FindSaveables()
        {
            List<ISaveable> saveables = new List<ISaveable>();

            foreach (var gameObjectInScene in GetGameObjectsInScene())
            {
                ISaveable[] gameObjectSaveables = gameObjectInScene.GetComponents<ISaveable>();

                if (gameObjectSaveables != null)
                {
                    saveables.AddRange(gameObjectSaveables);
                }
            }

            _saveables = saveables.ToArray();
        }

        private void OnDestroy()
        {
            _saveables = Array.Empty<ISaveable>();
        }

        public static string CreateSaveDataString(bool shouldLoad)
        {
            DateTime date = DateTime.Now;

            return SceneScript.GetSceneName() + "/" + shouldLoad + "/" + date.Year + "/" + date.Month + "/" +
                   date.Day + "/" + date.Hour + "/" + date.Minute;
        }

        public static void SaveDataStringIntoVariables(string saveDataString, out string sceneName, out bool shouldLoad,
            out DateTime date)
        {
            string[] splitString = saveDataString.Split('/');

            sceneName = splitString[0];
            shouldLoad = bool.Parse(splitString[1]);

            int year = int.Parse(splitString[2]);
            int month = int.Parse(splitString[3]);
            int day = int.Parse(splitString[4]);
            int hour = int.Parse(splitString[5]);
            int minute = int.Parse(splitString[6]);

            date = new DateTime(year, month, day, hour, minute, 0);
        }

        public static void DefaultSaveScene(bool shouldLoad)
        {
            Debug.Log("DefaultSaveScene()");

            FindPreSaveables();

            foreach (IPreSaveable preSaveable in _preSaveables)
            {
                try
                {
                    preSaveable.Save();
                }
                catch (Exception e)
                {
                    Debug.LogError("Error while saving " + preSaveable + ": " + e);
                }
            }

            if (_saveables.Length == 0)
            {
                Debug.LogError("No saveables found in scene! " +
                               "Check if you have added ISaveable to your scripts and SaveSystem is in the scene!");
            }

            foreach (ISaveable saveable in _saveables)
            {
                try
                {
                    saveable.Save();
                }
                catch (Exception e)
                {
                    string stackTrace = e.ToString();
                    
                    Debug.LogError("Error while saving " + saveable + ": " + e.Message + "\n" + stackTrace);
                }
            }

            SavePrefs.SetString("SaveData", CreateSaveDataString(shouldLoad));
            SavePrefs.Flush();
            
            OnSaveCreatedEvent?.Invoke(shouldLoad);
        }

        public static bool SaveExists()
        {
            return File.Exists(Application.persistentDataPath + "/DefaultSave.txt");
        }

        public static string GetSaveContext(int i)
        {
            string resultString = "";

            if (File.Exists(Application.persistentDataPath + "/Save" + i + ".txt"))
            {
                if (i == 1)
                {
                    resultString += "AUTOSAVE ";
                }
                else
                {
                    resultString += "SAVE ";
                }

                string[] parameters = File.ReadAllText(Application.persistentDataPath + "/Save" + i + ".txt")
                    .Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries);

                foreach (string parameter in parameters)
                {
                    string[] parameterContent = parameter.Split(new string[] { " : " }, StringSplitOptions.None);

                    if (parameterContent[0] == "SaveData")
                    {
                        SaveDataStringIntoVariables(parameterContent[1], out string sceneName, out _, out var date);
                        resultString += (sceneName + " " + date.Year + "/" + date.Month + "/" + date.Day + " " + date.Hour + ":" +
                                         ToProperView(date.Minute));
                    }
                }
            }
            else
            {
                resultString += " - ";
            }

            return resultString;
        }

        public static bool LoadDefaultSaveScene()
        {
            string filePath = Application.persistentDataPath + "/DefaultSave.txt";

            if (!File.Exists(filePath))
            {
                Debug.Log("No save file found!");
                return false;
            }

            string[] parameters = File.ReadAllText(filePath).Split(new[] { "\n" }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string parameter in parameters)
            {
                string[] parameterContent = parameter.Split(new[] { " : " }, StringSplitOptions.None);

                if (parameterContent[0] == "SaveData")
                {
                    SaveDataStringIntoVariables(parameterContent[1], out var sceneName, out _, out _);
                    SceneManager.LoadScene(sceneName);
                    Debug.Log("Loaded scene: " + sceneName);
                    return true;
                }
            }

            Debug.LogError("Save file is corrupted!");
            return false;
        }

        public static void CreateAutoSave(bool shouldLoad)
        {
            DefaultSaveScene(shouldLoad);

            string savePath = Application.persistentDataPath + "/Save1.txt";
            File.Copy(SavePrefs.fileName, savePath, true);

            string screenshotSavePath = Application.persistentDataPath + "/Save1Screenshot.png";
            
            if (SaveScreenshotCameraScript.Instance == null)
            {
                Debug.LogError("SaveScreenshotCameraScript is not in the scene! Screenshot will not be saved!");
            }
            
            SaveScreenshotCameraScript.Instance.SaveScreenshotAsFile(screenshotSavePath, 0.25f);
        }

        public static void CreateSave(int setSlot)
        {
            DefaultSaveScene(true);

            string savePath = Application.persistentDataPath + "/Save" + setSlot + ".txt";
            File.Copy(SavePrefs.fileName, savePath, true);
            
            string screenshotSavePath = Application.persistentDataPath + "/Save" + setSlot + "Screenshot.png";
            
            if (SaveScreenshotCameraScript.Instance == null)
            {
                Debug.LogError("SaveScreenshotCameraScript is not in the scene! Screenshot will not be saved!");
            }
            
            SaveScreenshotCameraScript.Instance.SaveScreenshotAsFile(screenshotSavePath, 0.25f);
        }

        public static void PushSave(int getSlot)
        {
            string savePath = Application.persistentDataPath + "/Save" + getSlot + ".txt";

            if (File.Exists(savePath))
            {
                File.Copy(savePath, SavePrefs.fileName, true);
            }
            else
            {
                Debug.LogError("Save file not found! Can not push slot " + getSlot + " to default save! Expected path: " + savePath);
            }

            SavePrefs = new CustomPrefs("/DefaultSave.txt");
        }

        public static void UnpackSave()
        {
            foreach (IPreSaveable preSaveable in _preSaveables)
            {
                try
                {
                    preSaveable.Load();
                }
                catch (Exception e)
                {
                    Debug.LogError("Error while preloading " + preSaveable + ": " + e);
                }
            }

            FindSaveables();

            if (_saveables.Length == 0)
            {
                Debug.LogError("No saveables found in scene! " +
                               "Check if you have added ISaveable to your scripts and SaveSystem is in the scene!");
            }

            foreach (ISaveable saveable in _saveables)
            {
                try
                {
                    saveable.Load();
                }
                catch (Exception e)
                {
                    Debug.LogError("Error while loading " + saveable + ": " + e);
                }
            }
        }

        public static void RunNoLoads()
        {
            foreach (IPreSaveable preSaveable in _preSaveables)
            {
                try
                {
                    preSaveable.NoLoad();
                }
                catch (Exception e)
                {
                    Debug.LogError("Error while noloading " + preSaveable + ": " + e);
                }
            }

            FindSaveables();

            if (_saveables.Length == 0)
            {
                Debug.LogError("No saveables found in scene! " +
                               "Check if you have added ISaveable to your scripts and SaveSystem is in the scene!");
            }

            Debug.Log("NoLoad");

            foreach (ISaveable saveable in _saveables)
            {
                try
                {
                    saveable.NoLoad();
                }
                catch (Exception e)
                {
                    Debug.LogError("Error while noloading " + saveable + ": " + e);
                }
            }
        }

        private static List<GameObject> GetGameObjectsInScene()
        {
            List<GameObject> rootObjects = new List<GameObject>();
            SceneManager.GetActiveScene().GetRootGameObjects(rootObjects);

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
        
        private static string ToProperView(int time)
        {
            return ToProperView(time.ToString());
        }

        private static string ToProperView(string time)
        {
            string minute = time;

            if (minute == "0")
            {
                minute = "00";
            }
            else if (minute == "1")
            {
                minute = "01";
            }
            else if (minute == "2")
            {
                minute = "02";
            }
            else if (minute == "3")
            {
                minute = "03";
            }
            else if (minute == "4")
            {
                minute = "04";
            }
            else if (minute == "5")
            {
                minute = "05";
            }
            else if (minute == "6")
            {
                minute = "06";
            }
            else if (minute == "7")
            {
                minute = "07";
            }
            else if (minute == "8")
            {
                minute = "08";
            }
            else if (minute == "9")
            {
                minute = "09";
            }

            return minute;
        }
    }
}

using UnityEngine;

namespace Kit.Saving
{
    // MainScript and StartConfigurationScript must go before this script executes
    [DefaultExecutionOrder(-140)]
    public class LoadingScript : MonoBehaviour
    {
        private static LoadingScript _instance;
        public static LoadingScript Instance => _instance;
        
        public delegate void OnConfigureFirstLaunch();
        public static event OnConfigureFirstLaunch OnConfigureFirstLaunchEvent;
        
        public delegate void OnNoLoading();
        public static event OnNoLoading OnNoLoadingEvent;

        private void Start()
        {
            TryLoad();
        }

        private void TryLoad()
        {
            bool firstLaunch = false;

            if (UnityEngine.PlayerPrefs.GetInt("NotFirstLaunch") == 0)
            {
                firstLaunch = true;
                UnityEngine.PlayerPrefs.SetInt("NotFirstLaunch", 1);
            }

            // Checking if there is a save to load

            bool shouldLoad = false;

            if (SaveSystem.SavePrefs.HasKey("SaveData"))
            {
                string saveData = SaveSystem.SavePrefs.GetString("SaveData");

                if (saveData.Split('/').Length < 2)
                {
                    Debug.LogError("Incorrect saveData format.");
                }
                else if (saveData.Split('/')[1] == "True" && saveData.Split('/')[0] == SceneScript.GetSceneName())
                {
                    shouldLoad = true;
                }
            }

            // Load or don't load

            if (shouldLoad)
            {
                if (SaveSystem.SavePrefs.GetInt("CustomPrefs Version Count") < Kit.Saving.CustomPrefs.VERSION)
                {
                    Debug.LogError("Outdated Kit.Saving! No Loading!");
                    
                    OnConfigureFirstLaunchEvent?.Invoke();
                    OnNoLoadingEvent?.Invoke();

                    SaveSystem.RunNoLoads();
                    SaveSystem.CreateAutoSave(false);
                    return;
                }

                SaveSystem.UnpackSave();
                Debug.Log("Did Load");
            }
            else
            {
                if (firstLaunch)
                {
                    OnConfigureFirstLaunchEvent?.Invoke();
                }

                OnNoLoadingEvent?.Invoke();
                
                SaveSystem.RunNoLoads();
                SaveSystem.CreateAutoSave(false);
                Debug.Log("There was no loading");
            }
        }
    }
    
    // Methods previously used in GlowingLamps:
    // WillNotLoadSave();
    // WeaponsSystem.Instance.NoLoadingOuterBeforeStart();
    //
    // ConfigureFirstLaunch();
}
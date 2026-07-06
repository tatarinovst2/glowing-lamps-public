using UnityEngine;
using UnityEngine.SceneManagement;

namespace Kit.Saving
{
    public class SceneScript : MonoBehaviour
    {
        private static SceneScript _instance;
        public static SceneScript Instance => _instance;

        [SerializeField]
        private bool _useCustomSceneName;
        [SerializeField]
        private string _sceneName;

        public static string GetSceneName()
        {
            if (_instance == null)
            {
                return SceneManager.GetActiveScene().name;
            }

            if (_instance._useCustomSceneName)
            {
                return _instance._sceneName;
            }

            return SceneManager.GetActiveScene().name;
        }

        private void Awake()
        {
            if (_instance != null)
            {
                Debug.LogError("More than one SceneScript in the scene!");
                return;
            }

            _instance = this;
        }

        private void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }
    }
}
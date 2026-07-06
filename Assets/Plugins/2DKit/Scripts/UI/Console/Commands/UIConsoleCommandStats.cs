using System.Text;
using Kit.Saving;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Kit.UI.Commands
{
    [System.Serializable]
    [CreateAssetMenu(menuName = "Kit/Console Commands/Stats")]
    public class UIConsoleCommandStats : UIConsoleCommand
    {
        private GameObject _graphy;
        
        public override string GetName()
        {
            return "stats";
        }

        public override string GetQuickInfo()
        {
            return "stats";
        }

        public override string GetHelp()
        {
            StringBuilder stringBuilder = new StringBuilder();

            stringBuilder.AppendLine("A command to show statistics like FPS, frame time etc.");

            return stringBuilder.ToString();
        }

        public override string Action(string[] parameters)
        {
            GameObject[] rootObjects = SceneManager.GetActiveScene().GetRootGameObjects();
            
            foreach (GameObject rootObject in rootObjects)
            {
                if (rootObject.name == "[Graphy]")
                {
                    _graphy = rootObject;
                    break;
                }
            }

            if (_graphy == null)
            {
                return "Stats - failed - Graphy not found! It must be added to the scene as a root object.";
            }

            _graphy.SetActive(!_graphy.activeSelf);

            return "Stats - successful";
        }
    }
}
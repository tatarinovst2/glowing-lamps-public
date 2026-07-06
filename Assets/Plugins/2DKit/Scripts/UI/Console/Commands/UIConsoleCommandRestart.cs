using System.Text;
using Kit.Saving;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Kit.UI.Commands
{
    [System.Serializable]
    [CreateAssetMenu(menuName = "Kit/Console Commands/Restart")]
    public class UIConsoleCommandRestart : UIConsoleCommand
    {
        public override string GetName()
        {
            return "restart";
        }

        public override string GetQuickInfo()
        {
            return "restart";
        }

        public override string GetHelp()
        {
            StringBuilder stringBuilder = new StringBuilder();

            stringBuilder.AppendLine("A command to restart. Will load the current save or the start of the scene.");

            return stringBuilder.ToString();
        }

        public override string Action(string[] parameters)
        {
            SceneManager.LoadScene(SceneScript.GetSceneName());
            return "Restart - successful";
        }
    }
}

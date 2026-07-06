using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Kit.Saving;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Kit.UI.Commands
{
    [System.Serializable]
    [CreateAssetMenu(menuName = "Kit/Console Commands/LoadSave")]
    public class UIConsoleCommandLoadSave : UIConsoleCommand
    {
        public override string GetName()
        {
            return "loadsave";
        }

        public override string GetQuickInfo()
        {
            return "loadSave [save slot]";
        }

        public override string GetHelp()
        {
            StringBuilder stringBuilder = new StringBuilder();

            stringBuilder.AppendLine("A command to load a save in a particular save slot. Possible ways to use are: ");
            stringBuilder.AppendLine("loadSave [save slot]");

            stringBuilder.AppendLine("Available save slots: ");

            for (int i = 1; i < 9; i++)
            {
                stringBuilder.AppendLine(SaveSystem.GetSaveContext(i));
            }

            return stringBuilder.ToString();
        }

        public override string Action(string[] parameters)
        {
            if (parameters.Length != 1)
            {
                return "Load save - error - Not enough or too many parameters!";
            }

            int slot;

            try
            {
                slot = int.Parse(parameters[0]);
            }
            catch (Exception e)
            {
                return "LoadSave - error - Slot must be a number!";
            }

            if (File.Exists(Application.persistentDataPath + "/Save" + (slot) + ".txt"))
            {
                string[] saveParameters = File.ReadAllText(Application.persistentDataPath + "/Save" + (slot) + ".txt")
                    .Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries);

                foreach (string saveParameter in saveParameters)
                {
                    string[] parameterContent = saveParameter.Split(new string[] { " : " }, StringSplitOptions.None);

                    if (parameterContent[0] == "SaveData")
                    {
                        SaveSystem.SaveDataStringIntoVariables(parameterContent[1], out var sceneName, out _,
                            out _);

                        SaveSystem.PushSave(slot);
                        SceneManager.LoadScene(sceneName);
                    }
                }
            }
            else
            {
                return "LoadSave - error - Slot does not exist!";
            }
            
            return "LoadSave - success - Save will load!";
        }
    }
}

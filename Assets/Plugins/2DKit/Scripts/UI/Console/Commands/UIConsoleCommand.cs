using UnityEngine;

namespace Kit.UI.Commands
{
    [System.Serializable]
    public abstract class UIConsoleCommand : ScriptableObject
    {
        public abstract string GetName();
        public abstract string GetQuickInfo();
        public abstract string GetHelp();
        public abstract string Action(string[] parameters);
    }
}

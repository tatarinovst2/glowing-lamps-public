using System.Collections.Generic;
using UnityEngine;

namespace Kit.UI
{
    [CreateAssetMenu(fileName = "ConsoleHistory", menuName = "Kit/ConsoleHistory")]
    public class ConsoleHistory : ScriptableObject
    {
        [SerializeField]
        private int _maxHistory = 50;

        private List<string> _history = new();
        public List<string> History => _history;

        public void Add(string command)
        {
            if (_history.Count > 0 && _history[^1] == command)
            {
                return;
            }
            
            if (_history.Count >= _maxHistory)
            {
                _history.RemoveAt(0);
            }

            _history.Add(command);
        }

        public void Clear()
        {
            _history.Clear();
        }

        public string GetFromLast(int index)
        {
            if (index < 0 || index >= _history.Count)
            {
                return "";
            }

            return _history[_history.Count - 1 - index];
        }
    }
}
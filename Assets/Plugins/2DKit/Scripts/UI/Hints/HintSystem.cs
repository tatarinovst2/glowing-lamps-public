using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kit.UI
{
    public class HintSystem : MonoBehaviour
    {
        private static HintSystem _instance;
        public static HintSystem Instance => _instance;

        [SerializeField]
        private List<Hint> _hints = new();

        protected void Awake()
        {
            _instance = this;
        }

        public Hint GetHintWithName(string hintName)
        {
            foreach (Hint hint in _hints)
            {
                if (hint.HintName.Equals(hintName, StringComparison.OrdinalIgnoreCase))
                {
                    return hint;
                }
            }

            Debug.LogError($"Hint with name {hintName} not found");
            return null;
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

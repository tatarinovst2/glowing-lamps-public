using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kit.UI.Commands
{
    public class ConsoleTeleportDataScript : MonoBehaviour
    {
        private static ConsoleTeleportDataScript _instance = null;
        public static ConsoleTeleportDataScript Instance => _instance;

        [SerializeField]
        private List<TeleportPoint> _teleportPoints = new();
        public List<TeleportPoint> TeleportPoints => _teleportPoints;

        private void Awake()
        {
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
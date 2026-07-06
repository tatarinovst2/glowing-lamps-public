using System.Collections.Generic;
using UnityEngine;

namespace Kit.UI
{
    public class PlayerConsolableScript : MonoBehaviour
    {
        private static PlayerConsolableScript _instance;
        public static PlayerConsolableScript Instance => _instance;
        
        private void Awake()
        {
            _instance = this;
        }
        
        private void OnDestroy()
        {
            _instance = null;
        }
    }
}
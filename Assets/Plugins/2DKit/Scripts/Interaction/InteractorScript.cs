using System.Collections.Generic;
using UnityEngine;

namespace Kit.Interaction
{
    public class InteractorScript : MonoBehaviour
    {
        private static InteractorScript _instance;
        public static InteractorScript Instance => _instance;

        [SerializeField]
        private GameObject _mainObject;
        public GameObject MainObject => _mainObject;

        private void Start()
        {
            if (InteractionSystem.Instance is null)
            {
                Debug.LogError("InteractorScript: InteractionSystem not found!");
            }
        }

        private void OnEnable()
        {
            if (_instance is null)
            {
                _instance = this;
            }
            else
            {
                Debug.LogWarning("InteractorScript: Multiple instances detected!");
            }
        }

        private void OnDisable()
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }
    }
}

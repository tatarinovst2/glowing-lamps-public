using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kit.Saving.PersistantVariables
{
    [CreateAssetMenu(menuName = "Kit/Saving/Common Variables")]
    public class CommonVariables : ScriptableObject
    {
        [SerializeField]
        private List<PersistantVariable> _variables = new();
        public List<PersistantVariable> Variables => _variables;
    }
}

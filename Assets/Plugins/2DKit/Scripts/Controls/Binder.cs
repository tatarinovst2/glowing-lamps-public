using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Kit.Controls
{
    [CreateAssetMenu(menuName = "Kit/Controls/Binder")]
    public class Binder : ScriptableObject
    {
        [SerializeField]
        private string _bindName;
        public string BindName => _bindName;

        [SerializeField]
        private ControlsType _controlsType = ControlsType.InGame;
        public ControlsType ControlsType => _controlsType;
    }
}

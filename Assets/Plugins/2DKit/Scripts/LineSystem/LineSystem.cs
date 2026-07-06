using System.Collections.Generic;
using UnityEngine;

namespace Kit.Lines
{
    public class LineSystem : MonoBehaviour
    {
        private static LineSystem _instance;
        public static LineSystem Instance => _instance;

        [SerializeField]
        private List<TextPresenterEffect> _linePresenterEffects;
        public List<TextPresenterEffect> LinePresenterEffects => _linePresenterEffects;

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

using UnityEngine;

namespace Kit.UI
{
    public abstract class UIModeScript : MonoBehaviour
    {
        [SerializeField]
        private bool _isCachable = true;
        public bool IsCachable => _isCachable;

        [SerializeField]
        private bool _superMode;
        public bool SuperMode => _superMode;

        [SerializeField]
        private float _timeScale = 1f;
        public float TimeScale => _timeScale;

        [SerializeField]
        private bool _freezeInGameControls = true;
        public bool FreezeInGameControls => _freezeInGameControls;

        [SerializeField]
        private string _modeName;
        public string ModeName => _modeName;
        
        [SerializeField]
        private bool _useDefaultBlur;
        public bool UseDefaultBlur => _useDefaultBlur;

        public abstract void OnActivate();

        public abstract void OnDeactivate();

        public abstract void OnCache();

        public abstract void OnUseCached();
    }
}
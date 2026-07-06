using UnityEngine;

namespace Kit.UI
{
    public class UIGameOverModeScript : UIModeScript
    {
        [SerializeField]
        private UIGameOverScript _uiGameOverScript;

        public override void OnActivate()
        {
            _uiGameOverScript.gameObject.SetActive(true);
        }

        public override void OnDeactivate()
        {
            
        }

        public override void OnCache()
        {
            
        }

        public override void OnUseCached()
        {
            
        }
    }
}

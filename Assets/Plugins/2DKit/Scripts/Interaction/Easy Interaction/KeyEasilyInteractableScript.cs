using Kit.UI;

namespace Kit.Interaction
{
    public class KeyEasilyInteractableScript : KeyInteractableObjectScript
    {
        private IEasilyInteractable _easilyInteractable;
        public IEasilyInteractable EasilyInteractable => _easilyInteractable;

        protected override void Awake()
        {
            base.Awake();
            
            _easilyInteractable = GetComponent<IEasilyInteractable>();
        }

        public override bool IsInteractivityBlocked()
        {
            if (UIScript.Instance.CurrentUIModeScript != null)
            {
                return true;
            }

            if (_easilyInteractable == null || _easilyInteractable.enabled == false)
            {
                return true;
            }

            return false;
        }

        protected override void Action(InteractorScript interactorScript)
        {
            base.Action(interactorScript);
        
            _easilyInteractable.Action(interactorScript, this);
        }

        public override void OnInteractableAreaLeave()
        {
            base.OnInteractableAreaLeave();

            _easilyInteractable.OnInteractableAreaLeave();
        }

        public override void OnInteractableAreaEnter()
        {
            base.OnInteractableAreaEnter();

            _easilyInteractable.OnInteractableAreaEnter();
        }
    }
}
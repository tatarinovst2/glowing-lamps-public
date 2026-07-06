namespace Kit.Interaction
{
    public interface IEasilyInteractable
    {
        public bool enabled { get; }
        
        public void Action(InteractorScript interactorScript, KeyEasilyInteractableScript keyEasilyInteractableScript);

        public void OnInteractableAreaLeave();
        public void OnInteractableAreaEnter();
    }
}

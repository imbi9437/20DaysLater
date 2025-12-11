namespace Interface
{
    public interface IInteractable
    {
        public void HoveredEnter();
        public void HoveredExit();
        
        public void Interact(IInteractor interactor);
    }
}

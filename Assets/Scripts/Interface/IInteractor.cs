namespace Interface
{
    public interface IInteractor
    {
        public IInteractable SelectInteractable { get; set; }
        
        public void FindInteractable();
    }
}

public interface IInteractable
{
    public string DisplayName { get; }
    public bool IsAvailable {  get; }
    public bool IsConfigurationValid { get; }

    public InteractableStateInfo CurrentStateInfo { get; }
    public void OnInteract();
}

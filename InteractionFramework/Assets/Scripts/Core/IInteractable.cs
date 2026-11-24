using UnityEngine;

public interface IInteractable
{
    public bool IsAvailable {  get; }
    public void OnInteract();
}

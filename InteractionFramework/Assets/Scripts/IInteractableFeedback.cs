using UnityEngine;

public interface IInteractableFeedback
{
    public void OnInteractFeedback(IInteractable currentInteractable, IInteractable previousInteractable);
}

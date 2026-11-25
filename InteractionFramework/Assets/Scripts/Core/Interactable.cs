using UnityEngine;

public class Interactable : MonoBehaviour, IInteractable
{
    public bool IsAvailable { get; private set; }
    public void OnInteract()
    {
        Debug.Log("Interacted");
    }
}

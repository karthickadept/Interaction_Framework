using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
    [SerializeField] private bool isAvailable = true;

    public bool IsAvailable 
    { 
        get {  return isAvailable; } 
    }
    public void OnInteract()
    {
        if (isAvailable)
        {
            Debug.Log("Door is Opened");
        }
        else {
            Debug.Log("Door is Locked");
        }
    }
}

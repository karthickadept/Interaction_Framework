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
        Debug.Log("Door is Opened");
        isAvailable = false;
        transform.localRotation = Quaternion.Euler(0f, 45f, 0f);
    }
}

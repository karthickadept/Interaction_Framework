using UnityEngine;

public class Terminal : MonoBehaviour, IInteractable
{
    [SerializeField] private bool isAvailable = true;
    

    public bool IsAvailable
    {
        get { return isAvailable; }
    }
    public void OnInteract()
    {
        Debug.Log("Terminal is Accessed");
    }
}
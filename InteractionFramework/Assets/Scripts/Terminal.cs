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
        if (isAvailable)
        {
            Debug.Log("Terminal is Accessed");
        }
        else
        {
            Debug.Log("Terminal is Locked");
        }
    }
}

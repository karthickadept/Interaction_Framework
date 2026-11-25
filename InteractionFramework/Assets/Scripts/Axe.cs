using UnityEngine;

public class Axe : MonoBehaviour, IInteractable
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
            Debug.Log("Axe is Collected");
            isAvailable = false;
        }
        else
        {
            Debug.Log("Axe is Locked");
        }
    }
}

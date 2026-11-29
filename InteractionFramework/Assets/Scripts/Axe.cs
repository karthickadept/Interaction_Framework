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
        Debug.Log("Axe is Collected");
        isAvailable = false;
        transform.gameObject.SetActive(false);
    }
}

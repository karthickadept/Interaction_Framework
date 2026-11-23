using UnityEngine;

public class Interactable : MonoBehaviour, IInteractable
{
    public bool IsAvailable { get; private set; }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnInteract()
    {
        Debug.Log("Interacted");
    }
}

using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
    [SerializeField] private bool isAvailable = true;

    public bool IsAvailable 
    { 
        get {  return isAvailable; } 
    }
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
        if (isAvailable)
        {
            Debug.Log("Door is Opened");
        }
        else {
            Debug.Log("Door is Locked");
        }
    }
}

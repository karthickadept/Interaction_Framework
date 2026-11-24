using UnityEngine;

public class Terminal : MonoBehaviour, IInteractable
{
    [SerializeField] private bool isAvailable = true;

    public bool IsAvailable
    {
        get { return isAvailable; }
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
            Debug.Log("Terminal is Accessed");
        }
        else
        {
            Debug.Log("Terminal is Locked");
        }
    }
}

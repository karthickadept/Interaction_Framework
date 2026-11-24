using UnityEngine;

public class Axe : MonoBehaviour, IInteractable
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
            Debug.Log("Axe is Collected");
            isAvailable = false;
        }
        else
        {
            Debug.Log("Axe is Locked");
        }
    }
}

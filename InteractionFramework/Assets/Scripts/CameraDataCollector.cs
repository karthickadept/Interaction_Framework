using UnityEditor.PackageManager;
using UnityEngine;

public class CameraDataCollector : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private LayerMask interactableMask;
    [SerializeField] private float interactableDetectionRange;
    [SerializeField] private IInteractable currentInteractable;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
    
        if (Physics.Raycast(cameraTransform.position, cameraTransform.forward, out RaycastHit hitInfo,  interactableDetectionRange, interactableMask))
        {
            
            if (hitInfo.collider != null && hitInfo.transform != null && hitInfo.transform.gameObject.activeInHierarchy)
            {
                currentInteractable = hitInfo.transform.GetComponent<IInteractable>();
                Debug.Log($"Hit: {hitInfo.transform}");
                currentInteractable.OnInteract();
            } 
        }
    }
}

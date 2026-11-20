using UnityEditor.PackageManager;
using UnityEngine;

public class CameraDataCollector : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private LayerMask interactableMask;
    [SerializeField] private float interactableDetectionRange;
    [SerializeField] private IInteractable currentInteractable, previousInteractable;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log("Previous Interactable.." + previousInteractable);
        if(currentInteractable != previousInteractable)
        {
            if (Physics.Raycast(cameraTransform.position, cameraTransform.forward, out RaycastHit hitInfo,  interactableDetectionRange))
                {
                     if (((1 << hitInfo.collider.gameObject.layer) & interactableMask) != 0)
                    {
                         if (hitInfo.collider != null && hitInfo.transform != null && hitInfo.transform.gameObject.activeInHierarchy)
                            {
                                currentInteractable = hitInfo.transform.GetComponent<IInteractable>();
                                Debug.Log($"Hit: {hitInfo.transform}");
                                currentInteractable.OnInteract();
        Debug.Log("Current Interactable.." + currentInteractable);

                    }
                }
                }
            previousInteractable = currentInteractable;
            Debug.Log("Previous Interactable.." + previousInteractable);

        }

    }
}

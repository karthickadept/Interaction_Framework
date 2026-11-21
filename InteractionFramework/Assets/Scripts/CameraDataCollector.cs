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
        currentInteractable = null;
        previousInteractable = null;
    }

    // Update is called once per frame
    void Update()
    {
        currentInteractable = null;
        if (Physics.Raycast(cameraTransform.position, cameraTransform.forward, out RaycastHit hitInfo, interactableDetectionRange))
        {
            if (((1 << hitInfo.collider.gameObject.layer) & interactableMask) != 0)
            {
                if (hitInfo.collider != null && hitInfo.transform != null && hitInfo.transform.gameObject.activeInHierarchy)
                {
                    currentInteractable = hitInfo.transform.GetComponent<IInteractable>();
                    Debug.Log("Current Interactable.." + currentInteractable);
                    Debug.Log("Previous Interactable.." + previousInteractable);
                }
            }
        }
        if (previousInteractable != currentInteractable)
        {
            previousInteractable = currentInteractable;
            Debug.Log("Previous Interactable.." + previousInteractable);
        }
    }
}

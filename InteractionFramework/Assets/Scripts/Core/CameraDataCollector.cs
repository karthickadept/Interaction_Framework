using System;
using UnityEngine;

public class CameraDataCollector : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private LayerMask interactableMask;
    [SerializeField] private float interactableDetectionRange;
    private IInteractable currentInteractable, previousInteractable;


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
                    if (currentInteractable == null)
                    {
                        if(hitInfo.transform.parent != null)
                        {
                            currentInteractable = hitInfo.transform.GetComponentInParent<IInteractable>();
                        }
                        else if (hitInfo.transform.parent == null && hitInfo.transform.childCount > 0)
                        {
                            currentInteractable = hitInfo.transform.GetComponentInChildren<IInteractable>();
                        }
                    }
                }
            }
        }
        if (previousInteractable != currentInteractable)
        {
            TargetChanged(currentInteractable, previousInteractable);
            previousInteractable = currentInteractable;
        }
    }

    public event Action<IInteractable, IInteractable> onTargetChanged;

    public void TargetChanged(IInteractable currentTarget, IInteractable previousTarget)
    {
        if(onTargetChanged != null)
        {
            onTargetChanged(currentTarget,previousTarget);
        }
    }

    public IInteractable GetCurrentInteractable()
    {
        return currentInteractable;
    }
}

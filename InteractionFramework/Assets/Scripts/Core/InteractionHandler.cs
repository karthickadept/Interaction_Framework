using UnityEngine;

public class InteractionHandler : MonoBehaviour
{
    private PlayerInput playerInput;
    private CameraDataCollector cameraDataCollector;
    private IInteractable objectToInteract;

    private void Awake()
    {
        playerInput = FindAnyObjectByType<PlayerInput>();
        cameraDataCollector = FindAnyObjectByType<CameraDataCollector>();
    }

    private void OnEnable()
    {
        if (playerInput != null) {
            playerInput.OnInteractRequested += OnInteractInput;
        }
    }

    private void OnDisable()
    {
        if (playerInput != null)
        {
            playerInput.OnInteractRequested -= OnInteractInput;
        }
    }
    public void OnInteractInput()
    {
        if (cameraDataCollector != null) {
            objectToInteract = cameraDataCollector.GetCurrentInteractable();
            if (objectToInteract != null && objectToInteract.IsAvailable && objectToInteract.IsConfigurationValid)
            {
                objectToInteract.OnInteract();
            }
        }
    }
}

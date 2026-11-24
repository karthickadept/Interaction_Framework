using UnityEngine;
using UnityEngine.InputSystem;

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
        playerInput.OnInteractRequested += OnInteractInput;
    }

    private void OnDisable()
    {
        playerInput.OnInteractRequested -= OnInteractInput;
    }
    void Start()
    {
        
    }
    void Update()
    {
        
    }

    public void OnInteractInput()
    {
        objectToInteract = cameraDataCollector.GetCurrentInteractable();
        if(objectToInteract != null && objectToInteract.IsAvailable)
        {
            Debug.Log("Interact Input Received");
        }
    }
}

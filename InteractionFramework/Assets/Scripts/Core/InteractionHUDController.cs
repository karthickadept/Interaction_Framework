using TMPro;
using UnityEngine;

public class InteractionHUDController : MonoBehaviour
{
    [SerializeField] private TMP_Text displayNameText;
    [SerializeField] private TMP_Text stateText;
    [SerializeField] private TMP_Text instructionText;
    [SerializeField] private GameObject objectInfoGroup;
    [SerializeField] private GameObject instructionInfoGroup;

    private CameraDataCollector cameraDataCollector;
    
    void Awake()
    {
        cameraDataCollector = FindAnyObjectByType<CameraDataCollector>();
        objectInfoGroup.SetActive(false);
        instructionInfoGroup.SetActive(false);
    }

    private void OnEnable()
    {
        if (cameraDataCollector != null)
        {
            cameraDataCollector.onTargetChanged += OnTargetLooked;
        }
    }

    private void OnDisable()
    {
        if (cameraDataCollector != null)
        {
            cameraDataCollector.onTargetChanged -= OnTargetLooked;
        }
    }

    public void OnTargetLooked(IInteractable current, IInteractable previous)
    {
        if (current != null) {
            UpdateText(current);
        }
        else
        {
            objectInfoGroup.SetActive(false);
            instructionInfoGroup.SetActive(false);
        }
    }

    private void Update()
    {
        IInteractable current = cameraDataCollector.GetCurrentInteractable();

        if (current != null)
        {
            if(current.CurrentStateInfo.stateName != stateText.text)
            {
                UpdateText(current);
            }
        }
    }

   private void UpdateText(IInteractable current)
    {
        displayNameText.text = current.DisplayName;
        stateText.text = current.CurrentStateInfo.stateName;
        stateText.color = current.CurrentStateInfo.responseColour;
        objectInfoGroup.SetActive(true);

        if (current.IsAvailable)
        {
            instructionText.text = current.CurrentStateInfo.response;
            instructionInfoGroup.SetActive(true);
        }
        else
        {
            instructionInfoGroup.SetActive(false);
        }
    }
}

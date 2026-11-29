using UnityEngine;

public class Interactable : MonoBehaviour, IInteractable
{
    public bool IsAvailable { get; private set; }
    public string DisplayName { get; private set; }
    public bool IsConfigurationValid { get; private set; }

    public InteractableStateInfo CurrentStateInfo {  get; private set; }
    public void OnInteract()
    {
        Debug.Log("Interacted");
    }
}

[System.Serializable]
public struct InteractableStateInfo
{
    public string stateName;
    public string response;
    public Color responseColour;
}

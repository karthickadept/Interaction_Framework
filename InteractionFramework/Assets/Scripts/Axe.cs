using UnityEngine;
using System.Collections.Generic;

public class Axe : MonoBehaviour, IInteractable
{
    private const string displayName = "AXE";
    [SerializeField] private bool isAvailable = true;
    private bool isConfigurationValid = true;
    [SerializeField] private InteractableStateInfo interactableStateInfo;

    public bool IsAvailable
    {
        get { return isAvailable; }
    }

    public string DisplayName
    {
        get { return  displayName; }
    }


    public bool IsConfigurationValid
    {
        get { return isConfigurationValid; }
    }

    public InteractableStateInfo CurrentStateInfo
    {
        get { return interactableStateInfo; }
    }

    public void OnInteract()
    {
        Debug.Log("Axe is Collected");
        isAvailable = false;
        transform.gameObject.SetActive(false);
    }
}

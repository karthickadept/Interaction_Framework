using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
    private const string displayName = "DOOR";
    [SerializeField] private bool isAvailable = false;

    private bool isConfigurationValid;
    [SerializeField] private DOOR_STATE currentDoorState;
    [SerializeField] private Quaternion doorInitialRotation;

    [SerializeField] private List<InteractableStateInfo> interactableStateInfoDoor;
    

    enum DOOR_STATE {
        LOCKED,
        UNLOCKED,
        OPENED
    }

    private void Awake()
    {
        isConfigurationValid = ValidateStates();
        doorInitialRotation = transform.localRotation;
    }

    private void OnValidate()
    {
        isConfigurationValid = ValidateStates();
    }

    public bool IsAvailable 
    { 
        get {  return isAvailable; } 
    }

    public string DisplayName
    {
        get { return  displayName; }
    }

    public bool IsConfigurationValid
    {
        get { return isConfigurationValid;  }
    }


    public InteractableStateInfo CurrentStateInfo
    {
        get { return interactableStateInfoDoor.Find(x => x.stateName == currentDoorState.ToString()); }
    }

    public void OnInteract()
    {
        UpdateDoorState();
    }


    public void UnlockDoor()
    {
        if (isConfigurationValid)
        {
            isAvailable = true;
            currentDoorState = DOOR_STATE.UNLOCKED;
        }
    }

    public void UpdateDoorState()
    {
        if (isConfigurationValid)
        {
            if (currentDoorState == DOOR_STATE.UNLOCKED)
            {
                currentDoorState = DOOR_STATE.OPENED;
                transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
                Debug.Log("Door is Opened");
                isAvailable = false;
            }
        }
    }

    public bool ValidateStates()
    {
        if (interactableStateInfoDoor == null)
            return false;

        bool isValid = interactableStateInfoDoor.Count == Enum.GetNames(typeof(DOOR_STATE)).Length
   && interactableStateInfoDoor.All(x => !string.IsNullOrWhiteSpace(x.stateName))
   && interactableStateInfoDoor.Select(x => x.stateName).Distinct().Count() == interactableStateInfoDoor.Count
   && Enum.GetNames(typeof(DOOR_STATE)).All(enumName => interactableStateInfoDoor.Any(x => x.stateName == enumName));
        return isValid;

    }

    
}

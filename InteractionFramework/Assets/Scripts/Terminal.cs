using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

public class Terminal : MonoBehaviour, IInteractable
{
    private const string displayName = "TERMINAL";
    [SerializeField] private bool isAvailable = true;
    private bool isConfigurationValid;
    [SerializeField] private TERMINAL_STATE currentTerminalState;
    [SerializeField] private Door door;

    [SerializeField] private List<InteractableStateInfo> interactableStateTerminal;

    enum TERMINAL_STATE
    {
        LOCKED,
        UNLOCKED
    }

    private void Awake()
    {
        isConfigurationValid = ValidateStates();
    }

    private void OnValidate()
    {
        isConfigurationValid = ValidateStates();
    }

    public string DisplayName
    {
        get { return displayName; }
    }

    public bool IsAvailable
    {
        get { return isAvailable; }
    }

    public bool IsConfigurationValid
    {
        get { return isConfigurationValid; }
    }

    public InteractableStateInfo CurrentStateInfo
    {
        get { return interactableStateTerminal.Find(x => x.stateName == currentTerminalState.ToString()); }
    }

    public void OnInteract()
    {
        if (door != null && door.IsConfigurationValid) {
            door.UnlockDoor();
            currentTerminalState = TERMINAL_STATE.UNLOCKED;
            isAvailable = false;
        }
    }

    public bool ValidateStates()
    {
        if (interactableStateTerminal == null)
            return false;

        bool isValid = interactableStateTerminal.Count == Enum.GetNames(typeof(TERMINAL_STATE)).Length
   && interactableStateTerminal.All(x => !string.IsNullOrWhiteSpace(x.stateName))
   && interactableStateTerminal.Select(x => x.stateName).Distinct().Count() == interactableStateTerminal.Count
   && Enum.GetNames(typeof(TERMINAL_STATE)).All(enumName => interactableStateTerminal.Any(x => x.stateName == enumName))
   && door != null;
        return isValid;

    }
}
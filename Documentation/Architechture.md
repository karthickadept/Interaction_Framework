# Architecture — GP01 Interaction Framework

## 1. Overview

GP01 follows a modular, event-driven architecture in which each component handles a specific part of the interaction process.

The framework separates object detection, visual feedback, player input, interaction execution, and UI presentation.

This separation allows new interactable objects to be introduced without modifying the core framework.

## 2. System Architecture

### Component Responsibilities

| Component | Responsibility |
|---|---|
| IInteractable | Defines the interaction contract |
| CameraDataCollector | Detects and tracks the current interactable |
| InteractableFeedback | Applies and restores visual highlighting |
| PlayerInput | Handles player input and publishes interaction requests |
| InteractionHandler | Validates and executes interactions |
| InteractionHUDController | Displays object information and state |

### Interaction Flow

1. CameraDataCollector performs a Raycast from the camera.
2. The first physical hit is checked against the configured interaction LayerMask.
3. The system resolves the hit object to an IInteractable implementation.
4. Invalid configurations are rejected.
5. When the target changes, CameraDataCollector broadcasts an event containing the current and previous targets.
6. InteractableFeedback responds to the event and updates visual highlighting.
7. InteractionHUDController responds to the same event and updates the HUD.
8. When the player presses the interaction button, PlayerInput publishes an interaction request.
9. InteractionHandler retrieves the current target and validates its availability and configuration.
10. The target's OnInteract() method is invoked when all checks pass.

## 3. Core Components

### 3.1 IInteractable

IInteractable defines the common contract for all interactable objects.

Implementing classes provide:

- DisplayName
- IsAvailable
- IsConfigurationValid
- CurrentStateInfo
- OnInteract()

The interface allows different object types to implement their own behaviour without requiring a shared base class.

### 3.2 CameraDataCollector

CameraDataCollector manages target detection.

Responsibilities:

- Performs camera-centred Raycasting.
- Uses a configurable interaction range.
- Filters hits using a LayerMask.
- Resolves interactable components through supported hierarchy arrangements.
- Rejects objects with invalid configurations.
- Tracks current and previous targets.
- Broadcasts target changes through an event.

The component does not handle player input or execute interactions.

### 3.3 InteractableFeedback

InteractableFeedback manages the visual response to target selection.

Responsibilities:

- Collects renderers from the configured object hierarchy.
- Stores original material arrays.
- Prepares highlight material arrays.
- Applies highlighting when its object becomes the current target.
- Restores original materials when its object stops being the target.
- Unsubscribes from target change events and restores materials when disabled.

V1 uses material replacement for visual feedback.

### 3.4 PlayerInput

PlayerInput handles player controls using Unity's New Input System.

Responsibilities:

- Reads movement input.
- Reads camera look input.
- Applies player movement and rotation.
- Handles camera pitch.
- Publishes interaction requests through an event.

It does not determine which object is targeted or whether an interaction is valid.

### 3.5 InteractionHandler

InteractionHandler connects player interaction input with the currently targeted object.

When an interaction request is received:

1. Retrieves the current interactable from CameraDataCollector.
2. Checks whether a target exists.
3. Checks IsAvailable.
4. Checks IsConfigurationValid.
5. Invokes OnInteract() when validation succeeds.

### 3.6 InteractionHUDController

InteractionHUDController presents information about the current target.

It displays:

- Object display name.
- Current object state.
- Contextual response or interaction instruction.
- State-specific response colour.

Available objects display their interaction instruction. Unavailable objects retain their name and state information but hide the instruction.

Target changes are handled through events. The controller also checks the current target's state information so that changes occurring without a target switch can be reflected in the HUD.

## 4. Event Communication

The framework uses C# events to notify interested components when the current target changes.

CameraDataCollector publishes:

`onTargetChanged(currentTarget, previousTarget)`

The current and previous references allow receivers to update their own presentation without independently tracking the previous target.

For example:

- InteractableFeedback highlights the new target and restores the previous target.
- InteractionHUDController updates or clears the displayed information.

This avoids unnecessary polling for target changes.

## 5. Object State Representation

InteractableStateInfo stores presentation information for an object's state.

It contains:

- `stateName`
- `response`
- `responseColour`

Individual interactable classes manage their own state transitions and availability.

## 6. Extending the Framework

A new object can become interactable by implementing IInteractable and defining its own interaction logic.

The existing detection and execution pipeline does not need to know the internal behaviour of the new object.

This allows the framework to support different interaction types while maintaining separation of responsibilities.
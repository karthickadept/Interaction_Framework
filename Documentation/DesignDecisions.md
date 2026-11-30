# Design Decisions — GP01 Interaction Framework

This document records the main architectural and implementation decisions made during the development of GP01 V1.

## 1. Interface-Based Interaction Contract

**Decision:** Use IInteractable instead of a common interactable base class.

**Reasoning:**

Different game objects may already inherit from different classes or require their own inheritance structures.

Using an interface allows these objects to implement the interaction contract without being restricted to a shared base class.

It also keeps the framework independent of individual object implementations.

## 2. Separation of Responsibilities

**Decision:** Separate target detection, visual feedback, input handling, interaction execution, and UI presentation.

**Reasoning:**

Combining all interaction functionality into one component would make the system harder to maintain and extend.

Independent components make responsibilities clearer and reduce dependencies between systems.

## 3. Event-Driven Target Notifications

**Decision:** Use a C# event to notify components when the current target changes.

**Reasoning:**

Visual feedback and UI presentation need to respond to target changes, but neither component needs to perform its own target detection.

Event-driven communication allows interested components to respond only when the target changes.

## 4. Sending Current and Previous Targets

**Decision:** Pass both current and previous interactable references through the target change event.

**Reasoning:**

Visual feedback needs to highlight the newly selected object and restore the previous object.

Providing both references avoids requiring each feedback component to maintain its own target history.

## 5. Separate Availability from Target Detection

**Decision:** Allow unavailable objects to remain detectable and highlighted.

**Reasoning:**

An object can be identifiable without currently being usable.

For example, a locked door should still provide visual feedback and communicate its current state to the player.

Availability is therefore checked during interaction execution rather than used as a condition for target detection.

Invalid configurations, however, are rejected by the target detection system.

## 6. Interaction Validation

**Decision:** Validate the target immediately before executing its interaction.

**Reasoning:**

An object's availability can change while the player is looking at it.

Checking availability at the moment of interaction prevents an outdated target state from allowing an invalid interaction.

## 7. Independent Interaction Behaviour

**Decision:** Each interactable object implements its own OnInteract() behaviour.

**Reasoning:**

Different objects have different interaction requirements.

The framework should not need object-specific conditions or special cases to execute their behaviour.

For example, the Axe handles collection, the Terminal unlocks the Door, and the Door handles opening.

## 8. Material Replacement for V1 Feedback

**Decision:** Use material replacement for target highlighting in V1.

**Reasoning:**

Material replacement provides a straightforward way to demonstrate visual feedback without introducing a more complex rendering or shader-based feedback system.

Original material arrays are stored and restored when highlighting ends.

More configurable feedback approaches can be explored in future versions.

## 9. Fixed HUD Presentation

**Decision:** Use a fixed screen-space HUD instead of world-space interaction prompts.

**Reasoning:**

A fixed HUD provides a consistent location for displaying object information and interaction instructions.

It also keeps the presentation system independent of the position and orientation of individual interactable objects.

## 10. Contextual State Information

**Decision:** Use InteractableStateInfo to store state names, response text, and response colours.

**Reasoning:**

This allows individual interactable objects to communicate their current state through a common presentation structure.

The same structure supports available and unavailable states without requiring separate UI implementations.

## 11. Validation of Object State Configuration

**Decision:** Validate configured state entries against the states defined by each interactable's enum.

**Reasoning:**

Missing, empty, or duplicate state entries can cause incorrect state presentation.

Configuration validation prevents incorrectly configured interactables from entering the normal interaction pipeline.

## 12. V1 Scope

**Decision:** Prioritise a stable core interaction framework over extensive edge-case support.

**Reasoning:**

V1 aims to demonstrate the architecture, reusability, and essential interaction flow.

Additional hierarchy arrangements, more advanced feedback customisation, and broader edge-case handling are reserved for future development.
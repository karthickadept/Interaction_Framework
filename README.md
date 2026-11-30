# GP01 — Reusable Interaction Framework

A modular interaction framework built in Unity that allows developers to make scene objects interactable with minimal setup.

## Overview

GP01 is a reusable interaction system developed to simplify how players interact with objects in a game environment.

The main goal was to create a framework that is easy to understand, configure, and extend without requiring developers to modify the core interaction pipeline every time a new interactable object is introduced.

The framework separates target detection, visual feedback, player input, interaction execution, and UI presentation into independent components.

## Demo

Watch the project showcase to see the interaction framework in action.

"▶ Watch GP01 – Unity Interaction Framework Showcase" (https://youtu.be/_wXCnaBypiM)

Demonstrated Features

- Camera-based object detection
- Visual highlighting of interactable objects
- HUD feedback for target selection and interaction availability
- Axe collection and interaction handling
- Terminal interaction and door unlocking
- Door state transition and opening behaviour

The showcase demonstrates the framework's core functionality through a small gameplay environment.

## Features

- Camera-centred interaction detection using Raycasting.
- Configurable interaction range and LayerMask.
- Support for different object hierarchy arrangements.
- Interface-based interaction contract.
- Event-driven target change notifications.
- Dynamic visual highlighting.
- Interaction availability validation.
- Configurable object states and contextual UI messages.
- HUD updates when the player looks at different objects or when an object's state changes.
- Independent interaction behaviours for different objects.

## How It Works

The framework is built around a few independent components:

1. **CameraDataCollector** — Detects interactable objects using a camera-centred Raycast and maintains the current target.
2. **IInteractable** — Defines the common contract that every interactable object must implement.
3. **InteractableFeedback** — Handles visual highlighting when an object becomes the current target.
4. **PlayerInput** — Reads player movement, camera input, and interaction input.
5. **InteractionHandler** — Validates the current target and invokes its interaction behaviour.
6. **InteractionHUDController** — Displays object information, state, and contextual interaction instructions.

These components communicate through references, interfaces, and events rather than relying on a central manager.

## Demonstration

The demo scene contains three interactable objects:

| Object | Interaction |
|---|---|
| Axe | Collects and deactivates the object |
| Terminal | Unlocks the door |
| Door | Opens after being unlocked |

The demo also showcases object highlighting, availability changes, contextual HUD information, and interaction validation.

## Setting Up an Interactable

To create a new interactable object:

1. Implement the `IInteractable` interface.
2. Provide a display name.
3. Define its availability.
4. Implement configuration validation.
5. Provide its current state information.
6. Implement its interaction behaviour.
7. Configure the required Collider and interaction LayerMask.
8. Add and configure `InteractableFeedback` if visual highlighting is required.

The new object defines what happens when interacted with. The framework handles detection, input requests, validation, and execution.

## Design Philosophy

The framework follows three main principles:

- **Modularity:** Each component has a clearly defined responsibility.
- **Simplicity:** Adding a new interactable should not require modifying existing framework components.
- **Extensibility:** New interaction behaviours can be introduced by implementing the existing interface.

## Technology

- Unity
- C#
- Unity New Input System
- TextMeshPro
- Rigidbody-based player movement

## Development Status

**GP01 V1 — Core implementation complete.**

V1 focuses on establishing a reusable interaction pipeline with target detection, availability validation, visual feedback, object state presentation, and interaction execution.

Future versions may explore additional hierarchy arrangements, more configurable feedback options, and broader edge-case handling.

## Documentation

- [Architecture](Documentation/Architecture.md)
- [Design Decisions](Documentation/DesignDecisions.md)
- [Testing](Documentation/Testing.md)
- [Credits](Documentation/Credits.md)

## License

Third-party assets remain subject to their respective licenses and terms.
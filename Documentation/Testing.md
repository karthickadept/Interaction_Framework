# Testing and Validation — GP01 Interaction Framework V1

## 1. Overview

This document records the functional and regression testing performed on GP01 V1.

Testing focused on target detection, visual feedback, interaction availability, hierarchy compatibility, lifecycle cleanup, object configuration, and HUD behaviour.

## 2. Target Detection and Visual Feedback

| Test | Expected Result | Result |
|---|---|---|
| Look away from interactable | No target feedback | Passed |
| Look at an interactable within range | Object is highlighted | Passed |
| Look away from the current target | Original materials are restored | Passed |
| Look back at the same object | Highlighting is applied again | Passed |

## 3. Interaction Availability

| Test | Expected Result | Result |
|---|---|---|
| Target an available object | Object is highlighted | Passed |
| Target an unavailable object | Object remains highlighted | Passed |
| Interact with an available object | Interaction executes | Passed |
| Interact with an unavailable object | Interaction is rejected | Passed |
| Send repeated interaction input after availability changes | Further interaction is rejected | Passed |

## 4. Hierarchy Compatibility

The following hierarchy arrangements were tested:

| Arrangement | Configuration | Result |
|---|---|---|
| Hierarchy A | Interactable component on parent, Collider on child | Passed |
| Hierarchy B | Collider on parent, Interactable component on child | Passed |
| Multiple child renderers | Different material configurations across child renderers | Passed |

The resolver currently has a known limitation with some deeper or alternative hierarchy arrangements. These are outside the supported V1 test scope.

## 5. Lifecycle and Material Restoration

| Test | Expected Result | Result |
|---|---|---|
| Disable highlighted object | Original materials are restored | Passed |
| Destroy highlighted object | Original materials are restored during cleanup | Passed |
| Disable feedback component | Event subscription is removed | Passed |

## 6. Occlusion Testing

| Test | Expected Result | Result |
|---|---|---|
| Place an obstruction between the camera and an interactable | Obstruction blocks target detection | Passed |
| Look at an interactable behind a wall | Object behind the wall is not selected | Passed |

The system processes the first physical Raycast hit rather than searching through obstructions for an interactable behind them.

## 7. Configuration Validation

The following object state configuration cases were tested:

| Test | Expected Result | Result |
|---|---|---|
| All required state entries configured | Configuration is valid | Passed |
| Required state entry missing | Configuration is invalid | Passed |
| Duplicate state names | Configuration is invalid | Passed |
| Empty state name | Configuration is invalid | Passed |

## 8. HUD Regression Testing

| Test | Expected Result | Result |
|---|---|---|
| No current target | Object information and instruction are hidden | Passed |
| Available target | Name, state, and instruction are displayed | Passed |
| Unavailable target | Name and state are displayed; instruction is hidden | Passed |
| Change target | HUD updates immediately | Passed |
| Same target changes state | HUD refreshes | Passed |
| Invalid target | HUD information is cleared | Passed |

## 9. Demonstration Scene Validation

The following interaction sequence was tested in the demo scene:

1. Player targets and collects the Axe.
2. Axe becomes unavailable and is deactivated.
3. Player interacts with the Terminal.
4. Terminal unlocks the Door and becomes unavailable.
5. Player targets the Door.
6. Door displays its unlocked state.
7. Player interacts with the Door.
8. Door opens and becomes unavailable.

The complete sequence was tested successfully.

## 10. Known Limitations

The following limitations are acknowledged in V1:

- Not every possible object hierarchy arrangement is supported.
- Visual feedback uses material replacement and has limited customisation.
- The HUD uses state-name changes to detect same-target presentation updates; independent availability changes with an unchanged state name are not covered.
- More extensive edge-case and lifecycle testing is reserved for future versions.

## 11. Test Summary

GP01 V1 passed the documented functional and regression tests.

The tests establish the expected behaviour of the core interaction pipeline and the demonstration scene. They do not represent exhaustive validation of every possible Unity hierarchy, component configuration, or runtime condition.
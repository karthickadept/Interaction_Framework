# Camera Data Collector
Overview
This class is responsible for the target tracking it keeps track of the current and previous targets and triggers an event when there is a change.

Working
This class initialize a placeholders for the targets with null and then casts a ray to detect the collision of it on any objects
To filter and minimize the validation check this class uses the Unity's Layermask system to filter it and
then it detect the object's active status before proceeding furthe
then it will check whether object is interactle with the help of the Interactable script check on that object
Then it will identify the current target the player is looking at.
This also has the ablity to identify the interactable under different orientation setup irrespective of the collider and script positioning for this version the base orientations alone tracked soon every edge cases will be handled
Then it also tracks if the target is changed if yes then it will send an event broadcast with the current and previous target information


# Interactable Feedback
Overview
This class handles the visualizing part of letting the player know which object is being the current target the player is looking

Working
This class first maintain a collection of the renderers that are there in the gameobject and in the children if there are any

Then it captures the event thrown from the camera data collector by subscribing to it 
Once it receives the event it will replace the shared materials in the gameobject with the highlight material
For this version the visualizing is kept as simple as it sounds which will be altered in the upcoming versions.

# Interaction Handler
Overview
This class validate the interaction by checking the state of the interactable and then let the user to interact with it

Working
This class subscribes and wait for the event from the player Input class and once the event is received
then this cvlass will check if there is an objec to interact if there is one and also it checks for the object's 
availablity status if the object is available then it will trigger the OnInteract Method in the Interactable it received.

# Player Input
Overview
This class is responsible for the receiving the player input and sending it for processsing

Working
To make the player gameobject move this tracks the horizontal and vertical input using the new input system in unity
Also this handles the rotation of the player with the help of receiving and managing the mouse input
It also handles the head tilt up and down functionality by receiving and processing the mouse input

# IInteractable
Overview 
This interface is one of the core important setup of this architechture. This let the developers to easily expand their setup
without thinking much about the system just extend and think more about the interaction setup of that particular object rather than spending time on configuration

Working
This has a boolean to keep the availablity status of the interactable visible to the other classes also this defines a signature method for the interaction
which can be just implemented on the other classes which inherits this interface

# Interaction_Framework
The purpose of this framework is to build a reusable system for making any object in the game interactable and let the player know what they can interact with and for the fellow devs how to set it up easily without spending hours to configure everything
so the main objective was to establish a stable framework which supports a wide variety of interactable to setup and one other important factor thats been considered while developing it is make it absolutely easy for the fellow devs
and artist to reuse rather than spend hours to figure it out and set it up
So with that in mind the architechture was setup like keeping the modularity as the core factor and expand a stable system without making it complex.
So the architecture is designed in a event driven basis rather than using any other I belived this was a better objective for the interactable instead of it waiting for the user input.
The system first tracks the interactable object with the help of the camera then then it waits for the player input then the player input is validated with the 
help of CameraDataCollector which already identified the interactable for us and then the Interactable helps the CameraDataCollector in turn to 
identify the interactable and then InteractableFeedback provides a way to visualize the interaction and then the interactionHandler validates 
the interactable availability then executes the interavction
This is made with interface setup so that the system supports the smooth and modular expansion of the system without modifying the core architechture
This is just in the intial stages so only the core functionality with the limited edge cases have been identified and resolved and many are planned to be 
added and refined in the upcoming versions so stay tuned :)
For now the visualization setup is just a material replacement highlighter setup sooner this is going to support wide variety of visualizatiion customizer

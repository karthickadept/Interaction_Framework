using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public class InteractableFeedback : MonoBehaviour, IInteractableFeedback
{
    
    private IInteractable thisObjectInteractable;
    private CameraDataCollector cameraDataCollector;
    public List<Renderer> meshRenderers;
    [SerializeField] private Material highlightMaterial;
    [SerializeField] private Material[] originalMaterialArray, highlightMaterialArray;

    private void Awake()
    {
        thisObjectInteractable = transform.GetComponent<IInteractable>();
        meshRenderers = new List<Renderer>();
        if (transform.GetComponent<Renderer>() != null) {
            meshRenderers.Add(transform.GetComponent<Renderer>());
        }
        else
        {
            foreach(Transform child in transform.GetComponentsInChildren<Transform>())
            {
                meshRenderers.Add(child.GetComponent<Renderer>());
            }
            meshRenderers.RemoveAt(0);
        }
        cameraDataCollector = FindFirstObjectByType<CameraDataCollector>();
        foreach (Renderer renderer in meshRenderers)
        {
            originalMaterialArray = new Material[renderer.materials.Length];
            highlightMaterialArray = new Material[renderer.materials.Length];
            highlightMaterialArray[0] = highlightMaterial;
            originalMaterialArray = renderer.materials;
        }
    }

    private void OnEnable()
    {
        cameraDataCollector.onTargetChanged += OnInteractFeedback;
    }

    private void OnDisable()
    {
        cameraDataCollector.onTargetChanged -= OnInteractFeedback;
    }
    public void OnInteractFeedback(IInteractable current, IInteractable previous)
    {
        if (thisObjectInteractable == current)
        {
            foreach (Renderer renderer in meshRenderers)
            {
                renderer.sharedMaterials = highlightMaterialArray;
            }
        }
        else if(thisObjectInteractable == previous)
        {
            foreach (Renderer renderer in meshRenderers)
            {
                renderer.sharedMaterials = originalMaterialArray;
            }
        }
    }
}

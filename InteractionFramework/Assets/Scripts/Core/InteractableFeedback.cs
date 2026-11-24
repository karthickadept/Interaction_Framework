using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public class InteractableFeedback : MonoBehaviour, IInteractableFeedback
{
    
    private IInteractable thisObjectInteractable;
    private CameraDataCollector cameraDataCollector;
    public List<RendererData> meshRenderers;
    [SerializeField] private Material highlightMaterial;

   

    private void Awake()
    {
        thisObjectInteractable = transform.GetComponent<IInteractable>();
        meshRenderers = new List<RendererData>();
        if (transform.GetComponent<Renderer>() != null) {
            meshRenderers.Add(GetRendererData(transform.GetComponent<Renderer>()));
            if (transform.childCount > 0) {
                foreach (Transform child in transform.GetComponentsInChildren<Transform>())
                {
                    meshRenderers.Add(GetRendererData(child.GetComponent<Renderer>()));
                }
            }
        }
        else
        {
            foreach(Transform child in transform.GetComponentsInChildren<Transform>())
            {
                meshRenderers.Add(GetRendererData(child.GetComponent<Renderer>()));
            }
            meshRenderers.RemoveAt(0);
        }
        cameraDataCollector = FindFirstObjectByType<CameraDataCollector>();
    }

    private void OnEnable()
    {
        cameraDataCollector.onTargetChanged += OnInteractFeedback;
    }

    private void OnDisable()
    {
        cameraDataCollector.onTargetChanged -= OnInteractFeedback;
        foreach (RendererData data in meshRenderers)
        {
            data.thisRenderer.sharedMaterials = data.originalMaterialArray;
        }
    }
    public void OnInteractFeedback(IInteractable current, IInteractable previous)
    {
        if (thisObjectInteractable == current)
        {
            foreach (RendererData data in meshRenderers)
            {
                data.thisRenderer.sharedMaterials = data.highlightMaterialArray;
            }
        }
        else if (thisObjectInteractable == previous)
        {
            foreach (RendererData data in meshRenderers)
            {
                data.thisRenderer.sharedMaterials = data.originalMaterialArray;
            }
        }
    }

    public RendererData GetRendererData(Renderer renderer)
    {
        RendererData data = new RendererData();
        if(renderer != null)
        {
            data.thisRenderer = renderer;
            data.originalMaterialArray = data.thisRenderer.materials;
            data.highlightMaterialArray = data.thisRenderer.materials;
            data.originalMaterialArray = data.thisRenderer.materials;
            data.highlightMaterialArray[0] = highlightMaterial;
        }
        return data;
    }
}

[System.Serializable]
public class RendererData
{
    public Renderer thisRenderer;
    public Material[] originalMaterialArray;
    public Material[] highlightMaterialArray;
}
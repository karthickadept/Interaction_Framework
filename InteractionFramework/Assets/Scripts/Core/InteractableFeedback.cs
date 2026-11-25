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
                foreach(Renderer renderer in transform.GetComponentsInChildren<Renderer>())
                {
                    meshRenderers.Add(GetRendererData(renderer));
                }
            }
        }
        else
        {
            foreach (Renderer renderer in transform.GetComponentsInChildren<Renderer>())
            {
                meshRenderers.Add(GetRendererData(renderer));
            }
        }
        cameraDataCollector = FindFirstObjectByType<CameraDataCollector>();
    }

    private void OnEnable()
    {
        if (cameraDataCollector != null)
        {
            cameraDataCollector.onTargetChanged += OnInteractFeedback;
        }
    }

    private void OnDisable()
    {
        if(cameraDataCollector != null)
        {
            cameraDataCollector.onTargetChanged -= OnInteractFeedback;
        }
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
            data.originalMaterialArray = data.thisRenderer.sharedMaterials;
            data.highlightMaterialArray = (Material[])data.originalMaterialArray.Clone();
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
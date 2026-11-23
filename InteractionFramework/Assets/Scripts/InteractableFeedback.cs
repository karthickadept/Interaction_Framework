using UnityEditor;
using UnityEngine;

public class InteractableFeedback : MonoBehaviour, IInteractableFeedback
{
    
    private IInteractable thisObjectInteractable;
    private CameraDataCollector cameraDataCollector;
    private Renderer meshRenderer;
    [SerializeField] private Material highlightMaterial;
    [SerializeField] private Material[] originalMaterialArray, highlightMaterialArray;

    private void Awake()
    {
       
        if (transform.parent != null)
        {
            meshRenderer = GetComponentInParent<MeshRenderer>();
        }
        else
        {
            meshRenderer = GetComponent<MeshRenderer>();
        }
        originalMaterialArray = new Material[meshRenderer.materials.Length];
        highlightMaterialArray = new Material[meshRenderer.materials.Length];
        highlightMaterialArray[0] = highlightMaterial;

        thisObjectInteractable = transform.GetComponent<IInteractable>();
        cameraDataCollector = FindFirstObjectByType<CameraDataCollector>();
       
        originalMaterialArray = meshRenderer.materials;

        Debug.Log("Renderer found: " + meshRenderer);
Debug.Log("Original materials: " + meshRenderer.sharedMaterials.Length);
Debug.Log("Highlight material: " + highlightMaterial);
    }

    private void OnEnable()
    {
        cameraDataCollector.onTargetChanged += OnInteractFeedback;

    }

    private void OnDisable()
    {
        cameraDataCollector.onTargetChanged -= OnInteractFeedback;

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnInteractFeedback(IInteractable current, IInteractable previous)
    {
        if(thisObjectInteractable == current)
        {
            meshRenderer.sharedMaterials = highlightMaterialArray;
            Debug.Log(meshRenderer.sharedMaterials[0].name);
            Debug.Log(meshRenderer.sharedMaterials[0].shader.name);
            Debug.Log("Highlighted material set");
        }
        else if(thisObjectInteractable == previous)
        {
            meshRenderer.sharedMaterials = originalMaterialArray;
            Debug.Log("Highlighted material reset");
        }
        if (thisObjectInteractable == current)
        {
            Debug.Log("HIGHLIGHT ON: " + current);
        }
        else if (thisObjectInteractable == previous)  
        {
            Debug.Log("HIGHLIGHT OFF: " + previous);
        }
    }
}

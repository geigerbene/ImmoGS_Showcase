using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using GaussianSplatting.Runtime;

public class GSChanger : MonoBehaviour
{
    public static GSChanger Instance;
    public event System.Action<string> OnGaussianChanged = new System.Action<string>(delegate { });

    // For future use: more efficient gaussian swapper, need to clear and reset resources of renderer properly for it to work
    [SerializeField] private List<GaussianSplatAsset> gaussianAssetPaths;
    [SerializeField] private float loadingTime = 2.0f;

    [SerializeField] private List<string> gaussianAssetLabels;
    [SerializeField] private List<GameObject> gaussianObjects;

    private GaussianSplatRenderer currentRenderer;
    private int currentIndex = 0;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    void Start()
    {
        // Future use
        // currentRenderer = FindObjectOfType<GaussianSplatRenderer>();
        // if (currentRenderer == null)
        // {
        //     Debug.LogError("No GaussianSplatRenderer found in the scene!");
        // }
    }

    public void HandleLeftPressed()
    {
        Debug.Log("Left button pressed");

        gaussianObjects[currentIndex].SetActive(false);
        // current index lowers by one, if below 0, set to last index
        currentIndex--;
        if (currentIndex < 0)
        {
            currentIndex = gaussianAssetPaths.Count - 1;
        }
        gaussianObjects[currentIndex].SetActive(true);
        OnGaussianChanged(gaussianAssetLabels[currentIndex]);
    }

    public void HandleRightPressed()
    {
        Debug.Log("Right button pressed");
        currentIndex++;
        if (currentIndex >= gaussianAssetPaths.Count)
        {
            currentIndex = 0;
        }
        gaussianObjects[currentIndex].SetActive(true);
        OnGaussianChanged(gaussianAssetLabels[currentIndex]);
    }

    private void ChangeGaussianAsset()
    {
        if (currentRenderer == null || gaussianAssetPaths == null || currentIndex < 0 || currentIndex >= gaussianAssetPaths.Count)
        {
            Debug.LogError("Invalid renderer or asset configuration");
            return;
        }

        // Start the safe asset change coroutine
        StartCoroutine(SafeChangeAssetCoroutine());
    }

    private System.Collections.IEnumerator SafeChangeAssetCoroutine()
    {
        var newAsset = gaussianAssetPaths[currentIndex];
        
        // Disable the renderer and dispose current resources
        bool wasEnabled = currentRenderer.enabled;
        currentRenderer.enabled = false;
        
        // Wait a frame to ensure rendering stops
        yield return null;
        
        // Force dispose current resources by temporarily setting asset to null
        currentRenderer.m_Asset = null;
        
        // Wait for disposal to complete
        yield return null;
        
        // Now set the new asset
        currentRenderer.m_Asset = newAsset;
        
        // Wait for the new asset to be processed
        yield return null;
        
        // Re-enable the renderer only if the asset is valid
        if (currentRenderer.HasValidAsset)
        {
            currentRenderer.enabled = wasEnabled;
        }
        else
        {
            Debug.LogError($"Failed to load asset {newAsset.name}");
            yield break;
        }
        
        // Trigger the UI update event with the corresponding label
        if (gaussianAssetLabels != null && currentIndex < gaussianAssetLabels.Count)
        {
            OnGaussianChanged?.Invoke(gaussianAssetLabels[currentIndex]);
        }
        else
        {
            OnGaussianChanged?.Invoke($"Gaussian {currentIndex + 1}");
        }
    }
    
}


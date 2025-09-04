using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LoadingScreenManager : MonoBehaviour
{
    [Header("Loading Screen Components")]
    [SerializeField] private GameObject loadingScreenObject;
    [SerializeField] private Slider progressSlider;
    
    // Public event following C# naming conventions
    public static event Action<float> OnStartLoading;
    
    private Coroutine currentLoadingCoroutine;
    
    void Start()
    {
        // Subscribe to the loading event
        OnStartLoading += HandleStartLoading;
        
        // Ensure loading screen is initially disabled
        if (loadingScreenObject != null)
        {
            loadingScreenObject.SetActive(false);
        }
        
        // Initialize progress slider to 0
        if (progressSlider != null)
        {
            progressSlider.value = 0f;
        }
    }
    
    void OnDestroy()
    {
        // Unsubscribe from the event to prevent memory leaks
        OnStartLoading -= HandleStartLoading;
        
        // Stop any running coroutine
        if (currentLoadingCoroutine != null)
        {
            StopCoroutine(currentLoadingCoroutine);
        }
    }
    
    /// <summary>
    /// Handles the start loading event
    /// </summary>
    /// <param name="duration">Duration in seconds for the loading animation</param>
    private void HandleStartLoading(float duration)
    {
        // Validate duration parameter
        if (duration <= 0f)
        {
            Debug.LogWarning("LoadingScreenManager: Duration must be greater than 0. Using default duration of 1 second.");
            duration = 1f;
        }
        
        // Stop any existing loading coroutine
        if (currentLoadingCoroutine != null)
        {
            StopCoroutine(currentLoadingCoroutine);
        }
        
        // Start the loading screen animation
        currentLoadingCoroutine = StartCoroutine(ShowLoadingScreen(duration));
    }
    
    /// <summary>
    /// Coroutine that handles the loading screen animation
    /// </summary>
    /// <param name="duration">Duration in seconds for the loading animation</param>
    /// <returns>IEnumerator for coroutine</returns>
    private IEnumerator ShowLoadingScreen(float duration)
    {
        // Error checking for null references
        if (loadingScreenObject == null)
        {
            Debug.LogError("LoadingScreenManager: Loading screen GameObject is not assigned!");
            yield break;
        }
        
        if (progressSlider == null)
        {
            Debug.LogError("LoadingScreenManager: Progress slider is not assigned!");
            yield break;
        }
        
        // Enable the loading screen
        loadingScreenObject.SetActive(true);
        
        // Reset slider to 0
        progressSlider.value = 0f;
        
        // Animate the slider from 0 to 1 over the specified duration
        float elapsedTime = 0f;
        
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsedTime / duration);
            progressSlider.value = progress;
            
            yield return null; // Wait for next frame
        }
        
        // Ensure slider reaches exactly 1.0
        progressSlider.value = 1f;
        
        // Disable the loading screen after animation completes
        loadingScreenObject.SetActive(false);
        
        // Clear the coroutine reference
        currentLoadingCoroutine = null;
    }
    
    /// <summary>
    /// Public method to trigger loading screen (alternative to event)
    /// </summary>
    /// <param name="duration">Duration in seconds for the loading animation</param>
    public void StartLoadingScreen(float duration)
    {
        OnStartLoading?.Invoke(duration);
    }
    
    /// <summary>
    /// Public method to immediately hide the loading screen
    /// </summary>
    public void HideLoadingScreen()
    {
        if (currentLoadingCoroutine != null)
        {
            StopCoroutine(currentLoadingCoroutine);
            currentLoadingCoroutine = null;
        }
        
        if (loadingScreenObject != null)
        {
            loadingScreenObject.SetActive(false);
        }
        
        if (progressSlider != null)
        {
            progressSlider.value = 0f;
        }
    }
}

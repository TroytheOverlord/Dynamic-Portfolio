using UnityEngine;
using TMPro;

public class RefreshController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private StrapiAPIClient apiClient;
    [SerializeField] private ContentSectionManager sectionManager;
    
    [Header("UI (Optional)")]
    [SerializeField] private TextMeshProUGUI statusText; // Optional UI text for status
    
    [Header("Settings")]
    [SerializeField] private KeyCode refreshKey = KeyCode.R;
    [SerializeField] private bool autoRefreshOnInterval = false;
    [SerializeField] private float refreshInterval = 30f; // seconds
    
    private float timeSinceLastRefresh = 0f;
    private bool isRefreshing = false;
    
    void Start()
    {
        UpdateStatusText("Press R to refresh content");
    }
    
    void Update()
    {
        // Manual refresh with key press
        if (Input.GetKeyDown(refreshKey) && !isRefreshing)
        {
            RefreshContent();
        }
        
        // Auto refresh if enabled
        if (autoRefreshOnInterval)
        {
            timeSinceLastRefresh += Time.deltaTime;
            if (timeSinceLastRefresh >= refreshInterval)
            {
                RefreshContent();
                timeSinceLastRefresh = 0f;
            }
        }
    }
    
    /// <summary>
    /// Manually trigger a content refresh
    /// </summary>
    public void RefreshContent()
    {
        if (isRefreshing)
        {
            Debug.LogWarning("Already refreshing...");
            return;
        }
        
        isRefreshing = true;
        UpdateStatusText("Refreshing content...");
        
        Debug.Log("=== Manual Refresh Triggered ===");
        
        // Subscribe to the data loaded event (one-time)
        apiClient.OnDataLoaded += HandleRefreshComplete;
        
        // Trigger the API fetch
        apiClient.FetchArtworks();
    }
    
    /// <summary>
    /// Called when new data is loaded
    /// </summary>
    private void HandleRefreshComplete(StrapiResponse response)
    {
        // Unsubscribe immediately
        apiClient.OnDataLoaded -= HandleRefreshComplete;
        
        Debug.Log($"Refresh complete: {response.data.Length} artworks loaded");
        UpdateStatusText($"Loaded {response.data.Length} artworks - Press R to refresh");
        
        isRefreshing = false;
    }
    
    /// <summary>
    /// Update status text if available
    /// </summary>
    private void UpdateStatusText(string message)
    {
        if (statusText != null)
        {
            statusText.text = message;
        }
    }
}
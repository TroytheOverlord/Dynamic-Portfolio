using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class StrapiAPIClient : MonoBehaviour
{
    [Header("Strapi Configuration")]
    [SerializeField] private string strapiBaseURL = "http://localhost:1337";
    [SerializeField] private string apiEndpoint = "/api/edrex-artworks";
    [SerializeField] private string populateQuery = "?populate=*";
    [SerializeField] private ProjectConfig config;
    
    [Header("Debug")]
    [SerializeField] private bool logResponse = true;
    
    // Cached data
    private StrapiResponse cachedResponse;
    public StrapiResponse CachedResponse => cachedResponse;
    
    // Events (optional but useful for other scripts to listen to)
    public System.Action<StrapiResponse> OnDataLoaded;
    public System.Action<string> OnError;
    
    void Start()
    {
        if(config == null)
        {
            Debug.LogError("ProjectConfig is not assigned");
            return;
        }

        if(config.autoFetchOnStart)
        {
            FetchArtworks();
        }
        // Test after a delay (give it time to fetch)
        StartCoroutine(TestAfterDelay());
    }
    
    /// <summary>
    /// Fetches all artworks from Strapi
    /// </summary>
    public void FetchArtworks()
    {
        StartCoroutine(FetchArtworksCoroutine());
    }
    
    /// <summary>
    /// Coroutine that handles the actual API request
    /// </summary>
    private IEnumerator FetchArtworksCoroutine()
    {
        string fullURL = config.GetFullAPIURL();

        if (config.enableDebugLogs)
        {
            Debug.Log($"Feching artworks from: {fullURL}");
        }
        
        if (logResponse)
        {
            Debug.Log($"Fetching data from: {fullURL}");
        }
        
        // Create the web request
        using (UnityWebRequest request = UnityWebRequest.Get(fullURL))
        {
            // Send the request and wait for response
            yield return request.SendWebRequest();
            
            // Check for errors
            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"Error fetching artworks: {request.error}");
                OnError?.Invoke(request.error);
                yield break;
            }
            
            // Get the response text
            string jsonResponse = request.downloadHandler.text;
            
            if (logResponse)
            {
                Debug.Log($"Response received: {jsonResponse}");
            }
            
            // Parse the JSON
            try
            {
                cachedResponse = JsonUtility.FromJson<StrapiResponse>(jsonResponse);
                
                if (logResponse)
                {
                    Debug.Log($"Successfully parsed {cachedResponse.data.Length} artworks");
                    
                    // Log each artwork title for verification
                    foreach (var artwork in cachedResponse.data)
                    {
                        Debug.Log($"Artwork: {artwork.Title} (Order: {artwork.Order})");
                    }
                }
                
                // Invoke success callback
                OnDataLoaded?.Invoke(cachedResponse);
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Error parsing JSON: {e.Message}");
                OnError?.Invoke(e.Message);
            }
        }
    }
    
    /// <summary>
    /// Get the full URL for an image
    /// </summary>
    public string GetImageURL(string relativeURL)
    {
        if (string.IsNullOrEmpty(relativeURL))
        {
            Debug.LogWarning("Image URL is null or empty");
            return null;
        }
        
        // If URL already has http, return as-is
        if (relativeURL.StartsWith("http"))
        {
            return relativeURL;
        }
        
        // Otherwise prepend the base URL
        return strapiBaseURL + relativeURL;
    }
    
    /// <summary>
    /// Get artworks sorted by Order field
    /// </summary>
    public ArtworkData[] GetSortedArtworks()
    {
        if (cachedResponse == null || cachedResponse.data == null)
        {
            Debug.LogWarning("No data cached yet");
            return null;
        }
        
        // Create a copy and sort by Order
        ArtworkData[] sorted = new ArtworkData[cachedResponse.data.Length];
        System.Array.Copy(cachedResponse.data, sorted, cachedResponse.data.Length);
        System.Array.Sort(sorted, (a, b) => a.Order.CompareTo(b.Order));
        
        return sorted;
    }
    
    /// <summary>
    /// Get a specific artwork by ID
    /// </summary>
    public ArtworkData GetArtworkByID(int id)
    {
        if (cachedResponse == null || cachedResponse.data == null)
        {
            return null;
        }
        
        foreach (var artwork in cachedResponse.data)
        {
            if (artwork.id == id)
            {
                return artwork;
            }
        }
        
        return null;
    }

    IEnumerator TestAfterDelay()
    {
    yield return new WaitForSeconds(2f);
    
    // Test sorted artworks
    var sorted = GetSortedArtworks();
    Debug.Log($"First artwork by order: {sorted[0].Title}");
    
    // Test image URL
    if (sorted[0].Images != null && sorted[0].Images.Length > 0)
    {
        string fullURL = GetImageURL(sorted[0].Images[0].url);
        Debug.Log($"Full image URL: {fullURL}");
    }

    }   
}
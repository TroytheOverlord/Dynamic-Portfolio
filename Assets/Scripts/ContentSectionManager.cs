using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ContentSectionManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private StrapiAPIClient apiClient;
    
    [Header("Section Prefab")]
    [SerializeField] private GameObject sectionPrefab; // We'll create this next
    
    [Header("Layout Settings")]
    [SerializeField] private float sectionWidth = 3f;
    [SerializeField] private float sectionHeight = 4f;
    [SerializeField] private float spacing = 0.5f;
    [SerializeField] private int sectionsPerRow = 3;
    
    [Header("Debug")]
    [SerializeField] private bool autoGenerate = true;
    
    // Keep track of generated sections
    private List<ContentSection> sections = new List<ContentSection>();
    
    void Start()
    {
        // Subscribe to API client's data loaded event
        if (apiClient != null)
        {
            apiClient.OnDataLoaded += HandleDataLoaded;
        }
        else
        {
            Debug.LogError("StrapiAPIClient reference is missing!");
        }
    }
    
    /// <summary>
    /// Called when Strapi data is successfully loaded
    /// </summary>
    private void HandleDataLoaded(StrapiResponse response)
    {
        Debug.Log($"Data loaded: {response.data.Length} artworks");
        
        if (autoGenerate)
        {
            GenerateSections(response);
        }
    }
    
    /// <summary>
    /// Main function: Generate sections based on artwork data
    /// </summary>
    public void GenerateSections(StrapiResponse response)
    {
        // Clear any existing sections first
        ClearSections();
        
        // Get sorted artworks by Order field
        ArtworkData[] artworks = apiClient.GetSortedArtworks();
        
        if (artworks == null || artworks.Length == 0)
        {
            Debug.LogWarning("No artworks to display");
            return;
        }
        
        Debug.Log($"Generating {artworks.Length} sections...");
        
        // Generate a section for each artwork
        for (int i = 0; i < artworks.Length; i++)
        {
            CreateSection(artworks[i], i);
        }
        
        Debug.Log($"Successfully generated {sections.Count} sections");

        StartCoroutine(LogStatisticsAfterDelay());
    }
    
    /// <summary>
    /// Create a single section at the correct position
    /// </summary>
    private void CreateSection(ArtworkData artwork, int index)
    {
        // Calculate position based on index
        Vector3 position = CalculateSectionPosition(index);
        
        // Instantiate the section prefab
        GameObject sectionObj = Instantiate(sectionPrefab, position, Quaternion.identity, transform);
        sectionObj.name = $"Section_{index}_{artwork.Title}";
        
        // Get the ContentSection component and initialize it
        ContentSection section = sectionObj.GetComponent<ContentSection>();
        if (section != null)
        {
            section.Initialize(artwork, index, apiClient);
            sections.Add(section);
        }
        else
        {
            Debug.LogError("Section prefab is missing ContentSection component!");
        }
    }
    
    /// <summary>
    /// Calculate position for a section based on its index
    /// Grid layout: arranges sections in rows
    /// </summary>
    private Vector3 CalculateSectionPosition(int index)
    {
        // Calculate row and column
        int row = index / sectionsPerRow;
        int col = index % sectionsPerRow;
        
        // Calculate position
        float x = col * (sectionWidth + spacing);
        float y = -row * (sectionHeight + spacing);
        float z = 0f;
        
        // Center the grid
        float totalWidth = sectionsPerRow * (sectionWidth + spacing) - spacing;
        x -= totalWidth / 2f;
        
        return new Vector3(x, y, z);
    }
    
    /// <summary>
    /// Clear all generated sections
    /// </summary>
    public void ClearSections()
    {
        foreach (var section in sections)
        {
            if (section != null)
            {
                Destroy(section.gameObject);
            }
        }
        sections.Clear();
        
        Debug.Log("Cleared all sections");
    }
    
    /// <summary>
    /// Public method to manually trigger regeneration
    /// </summary>
    public void RefreshSections()
    {
        if (apiClient != null && apiClient.CachedResponse != null)
        {
            GenerateSections(apiClient.CachedResponse);
        }
        else
        {
            Debug.LogWarning("No cached data available. Fetch from API first.");
        }
    }
    
    void OnDestroy()
    {
        // Unsubscribe from events
        if (apiClient != null)
        {
            apiClient.OnDataLoaded -= HandleDataLoaded;
        }
    }

    /// <summary>
/// Get statistics about generated sections
/// </summary>
    public void LogSectionStatistics()
    {
        if (sections.Count == 0)
        {
            Debug.Log("No sections generated yet");
            return;
        }
        
        int loadedImages = 0;
        int errorImages = 0;
        int loadingImages = 0;
        int featuredCount = 0;
        
        foreach (var section in sections)
        {
            if (section == null) continue;
            
            // Check image state
            var state = section.GetImageState();
            switch (state)
            {
                case ContentSection.ImageState.Loaded:
                    loadedImages++;
                    break;
                case ContentSection.ImageState.Error:
                    errorImages++;
                    break;
                case ContentSection.ImageState.Loading:
                    loadingImages++;
                    break;
            }
            
            // Check if featured
            var data = section.GetArtworkData();
            if (data.Metadata != null && data.Metadata.featured)
            {
                featuredCount++;
            }
        }
        
        Debug.Log("=== Section Statistics ===");
        Debug.Log($"Total Sections: {sections.Count}");
        Debug.Log($"Images Loaded: {loadedImages}");
        Debug.Log($"Images Failed: {errorImages}");
        Debug.Log($"Images Loading: {loadingImages}");
        Debug.Log($"Featured Artworks: {featuredCount}");
        Debug.Log("========================");
    }

    private IEnumerator LogStatisticsAfterDelay()
    {
        yield return new WaitForSeconds(3f); 
        LogSectionStatistics();
    }
}
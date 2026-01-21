using UnityEngine;

[CreateAssetMenu(fileName = "ProjectConfig", menuName = "Portfolio/Project Config")]
public class ProjectConfig : ScriptableObject
{
    [Header("API Settings")]
    public string strapiBaseURL = "http://localhost:1337";
    public string apiEndpoint = "/api/edrex-artworks";
    public bool autoFetchOnStart = true;
    
    [Header("Layout Settings")]
    public float sectionWidth = 3f;
    public float sectionHeight = 4f;
    public float spacing = 0.5f;
    public int sectionsPerRow = 3;
    
    
    public enum ImageQuality { Thumbnail, Small, Medium, Large, Original }
    public ImageQuality preferredImageQuality = ImageQuality.Small;
    
    [Header("Visual Settings")]
    public float featuredScale = 1.2f;
    public Color featuredTitleColor = new Color(1f, 0.84f, 0f);
    public Color loadingColor = new Color(0.8f, 0.8f, 0.8f);
    public Color errorColor = new Color(1f, 0.3f, 0.3f);
    
    [Header("Performance")]
    public int maxConcurrentImageLoads = 3;
    public float imageLoadTimeout = 10f;
    
    [Header("Debug")]
    public bool enableDebugLogs = true;
    public bool showSectionStatistics = true;
    
    /// <summary>
    /// Get the full API URL
    /// </summary>
    public string GetFullAPIURL()
    {
        return strapiBaseURL + apiEndpoint + "?populate=*";
    }
    
    /// <summary>
    /// Get image URL for a specific quality
    /// </summary>
    public string GetImageURL(ImageData imageData, string baseURL)
    {
        if (imageData == null) return null;
        
        string relativeURL = null;
        
        switch (preferredImageQuality)
        {
            case ImageQuality.Thumbnail:
                relativeURL = imageData.formats?.thumbnail?.url;
                break;
            case ImageQuality.Small:
                relativeURL = imageData.formats?.small?.url;
                break;
            case ImageQuality.Medium:
                relativeURL = imageData.formats?.medium?.url;
                break;
            case ImageQuality.Large:
                relativeURL = imageData.formats?.large?.url;
                break;
            case ImageQuality.Original:
                relativeURL = imageData.url;
                break;
        }
        
        // Fallback to original if preferred quality not available
        if (string.IsNullOrEmpty(relativeURL))
        {
            relativeURL = imageData.url;
        }
        
        return string.IsNullOrEmpty(relativeURL) ? null : baseURL + relativeURL;
    }
}
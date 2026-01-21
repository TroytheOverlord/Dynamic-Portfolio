using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using TMPro; 

public class ContentSection : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshPro titleText;
    [SerializeField] private TextMeshPro descriptionText;
    [SerializeField] private TextMeshPro metadataText;
    [SerializeField] private MeshRenderer imageRenderer;
    
    [Header("Settings")]
    [SerializeField] private bool useSmallImage = true; // Use 'small' format from Strapi
    [SerializeField] private Color loadingColor = new Color(0.8f, 0.8f, 0.8f);
    [SerializeField] private Color errorColor = new Color(1f, 0.3f, 0.3f);

    [Header("Debug")]
    [SerializeField] private bool showDebugInfo = true;
    
    // Data
    private ArtworkData artworkData;
    private int sectionIndex;
    private StrapiAPIClient apiClient;
    
    // State tracking
    public enum ImageState { Loading, Loaded, Error }
    public ImageState currentImageState = ImageState.Loading;
    
    /// <summary>
    /// Initialize this section with artwork data
    /// </summary>
    public void Initialize(ArtworkData data, int index, StrapiAPIClient client)
    {
        artworkData = data;
        sectionIndex = index;
        apiClient = client;
        
        // Set loading state initially
        SetImageLoadingState();
        
        // Populate the section
        PopulateContent();
    }
    
    /// <summary>
    /// Set the image plane to show loading state
    /// </summary>
    private void SetImageLoadingState()
    {
        if (imageRenderer != null && imageRenderer.material != null)
        {
            imageRenderer.material.color = loadingColor;
        }
    }
    
    /// <summary>
    /// Set the image plane to show error state
    /// </summary>
    private void SetImageErrorState()
    {
        if (imageRenderer != null && imageRenderer.material != null)
        {
            imageRenderer.material.color = errorColor;
            currentImageState = ImageState.Error;
        }
    }
    
    /// <summary>
    /// Fill this section with content from the artwork data
    /// </summary>
    private void PopulateContent()
    {
        // Set title
        if (titleText != null)
        {
            titleText.text = artworkData.Title;
            titleText.fontStyle = FontStyles.Bold;
        }
        
        // Set description
        if (descriptionText != null)
        {
            descriptionText.text = artworkData.Description;
        }
        
        // Set metadata
        if (metadataText != null)
        {
            metadataText.text = FormatMetadata();
        }
        
        // Load image
        if (imageRenderer != null && artworkData.Images != null && artworkData.Images.Length > 0)
        {
            LoadImage();
        }
        else
        {
            Debug.LogWarning($"Section {sectionIndex}: No images available for {artworkData.Title}");
            SetImageErrorState();
        }
        
        if (showDebugInfo)
        {
            Debug.Log($"Section {sectionIndex} populated: {artworkData.Title}");
        }
    }
    
    /// <summary>
    /// Format metadata into readable string
    /// </summary>
    private string FormatMetadata()
    {
        if (artworkData.Metadata == null)
        {
            return "";
        }
        
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        
        // Year
        if (artworkData.Metadata.year > 0)
        {
            sb.Append(artworkData.Metadata.year);
        }
        
        // Medium
        if (!string.IsNullOrEmpty(artworkData.Metadata.medium))
        {
            if (sb.Length > 0) sb.Append(" • ");
            sb.Append(artworkData.Metadata.medium);
        }
        
        // Tags
        if (artworkData.Metadata.tags != null && artworkData.Metadata.tags.Length > 0)
        {
            if (sb.Length > 0) sb.Append("\n");
            sb.Append("Tags: ");
            sb.Append(string.Join(", ", artworkData.Metadata.tags));
        }
        
        // Dimensions
        if (!string.IsNullOrEmpty(artworkData.Metadata.dimensions))
        {
            if (sb.Length > 0) sb.Append("\n");
            sb.Append(artworkData.Metadata.dimensions);
        }
        
        // Featured indicator
        if (artworkData.Metadata.featured)
        {
            if (sb.Length > 0) sb.Append("\n");
            sb.Append("⭐ Featured");
        }
        
        return sb.ToString();
    }
    
    /// <summary>
    /// Load the image from Strapi
    /// </summary>
    private void LoadImage()
    {
        string imageURL = GetImageURL();
        
        if (string.IsNullOrEmpty(imageURL))
        {
            Debug.LogWarning($"No valid image URL for {artworkData.Title}");
            SetImageErrorState();
            return;
        }
        
        StartCoroutine(LoadImageCoroutine(imageURL));
    }
    
    /// <summary>
    /// Get the appropriate image URL based on settings
    /// </summary>
    private string GetImageURL()
    {
        ImageData firstImage = artworkData.Images[0];
        
        // Check if image format is supported
        string extension = System.IO.Path.GetExtension(firstImage.url).ToLower();
        if (extension == ".nef" || extension == ".raw" || extension == ".cr2")
        {
            Debug.LogWarning($"Unsupported image format: {extension} for {artworkData.Title}");
            return null;
        }
        
        // Try to use small format if available, otherwise use original
        if (useSmallImage && firstImage.formats != null && firstImage.formats.small != null)
        {
            return apiClient.GetImageURL(firstImage.formats.small.url);
        }
        
        return apiClient.GetImageURL(firstImage.url);
    }
    
    /// <summary>
    /// Coroutine to download and apply the image texture
    /// </summary>
    private IEnumerator LoadImageCoroutine(string url)
    {
        if (showDebugInfo)
        {
            Debug.Log($"Loading image for {artworkData.Title} from: {url}");
        }
        
        using (UnityWebRequest request = UnityWebRequestTexture.GetTexture(url))
        {
            // Set a timeout
            request.timeout = 10;
            
            yield return request.SendWebRequest();
            
            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"Failed to load image for {artworkData.Title}: {request.error}");
                SetImageErrorState();
                yield break;
            }
            
            // Get the texture
            Texture2D texture = DownloadHandlerTexture.GetContent(request);
            
            // Apply to material
            if (imageRenderer != null && imageRenderer.material != null)
            {
                imageRenderer.material.mainTexture = texture;
                imageRenderer.material.color = Color.white; // Reset color to show image properly
                currentImageState = ImageState.Loaded;
                
                if (showDebugInfo)
                {
                    Debug.Log($"✓ Image loaded for {artworkData.Title}");
                }
            }
        }
    }
    
    /// <summary>
    /// Get the current state of this section
    /// </summary>
    public ImageState GetImageState()
    {
        return currentImageState;
    }
    
    /// <summary>
    /// Get the artwork data for this section
    /// </summary>
    public ArtworkData GetArtworkData()
    {
        return artworkData;
    }
}

using UnityEngine;
using TMPro;

public class SectionVisualEnhancer : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ContentSection contentSection;
    [SerializeField] private Transform sectionTransform;
    [SerializeField] private TextMeshPro titleText;
    
    [Header("Featured Settings")]
    [SerializeField] private float featuredScale = 1.2f;
    [SerializeField] private Color featuredTitleColor = new Color(1f, 0.84f, 0f); // Gold
    [SerializeField] private float pulseSpeed = 1f;
    [SerializeField] private float pulseAmount = 0.05f;
    
    private bool isFeatured = false;
    private Vector3 originalScale;
    private float pulseTimer = 0f;
    
    void Start()
    {
        if (sectionTransform == null)
        {
            sectionTransform = transform;
        }
        
        originalScale = sectionTransform.localScale;
        
        // Check if featured after a short delay (to let ContentSection initialize)
        Invoke(nameof(CheckFeaturedStatus), 0.5f);
    }
    
    void CheckFeaturedStatus()
    {
        if (contentSection == null) return;
        
        ArtworkData data = contentSection.GetArtworkData();
        if (data != null && data.Metadata != null && data.Metadata.featured)
        {
            ApplyFeaturedStyle();
        }
    }
    
    void ApplyFeaturedStyle()
    {
        isFeatured = true;
        
        // Scale up
        sectionTransform.localScale = originalScale * featuredScale;
        
        // Change title color
        if (titleText != null)
        {
            titleText.color = featuredTitleColor;
        }
        
        Debug.Log($"Applied featured style to {contentSection.GetArtworkData().Title}");
    }
    
    void Update()
    {
        if (isFeatured)
        {
            // Gentle pulsing animation
            pulseTimer += Time.deltaTime * pulseSpeed;
            float pulse = Mathf.Sin(pulseTimer) * pulseAmount;
            sectionTransform.localScale = originalScale * featuredScale * (1f + pulse);
        }
    }
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class StrapiResponse
{
    public ArtworkData[] data;
    public MetaData meta;
}

[System.Serializable]
public class ArtworkData
{
    public int id;
    public string documentId;
    public string Title;           
    public string Description;     
    public int Order;              
    public ArtworkMetadata Metadata; 
    public ImageData[] Images;     
}

[System.Serializable]
public class ArtworkMetadata
{
    public string[] tags;
    public int year;
    public string medium;
    public string dimensions;
    public bool featured;
    public string[] colors;
    public string software;
}

[System.Serializable]
public class ImageData
{
    public int id;
    public string name;
    public string alternativeText;
    public int width;
    public int height;
    public ImageFormats formats;
    public string url;              // Main image URL
}

[System.Serializable]
public class ImageFormats
{
    public ImageFormat thumbnail;
    public ImageFormat small;
    public ImageFormat medium;
    public ImageFormat large;
}

[System.Serializable]
public class ImageFormat
{
    public string url;
    public int width;
    public int height;
}

[System.Serializable]
public class MetaData
{
    public PaginationData pagination;
}

[System.Serializable]
public class PaginationData
{
    public int page;
    public int pageSize;
    public int pageCount;
    public int total;
}

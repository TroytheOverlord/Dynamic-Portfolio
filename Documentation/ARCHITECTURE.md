# System Architecture

## Overview

The Dynamic Portfolio System uses a headless CMS (Strapi) to manage content that is dynamically rendered by a Unity WebGL application.

---

## High-Level Architecture

```
┌─────────────┐         ┌──────────────┐         ┌─────────────────┐
│   Strapi    │ ◄─API─► │    Unity     │ ◄─────► │   Web Browser   │
│     CMS     │         │    WebGL     │         │   (End User)    │
└─────────────┘         └──────────────┘         └─────────────────┘
      │                        │
      │                        │
   Content                  Renders
   Storage                  Visuals
```

---

## Components

### 1. Strapi CMS (Backend)
**Purpose:** Content management and storage

**Location:** `~/my-strapi-project/` (local) or cloud deployment

**Key Features:**
- REST API server
- Admin panel for content management
- Media storage (images)
- SQLite database (local) or PostgreSQL (production)
- User authentication

**Content Type:**
- **EdrexArtwork** - Custom content type for portfolio pieces

**API Endpoint:**
```
http://localhost:1337/api/edrex-artworks?populate=*
```

---

### 2. Unity WebGL Application (Frontend)
**Purpose:** Visual presentation layer

**Location:** `Plane-Cylinder Stage 1/` Unity project

**Key Scripts:**

**StrapiAPIClient.cs**
- Fetches data from Strapi REST API
- Parses JSON responses
- Caches artwork data
- Fires events when data loads

**ContentSectionManager.cs**
- Generates section GameObjects based on data count
- Calculates grid layout positions
- Manages section lifecycle
- Updates camera boundaries

**ContentSection.cs**
- Represents individual artwork display
- Loads images asynchronously
- Displays text (title, description, metadata)
- Handles loading/error states

**CameraController.cs**
- User navigation (WASD, arrows)
- Zoom controls (scroll wheel)
- Dynamic boundary calculation
- Smooth camera movement

**RefreshController.cs**
- Manual content refresh (R key)
- Triggers API re-fetch
- Updates display without restart

**ProjectConfig.cs (ScriptableObject)**
- Centralized configuration
- API endpoints
- Layout settings
- Visual styling

---

## Data Flow

### Application Startup

```
1. Unity WebGL loads in browser
   ↓
2. StrapiAPIClient.Start() executes
   ↓
3. HTTP GET request to Strapi API
   ↓
4. Strapi returns JSON with all artworks
   ↓
5. JSON parsed into C# ArtworkData objects
   ↓
6. OnDataLoaded event fires
   ↓
7. ContentSectionManager receives event
   ↓
8. Sections generated (one per artwork)
   ↓
9. Each ContentSection loads its image
   ↓
10. Portfolio displayed to user
```

### Adding New Artwork

```
1. User adds artwork in Strapi admin
   ↓
2. Clicks "Save" then "Publish"
   ↓
3. Content stored in Strapi database
   ↓
4. User presses R in WebGL
   ↓
5. RefreshController triggers API fetch
   ↓
6. New JSON data retrieved (now with new artwork)
   ↓
7. ContentSectionManager clears old sections
   ↓
8. Generates new sections (N+1 sections now)
   ↓
9. New artwork appears in grid
   ↓
10. Camera boundaries update automatically
```

---

## Data Structures

### Strapi API Response

```json
{
  "data": [
    {
      "id": 7,
      "documentId": "...",
      "Title": "Cascade",
      "Description": "Various boxes...",
      "Order": 0,
      "Metadata": {
        "tags": ["sketch"],
        "year": 2024
      },
      "Images": [
        {
          "id": 12,
          "url": "/uploads/cascade_01_02_59_09.jpg",
          "formats": {
            "thumbnail": {...},
            "small": {...},
            "medium": {...},
            "large": {...}
          }
        }
      ]
    }
  ],
  "meta": {
    "pagination": {...}
  }
}
```

### Unity C# Classes

```csharp
StrapiResponse
├── data: ArtworkData[]
└── meta: MetaData

ArtworkData
├── id: int
├── Title: string
├── Description: string
├── Order: int
├── Metadata: ArtworkMetadata
└── Images: ImageData[]

ArtworkMetadata
├── tags: string[]
├── year: int
├── medium: string
├── featured: bool
└── (other optional fields)

ImageData
├── url: string
├── formats: ImageFormats
│   ├── thumbnail
│   ├── small
│   ├── medium
│   └── large
└── (dimensions, etc.)
```

---

## Section Generation Algorithm

```
For each artwork in sorted array (by Order field):
  1. Calculate grid position
     - Row = index / sectionsPerRow
     - Column = index % sectionsPerRow
     - X = column * (sectionWidth + spacing)
     - Y = -row * (sectionHeight + spacing)
  
  2. Instantiate SectionPrefab at position
  
  3. Initialize section with artwork data
  
  4. Section loads its image asynchronously
  
  5. Add to sections list
```

---

## Camera Boundary Calculation

```
totalRows = ceil(artworkCount / sectionsPerRow)
gridWidth = sectionsPerRow * (sectionWidth + spacing)
gridHeight = totalRows * (sectionHeight + spacing)

minX = -(gridWidth / 2) - padding
maxX = (gridWidth / 2) + padding
maxY = (sectionHeight / 2) + padding
minY = -(gridHeight - sectionHeight/2) - padding
```

Camera is constrained to these boundaries to prevent viewing empty space.

---

## File Organization

### Unity Project Structure

```
Assets/
├── Scenes/
│   └── SampleScene.unity          # Main scene
├── Scripts/
│   ├── ArtworkData.cs             # Data models
│   ├── StrapiAPIClient.cs         # API client
│   ├── ContentSectionManager.cs   # Section generator
│   ├── ContentSection.cs          # Individual section
│   ├── CameraController.cs        # Camera navigation
│   ├── RefreshController.cs       # Manual refresh
│   └── ProjectConfig.cs           # Configuration
├── Prefabs/
│   └── SectionPrefab.prefab       # Section template
└── Editor/
    └── BuildScript.cs             # Build automation
```

### Strapi Project Structure

```
my-strapi-project/
├── config/
│   ├── database.js                # Database config
│   ├── server.js                  # Server config
│   └── middlewares.js             # CORS, etc.
├── src/
│   └── api/
│       └── edrex-artwork/         # Content type definition
│           ├── content-types/
│           └── routes/
├── public/
│   └── uploads/                   # User-uploaded images
├── database/
│   └── data.db                    # SQLite database
└── package.json                   # Dependencies
```

---

## Communication Patterns

### Event-Driven Architecture

```
StrapiAPIClient
  ↓ (fires)
OnDataLoaded event
  ↓ (listened by)
ContentSectionManager
  ↓ (generates)
ContentSection instances
  ↓ (each loads)
Individual images
```

This loose coupling means components don't directly depend on each other.

---

## Configuration

All configurable settings are in `ProjectConfig` ScriptableObject:

**API Settings:**
- Base URL
- Endpoint path
- Auto-fetch on start

**Layout Settings:**
- Section dimensions
- Grid spacing
- Sections per row

**Visual Settings:**
- Colors (loading, error, featured)
- Featured artwork scale
- Image quality preference

**Performance:**
- Image load timeout
- Max concurrent loads

Changes to ProjectConfig apply without code modification.

---

## Performance Considerations

**Async Loading:**
- Images load asynchronously (non-blocking)
- Uses UnityWebRequest with coroutines
- Parallel downloads for multiple images

**Memory Management:**
- Sections destroyed and regenerated on refresh
- Old textures released from memory
- No memory leaks in testing

**WebGL Constraints:**
- Build size: ~45-50 MB compressed
- Initial load: 5-10 seconds
- Subsequent loads: <2 seconds (cached)

**Optimization:**
- Uses "small" image format by default (500px)
- Larger formats available if needed
- Texture compression enabled

---

## Security

**API Access:**
- Public read-only access to published content
- No authentication required for viewing
- Admin panel requires login

**CORS:**
- Configured to allow WebGL origin
- Whitelist specific domains in production

**Content Control:**
- Draft/Publish workflow in Strapi
- Unpublished content not accessible via API

---

## Extensibility

### Easy to Add:
- New metadata fields (JSON structure)
- More artworks (unlimited)
- New admin users (Strapi built-in)

### Medium Difficulty:
- New layout modes
- Click interactions
- Filtering/search

### Complex:
- Real-time updates (WebSocket)
- Multi-language support
- Video content

---

## Technology Stack

**Frontend:**
- Unity 2021.3+ LTS
- C# scripting
- TextMeshPro for text
- WebGL build target

**Backend:**
- Strapi 4.x (Node.js)
- SQLite (local) / PostgreSQL (production)
- REST API

**Deployment:**
- Railway.app / Heroku (Strapi)
- Netlify / Vercel (WebGL)

---

## Design Decisions

**Why Strapi?**
- Open-source and free
- Easy admin interface
- RESTful API out of the box
- Flexible content modeling

**Why Unity WebGL?**
- 3D capabilities for future features
- Cross-platform (any browser)
- Rich interaction possibilities
- Client requirement

**Why SQLite locally?**
- No setup required
- Single file database
- Easy to backup/share

**Why event-driven architecture?**
- Loose coupling
- Easier testing
- Modular components
- Future-proof

---

## Known Limitations

1. **WebGL-specific:**
   - No threading support
   - Larger file size than native web
   - Initial load time

2. **Content:**
   - Image formats only (no video in Phase 1)
   - No real-time sync (manual refresh)

3. **UI:**
   - Desktop-optimized controls
   - Mobile works but not optimal

4. **Scale:**
   - Tested up to 20 artworks
   - Performance untested beyond 100

---

## Future Architecture Considerations

**Phase 2 Enhancements:**
- Cylinder implementation (3D layout)
- Click interactions
- Detail views
- Mobile optimization

**Potential Additions:**
- WebSocket for real-time updates
- CDN for image delivery
- Progressive image loading
- Caching strategies
- Analytics integration

---

**Last Updated:** January 20, 2026  
**Version:** Phase 1 (Plane Prototype)

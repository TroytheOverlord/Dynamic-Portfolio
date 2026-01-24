# Setup Guide - Dynamic Portfolio System

Complete instructions for setting up the project independently.

---

## 📋 Prerequisites

### Required Software
- **Unity Hub** - Download from unity.com
- **Unity Editor 2021.3 LTS** (or newer)
- **Node.js 16+** - Download from nodejs.org
- **Git** - Download from git-scm.com
- **Code Editor** - VS Code recommended

### Recommended
- **Modern browser** - Chrome, Firefox, or Safari
- **Postman** - For API testing (optional)

---

## 🚀 Part 1: Strapi Setup

### Step 1: Install Strapi

```bash
# Navigate to project directory
cd Dynamic-Portfolio

# Navigate to Strapi folder
cd Strapi

# Install dependencies
npm install

# Start Strapi in development mode
npm run develop
```

Strapi will open at `http://localhost:1337/admin`

### Step 2: Create Admin Account

On first run:
1. Fill in admin credentials:
   - Username: (your choice)
   - Email: (your email)
   - Password: (min 8 characters)
2. Click "Let's start"

### Step 3: Configure Content Type

**If not already configured:**

1. Go to **Content-Type Builder** (left sidebar)
2. Click **"Create new collection type"**
3. Name: `EdrexArtwork`
4. Click **Continue**

**Add Fields:**

| Field Name | Type | Settings |
|-----------|------|----------|
| Title | Text | Required, Short text |
| Description | Rich Text | Required |
| Order | Number | Required, Integer format |
| Images | Media | Required, Multiple files |
| Metadata | JSON | Not required |

5. Click **Save**
6. Strapi will restart automatically

### Step 4: Set Permissions

1. Go to **Settings** → **Users & Permissions Plugin** → **Roles**
2. Click **Public**
3. Scroll to **EdrexArtwork**
4. Check boxes: ☑ `find` and ☑ `findOne`
5. Click **Save**

### Step 5: Add Sample Content

1. Go to **Content Manager** → **EdrexArtwork**
2. Click **"Create new entry"**
3. Fill in:
   - Title: "Sample Artwork"
   - Description: "This is a test artwork"
   - Order: 0
   - Upload an image
   - Metadata (optional):
     ```json
     {
       "tags": ["sample", "test"],
       "year": 2026
     }
     ```
4. Click **Save**
5. Click **Publish** (top right)

Repeat to create 3-5 sample entries.

### Step 6: Test API

Open browser and navigate to:
```
http://localhost:1337/api/edrex-artworks?populate=*
```

You should see JSON with your artworks. ✅

---

## 🎮 Part 2: Unity Setup

### Step 1: Clone/Download Project

```bash
git clone https://github.com/yourusername/Dynamic-Portfolio.git
cd Dynamic-Portfolio
```

Or download ZIP and extract.

### Step 2: Open in Unity

1. Open **Unity Hub**
2. Click **Add** (or **Open**)
3. Navigate to project folder
4. Select folder and click **Open**
5. Unity will import assets (5-10 minutes first time)

### Step 3: Verify Configuration

1. **Check ProjectConfig:**
   - In Project window, find `ProjectConfig` ScriptableObject
   - Verify settings:
     - Strapi Base URL: `http://localhost:1337`
     - API Endpoint: `/api/edrex-artworks`
     - Auto Fetch On Start: ✅ Checked

2. **Check Scene Setup:**
   - Open `Scenes/SampleScene`
   - Verify these GameObjects exist:
     - Main Camera (with CameraController)
     - ContentManager (with ContentSectionManager)
     - StrapiManager (with StrapiAPIClient)
     - RefreshController

3. **Check References:**
   - Select **StrapiManager**
   - Verify `config` field has ProjectConfig assigned
   - Select **ContentManager**
   - Verify `apiClient` and `sectionPrefab` are assigned

### Step 4: Test in Unity Editor

1. **Ensure Strapi is running:**
   ```bash
   cd Strapi
   npm run develop
   ```

2. **In Unity, press Play**

3. **Check Console:**
   - Should see: "Fetching data from..."
   - Should see: "Successfully parsed X artworks"
   - Should see: "Section X populated: [Title]"

4. **Check Game View:**
   - Artworks should display in grid
   - Use WASD to pan camera
   - Press R to refresh

If everything works: ✅ Ready to build!

---

## 🌐 Part 3: WebGL Build

### Step 1: Configure Build Settings

1. **File → Build Settings**
2. **Switch Platform:**
   - Select **WebGL**
   - Click **Switch Platform** (wait for reimport)
3. **Player Settings:**
   - Company Name: "Edrex Fontanilla"
   - Product Name: "Dynamic Portfolio"
   - Compression Format: `Brotli` or `Gzip`
   - Enable Exceptions: `Explicitly Thrown Exceptions Only`

### Step 2: Create Build

1. **In Build Settings, click "Build And Run"**
2. **Create build folder:**
   - Create: `Builds/WebGL/Production/`
   - Select this folder
3. **Wait for build** (10-20 minutes)
4. **Unity will open browser automatically**

### Step 3: Test WebGL Build

1. **Verify Strapi is still running**
2. **In browser:**
   - Check artworks display
   - Test camera controls (WASD, scroll)
   - Press R to refresh
   - Open console (F12) - check for errors

---

## 🔧 Part 4: CORS Configuration

If you see CORS errors in browser console:

### Update Strapi CORS Settings

1. **Stop Strapi** (Ctrl+C in terminal)

2. **Edit:** `Strapi/config/middlewares.js`

3. **Replace with:**
```javascript
module.exports = [
  'strapi::logger',
  'strapi::errors',
  'strapi::security',
  {
    name: 'strapi::cors',
    config: {
      enabled: true,
      origin: [
        'http://localhost:8000',
        'http://localhost:1337',
        'http://127.0.0.1:8000',
        'http://localhost:55831', // Unity's default WebGL port
        '*' // Allow all (development only!)
      ],
      credentials: true,
      headers: ['Content-Type', 'Authorization', 'Origin', 'Accept'],
    },
  },
  'strapi::poweredBy',
  'strapi::query',
  'strapi::body',
  'strapi::session',
  'strapi::favicon',
  'strapi::public',
];
```

4. **Save and restart Strapi:**
```bash
npm run develop
```

5. **Refresh WebGL build** (Cmd+Shift+R / Ctrl+Shift+F5)

---

## 📦 Part 5: Making It Shareable

### Option A: Package for Local Use

**Create a distribution package:**

```bash
# Create folder structure
mkdir DynamicPortfolio-Distribution
cd DynamicPortfolio-Distribution

# Copy necessary files
cp -r ../Strapi ./Strapi
cp -r ../Builds/WebGL/Production ./WebGL-Build
cp ../README.md ./README.md
```

**Create a simple README-QUICKSTART.md:**

```markdown
# Quick Start Guide

## 1. Start Strapi
cd Strapi
npm install
npm run develop

## 2. Run WebGL Build
Open Unity and use "Build And Run"
Or serve manually:
cd WebGL-Build
python3 -m http.server 8000

Open browser: http://localhost:8000

## 3. Add Artworks
Go to http://localhost:1337/admin
Content Manager → EdrexArtwork → Create new entry
Press R in browser to refresh
```

**Zip it:**
```bash
zip -r DynamicPortfolio-Distribution.zip DynamicPortfolio-Distribution/
```

Send this ZIP to client.

---

### Option B: Cloud Deployment

For client to manage independently:

**Deploy Strapi (Choose one):**

1. **Railway.app** (Easiest)
   - Create account at railway.app
   - New Project → Deploy from GitHub
   - Select Strapi folder
   - Railway auto-detects and deploys
   - Copy provided URL (e.g., `https://yourapp.railway.app`)

2. **Heroku**
   - Create Heroku account
   - Install Heroku CLI
   - Deploy Strapi following official guide
   - Copy app URL

3. **Render.com**
   - Create account
   - New Web Service
   - Connect GitHub repo
   - Deploy

**Update Unity for Production:**

1. **Edit ProjectConfig:**
   - Strapi Base URL: `https://yourapp.railway.app`
   
2. **Rebuild WebGL**

3. **Deploy WebGL to:**
   - **Netlify** - Drag & drop build folder
   - **Vercel** - Connect GitHub, auto-deploy
   - **GitHub Pages** - Push to gh-pages branch

**Update Strapi CORS:**
```javascript
origin: [
  'https://your-netlify-site.netlify.app',
  // Add your production WebGL URL
],
```

---

## 🎬 Part 6: Client Independence

### For Client to Manage Artworks:

**Give client access to:**

1. **Strapi Admin Panel**
   - URL: `http://localhost:1337/admin` (local)
   - Or: `https://yourapp.railway.app/admin` (cloud)
   - Login credentials you created

2. **Simple Instructions:**

```
HOW TO ADD NEW ARTWORK:

1. Go to Strapi admin panel
2. Click "Content Manager" → "EdrexArtwork"
3. Click "Create new entry"
4. Fill in:
   - Title: Your artwork title
   - Description: About the artwork
   - Order: Next number (0, 1, 2, 3...)
   - Upload image (JPG or PNG)
   - Metadata (optional):
     {
       "tags": ["tag1", "tag2"],
       "year": 2026,
       "medium": "Digital Art"
     }
5. Click "Save"
6. Click "Publish" (top right)
7. Refresh portfolio website (press R key)
8. New artwork appears!
```

**No Unity knowledge required!** ✅

---

## 🔐 Security for Production

### Strapi Security

1. **Change default settings:**
   - Admin path: Move from `/admin` to custom path
   - Strong passwords
   - Enable 2FA

2. **Environment variables:**
   ```bash
   # Create .env file in Strapi folder
   DATABASE_CLIENT=postgres
   DATABASE_HOST=your-db-host
   DATABASE_PORT=5432
   # etc...
   ```

3. **Restrict CORS:**
   - Remove `'*'` from allowed origins
   - Only whitelist your production URL

### Unity Build

1. **Remove debug logs:**
   - Set `config.enableDebugLogs = false`
   - Rebuild

2. **Minify code:**
   - Player Settings → Publishing Settings
   - Enable code stripping

---

## 📊 Monitoring

### Track Usage

**Strapi Analytics:**
- Built-in admin panel shows content stats
- See number of API calls
- Monitor uploads

**Google Analytics (Optional):**
- Add tracking code to WebGL template
- Track page views, interactions

---

## 🆘 Common Setup Issues

### Issue: "npm: command not found"
**Solution:** Install Node.js from nodejs.org

### Issue: Unity won't open project
**Solution:** Install Unity 2021.3 LTS or newer

### Issue: Can't connect to Strapi
**Solution:** 
- Verify Strapi is running: `npm run develop`
- Check URL is correct: `http://localhost:1337`

### Issue: No images in Unity
**Solution:**
- Check Strapi permissions (Public role, find/findOne)
- Verify images are published in Strapi

### Issue: CORS errors in WebGL
**Solution:** Update `middlewares.js` as shown above

---

## ✅ Setup Verification Checklist

Before delivering to client:

- [ ] Strapi runs and accessible at localhost:1337
- [ ] Can create/edit/delete artworks in Strapi
- [ ] Unity project opens without errors
- [ ] Unity Editor mode loads artworks
- [ ] WebGL build completes successfully
- [ ] WebGL build loads artworks in browser
- [ ] Refresh (R key) works in browser
- [ ] Camera controls work
- [ ] All documentation included
- [ ] GitHub repo updated
- [ ] Distribution package created

---

## 📞 Support

If issues arise during setup:
1. Check Console (Unity) or Browser Console (F12) for errors
2. Refer to TROUBLESHOOTING.md
3. Check GitHub Issues
4. Contact developer

---

**Setup complete! Ready for delivery.** 🎉

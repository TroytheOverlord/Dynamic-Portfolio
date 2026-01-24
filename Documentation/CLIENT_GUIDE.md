# Client Deployment Guide

**For Edrex Fontanilla - Managing Your Dynamic Portfolio Independently**

This guide explains how to manage your artwork portfolio without developer assistance.

---

## 🎯 What You Can Do

✅ Add new artworks  
✅ Edit existing artworks  
✅ Delete artworks  
✅ Reorder artworks  
✅ Update descriptions and metadata  
✅ See changes live in the portfolio

**No coding required!** All changes happen through the Strapi admin panel.

---

## 🚀 Daily Usage

### Starting the System

**Option 1: Running Locally (on your computer)**

1. **Open Terminal/Command Prompt**

2. **Navigate to Strapi folder:**
   ```bash
   cd path/to/Dynamic-Portfolio/Strapi
   ```

3. **Start Strapi:**
   ```bash
   npm run develop
   ```

4. **Open browser:**
   - Go to `http://localhost:1337/admin`
   - Log in with your credentials

5. **Open portfolio:**
   - Open Unity WebGL build in browser
   - Or use Unity "Build And Run"

**Option 2: Cloud Deployment (recommended for permanent use)**
- Access admin panel at your deployed URL (e.g., `https://yourportfolio.railway.app/admin`)
- Portfolio is always online, no need to start anything

---

## ➕ Adding New Artwork

### Step-by-Step:

1. **Log into Strapi admin panel**
   - URL: `http://localhost:1337/admin` (local) or your cloud URL

2. **Click "Content Manager"** (left sidebar)

3. **Click "EdrexArtwork"**

4. **Click "Create new entry"** (top right)

5. **Fill in the form:**

   **Title:** (Required)
   - Example: "Sunset Dreams"

   **Description:** (Required)
   - Example: "A vibrant exploration of color and light"

   **Order:** (Required)
   - Enter the next number in sequence
   - If you have 8 artworks, enter `8` for the 9th
   - This controls display order (0 = first, 1 = second, etc.)

   **Images:** (Required)
   - Click "Add more files"
   - Upload your image (.jpg, .png, or .gif)
   - **Important:** Avoid .NEF, .RAW, or other camera formats
   - Convert to .JPG first if needed

   **Metadata:** (Optional)
   - Click to expand JSON editor
   - Copy and paste this template:
   ```json
   {
     "tags": ["tag1", "tag2", "tag3"],
     "year": 2026,
     "medium": "Digital Art",
     "dimensions": "1920x1080",
     "featured": false
   }
   ```
   - Customize as needed
   - Set `"featured": true` to highlight special pieces

6. **Click "Save"** (top right)

7. **Click "Publish"** (top right)

8. **Refresh your portfolio:**
   - In the WebGL browser window, press **R** key
   - New artwork appears automatically! ✨

---

## ✏️ Editing Existing Artwork

1. **Go to Content Manager → EdrexArtwork**

2. **Click on the artwork you want to edit**

3. **Make your changes:**
   - Update title, description, or metadata
   - Replace image
   - Change order number

4. **Click "Save"**

5. **Refresh portfolio (R key)** to see changes

---

## 🗑️ Deleting Artwork

1. **Go to Content Manager → EdrexArtwork**

2. **Click on artwork to delete**

3. **Click three dots (⋮)** in top right

4. **Select "Delete this entry"**

5. **Confirm deletion**

6. **Refresh portfolio (R key)** - artwork disappears

---

## 🔢 Reordering Artworks

The `Order` field controls display sequence:

**Example:**
- Order 0 → Displays first (top-left)
- Order 1 → Displays second
- Order 2 → Displays third
- etc.

**To reorder:**

1. **Decide new order**
   - Example: Move "Cascade" from position 0 to position 5

2. **Edit each affected artwork:**
   - "Cascade": Change Order from `0` to `5`
   - "Erosion": Change Order from `1` to `0`
   - etc.

3. **Save and publish each change**

4. **Refresh portfolio** - artworks rearrange!

**Tip:** You can leave gaps (0, 5, 10, 15) to make reordering easier later.

---

## 🎨 Metadata Guide

Metadata is optional but enhances the display.

### Available Fields:

```json
{
  "tags": ["array", "of", "tags"],
  "year": 2026,
  "medium": "Your medium here",
  "dimensions": "Width x Height",
  "featured": true,
  "colors": ["color1", "color2"],
  "software": "Tool name"
}
```

### Examples:

**Digital Art:**
```json
{
  "tags": ["digital", "abstract", "experimental"],
  "year": 2026,
  "medium": "Digital Painting",
  "dimensions": "3840x2160",
  "featured": false,
  "software": "Procreate"
}
```

**Photography:**
```json
{
  "tags": ["photography", "landscape", "nature"],
  "year": 2025,
  "medium": "Digital Photography",
  "dimensions": "5568x3712",
  "colors": ["blue", "green", "gold"]
}
```

**Physical Art:**
```json
{
  "tags": ["painting", "acrylic", "portrait"],
  "year": 2024,
  "medium": "Acrylic on Canvas",
  "dimensions": "24x36 inches",
  "featured": true
}
```

---

## 🖼️ Image Guidelines

### Recommended Specs:
- **Format:** .JPG or .PNG (best compatibility)
- **Size:** 1920x1080 to 3840x2160 pixels
- **File Size:** Under 5MB each (smaller = faster loading)
- **Aspect Ratio:** Any (system handles different sizes)

### ⚠️ Avoid:
- ❌ .NEF, .RAW, .CR2 (camera formats)
- ❌ Files over 10MB (slow loading)
- ❌ Very small images (<500px)

### Image Preparation:
1. Export from camera/software as .JPG
2. Resize if needed (online tools like TinyPNG.com)
3. Upload to Strapi

---

## 🌐 Viewing Your Portfolio

### Local (on your computer):
- Start Strapi: `npm run develop`
- Open WebGL build in browser
- URL usually: `http://localhost:55831` (Unity provides)

### Cloud (online):
- Just visit your deployed URL
- Example: `https://yourportfolio.netlify.app`
- Always accessible, no setup needed

### Controls:
- **Arrow Keys / WASD:** Pan camera
- **Mouse Scroll:** Zoom in/out
- **R Key:** Refresh content from CMS

---

## 🔐 Managing Users

If you want others to help manage content:

### Add a New User:

1. **Settings → Users & Permissions → Users**

2. **Click "Add new user"**

3. **Fill in details:**
   - Username
   - Email
   - Password
   - Role: Choose "Author" (can create/edit content)

4. **Click "Save"**

5. **Share login URL** and credentials with them

### Roles:
- **Super Admin:** Full access (you)
- **Editor:** Can create/edit/delete content
- **Author:** Can create/edit own content

---

## 📊 Monitoring

### Check Your Portfolio Stats:

1. **Content Manager → EdrexArtwork**
   - See total entries
   - Filter by published/draft

2. **Media Library**
   - See all uploaded images
   - Total storage used

3. **API Logs** (if enabled)
   - See how many times portfolio was viewed

---

## 🆘 Common Issues

### Issue: "Can't log into admin panel"
**Solution:** 
- Check URL is correct
- Verify Strapi is running (if local)
- Reset password if forgotten

### Issue: "New artwork doesn't appear"
**Solution:**
- Did you click "Publish"? (not just Save)
- Did you refresh the portfolio (R key)?
- Check browser console (F12) for errors

### Issue: "Image shows as gray/red square"
**Solution:**
- Verify image format is .JPG or .PNG
- Convert camera RAW files to JPG first
- Re-upload the image

### Issue: "Artworks in wrong order"
**Solution:**
- Check Order field numbers
- Lower numbers display first (0, 1, 2...)
- Edit Order numbers as needed

---

## 💾 Backup Your Content

### Regular Backups (Recommended):

**Option 1: Export from Strapi**
1. Install Strapi Export plugin
2. Settings → Import/Export → Export
3. Download JSON file
4. Store safely

**Option 2: Database Backup**
- If using cloud hosting, enable automatic backups
- Railway, Heroku, etc. offer this feature

**Option 3: Manual**
- Take screenshots of admin panel
- Keep copies of original images

---

## 🚀 Going Live (Cloud Deployment)

If you want your portfolio online 24/7:

### Deploy Strapi (CMS):

**Recommended: Railway.app**

1. Create account at railway.app
2. "New Project" → "Deploy from GitHub"
3. Connect your GitHub account
4. Select "Dynamic-Portfolio" repo
5. Railway auto-detects Strapi and deploys
6. Copy the provided URL (e.g., `https://dynamic-portfolio-production.up.railway.app`)

**Cost:** ~$5-10/month

### Deploy WebGL (Portfolio Website):

**Recommended: Netlify**

1. Create account at netlify.com
2. Drag & drop your WebGL build folder
3. Site deploys instantly
4. Copy the provided URL (e.g., `https://your-portfolio.netlify.app`)

**Cost:** Free!

### Update Unity Configuration:

1. **Edit ProjectConfig in Unity:**
   - Strapi Base URL: `https://your-railway-app.railway.app`

2. **Rebuild WebGL** (File → Build Settings → Build)

3. **Upload to Netlify again**

### Update Strapi CORS:

1. **Edit `Strapi/config/middlewares.js`:**
   ```javascript
   origin: [
     'https://your-portfolio.netlify.app',
     // Add your production URL
   ],
   ```

2. **Redeploy to Railway** (git push)

**Now your portfolio is live and accessible worldwide!** 🌍

---

## 📞 Getting Help

### Resources:
- **README.md** - Project overview
- **SETUP_GUIDE.md** - Technical setup details
- **TROUBLESHOOTING.md** - Common problems and fixes

### Contact Developer:
- If something breaks that you can't fix
- For new features or customizations
- For technical questions beyond content management

---

## ✅ Quick Reference Checklist

**To add new artwork:**
- [ ] Log into Strapi admin
- [ ] Create new EdrexArtwork entry
- [ ] Fill in Title, Description, Order
- [ ] Upload image (.JPG or .PNG)
- [ ] Add metadata (optional)
- [ ] Click Save
- [ ] Click Publish
- [ ] Press R in portfolio to refresh

**File formats:**
- ✅ .JPG, .PNG, .GIF (good)
- ❌ .NEF, .RAW, .CR2 (won't work)

**Important URLs:**
- Strapi Admin: `http://localhost:1337/admin`
- Portfolio: [Your WebGL URL]

---

**You're all set to manage your portfolio independently!** 🎨✨

For routine content updates, you won't need any developer help. Just log in, add your artworks, and they appear instantly in your portfolio.

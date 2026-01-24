# Troubleshooting Guide

Common issues and solutions for the Dynamic Portfolio System.

---

## 🔧 Strapi Issues

### Issue: Can't Access Admin Panel

**Symptoms:**
- Browser shows "This site can't be reached"
- Connection refused error

**Solutions:**

1. **Check if Strapi is running:**
   ```bash
   # Should see "Server started" in terminal
   # If not, start it:
   cd ~/my-strapi-project
   npm run develop
   ```

2. **Verify the URL:**
   - Should be: `http://localhost:1337/admin`
   - NOT: `https://` (no 's')
   - NOT: `localhost:3000` (wrong port)

3. **Check for port conflicts:**
   ```bash
   # See what's using port 1337
   lsof -i :1337
   
   # If something else is using it, kill it:
   kill -9 [PID]
   ```

---

### Issue: Login Credentials Don't Work

**Symptoms:**
- "Invalid credentials" error
- Can't log into admin panel

**Solutions:**

1. **Check credentials in README:**
   - Email and password are case-sensitive
   - Copy-paste to avoid typos

2. **Reset password:**
   ```bash
   # Stop Strapi (Ctrl+C)
   # Delete user data
   rm -rf database
   
   # Restart Strapi
   npm run develop
   
   # First screen will ask you to create new admin
   ```

3. **Check caps lock is off**

---

### Issue: Strapi Won't Start

**Symptoms:**
- Error messages when running `npm run develop`
- "Cannot find module" errors

**Solutions:**

1. **Reinstall dependencies:**
   ```bash
   cd my-strapi-project
   rm -rf node_modules
   npm install
   npm run develop
   ```

2. **Check Node.js version:**
   ```bash
   node --version
   # Should be 16.x or higher
   
   # If too old, update Node.js from nodejs.org
   ```

3. **Clear cache:**
   ```bash
   rm -rf .cache
   rm -rf build
   npm run develop
   ```

---

### Issue: Can't Upload Images

**Symptoms:**
- Upload button doesn't work
- Images don't save

**Solutions:**

1. **Check file format:**
   - ✅ Use: .jpg, .png, .gif
   - ❌ Avoid: .nef, .raw, .cr2

2. **Check file size:**
   - Max: 10MB per image
   - If larger, compress first

3. **Check permissions:**
   ```bash
   # Make sure uploads folder is writable
   chmod -R 755 public/uploads
   ```

---

### Issue: API Returns Empty Data

**Symptoms:**
- No artworks in API response
- Empty array in JSON

**Solutions:**

1. **Check if content is published:**
   - In admin panel, look for "Published" badge
   - If says "Draft", click "Publish" button

2. **Check API permissions:**
   - Settings → Users & Permissions → Roles → Public
   - Ensure "find" and "findOne" are checked for EdrexArtwork

3. **Test API directly:**
   ```bash
   # Open in browser:
   http://localhost:1337/api/edrex-artworks?populate=*
   
   # Should see JSON with your artworks
   ```

---

## 🎮 Unity Issues

### Issue: Unity Won't Open Project

**Symptoms:**
- "Failed to load" error
- Unity crashes

**Solutions:**

1. **Check Unity version:**
   - Need Unity 2021.3 LTS or newer
   - Download from unity.com

2. **Delete Library folder:**
   ```bash
   cd "Plane-Cylinder Stage 1"
   rm -rf Library
   # Unity will regenerate it
   ```

3. **Check for corrupt files:**
   - Try opening a different Unity project first
   - If that works, issue is with this project

---

### Issue: No Artworks Show in Unity Editor

**Symptoms:**
- Press Play, nothing appears
- Console shows errors

**Solutions:**

1. **Check Strapi is running:**
   ```bash
   # In separate terminal:
   cd ~/my-strapi-project
   npm run develop
   ```

2. **Check Console for errors:**
   - Look for red error messages
   - Common: "Connection refused" → Strapi not running
   - Common: "CORS policy" → See CORS section below

3. **Verify ProjectConfig:**
   - Find ProjectConfig in Project window
   - Check Strapi Base URL: `http://localhost:1337`
   - Check API Endpoint: `/api/edrex-artworks`

4. **Check GameObject references:**
   - Select StrapiManager in Hierarchy
   - Verify "config" field is assigned
   - Select ContentManager
   - Verify "apiClient" and "sectionPrefab" are assigned

---

### Issue: Images Don't Load in Unity

**Symptoms:**
- Sections appear but show gray or red squares
- No images visible

**Solutions:**

1. **Gray squares = Loading:**
   - Wait a few seconds
   - Check internet connection
   - Check Strapi is running

2. **Red squares = Error:**
   - Check image format (.nef files won't work)
   - Check image exists in Strapi uploads folder
   - Look at Console for error messages

3. **Check image URLs:**
   - Console should show: "Loading image from: http://localhost:1337/uploads/..."
   - Copy that URL and paste in browser
   - Should show the image

---

### Issue: Build Fails in Unity

**Symptoms:**
- Errors during WebGL build
- Build stops partway through

**Solutions:**

1. **Check for script errors:**
   - Fix any red errors in Console first
   - Build won't work with compile errors

2. **Clear build cache:**
   - Edit → Preferences → GI Cache → Clean Cache
   - Try building again

3. **Check disk space:**
   - WebGL builds need ~2GB free space
   - Free up disk space if needed

4. **Try different compression:**
   - Edit → Project Settings → Player → Publishing Settings
   - Change Compression Format to "Disabled"
   - Try building again

---

## 🌐 WebGL Issues

### Issue: WebGL Build Stuck at 90%

**Symptoms:**
- Loading bar stops at ~90%
- Nothing happens for several minutes

**Solutions:**

1. **Check browser console (F12):**
   - Look for JavaScript errors
   - Look for CORS errors (see CORS section below)

2. **Check Strapi is running:**
   - Open new tab: `http://localhost:1337/admin`
   - Should load admin panel
   - If not, start Strapi

3. **Hard refresh browser:**
   - Mac: Cmd+Shift+R
   - Windows: Ctrl+Shift+F5

4. **Try different browser:**
   - Chrome/Edge usually work best
   - Firefox sometimes has issues
   - Safari can be strict with CORS

---

### Issue: CORS Errors in Browser Console

**Symptoms:**
- Console shows: "blocked by CORS policy"
- Can't load data from Strapi

**Solutions:**

1. **Update Strapi CORS config:**
   ```bash
   # Stop Strapi (Ctrl+C)
   
   # Edit config file:
   nano ~/my-strapi-project/config/middlewares.js
   ```

2. **Add this configuration:**
   ```javascript
   module.exports = [
     'strapi::logger',
     'strapi::errors',
     'strapi::security',
     {
       name: 'strapi::cors',
       config: {
         enabled: true,
         origin: ['*'],  // Allow all origins (dev only)
         credentials: true,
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

3. **Save and restart Strapi:**
   ```bash
   npm run develop
   ```

4. **Refresh WebGL build** (hard refresh)

---

### Issue: Images Don't Load in WebGL

**Symptoms:**
- Sections show but images are missing
- Gray or red squares

**Solutions:**

1. **Check Network tab in DevTools:**
   - Press F12 → Network tab
   - Refresh page
   - Look for failed image requests (red/404)

2. **Check image URLs:**
   - Should be: `http://localhost:1337/uploads/...`
   - If showing different URL, check ProjectConfig

3. **Check image formats:**
   - Only .jpg, .png, .gif work in browsers
   - Convert .nef/.raw files to .jpg

4. **Check CORS** (see CORS section above)

---

### Issue: Controls Don't Work in WebGL

**Symptoms:**
- WASD/Arrow keys don't move camera
- R key doesn't refresh

**Solutions:**

1. **Click inside Unity canvas first:**
   - Browser needs focus on Unity window

2. **Check browser console:**
   - F12 → Console
   - Look for JavaScript errors

3. **Try different browser:**
   - Controls work best in Chrome/Edge

4. **Check keyboard layout:**
   - WASD based on QWERTY keyboard

---

## 📱 Content Management Issues

### Issue: New Artwork Doesn't Appear

**Symptoms:**
- Added artwork in Strapi
- Pressed R to refresh
- Doesn't show up

**Solutions:**

1. **Check if published:**
   - In Strapi, artwork must say "Published"
   - If says "Draft", click "Publish" button

2. **Verify Order field:**
   - Check Order number is set
   - Different order than existing artworks

3. **Check API response:**
   - Open: `http://localhost:1337/api/edrex-artworks?populate=*`
   - Your new artwork should be in the JSON

4. **Hard refresh WebGL:**
   - Cmd+Shift+R (Mac) or Ctrl+Shift+F5 (Windows)

---

### Issue: Artworks in Wrong Order

**Symptoms:**
- Artworks don't display in expected sequence

**Solutions:**

1. **Check Order field values:**
   - 0 displays first, 1 second, etc.
   - Make sure each artwork has unique Order number

2. **Order field is a number:**
   - Not text - must be integer
   - 0, 1, 2, 3... not "0", "1", "2"...

3. **Refresh after changing:**
   - Save → Publish → Press R in portfolio

---

### Issue: Can't Delete Artwork

**Symptoms:**
- Delete button doesn't work
- Artwork still shows after deleting

**Solutions:**

1. **Click three dots (⋮)** in top right
2. **Select "Delete this entry"**
3. **Confirm deletion**
4. **Refresh portfolio** (R key)

---

## 🔨 Common Error Messages

### "Cannot read property 'data' of undefined"

**Cause:** API response is empty or malformed

**Fix:**
1. Check Strapi is running
2. Check API permissions are set
3. Check content is published

---

### "ERR_CONNECTION_REFUSED"

**Cause:** Can't connect to Strapi

**Fix:**
1. Start Strapi: `npm run develop`
2. Check URL is correct: `localhost:1337`
3. Check firewall isn't blocking

---

### "403 Forbidden"

**Cause:** API permissions not set

**Fix:**
1. Strapi Settings → Roles → Public
2. Check "find" and "findOne" for EdrexArtwork
3. Save

---

### "Failed to load resource: net::ERR_FILE_NOT_FOUND"

**Cause:** Image file missing

**Fix:**
1. Check image exists in Strapi
2. Re-upload if needed
3. Check file path in Strapi

---

### "Invalid or unexpected token"

**Cause:** Corrupted build files

**Fix:**
1. Delete Builds folder
2. Rebuild in Unity
3. Use different compression format

---

## 🚀 Performance Issues

### Issue: WebGL Loads Very Slowly

**Symptoms:**
- Takes 30+ seconds to load
- Sluggish performance

**Solutions:**

1. **Optimize images:**
   - Compress images before upload
   - Use smaller file sizes
   - Try "small" format instead of "large"

2. **Check internet speed:**
   - Slow connection = slow image loads
   - Images load progressively

3. **Clear browser cache:**
   - Sometimes old files cause issues
   - Hard refresh or clear cache

4. **Reduce artwork count:**
   - Test with fewer artworks
   - If faster, it's a performance limit

---

### Issue: Unity Editor Running Slow

**Symptoms:**
- Laggy when pressing Play
- Low frame rate

**Solutions:**

1. **Close other applications**
2. **Reduce Unity Editor window size**
3. **Check Activity Monitor for CPU usage**
4. **Restart Unity**

---

## 🆘 Emergency Fixes

### "Everything is broken, help!"

**Nuclear option - Fresh start:**

```bash
# Backup important files first!

# 1. Save your images
cp -r ~/my-strapi-project/public/uploads ~/Desktop/uploads-backup

# 2. Delete Strapi database
cd ~/my-strapi-project
rm -rf database
rm -rf .tmp
rm -rf data

# 3. Restart Strapi
npm run develop

# 4. Create new admin account
# 5. Re-upload artworks
```

---

### "Unity project won't open at all"

**Extreme fix:**

```bash
# 1. Delete Unity cache
cd "Plane-Cylinder Stage 1"
rm -rf Library
rm -rf Temp
rm -rf Logs

# 2. Reopen in Unity Hub
# Unity will reimport everything (takes time)
```

---

## 📞 When to Ask for Help

Contact developer if:

- ✅ Issue persists after trying solutions above
- ✅ Seeing errors not listed in this guide
- ✅ Need custom features or changes
- ✅ Want help with deployment
- ✅ Need training on specific features

---

## 📝 Reporting Issues

When asking for help, provide:

1. **What you were trying to do**
2. **What happened instead**
3. **Error messages** (copy from Console)
4. **Screenshots** if relevant
5. **What you already tried**

This helps diagnose issues faster!

---

## ✅ Quick Diagnostic Checklist

Before deep troubleshooting, check:

- [ ] Strapi is running (`npm run develop`)
- [ ] Can access admin panel (`localhost:1337/admin`)
- [ ] Content is published (not draft)
- [ ] Images are proper format (.jpg/.png)
- [ ] Unity project has no compile errors
- [ ] Browser is up to date
- [ ] Checked browser console (F12) for errors

Most issues are one of these! ✨

---

**Last Updated:** January 20, 2026

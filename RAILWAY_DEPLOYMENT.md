# 🚂 Railway Deployment Guide - Super Easy!

## Why Railway?
- ✅ Excellent .NET support
- ✅ $5 free credit (lasts ~2-3 months for hobby projects)
- ✅ Auto-detects .NET projects
- ✅ Simpler than Render
- ✅ Fast deployment

---

## 🚀 Deploy Backend to Railway

### Step 1: Sign Up
1. Go to: https://railway.app/
2. Click **"Login"** (top right)
3. Choose **"Login with GitHub"**
4. Authorize Railway to access your GitHub

### Step 2: Create New Project
1. Click **"New Project"**
2. Select **"Deploy from GitHub repo"**
3. Find and select **"HR-System"**
4. Click on your repository

### Step 3: Configure Service
1. Railway will detect your project
2. Click **"Add variables"** or **"Variables"** tab
3. Add these environment variables:

```
ASPNETCORE_ENVIRONMENT=Production
Jwt__Key=YourSuperSecretKeyForJWTTokenGenerationMustBeAtLeast32CharactersLong!
Jwt__Issuer=HRSystemAPI
Jwt__Audience=HRSystemClient
AllowedOrigins__0=https://your-vercel-app.vercel.app
```

### Step 4: Set Root Directory
1. Go to **Settings** tab
2. Find **"Root Directory"**
3. Set to: `Backend`
4. Click **"Save"**

### Step 5: Deploy
1. Go to **"Deployments"** tab
2. Railway will automatically start building
3. Wait 3-5 minutes for deployment
4. Look for **"Success"** status

### Step 6: Get Your URL
1. Go to **"Settings"** tab
2. Scroll to **"Domains"**
3. Click **"Generate Domain"**
4. Copy your URL: `https://hr-system-production.up.railway.app`

---

## ✅ That's It!

Your backend is now live on Railway! 🎉

**Your API URL will be something like:**
```
https://hr-system-production.up.railway.app/api
```

---

## 🔧 Troubleshooting

### If build fails:
1. Check **"Deployments"** tab for logs
2. Make sure **Root Directory** is set to `Backend`
3. Check environment variables are correct

### If app crashes:
1. Click on the deployment
2. Check **"Deploy Logs"**
3. Look for error messages

---

## 💰 Free Tier Info

Railway gives you:
- **$5 free credit per month**
- **500 hours of usage**
- **100 GB bandwidth**

This is MORE than enough for a portfolio/demo project!

---

## Next Step

Once deployed, copy your Railway URL and update Vercel:
1. Go to Vercel → Settings → Environment Variables
2. Add/Update `VITE_API_URL` = `https://your-railway-url.railway.app/api`
3. Redeploy Vercel



# 🚀 Complete Deployment Guide - Vercel + Render

This guide will walk you through deploying:
- **Frontend** → Vercel (Free tier)
- **Backend** → Render (Free tier)

---

## 📋 Prerequisites

Before starting, you need:
1. ✅ GitHub account (create at https://github.com)
2. ✅ Vercel account (create at https://vercel.com - sign up with GitHub)
3. ✅ Render account (create at https://render.com - sign up with GitHub)
4. ✅ Git installed on your computer

**Time Required**: 30-45 minutes

---

## Part 1: Prepare Your Code (5 minutes)

### Step 1.1: Initialize Git Repository

Open terminal in your project root and run:

```bash
cd C:\Users\rohit\Desktop\HR-System
git init
git add .
git commit -m "Initial commit - HR Management System"
```

### Step 1.2: Create GitHub Repository

1. Go to https://github.com
2. Click the **"+"** icon → **"New repository"**
3. Name it: `hr-management-system`
4. **Don't** check "Initialize with README" (already have files)
5. Click **"Create repository"**

### Step 1.3: Push to GitHub

Copy the commands from GitHub (they'll look like this):

```bash
git remote add origin https://github.com/YOUR_USERNAME/hr-management-system.git
git branch -M main
git push -u origin main
```

Replace `YOUR_USERNAME` with your actual GitHub username.

✅ **Checkpoint**: Visit your GitHub repository - you should see all your files!

---

## Part 2: Deploy Backend to Render (15 minutes)

### Step 2.1: Sign Up for Render

1. Go to https://render.com
2. Click **"Get Started"**
3. Sign up with **GitHub** (easiest option)
4. Authorize Render to access your GitHub

### Step 2.2: Create New Web Service

1. Click **"New +"** → **"Web Service"**
2. Click **"Connect" next to your `hr-management-system` repository
3. If you don't see it, click **"Configure account"** → Give access to the repository

### Step 2.3: Configure the Web Service

Fill in these details:

| Field | Value |
|-------|-------|
| **Name** | `hr-system-api` (or any name you like) |
| **Region** | Choose closest to you |
| **Branch** | `main` |
| **Root Directory** | `Backend` |
| **Runtime** | `.NET` |
| **Build Command** | `dotnet publish -c Release -o out` |
| **Start Command** | `dotnet out/HRSystemAPI.dll` |
| **Instance Type** | **Free** |

### Step 2.4: Add Environment Variables

Scroll down to **"Environment Variables"** section and add these:

| Key | Value |
|-----|-------|
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `Jwt__Key` | `YourSuperSecretKeyForJWTTokenGenerationMustBeAtLeast32CharactersLong!` |
| `Jwt__Issuer` | `HRSystemAPI` |
| `Jwt__Audience` | `HRSystemClient` |
| `AllowedOrigins__0` | `http://localhost:5173` (we'll update this after frontend deployment) |

### Step 2.5: Deploy!

1. Click **"Create Web Service"**
2. Wait 5-10 minutes for deployment
3. You'll see logs scrolling - this is normal!

### Step 2.6: Get Your Backend URL

Once deployed:
1. Look for **"Your service is live 🎉"**
2. Copy your backend URL (looks like: `https://hr-system-api.onrender.com`)
3. **Save this URL** - you'll need it for frontend!

### Step 2.7: Test Your Backend

1. Open: `https://YOUR-BACKEND-URL.onrender.com/swagger`
2. You should see Swagger API documentation
3. Try the login endpoint:
   - Click **POST /api/auth/login**
   - Click **"Try it out"**
   - Enter: `{"username": "admin", "password": "admin123"}`
   - Click **"Execute"**
   - You should get a token! ✅

⚠️ **Note**: First request might be slow (free tier sleeps after inactivity)

---

## Part 3: Deploy Frontend to Vercel (10 minutes)

### Step 3.1: Sign Up for Vercel

1. Go to https://vercel.com
2. Click **"Sign Up"**
3. Choose **"Continue with GitHub"**
4. Authorize Vercel

### Step 3.2: Import Your Project

1. Click **"Add New..."** → **"Project"**
2. Find your `hr-management-system` repository
3. Click **"Import"**

### Step 3.3: Configure Project

| Field | Value |
|-------|-------|
| **Framework Preset** | Vite |
| **Root Directory** | `frontend` |
| **Build Command** | `npm run build` |
| **Output Directory** | `dist` |
| **Install Command** | `npm install` |

### Step 3.4: Add Environment Variable

**CRITICAL STEP**: Add your backend URL

1. Click **"Environment Variables"**
2. Add:
   - **Key**: `VITE_API_URL`
   - **Value**: `https://YOUR-BACKEND-URL.onrender.com/api`
   - (Replace with your actual Render backend URL)
3. Check all environments (Production, Preview, Development)

### Step 3.5: Deploy!

1. Click **"Deploy"**
2. Wait 2-3 minutes
3. You'll see **"Congratulations!"** when done

### Step 3.6: Get Your Frontend URL

1. Click **"Visit"** or copy the URL
2. It looks like: `https://hr-management-system-xyz.vercel.app`
3. **Save this URL**

---

## Part 4: Update Backend CORS (5 minutes)

Now that you have your frontend URL, update backend to accept requests from it:

### Step 4.1: Update Render Environment Variable

1. Go back to Render dashboard
2. Click your **hr-system-api** service
3. Go to **"Environment"** tab
4. Add new variable:
   - **Key**: `AllowedOrigins__1`
   - **Value**: `https://your-app.vercel.app` (your actual Vercel URL)
5. Click **"Save Changes"**
6. Service will auto-redeploy (wait 2-3 minutes)

---

## Part 5: Test Your Deployed App (5 minutes)

### Step 5.1: Open Your App

1. Go to your Vercel URL: `https://your-app.vercel.app`
2. You should see the beautiful home page!

### Step 5.2: Test Login

1. Click **"Login"** or **"Get Started"**
2. Enter:
   - Username: `admin`
   - Password: `admin123`
3. Click **"Sign In"**

✅ **Success**: You should be redirected to the dashboard!

### Step 5.3: Test Features

Try these to make sure everything works:
- ✅ View Dashboard
- ✅ Navigate to Employees
- ✅ Add a test employee
- ✅ View Reports
- ✅ Check Analytics

---

## 🎉 Congratulations!

Your app is now live and accessible from anywhere in the world!

### Your URLs:
- **Frontend**: https://your-app.vercel.app
- **Backend**: https://your-backend.onrender.com
- **API Docs**: https://your-backend.onrender.com/swagger

### Share Your App:
- Send the Vercel URL to anyone
- They can access it from any device
- Login credentials: admin / admin123

---

## 🔧 Updating Your Deployment

### To Update Frontend:
```bash
# Make your changes
git add .
git commit -m "Update frontend"
git push origin main
```
Vercel automatically deploys on every push! ✨

### To Update Backend:
```bash
# Make your changes
git add .
git commit -m "Update backend"
git push origin main
```
Render automatically deploys on every push! ✨

---

## ⚠️ Important Notes

### Free Tier Limitations:

**Render (Backend)**:
- ✅ Free tier available
- ⚠️ Sleeps after 15 minutes of inactivity
- ⚠️ First request after sleep takes ~30 seconds
- 💡 Tip: Use a uptime monitor like UptimeRobot (free) to keep it awake

**Vercel (Frontend)**:
- ✅ Completely free for personal projects
- ✅ No sleep time
- ✅ Fast global CDN
- ✅ Automatic HTTPS

### Database:
- Currently using SQLite
- ⚠️ Data may reset on Render free tier
- 💡 For production, consider upgrading to PostgreSQL (paid plan)

---

## 🐛 Troubleshooting

### Frontend shows "Connection Refused"
**Solution**: 
1. Check backend is deployed and running
2. Verify `VITE_API_URL` environment variable in Vercel
3. Make sure it ends with `/api` and no trailing slash

### Login fails
**Solution**:
1. Open browser DevTools (F12)
2. Check Console for errors
3. Check Network tab - is API call reaching backend?
4. Verify CORS is configured correctly

### Backend not responding
**Solution**:
1. Check Render logs (Logs tab in Render dashboard)
2. Service might be sleeping (first request takes 30s)
3. Check environment variables are set correctly

### Changes not appearing
**Solution**:
1. Check GitHub - are changes pushed?
2. Check Vercel/Render - did deployment succeed?
3. Clear browser cache (Ctrl+Shift+Delete)

---

## 📱 Next Steps

### Custom Domain (Optional):
1. Buy a domain (Namecheap, GoDaddy)
2. Add to Vercel: Settings → Domains
3. Update DNS records as instructed

### Database Upgrade (Optional):
1. Create PostgreSQL database on Render
2. Update connection string
3. Run migrations

### Monitoring (Recommended):
1. Use UptimeRobot to keep backend awake
2. Set up error tracking (Sentry)
3. Add analytics (Google Analytics)

---

## 🎓 What You've Learned

✅ Git and GitHub basics  
✅ Deploying .NET apps to Render  
✅ Deploying React apps to Vercel  
✅ Environment variables  
✅ CORS configuration  
✅ CI/CD (automatic deployments)  

**You're now a deployment expert! 🚀**

---

Need help? Check the troubleshooting section or contact support:
- Vercel Support: https://vercel.com/support
- Render Support: https://render.com/docs


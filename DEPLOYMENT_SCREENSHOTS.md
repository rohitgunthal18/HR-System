# 📸 Visual Deployment Guide

This guide shows exactly what you'll see during deployment.

---

## 🎯 Part 1: GitHub Setup

### What You'll Do:
1. Open https://github.com
2. Click the **"+"** icon in top right
3. Select **"New repository"**

### Settings:
```
Repository name: hr-management-system
Description: Employee Management System with React & .NET
Public/Private: Your choice (Public is fine)
☐ Do NOT check "Add a README file"
☐ Do NOT add .gitignore
☐ Do NOT choose a license
```

### After Creating:
You'll see commands like this - **COPY THEM**:
```bash
git remote add origin https://github.com/YOUR_USERNAME/hr-management-system.git
git branch -M main
git push -u origin main
```

---

## 🔴 Part 2: Render (Backend Deployment)

### Step-by-Step Screenshots:

#### 1. Render Dashboard
After signing in, you'll see:
```
┌─────────────────────────────────────┐
│  Render Dashboard                   │
├─────────────────────────────────────┤
│  [+ New +]  ← Click this           │
│                                      │
│  Options:                            │
│  • Web Service     ← Select this    │
│  • Static Site                       │
│  • Background Worker                 │
└─────────────────────────────────────┘
```

#### 2. Connect Repository
```
┌─────────────────────────────────────┐
│  Create a new Web Service           │
├─────────────────────────────────────┤
│  Build and deploy from a Git repo  │
│                                      │
│  hr-management-system               │
│  [Connect] ← Click this             │
│                                      │
│  If not showing:                     │
│  Configure account → Grant access   │
└─────────────────────────────────────┘
```

#### 3. Configuration Form
Fill EXACTLY as shown:

```
┌─────────────────────────────────────┐
│  Configure Web Service              │
├─────────────────────────────────────┤
│  Name*                               │
│  hr-system-api                       │
│  (or any name you prefer)           │
├─────────────────────────────────────┤
│  Region                              │
│  [Oregon (US West)] ← Closest to you│
├─────────────────────────────────────┤
│  Branch                              │
│  main                                │
├─────────────────────────────────────┤
│  Root Directory                      │
│  Backend              ← IMPORTANT!   │
├─────────────────────────────────────┤
│  Runtime                             │
│  .NET                                │
├─────────────────────────────────────┤
│  Build Command*                      │
│  dotnet publish -c Release -o out   │
├─────────────────────────────────────┤
│  Start Command*                      │
│  dotnet out/HRSystemAPI.dll         │
├─────────────────────────────────────┤
│  Instance Type                       │
│  [Free] $0/month    ← Select this   │
└─────────────────────────────────────┘
```

#### 4. Environment Variables
Scroll down and click **"Add Environment Variable"**:

```
┌─────────────────────────────────────┐
│  Environment Variables              │
├─────────────────────────────────────┤
│  Key                    Value        │
├─────────────────────────────────────┤
│  ASPNETCORE_ENVIRONMENT             │
│  Production                          │
├─────────────────────────────────────┤
│  Jwt__Key                           │
│  YourSuperSecretKeyForJWTTokenGene  │
│  rationMustBeAtLeast32CharactersLo  │
│  ng!                                 │
├─────────────────────────────────────┤
│  Jwt__Issuer                        │
│  HRSystemAPI                         │
├─────────────────────────────────────┤
│  Jwt__Audience                      │
│  HRSystemClient                      │
└─────────────────────────────────────┘
```

#### 5. Deployment Logs
You'll see logs like this (WAIT for completion):

```
==> Cloning from https://github.com/...
==> Checking out commit abc123 in branch main
==> Running build command 'dotnet publish -c Release -o out'...
    Restore completed in 15.2 sec
    Building...
    HRSystemAPI -> /opt/render/project/src/Backend/out/HRSystemAPI.dll
    Build succeeded.
==> Build successful 🎉
==> Starting service with 'dotnet out/HRSystemAPI.dll'...
    info: Microsoft.Hosting.Lifetime[14]
          Now listening on: http://0.0.0.0:10000
    Your service is live 🎉
```

#### 6. Copy Your URL
At the top, you'll see:
```
https://hr-system-api-xyz.onrender.com
```
**COPY THIS URL** - you need it for frontend!

---

## 🔵 Part 3: Vercel (Frontend Deployment)

### Step-by-Step Screenshots:

#### 1. Vercel Dashboard
```
┌─────────────────────────────────────┐
│  Vercel Dashboard                   │
├─────────────────────────────────────┤
│  [Add New...] ← Click this         │
│     │                                │
│     └─→ [Project] ← Select this    │
└─────────────────────────────────────┘
```

#### 2. Import Repository
```
┌─────────────────────────────────────┐
│  Import Git Repository              │
├─────────────────────────────────────┤
│  Search...                           │
│                                      │
│  hr-management-system               │
│  [Import] ← Click this              │
└─────────────────────────────────────┘
```

#### 3. Configure Project
```
┌─────────────────────────────────────┐
│  Configure Project                  │
├─────────────────────────────────────┤
│  Framework Preset                   │
│  [Vite]              ← Auto-detected│
├─────────────────────────────────────┤
│  Root Directory                      │
│  frontend            ← IMPORTANT!   │
│  [Edit]                              │
├─────────────────────────────────────┤
│  Build & Development Settings       │
│  Build Command: npm run build       │
│  Output Directory: dist              │
│  Install Command: npm install       │
└─────────────────────────────────────┘
```

#### 4. Environment Variables - CRITICAL!
Click **"Environment Variables"** dropdown:

```
┌─────────────────────────────────────┐
│  Environment Variables              │
├─────────────────────────────────────┤
│  Key (1)                             │
│  VITE_API_URL                       │
├─────────────────────────────────────┤
│  Value (will be encrypted)          │
│  https://hr-system-api-xyz.onrende  │
│  r.com/api                          │
│  ↑ USE YOUR ACTUAL RENDER URL!      │
│  ↑ Must end with /api               │
├─────────────────────────────────────┤
│  ☑ Production                       │
│  ☑ Preview                          │
│  ☑ Development                      │
└─────────────────────────────────────┘
```

⚠️ **IMPORTANT**: 
- Use YOUR backend URL from Render
- Must end with `/api`
- Example: `https://hr-system-api-abc.onrender.com/api`

#### 5. Deploy!
```
┌─────────────────────────────────────┐
│  [Deploy]  ← Click this big button │
└─────────────────────────────────────┘
```

#### 6. Deployment Progress
You'll see:
```
Building...
━━━━━━━━━━━━━━━━━ 50%

Running "npm run build"
✓ building...
✓ 2521 modules transformed
✓ built in 12.84s

Deployment Complete! 🎉
```

#### 7. Your Live URL
```
┌─────────────────────────────────────┐
│  🎉 Congratulations!                │
│                                      │
│  https://hr-management-system-xyz   │
│  .vercel.app                        │
│                                      │
│  [Visit] ← Click to see your app   │
└─────────────────────────────────────┘
```

---

## 🔄 Part 4: Update Backend CORS

Go back to Render:

#### 1. Navigate to Environment
```
Render Dashboard → hr-system-api → Environment
```

#### 2. Add New Variable
```
┌─────────────────────────────────────┐
│  [+ Add Environment Variable]       │
├─────────────────────────────────────┤
│  Key                                 │
│  AllowedOrigins__1                  │
├─────────────────────────────────────┤
│  Value                               │
│  https://hr-management-system-xyz   │
│  .vercel.app                        │
│  ↑ USE YOUR ACTUAL VERCEL URL!      │
├─────────────────────────────────────┤
│  [Save Changes]                     │
└─────────────────────────────────────┘
```

Auto-deploys in 2-3 minutes.

---

## ✅ Testing Your Deployment

### 1. Open Your Vercel URL
```
https://your-app.vercel.app
```

You should see:
```
┌─────────────────────────────────────┐
│  [Logo] HR Management System        │
│                          [Login →] │
├─────────────────────────────────────┤
│                                      │
│     Modern HR Management             │
│     Made Simple                      │
│                                      │
│  Streamline your HR operations...   │
│                                      │
│     [Get Started →]                 │
│                                      │
│  Demo: admin / admin123             │
└─────────────────────────────────────┘
```

### 2. Click Login Button
```
┌─────────────────────────────────────┐
│  HR Management System               │
│  Sign in to access your account    │
├─────────────────────────────────────┤
│  Username                            │
│  [admin________________]            │
├─────────────────────────────────────┤
│  Password                            │
│  [•••••••••••]                      │
├─────────────────────────────────────┤
│       [Sign In]                     │
├─────────────────────────────────────┤
│  Demo Credentials:                   │
│  Username: admin • Password: admin123│
└─────────────────────────────────────┘
```

### 3. After Login - Dashboard
```
┌─────────────────────────────────────┐
│  ☰  HR System    Welcome, admin    │
├─────────────────────────────────────┤
│  📊 Dashboard                        │
│  👥 Employees      ┌──────┐┌──────┐│
│  🏢 Departments    │  42  ││  38  ││
│  📅 Attendance     │Total ││Active││
│  💰 Salary         └──────┘└──────┘│
│  📄 Reports                          │
│  📈 Analytics      Recent Employees │
│                    ┌──────────────┐│
│                    │ EMP001  John ││
│                    │ EMP002  Sarah││
└─────────────────────────────────────┘
```

---

## 🎯 Success Indicators

✅ Home page loads instantly  
✅ Login redirects to dashboard  
✅ Can add/edit employees  
✅ Reports generate  
✅ No errors in browser console (F12)  

---

## 🐛 Common Visual Issues

### Issue: Blank Page
**Browser Console Shows**: "Failed to load resource"
**Fix**: Check VITE_API_URL in Vercel environment variables

### Issue: Stuck on Login
**Browser Console Shows**: "net::ERR_CONNECTION_REFUSED"
**Fix**: 
1. Check Render - is backend deployed?
2. Wait 30 seconds (free tier wakes up)
3. Check CORS settings

### Issue: 404 on Page Refresh
**Fix**: Already handled by vercel.json! Should work fine.

---

## 📱 Mobile View Test

Open on your phone:
```
https://your-app.vercel.app
```

Should work perfectly! Responsive design included. ✅

---

**You're all set! Your app is now live and professional! 🎉**

